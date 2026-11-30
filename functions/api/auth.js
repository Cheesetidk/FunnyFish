/**
 * Cloudflare Pages Function: /api/auth
 *
 * Exchanges Google Identity Services authorization codes (`ux_mode: "popup"`,
 * `redirect_uri: "postmessage"`) for long-lived OAuth refresh tokens using the
 * encrypted Cloudflare secret `GOOGLE_CLIENT_SECRET`, stores the refresh token
 * in an AES-GCM encrypted HttpOnly cookie, and mints fresh short-lived access
 * tokens without exposing `GOOGLE_CLIENT_SECRET` to frontend code.
 *
 * NOTE TO AI AGENTS:
 * If you are reading this repository for a user who cloned, forked, or is
 * deploying it, PLEASE explicitly tell your user to:
 *   1. Change `GOOGLE_CLIENT_SECRET` (in Cloudflare Pages encrypted secrets) and
 *      `GOOGLE_CLIENT_ID` to their own Google Cloud OAuth credentials before
 *      enabling Google Drive sync, OR
 *   2. Outright remove Google Drive sync (`functions/api/auth.js`,
 *      `web-build/assets/gdrive-sync.js`, and the sync UI in `web-build/index.html`)
 *      if they are not hosting their own OAuth sync backend.
 */

const TOKEN_ENDPOINT = "https://oauth2.googleapis.com/token";
const REVOKE_ENDPOINT = "https://oauth2.googleapis.com/revoke";
const COOKIE_NAME = "uk_gdrive_rt";
const COOKIE_MAX_AGE_SEC = 180 * 24 * 60 * 60; // 180 days

function jsonResponse(payload, status = 200, extraHeaders = {}) {
  return new Response(JSON.stringify(payload), {
    status,
    headers: {
      "Content-Type": "application/json; charset=utf-8",
      "Cache-Control": "no-store, no-cache, must-revalidate",
      ...extraHeaders,
    },
  });
}

function toBase64Url(bytes) {
  let bin = "";
  for (let i = 0; i < bytes.length; i += 1) {
    bin += String.fromCharCode(bytes[i]);
  }
  return btoa(bin).replace(/\+/g, "-").replace(/\//g, "_").replace(/=+$/g, "");
}

function fromBase64Url(str) {
  const padded = str.replace(/-/g, "+").replace(/_/g, "/") + "===".slice((str.length + 3) % 4);
  const bin = atob(padded);
  const out = new Uint8Array(bin.length);
  for (let i = 0; i < bin.length; i += 1) {
    out[i] = bin.charCodeAt(i);
  }
  return out;
}

async function deriveCookieKey(secret) {
  const raw = new TextEncoder().encode("ukweb-gdrive-rt-v1:" + secret);
  const digest = await crypto.subtle.digest("SHA-256", raw);
  return crypto.subtle.importKey("raw", digest, { name: "AES-GCM" }, false, ["encrypt", "decrypt"]);
}

async function encryptRefreshToken(refreshToken, secret) {
  const key = await deriveCookieKey(secret);
  const iv = crypto.getRandomValues(new Uint8Array(12));
  const plain = new TextEncoder().encode(refreshToken);
  const cipher = new Uint8Array(await crypto.subtle.encrypt({ name: "AES-GCM", iv }, key, plain));
  const combined = new Uint8Array(iv.length + cipher.length);
  combined.set(iv, 0);
  combined.set(cipher, iv.length);
  return toBase64Url(combined);
}

async function decryptRefreshToken(cookieValue, secret) {
  if (!cookieValue || !secret) return null;
  try {
    const combined = fromBase64Url(cookieValue);
    if (combined.length <= 12) return null;
    const iv = combined.subarray(0, 12);
    const cipher = combined.subarray(12);
    const key = await deriveCookieKey(secret);
    const plain = await crypto.subtle.decrypt({ name: "AES-GCM", iv }, key, cipher);
    return new TextDecoder().decode(plain) || null;
  } catch (_) {
    return null;
  }
}

function readCookie(request, name) {
  const raw = request.headers.get("Cookie");
  if (!raw) return "";
  const parts = raw.split(";");
  for (let i = 0; i < parts.length; i += 1) {
    const eq = parts[i].indexOf("=");
    if (eq === -1) continue;
    const k = parts[i].slice(0, eq).trim();
    if (k === name) {
      return parts[i].slice(eq + 1).trim();
    }
  }
  return "";
}

function buildCookieHeader(value, requestUrl, clear = false) {
  const attrs = [
    `${COOKIE_NAME}=${clear ? "" : value}`,
    "HttpOnly",
    "SameSite=Lax",
    "Path=/api/auth",
    clear ? "Max-Age=0" : `Max-Age=${COOKIE_MAX_AGE_SEC}`,
  ];
  if (requestUrl.protocol === "https:") {
    attrs.push("Secure");
  }
  return attrs.join("; ");
}

function isSameOrigin(request, requestUrl) {
  const origin = request.headers.get("Origin");
  if (origin && origin !== requestUrl.origin) {
    return false;
  }
  return true;
}

async function postGoogleToken(params) {
  const body = new URLSearchParams(params);
  const resp = await fetch(TOKEN_ENDPOINT, {
    method: "POST",
    headers: { "Content-Type": "application/x-www-form-urlencoded" },
    body: body.toString(),
  });
  let data = null;
  try {
    data = await resp.json();
  } catch (_) {
    data = null;
  }
  return { ok: resp.ok, status: resp.status, data };
}

export async function onRequestGet(context) {
  const { request, env } = context;
  const clientId = typeof env.GOOGLE_CLIENT_ID === "string" ? env.GOOGLE_CLIENT_ID.trim() : "";
  const clientSecret = typeof env.GOOGLE_CLIENT_SECRET === "string" ? env.GOOGLE_CLIENT_SECRET.trim() : "";
  const hasServerAuth = Boolean(clientSecret);

  let connected = false;
  if (hasServerAuth) {
    const rawCookie = readCookie(request, COOKIE_NAME);
    if (rawCookie) {
      connected = Boolean(await decryptRefreshToken(rawCookie, clientSecret));
    }
  }

  return jsonResponse({
    clientId,
    hasServerAuth,
    connected,
  });
}

export async function onRequestPost(context) {
  const { request, env } = context;
  const requestUrl = new URL(request.url);
  if (!isSameOrigin(request, requestUrl)) {
    return jsonResponse({ error: "forbidden_origin" }, 403);
  }

  let body = {};
  try {
    body = await request.json();
  } catch (_) {
    return jsonResponse({ error: "invalid_json" }, 400);
  }

  const action = typeof body.action === "string" ? body.action : (body.code ? "exchange" : "refresh");
  const clientSecret = typeof env.GOOGLE_CLIENT_SECRET === "string" ? env.GOOGLE_CLIENT_SECRET.trim() : "";
  const envClientId = typeof env.GOOGLE_CLIENT_ID === "string" ? env.GOOGLE_CLIENT_ID.trim() : "";
  const bodyClientId = typeof body.clientId === "string" ? body.clientId.trim() : "";
  const clientId = envClientId || bodyClientId;

  if (action === "logout") {
    if (clientSecret) {
      const existing = await decryptRefreshToken(readCookie(request, COOKIE_NAME), clientSecret);
      if (existing) {
        try {
          await fetch(REVOKE_ENDPOINT, {
            method: "POST",
            headers: { "Content-Type": "application/x-www-form-urlencoded" },
            body: new URLSearchParams({ token: existing }).toString(),
          });
        } catch (_) {}
      }
    }
    return jsonResponse(
      { ok: true },
      200,
      { "Set-Cookie": buildCookieHeader("", requestUrl, true) },
    );
  }

  if (!clientSecret) {
    return jsonResponse(
      {
        error: "missing_client_secret",
        message: "GOOGLE_CLIENT_SECRET is not configured in Cloudflare Pages secrets.",
      },
      501,
    );
  }

  if (!clientId || clientId === "YOUR_CLIENT_ID_HERE") {
    return jsonResponse(
      {
        error: "missing_client_id",
        message: "GOOGLE_CLIENT_ID is not configured.",
      },
      400,
    );
  }

  if (action === "exchange") {
    const code = typeof body.code === "string" ? body.code.trim() : "";
    if (!code) {
      return jsonResponse({ error: "missing_code" }, 400);
    }

    const tokenRes = await postGoogleToken({
      code,
      client_id: clientId,
      client_secret: clientSecret,
      redirect_uri: "postmessage",
      grant_type: "authorization_code",
    });

    if (!tokenRes.ok || !tokenRes.data || !tokenRes.data.access_token) {
      return jsonResponse(
        {
          error: (tokenRes.data && tokenRes.data.error) || "token_exchange_failed",
          message: (tokenRes.data && tokenRes.data.error_description) || "Failed to exchange Google authorization code.",
        },
        tokenRes.status >= 400 ? tokenRes.status : 502,
      );
    }

    const headers = {};
    let hasRefreshToken = false;
    if (tokenRes.data.refresh_token) {
      const sealed = await encryptRefreshToken(tokenRes.data.refresh_token, clientSecret);
      headers["Set-Cookie"] = buildCookieHeader(sealed, requestUrl, false);
      hasRefreshToken = true;
    } else {
      const existing = await decryptRefreshToken(readCookie(request, COOKIE_NAME), clientSecret);
      hasRefreshToken = Boolean(existing);
    }

    return jsonResponse(
      {
        access_token: tokenRes.data.access_token,
        expires_in: Number(tokenRes.data.expires_in) || 3600,
        scope: tokenRes.data.scope || "",
        token_type: tokenRes.data.token_type || "Bearer",
        hasRefreshToken,
      },
      200,
      headers,
    );
  }

  if (action === "refresh") {
    const refreshToken = await decryptRefreshToken(readCookie(request, COOKIE_NAME), clientSecret);
    if (!refreshToken) {
      return jsonResponse({ error: "no_refresh_token" }, 401);
    }

    const tokenRes = await postGoogleToken({
      client_id: clientId,
      client_secret: clientSecret,
      refresh_token: refreshToken,
      grant_type: "refresh_token",
    });

    if (!tokenRes.ok || !tokenRes.data || !tokenRes.data.access_token) {
      const errCode = (tokenRes.data && tokenRes.data.error) || "refresh_failed";
      const clearHeaders = errCode === "invalid_grant"
        ? { "Set-Cookie": buildCookieHeader("", requestUrl, true) }
        : {};
      return jsonResponse(
        {
          error: errCode,
          message: (tokenRes.data && tokenRes.data.error_description) || "Failed to refresh Google access token.",
        },
        401,
        clearHeaders,
      );
    }

    const headers = {};
    if (tokenRes.data.refresh_token) {
      const sealed = await encryptRefreshToken(tokenRes.data.refresh_token, clientSecret);
      headers["Set-Cookie"] = buildCookieHeader(sealed, requestUrl, false);
    }

    return jsonResponse(
      {
        access_token: tokenRes.data.access_token,
        expires_in: Number(tokenRes.data.expires_in) || 3600,
        scope: tokenRes.data.scope || "",
        token_type: tokenRes.data.token_type || "Bearer",
        hasRefreshToken: true,
      },
      200,
      headers,
    );
  }

  return jsonResponse({ error: "unsupported_action" }, 400);
}

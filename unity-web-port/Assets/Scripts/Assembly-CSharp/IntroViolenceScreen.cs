using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

public class IntroViolenceScreen : MonoBehaviour
{
	private Image img;

	private float fadeAmount;

	private bool fade;

	private float targetAlpha = 1f;

	private VideoPlayer vp;

	private bool videoOver;

	[SerializeField]
	private GameObject loadingScreen;

	[SerializeField]
	private Image red;

	private bool shouldLoadTutorial;

	private bool bundlesLoaded;

#if UNITY_WEBGL && !UNITY_EDITOR
	private bool webglVideoStarted;

	private float webglElapsed;
#endif

	private void Start()
	{
		img = GetComponent<Image>();
		vp = GetComponent<VideoPlayer>();
		vp.SetDirectAudioVolume(0, MonoSingleton<PrefsManager>.Instance.GetFloat("allVolume") / 2f);
#if UNITY_WEBGL && !UNITY_EDITOR
		string videoUrl = System.IO.Path.Combine(Application.streamingAssetsPath, "splashscreen.webm");
		vp.clip = null;
		vp.source = VideoSource.Url;
		vp.url = videoUrl;
		vp.SetDirectAudioMute(0, true);
		vp.errorReceived += OnWebGLVideoError;
		vp.loopPointReached += OnWebGLVideoFinished;
		vp.Prepare();
		vp.Play();
#endif
		if ((bool)loadingScreen && loadingScreen.TryGetComponent<AudioSource>(out var component))
		{
			component.volume = MonoSingleton<PrefsManager>.Instance.GetFloat("allVolume") / 2f;
		}
		Application.targetFrameRate = Screen.currentResolution.refreshRate;
		QualitySettings.vSyncCount = (MonoSingleton<PrefsManager>.Instance.GetBoolLocal("vSync") ? 1 : 0);
		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = false;
	}

	private string GetTargetScene()
	{
		shouldLoadTutorial = !GameProgressSaver.GetIntro() || !GameProgressSaver.GetTutorial();
		if (!shouldLoadTutorial)
		{
			return "Main Menu";
		}
		return "Tutorial";
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
		{
			Skip();
		}
		if (Gamepad.current != null && (Gamepad.current.startButton.wasPressedThisFrame || Gamepad.current.buttonSouth.wasPressedThisFrame))
		{
			Skip();
		}
#if UNITY_WEBGL && !UNITY_EDITOR
		webglElapsed += Time.unscaledDeltaTime;
		if (!webglVideoStarted && vp.isPlaying)
		{
			webglVideoStarted = true;
		}
		if (!videoOver && ((webglVideoStarted && vp.isPaused) || (!webglVideoStarted && webglElapsed > 4f)))
		{
			videoOver = true;
			vp.Stop();
			Invoke("FadeOut", 0.5f);
		}
#else
		if (!videoOver && vp.isPaused)
		{
			videoOver = true;
			vp.Stop();
			Invoke("FadeOut", 1f);
		}
#endif
		if (!fade)
		{
			return;
		}
		fadeAmount = Mathf.MoveTowards(fadeAmount, targetAlpha, Time.deltaTime);
		Color color = img.color;
		color.a = fadeAmount;
		if (targetAlpha == 1f)
		{
			img.color = color;
		}
		else
		{
			red.color = color;
		}
		if (fadeAmount == targetAlpha)
		{
			if (fadeAmount == 1f)
			{
				fade = false;
				targetAlpha = 0f;
				Invoke("Red", 1.5f);
				Invoke("FadeOut", 3f);
			}
			else
			{
				SceneHelper.LoadScene(GetTargetScene());
				base.enabled = false;
			}
		}
	}

	private void Skip()
	{
		if (vp.isPlaying)
		{
			vp.Stop();
			Invoke("FadeOut", 1f);
			return;
		}
		if (fade)
		{
			img.enabled = false;
			targetAlpha = 0f;
			return;
		}
		CancelInvoke("FadeOut");
		img.enabled = false;
		targetAlpha = 0f;
		fade = true;
	}

	private void Red()
	{
		red.color = new Color(1f, 1f, 1f, 1f);
		red.GetComponent<AudioSource>().Play(tracked: true);
		img.enabled = false;
	}

	private void FadeOut()
	{
		fade = true;
	}

#if UNITY_WEBGL && !UNITY_EDITOR
	private void OnWebGLVideoError(VideoPlayer source, string message)
	{
		Debug.LogWarning("[WebGL] Intro video error (" + message + "), fading out.");
		if (!videoOver)
		{
			videoOver = true;
			FadeOut();
		}
	}

	private void OnWebGLVideoFinished(VideoPlayer source)
	{
		if (!videoOver)
		{
			videoOver = true;
			Invoke("FadeOut", 0.5f);
		}
	}
#endif
}

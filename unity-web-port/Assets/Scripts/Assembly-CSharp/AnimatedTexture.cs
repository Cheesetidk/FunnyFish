using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public class AnimatedTexture : MonoBehaviour
{
	private static readonly Dictionary<Texture2DArray, Texture2D[]> s_SliceCache = new Dictionary<Texture2DArray, Texture2D[]>();
	[SerializeField]
	private bool randomFrame;

	[SerializeField]
	private bool manualTrigger;

	[SerializeField]
	private float delay = 0.0666f;

	[SerializeField]
	private Texture2D[] framePool;

	[SerializeField]
	public Texture2DArray arrayTex;

	[SerializeField]
	private TextureType textureType;

	private TimeSince counter;

	private int selector;

	private MaterialPropertyBlock block;

	private Renderer renderer;

	private LineRendererPortalHelper lrPortalHelper;

	private static readonly int MainTexID = Shader.PropertyToID("_MainTex");

	private static readonly int EmissiveTexID = Shader.PropertyToID("_EmissiveTex");

	private Texture2D arrayIndexTexture;

	private int texID;

	private void OnValidate()
	{
		Setup();
		SetTexture();
	}

	private void Awake()
	{
		Setup();
	}

	private void Start()
	{
		lrPortalHelper = GetComponent<LineRendererPortalHelper>();
	}

	private void Setup()
	{
		switch (textureType)
		{
		case TextureType.Main:
			texID = MainTexID;
			break;
		case TextureType.Emissive:
			texID = EmissiveTexID;
			break;
		}
		block = new MaterialPropertyBlock();
		renderer = GetComponent<Renderer>();
		renderer.GetPropertyBlock(block);
		counter = 0f;
		EnsureArrayIndexTexture();
	}

	private void EnsureArrayIndexTexture()
	{
		if (arrayTex == null)
		{
			return;
		}
		if (arrayIndexTexture == null || arrayIndexTexture.width != arrayTex.width || arrayIndexTexture.height != arrayTex.height || arrayIndexTexture.graphicsFormat != arrayTex.graphicsFormat)
		{
			if (arrayIndexTexture != null)
			{
				if (Application.isPlaying)
				{
					Destroy(arrayIndexTexture);
				}
				else
				{
					DestroyImmediate(arrayIndexTexture);
				}
			}
			arrayIndexTexture = new Texture2D(arrayTex.width, arrayTex.height, arrayTex.graphicsFormat, TextureCreationFlags.None);
			arrayIndexTexture.filterMode = FilterMode.Point;
			arrayIndexTexture.wrapMode = arrayTex.wrapMode;
		}
	}

	private void Update()
	{
		if (!manualTrigger && (float)counter > delay)
		{
			if (randomFrame)
			{
				if (arrayTex == null || arrayTex.depth <= 0)
				{
					return;
				}
				SetArraySlice(Random.Range(0, arrayTex.depth));
			}
			else
			{
				SetTexture();
			}
			counter = 0f;
		}
	}

	private Texture2D ResolveSliceTexture(int slice)
	{
		if (arrayTex == null || arrayTex.depth <= 0)
		{
			return null;
		}
		int clamped = Mathf.Clamp(slice, 0, arrayTex.depth - 1);
		if (Application.isPlaying && arrayTex.isReadable)
		{
			if (!s_SliceCache.TryGetValue(arrayTex, out Texture2D[] slices) || slices == null || slices.Length != arrayTex.depth)
			{
				slices = new Texture2D[arrayTex.depth];
				for (int i = 0; i < arrayTex.depth; i++)
				{
					Texture2D tex = new Texture2D(arrayTex.width, arrayTex.height, TextureFormat.RGBA32, false);
					tex.filterMode = arrayTex.filterMode;
					tex.wrapMode = arrayTex.wrapMode;
					tex.SetPixels32(arrayTex.GetPixels32(i));
					tex.Apply(false, true);
					slices[i] = tex;
				}
				s_SliceCache[arrayTex] = slices;
			}
			return slices[clamped];
		}
		EnsureArrayIndexTexture();
		Graphics.CopyTexture(arrayTex, clamped, 0, arrayIndexTexture, 0, 0);
		return arrayIndexTexture;
	}

	private void SetTexture()
	{
		renderer.GetPropertyBlock(block);
		if (framePool.Length != 0)
		{
			if (selector >= framePool.Length)
			{
				selector = 0;
			}
			block.SetTexture(texID, framePool[selector]);
		}
		else
		{
			if (arrayTex == null)
			{
				Debug.Log("MISMIDMSIMFSIMFISMDS " + base.gameObject.name, base.gameObject);
				return;
			}
			if (selector >= arrayTex.depth)
			{
				selector = 0;
			}
			block.SetTexture(texID, ResolveSliceTexture(selector));
		}
		renderer.SetPropertyBlock(block);
		selector++;
		UpdatePortalHelper();
	}

	public void AddTime(float newTime)
	{
		if (arrayTex == null)
		{
			return;
		}
		newTime *= (float)(arrayTex.depth - 1);
		int srcSlice = Mathf.Clamp(Mathf.RoundToInt(newTime), 0, arrayTex.depth - 1);
		renderer.GetPropertyBlock(block);
		block.SetTexture(texID, ResolveSliceTexture(srcSlice));
		renderer.SetPropertyBlock(block);
	}

	public void SetArraySlice(int slice)
	{
		if (arrayTex == null)
		{
			return;
		}
		renderer.GetPropertyBlock(block);
		block.SetTexture(texID, ResolveSliceTexture(slice));
		renderer.SetPropertyBlock(block);
		UpdatePortalHelper();
	}

	private void UpdatePortalHelper()
	{
		if (!(lrPortalHelper == null))
		{
			lrPortalHelper.UpdatePropertyBlock(block);
		}
	}
}

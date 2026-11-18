using SettingsMenu.Components.Pages;
using UnityEngine;
using UnityEngine.Rendering;

[ConfigureSingleton(SingletonFlags.PersistAutoInstance)]
public class ConvertPaletteToLUT : MonoSingleton<ConvertPaletteToLUT>
{
	public RenderTexture processedLUT;

	public RenderTexture lastLUT;

	public Texture2D lastPalette;

	private Material fallbackMaterial;

	public void ApplyLastPalette()
	{
		Shader.EnableKeyword("PALETTIZE");
		Shader.SetGlobalInt("_ColorPrecision", 2048);
		Shader.SetGlobalTexture("_LUT", processedLUT);
	}

	public void ConvertPalette(Texture2D inputPalette, ComputeShader paletteCompute, Shader paletteCalc)
	{
		if (inputPalette == null)
		{
			return;
		}
		bool useCompute = !SettingsMenu.Components.Pages.GraphicsSettings.disabledComputeShaders && SystemInfoEx.supportsComputeShaders && paletteCompute != null;
		if (processedLUT != null && processedLUT.enableRandomWrite != useCompute)
		{
			processedLUT.Release();
			Destroy(processedLUT);
			processedLUT = null;
		}
		if (!processedLUT)
		{
			RenderTextureFormat format = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32)
				? RenderTextureFormat.ARGB32
				: RenderTextureFormat.Default;
			processedLUT = new RenderTexture(256, 256, 0, format, 0)
			{
				dimension = TextureDimension.Tex3D,
				volumeDepth = 256,
				enableRandomWrite = useCompute,
				antiAliasing = 1,
				filterMode = FilterMode.Point
			};
			if (!processedLUT.Create())
			{
				return;
			}
		}
		Shader.SetGlobalTexture("_LUT", processedLUT);
		bool flag = true;
		if ((bool)lastPalette)
		{
			flag = lastPalette.name != inputPalette.name;
		}
		if (!flag)
		{
			return;
		}
		lastPalette = inputPalette;
		if (!useCompute)
		{
			if (!paletteCalc)
			{
				return;
			}
			if (!fallbackMaterial)
			{
				fallbackMaterial = new Material(paletteCalc);
			}
			fallbackMaterial.SetTexture("_PaletteTex", inputPalette);
			RenderTexture active = RenderTexture.active;
			for (int i = 0; i < processedLUT.volumeDepth; i++)
			{
				float value = (float)i / 255f;
				fallbackMaterial.SetFloat("_Slice", value);
				Graphics.SetRenderTarget(processedLUT, 0, CubemapFace.PositiveX, i);
				Graphics.Blit(null, fallbackMaterial);
			}
			RenderTexture.active = active;
		}
		else
		{
			paletteCompute.SetTexture(0, "_PaletteTex", inputPalette);
			paletteCompute.SetTexture(0, "Result", processedLUT);
			paletteCompute.Dispatch(0, 32, 32, 32);
		}
#if UNITY_WEBGL
		lastLUT = processedLUT;
#else
		if (lastLUT != null && lastLUT != processedLUT)
		{
			lastLUT.Release();
			Destroy(lastLUT);
		}
		lastLUT = new RenderTexture(processedLUT);
		lastLUT.antiAliasing = 1;
		lastLUT.filterMode = FilterMode.Point;
#endif
		processedLUT.antiAliasing = 1;
		processedLUT.filterMode = FilterMode.Point;
	}
}

using CarChanger.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static CarChanger.Common.Components.PaintMaterial;

namespace DE6HighHood.Common;

/// <summary>
/// Sets material property overrides on the renderer of this object through a MaterialPropertyBlock.
/// The block belongs to the renderer, not the material, so it survives material swaps (Skin Manager,
/// explosions, UseDefaultMaterial...) and never touches the shared material asset.
/// </summary>
[AddComponentMenu("DE6 High Hood/Material Property Overrides")]
public class MaterialPropertyOverrides : MonoBehaviour
{
	public FloatEntry[] FloatEntries = [];
	public TextureEntry[] TextureEntries = [];
	public ColorEntry[] ColorEntries = [];
	public VectorEntry[] VectorEntries = [];

	public enum MapType
	{
		None,
		Metallic,
		Smoothness
	}
	public MapType UseOriginalMap = MapType.None;

	public bool UseForPaint = false;
	[EnableIf(nameof(UseForPaint))]
	public TargetArea Area = TargetArea.Exterior;
	[EnableIf(nameof(UseForPaint))]
	public string[] Paints = [];

	public Renderer[] AffectedRenderers = [];
	[Button(nameof(SetupRenderers), "Auto Setup Renderers"), SerializeField]
	private bool _setRenderers;

	private void SetupRenderers()
	{
		AffectedRenderers = GetComponentsInChildren<Renderer>();
	}

	private MaterialPropertyBlock _block;

	// Flattened entries into arrays to get around Unity's serialization bug
	[SerializeField, HideInInspector] private MaterialFloats[] _floatNames = [];
	[SerializeField, HideInInspector] private float[] _floats = [];
	[SerializeField, HideInInspector] private MaterialTextures[] _textureNames = [];
	[SerializeField, HideInInspector] private Texture[] _textures = [];
	[SerializeField, HideInInspector] private MaterialColors[] _colorNames = [];
	[SerializeField, HideInInspector] private Color[] _colors = [];
	[SerializeField, HideInInspector] private MaterialVectors[] _vectorNames = [];
	[SerializeField, HideInInspector] private Vector4[] _vectors = [];
	private static Dictionary<(Texture, Texture), Texture2D> TextureCache { get; } = [];

	public void Apply()
	{
		RestoreEntries();

		_block ??= new MaterialPropertyBlock();

		foreach (var renderer in AffectedRenderers)
		{
			for (int i = 0; i < renderer.sharedMaterials.Length; i++)
			{
				renderer.GetPropertyBlock(_block, i);
				foreach(var entry in FloatEntries)
				{
					_block.SetFloat(entry.Name.ToString(), entry.Value);
				}
				foreach (var entry in TextureEntries)
				{
					if (entry.Value == null) continue;

					if (entry.Name.ToString() == "_MetallicGlossMap"
						&& UseOriginalMap != MapType.None)
					{
						var original = renderer.sharedMaterials[i].GetTexture("_MetallicGlossMap");

						if (original != null)
						{
							var combined = UseOriginalMap == MapType.Metallic
								? Combine(original, entry.Value)
								: Combine(entry.Value, original);

							_block.SetTexture("_MetallicGlossMap", combined);
							continue;
						}
					}
					_block.SetTexture(entry.Name.ToString(), entry.Value);
				}
				foreach (var entry in ColorEntries)
				{
					_block.SetColor(entry.Name.ToString(), entry.Value);
				}
				foreach (var entry in VectorEntries)
				{
					_block.SetVector(entry.Name.ToString(), entry.Value);
				}
				renderer.SetPropertyBlock(_block, i);
			}
		}
	}
	
	// Combines metallic and gloss maps into one
	public static Texture2D Combine(Texture metallic, Texture gloss)
	{
		if (TextureCache.TryGetValue((metallic, gloss), out var result)) return result;

		int width = Mathf.Max(metallic.width, gloss.width);
		int height = Mathf.Max(metallic.height, gloss.height);

		result = Read(metallic, width, height);
		Texture2D glossCopy = Read(gloss, width, height);

		var pixels = result.GetPixels32();
		var glossPixels = glossCopy.GetPixels32();

		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i].a = glossPixels[i].a;
		}

		result.SetPixels32(pixels);
		result.Apply(true, true);
		UnityEngine.Object.Destroy(glossCopy);

		return TextureCache[(metallic, gloss)] = result;
	}

	// Copies through a RenderTexture, so the source doesn't need Read/Write enabled.
	private static Texture2D Read(Texture source, int width, int height)
	{
		var rt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
		var previous = RenderTexture.active;
		Graphics.Blit(source, rt);
		RenderTexture.active = rt;

		var copy = new Texture2D(width, height, TextureFormat.RGBA32, true, true);
		copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
		copy.Apply();

		RenderTexture.active = previous;
		RenderTexture.ReleaseTemporary(rt);
		return copy;
	}

	// Only runs in the editor
	private void OnValidate()
	{
		if (TextureEntries.Length > 9) Array.Resize(ref TextureEntries, 9);
		if (ColorEntries.Length > 2) Array.Resize(ref ColorEntries, 2);
		if (VectorEntries.Length > 2) Array.Resize(ref VectorEntries, 2);

		_floatNames = Array.ConvertAll(FloatEntries, e => e.Name);
		_floats = Array.ConvertAll(FloatEntries, e => e.Value);

		_textureNames = Array.ConvertAll(TextureEntries, e => e.Name);
		_textures = Array.ConvertAll(TextureEntries, e => e.Value);

		_colorNames = Array.ConvertAll(ColorEntries, e => e.Name);
		_colors = Array.ConvertAll(ColorEntries, e => e.Value);

		_vectorNames = Array.ConvertAll(VectorEntries, e => e.Name);
		_vectors = Array.ConvertAll(VectorEntries, e => e.Value);
	}
	private void RestoreEntries()
	{
		FloatEntries = _floatNames.Zip(_floats, (n, v) => new FloatEntry { Name = n, Value = v }).ToArray();
		TextureEntries = _textureNames.Zip(_textures, (n, v) => new TextureEntry { Name = n, Value = v }).ToArray();
		ColorEntries = _colorNames.Zip(_colors, (n, v) => new ColorEntry { Name = n, Value = v }).ToArray();
		VectorEntries = _vectorNames.Zip(_vectors, (n, v) => new VectorEntry { Name = n, Value = v }).ToArray();
	}
}

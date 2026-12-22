using System;
using UnityEngine;

namespace DE6HighHood.Common;

/// <summary>
/// Sets material property overrides on the renderer of this object through a MaterialPropertyBlock.
/// The block belongs to the renderer, not the material, so it survives material swaps (Skin Manager,
/// explosions, UseDefaultMaterial...) and never touches the shared material asset.
/// </summary>
[AddComponentMenu("DE6 High Hood/Material Property Overrides")]
[DisallowMultipleComponent]
[RequireComponent(typeof(Renderer))]
public class MaterialPropertyOverrides : MonoBehaviour
{
	public enum PropertyType
	{
		Color,
		Float,
		Vector,
		Texture
	}

	[Serializable]
	public class Entry
	{
		[Tooltip("Shader property name, for example _Color or _EmissionColor.")]
		public string Name = "_Color";
		public PropertyType Type = PropertyType.Color;

		[ColorUsage(true, true)]
		public Color Color = Color.white;
		public float Float = 0.0f;
		public Vector4 Vector = Vector4.zero;
		public Texture Texture = null!;
	}

	[Tooltip("Material slot of the renderer to affect. -1 affects every slot.")]
	public int MaterialIndex = -1;
	public Entry[] Entries = [];

	private Renderer _renderer;
	private MaterialPropertyBlock _block;

	private void OnEnable()
	{
		Apply();
	}

	public void Apply()
	{
		if (_renderer == null)
		{
			_renderer = GetComponent<Renderer>();

			if (_renderer == null) return;
		}

		if (_block == null)
		{
			_block = new MaterialPropertyBlock();
		}

		int slots = _renderer.sharedMaterials.Length;

		for (int i = 0; i < slots; i++)
		{
			if (MaterialIndex >= 0 && MaterialIndex != i) continue;

			// Start from what the renderer already has so other overrides aren't wiped.
			_renderer.GetPropertyBlock(_block, i);

			foreach (var entry in Entries)
			{
				Set(_block, entry);
			}

			_renderer.SetPropertyBlock(_block, i);
		}
	}

	private static void Set(MaterialPropertyBlock block, Entry entry)
	{
		if (string.IsNullOrEmpty(entry.Name)) return;

		int id = Shader.PropertyToID(entry.Name);

		switch (entry.Type)
		{
			case PropertyType.Color:
				block.SetColor(id, entry.Color);
				break;
			case PropertyType.Float:
				block.SetFloat(id, entry.Float);
				break;
			case PropertyType.Vector:
				block.SetVector(id, entry.Vector);
				break;
			case PropertyType.Texture:
				if (entry.Texture != null) block.SetTexture(id, entry.Texture);
				break;
		}
	}
}


using System;
using UnityEngine;

namespace DE6HighHood.Common;

public enum MaterialFloats
{
	_BumpScale,
	_Cutoff,
	_DetailNormalMapScale,
	_DstBlend,
	_GlossMapScale,
	_Glossiness,
	_GlossyReflections,
	_Metallic,
	_Mode,
	_OcclusionStrength,
	_Parallax,
	_SmoothnessTextureChannel,
	_SpecularHighlights,
	_SrcBlend,
	_UVSec,
	_ZWrite
}

public enum MaterialColors
{
	_Color,
	_EmissionColor
}

public enum MaterialTextures
{
	_BumpMap,
	_DetailAlbedoMap,
	_DetailMask,
	_DetailNormalMap,
	_EmissionMap,
	_MainTex,
	_MetallicGlossMap,
	_OcclusionMap,
	_ParallaxMap
}

// Tiling and offset vectors (scaleX, scaleY, offsetX, offsetY)
public enum MaterialVectors
{
	_MainTex_ST,
	_DetailAlbedoMap_ST
}

[Serializable]
public class FloatEntry
{
	public MaterialFloats Name;
	public float Value = 0f;
}
[Serializable]
public class TextureEntry
{
	public MaterialTextures Name;
	public Texture Value = null!;
}
[Serializable]
public class ColorEntry
{
	public MaterialColors Name;
	[ColorUsage(true, true)]
	public Color Value = Color.white;
}
[Serializable]
public class VectorEntry
{
	public MaterialVectors Name;
	public Vector4 Value = Vector4.zero;
}

using SkinManagerMod;
using SMShared;
using SMShared.Json;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityModManagerNet;
using static UnityModManagerNet.UnityModManager;

namespace DE6HighHood;

/// <summary>
/// Replaces textures on materials with image files from the mod's folder that have the same name
/// as the original texture. Detection and loading reuse Skin Manager's own logic:
///  - which slots to look at / what a normal map is: TextureUtility.PropNames
///  - supported files:                                 SMShared.Constants.IsSupportedExtension
///  - loading, compression and disk cache:             TextureLoader + SkinTexture (as in SkinProvider.BeginLoadTexture)
///
/// Reference SkinManagerMod.dll and add "SkinManagerMod" to Requirements in info.json.
/// </summary>
public static class TextureSwapper
{
	// Texture name -> image file path, for every supported image in the mod folder.
	private static readonly Dictionary<string, string> files = [];
	private static readonly Dictionary<string, Texture2D?> textureCache = [];

	// Instance IDs of the material clones created here (so they are never cloned again).
	private static readonly HashSet<int> ownedMaterials = [];

	// Only Name and CarId are used by Skin Manager, to build its cache path.
	private static string CarId = null!;
	private static string Name = null!;

	/// <summary>Call once from your mod's Load(modEntry). Indexes the images in the mod's folder.</summary>
	public static void Init(UnityModManager.ModEntry modEntry)
	{
		CarId = Main.liveryID;
		Name = modEntry.Info.Id;

		foreach (string path in Directory.EnumerateFiles(modEntry.Path))
		{
			if (Constants.IsSupportedExtension(Path.GetExtension(path)))
				files[Path.GetFileNameWithoutExtension(path)] = path;
		}

		Main.Log($"Found {files.Count} texture file(s) in {modEntry.Path}");
	}

	/// <summary>
	/// Swap textures on every renderer under the root (car, interior or interactables).
	/// Only materials in allowedMaterialIds (instance IDs) that have a matching file are cloned.
	/// </summary>
	public static void SwapAll(GameObject root, ICollection<int> allowedMaterialIds)
	{
		if (root == null || files.Count == 0) return;

		foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
		{
			Material[] shared = renderer.sharedMaterials;
			bool changed = false;

			for (int i = 0; i < shared.Length; i++)
			{
				Material? mat = shared[i];
				if (mat == null) continue;

				int id = mat.GetInstanceID();
				if (ownedMaterials.Contains(id) || !allowedMaterialIds.Contains(id) || !HasReplacement(mat)) continue;

				var clone = new Material(mat);
				SwapMaterial(clone);
				ownedMaterials.Add(clone.GetInstanceID());
				shared[i] = clone;
				changed = true;
			}

			if (changed) renderer.sharedMaterials = shared;
		}
	}

	private static bool HasReplacement(Material mat)
	{
		foreach (string prop in TextureUtility.PropNames.AllTextures)
		{
			var original = TextureUtility.GetMaterialTexture(mat, prop);
			if (original != null && files.ContainsKey(original.name)) return true;
		}
		return false;
	}

	private static void SwapMaterial(Material mat)
	{
		foreach (string prop in TextureUtility.PropNames.AllTextures)
		{
			var original = TextureUtility.GetMaterialTexture(mat, prop);
			if (original == null || !files.TryGetValue(original.name, out string path)) continue;

			// Same rule Skin Manager uses (SkinProvider): only _BumpMap is a normal map.
			bool isNormalMap = prop == TextureUtility.PropNames.BumpMap;

			Texture2D? replacement = Load(original.name, path, isNormalMap);
			if (replacement != null)
			{
				mat.SetTexture(prop, replacement);
				Main.Log($"[TextureSwapper] {mat.name}.{prop}: replaced '{original.name}'");
			}
		}
	}

	// Mirrors SkinProvider.BeginLoadTexture.
	private static Texture2D? Load(string name, string path, bool isNormalMap)
	{
		if (textureCache.TryGetValue(name, out Texture2D? cached)) return cached;

		Texture2D? texture = null;
		try
		{
			DateTime modified = File.GetLastWriteTimeUtc(path);
			SkinTexture skinTexture;
			ResourceConfigJson config = new ResourceConfigJson { CarId = TextureSwapper.CarId, Name = TextureSwapper.Name };

			if (SkinManagerMod.Main.Settings.parallelLoading)
			{
				skinTexture = new SkinTexture(name, TextureLoader.LoadAsync(config, path, isNormalMap), modified);
			}
			else
			{
				TextureLoader.BustCache(config, path);
				skinTexture = new SkinTexture(name, TextureLoader.LoadSync(config, path, isNormalMap), modified);
			}

			// Waits for the load, names the texture, applies aniso settings and uploads it.
			texture = skinTexture.TextureData;
		}
		catch (Exception e)
		{
			Main.Warning($"[TextureSwapper] Failed to load '{path}': {e.Message}");
		}

		textureCache[name] = texture;
		return texture;
	}
}

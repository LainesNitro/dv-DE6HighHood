using CarChanger.Common;
using CarChanger.Game;
using DV.ThingTypes;
using SkinManagerMod;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityModManagerNet;

namespace DE6HighHood;

public static class ConfigTextureHooks
{
	private static readonly HashSet<ModelConfig> ownConfigs = [];

	// Instance IDs of every material used by the prefabs of this mod's configs.
	// Materials swapped in from the game (UseDefaultMaterial / PaintMaterial) are not in here.
	private static readonly HashSet<int> ownMaterials = [];

	public static string[] configIDs =
	[
		"DualControls",
		"FlexicoilBogies",
		"FlushCab",
		"FrontHandrails",
		"HighShortHood",
		"SideHorn",
		"SkirtlessBody",
		"TwinHornFlush",
		"TwinHornStock"
	];

	[MethodImpl(MethodImplOptions.NoInlining)]
	public static void Register()
	{
		if (Main.Instance == null) return;

		TextureSwapper.Init(Main.Instance); // textures live in the mod folder

		TrainCarLivery livery = Helpers.IdToLivery(Main.liveryID);

		foreach (var key in ConfigTextureHooks.configIDs)
		{
			if (ChangeManager.TryGetConfig(livery, key, out var config))
			{
				if (!ownConfigs.Add(config)) continue;
				CollectMaterials(config);

				config.OnConfigApplied += OnConfigApplied;
				config.OnInteriorApplied += OnInteriorApplied;
				config.OnInteractablesApplied += OnInteractablesApplied;

				Main.Log($"Hooked texture swapping for config '{config.ModificationId}'.");
			}
		}
	}

	private static void CollectMaterials(ModelConfig config)
	{
		foreach (var prefab in config.GetAllPrefabs(true))
		{
			foreach (var renderer in prefab.GetComponentsInChildren<Renderer>(true))
			{
				foreach (var mat in renderer.sharedMaterials)
				{
					if (mat == null || !ownMaterials.Add(mat.GetInstanceID())) continue;
					foreach (string prop in TextureUtility.PropNames.AllTextures)
					{
						var tex = TextureUtility.GetMaterialTexture(mat, prop);
						if (tex == null) continue;

						Main.Log($"[{config.ModificationId}] {mat.name}.{prop} = '{tex.name}'");
					}
				}
			}
		}
	}

	private static void OnConfigApplied(ModelConfig config, GameObject car) => TextureSwapper.SwapAll(car, ownMaterials);

	private static void OnInteriorApplied(ModelConfig config, GameObject interior, bool exploded) => TextureSwapper.SwapAll(interior, ownMaterials);

	private static void OnInteractablesApplied(ModelConfig config, GameObject interactables, bool exploded) => TextureSwapper.SwapAll(interactables, ownMaterials);
}

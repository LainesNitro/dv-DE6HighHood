using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DE6HighHood;

/// <summary>
/// Skips LocoMeshSplitter's LMSCustomizationPlacementMeshes.AddGadgetMesh, but only for DE6 cars.
/// Patched by name, so there is no compile-time reference to LocoMeshSplitter. If it isn't
/// installed (or the method is renamed) the patch is simply not applied.
/// </summary>
[HarmonyPatch]
public static class LMSCustomizationPlacementMeshesPatches
{
	private static MethodBase? Target =>
		AccessTools.Method("LocoMeshSplitter.MeshLoaders.LMSCustomizationPlacementMeshes:AddGadgetMesh");

	// Harmony calls Prepare first; returning false skips this patch class without an error.
	private static bool Prepare() => Target != null;

	private static MethodBase TargetMethod() => Target!;

	// Returning false skips the original method; other liveries run it as normal.
	[HarmonyPrefix]
	private static bool AddGadgetMeshPrefix(UnityEngine.Component __instance)
	{
		var interior = __instance.GetComponentInParent<TrainCarInteriorObject>();

		if (interior == null)
		{
			return true;
		}

		return interior.actualTrainCar.carLivery.id != Main.liveryID;
	}

	private static void Cleanup(MethodBase original)
	{
		if (original == Target)
		{
			Main.Log("Patched LMSCustomizationPlacementMeshes.AddGadgetMesh.");
		}
	}
}

// Patch a wrong item layer assignment in CarChanger
[HarmonyPatch]
public static class ColliderHolderPatches
{
	private static MethodBase? Target => AccessTools.Method("CarChanger.Game.ColliderHolder:Apply");
	private static bool Prepare() => Target != null;
	private static MethodBase TargetMethod() => Target!;

	[HarmonyPostfix]
	private static void ApplyPostfix(object __instance)
	{
		var items = Traverse.Create(__instance).Field("_itemsInstance").GetValue<GameObject>();

		if (items == null) return;

		foreach (var t in items.GetComponentsInChildren<Transform>(true))
		{
			t.gameObject.layer = 12;
		}
	}
	private static void Cleanup(MethodBase original)
	{
		if (original == Target)
		{
			Main.Log("Patched ColliderHolder:Apply.");
		}
	}
}

/// <summary>
/// Skin Manager's ReapplyThemes re-assigns every TrainCarPaint material set's original material
/// (ApplyAllCCLSubstitutions) on each run, which undoes the exploded materials that
/// ExplosionModelHandler swapped in. Skip that step while the car is exploded.
/// Patched by name, so there is no compile-time reference to Skin Manager.
/// </summary>
[HarmonyPatch]
public static class SkinManagerExplosionPatch
{
	private static MethodBase? Target =>
		AccessTools.Method("SkinManagerMod.Patches.TrainCarPaintPatches:ApplyAllCCLSubstitutions");

	private static bool Prepare() => Target != null;

	private static MethodBase TargetMethod() => Target!;

	// Parameter name must match the original: ApplyAllCCLSubstitutions(TrainCar train, ...).
	[HarmonyPrefix]
	private static bool Prefix(TrainCar train) => !train.isExploded;
}

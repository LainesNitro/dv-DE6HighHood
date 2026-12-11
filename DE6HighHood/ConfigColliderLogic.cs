using CarChanger.Common;
using CarChanger.Common.Components;
using CarChanger.Game;
using DV.Customization;
using DV.ThingTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UnityEngine;
using UnityModManagerNet;

namespace DE6HighHood;

public class ConfigColliderLogic
{
	private const string MeshWalkablePath = "[walkable]/MeshCollider";
	private const string OldWalkablePath = "[walkable]/[old]";
	
	TrainCarLivery livery = null!;
	ModelConfig config = null!;
	
	public ConfigColliderLogic(string liveryID, string configID)
	{
		livery = Helpers.IdToLivery(liveryID);

		if (livery == null || !ChangeManager.TryGetConfig(livery, configID, out var config))
		{
			Main.Warning($"Cannot find config '{configID}' for livery '{liveryID}'.");
			return;
		}

		this.config = config;
		config.OnConfigApplied += OnConfigApplied;
		config.OnConfigUnapplied += OnConfigUnapplied;

		//config.OnInteriorApplied += OnInteriorApplied;
		//config.OnInteriorUnapplied += OnInteriorUnapplied;

		//config.OnInteractablesApplied += OnInteractablesApplied;
		//config.OnInteractablesUnapplied += OnInteractablesUnapplied;
		
	}

	private static void OnConfigApplied(ModelConfig config, GameObject car)
	{
		TrainCar trainCar = TrainCar.Resolve(car);
		Transform interior = trainCar.interior;

		if (interior == null)
		{
			Main.Error("Interior root missing!");
			return;
		}

		SetOldWalkable(interior, true);

		if (!car.TryGetComponent<DV.Customization.CustomizationPlacementMeshes>(out var comp))
		{
			return;
		}

		Transform holder = comp.FindRoot(trainCar).holderTransform;

		foreach (GameObject child in holder.AllChildGOs())
		{
			// Disable duplicated Headlight Glass and all LMS generated colliders
			if (child.name == "[GadgetCollider][Headlight Glass]"
				|| child.name.StartsWith("[LMSGadgetMeshCollider]", StringComparison.Ordinal))
			{
				child.SetActive(false);
			}
		}

	//	AccessTools.Method("CarChanger.Game.ComponentProcessor:ProcessCustomizationMeshes")
	//		.Invoke(null, [interior.Find("[items]").gameObject]);
	}
	private static void OnConfigUnapplied(ModelConfig config, GameObject car)
	{
		TrainCar trainCar = TrainCar.Resolve(car);
		Transform interior = trainCar.interior;

		if (interior == null)
		{
			Main.Error("Interior root missing!");
			return;
		}

		SetOldWalkable(interior, false);
	}

	// Fallback to old walkable colliders
	private static void SetOldWalkable(Transform interior, bool active)
	{
		Transform? meshWalkable = interior.transform.Find(MeshWalkablePath);

		// ZCouplers disables mesh collider component so we use that as a telltale sign
		if (meshWalkable == null
			|| !meshWalkable.TryGetComponent(out MeshCollider meshCollider)
			|| !meshCollider.enabled)
		{
			return;
		}

		Transform? oldWalkable = interior.transform.Find(OldWalkablePath);

		if (oldWalkable == null)
		{
			return;
		}

		oldWalkable.gameObject.SetActive(active);
		meshWalkable.gameObject.SetActive(!active);
	}
	private static bool AreBuffersDisabled()
	{
		var entry = UnityModManager.modEntries.FirstOrDefault(mod => mod.Info.Id == "ZCouplers");
		if (entry != null && entry.Active)
		{	
			// Static field: Main.settings
			FieldInfo settingsField = entry.Assembly.GetType("DvMod.ZCouplers.Core.Main").GetField("settings");
			object? settings = settingsField?.GetValue(null); // null for static
			if (settings == null) return false;

			// Instance field: settings.showBuffersWithKnuckles
			FieldInfo bufferField = settings.GetType().GetField("showBuffersWithKnuckles");
			return (bool)bufferField.GetValue(settings);
		}
		return false;
	}
}

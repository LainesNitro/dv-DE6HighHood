using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using DV.ThingTypes;
using DV.ThingTypes.TransitionHelpers;
using UnityModManagerNet;
using UnityEngine;
using HarmonyLib;
using CarChanger.Game;
using CarChanger.Common;

namespace DE6HighHood;

[EnableReloading]
public static class Main
{
	public static UnityModManager.ModEntry? Instance;

	public static string liveryID = "LocoDE6";

	public static bool Load(UnityModManager.ModEntry modEntry)
	{
		Instance = modEntry;
		try
		{
			var harmony = new Harmony(modEntry.Info.Id);
			harmony.PatchAll(Assembly.GetExecutingAssembly());
		}
		catch (Exception ex)
		{
			modEntry.Logger.LogException($"Failed to load {modEntry.Info.DisplayName}:", ex);
			return false;
		}

		UnityModManager.toggleModsListen += OnModToggled;

		return true;
	}

	// Handlers run in subscription order. DVCarChanger subscribed first,
	// because your mod requires it and loads after it. Its LoadChanges for
	// your mod therefore runs before your handler does. This uses only public API.
	// It fires again if the user turns your mod off and on,
	// so make FindConfigs safe to run twice.
	public static void OnModToggled(UnityModManager.ModEntry mod, bool active)
	{
		if (mod != Instance || !active) return;

		ConfigTextureHooks.Register();
		ConfigCabMover.Register();
		ConfigHandbrakeMover.Register();
	}

	public static void Log(string message)
	{
		Instance?.Logger.Log(message);
	}

	public static void Warning(string message)
	{
		Instance?.Logger.Warning(message);
	}

	public static void Error(string message)
	{
		Instance?.Logger.Warning(message);
	}



	public static void OnApplied(ModelConfig config, GameObject car)
	{
		Debug.Log($"Config {config.name} applied to {car.name}");

		CarChanger.Common.Configs.LocoS282730AConfig locoS282Config = (CarChanger.Common.Configs.LocoS282730AConfig)config;

		if (locoS282Config.BodyPrefab == null)
		{
			return;
		}
		
		Debug.Log($"Body prefab: {locoS282Config.BodyPrefab.name}");
		
		var _originalAxleR = car.transform.Find("Axle_R/bogie_car/[axle]/axleR_model");
		_originalAxleR.name = "[replaced]";
		_originalAxleR.gameObject.SetActive(false);
		
		var _newAxleR = UnityEngine.Object.Instantiate(locoS282Config.BodyPrefab, _originalAxleR.transform.parent);
		_newAxleR.name = "axleR_model";
		_newAxleR.SetActive(true);
		
		locoS282Config.BodyPrefab.SetActive(false);
		
	}
	public static void OnUnapplied(ModelConfig config, GameObject car)
	{
		Debug.Log($"Config {(config != null ? config.name : null)} unapplied from {(car != null ? car.name : null)}");
	}


	public static System.Collections.IEnumerator DeleyadCheckAppliedChanges(TrainCar car)
	{
		yield return null;
		CheckAppliedChanges(car);
	}

	public static void CheckAppliedChanges(TrainCar car)
	{
		var applied = car.GetAppliedChanges();
		if (applied == null)
		{
			return;
		}
		if (!applied.Any())
		{
			return;
		}
	}

	public static void ApplyDE6CabOffset(UnityEngine.Vector3 offset)
	{
		UnityEngine.Transform prefabTransform = TrainCarType.LocoDiesel.ToV2().prefab.transform;
		UnityEngine.Transform interiorTransform = TrainCarType.LocoDiesel.ToV2().interiorPrefab.transform;
		UnityEngine.Transform externalInteractablesTransform = TrainCarType.LocoDiesel.ToV2().externalInteractablesPrefab.transform;

		prefabTransform.Find("[cab]").localPosition += offset;
		interiorTransform.Find("LeftColumn").localPosition += offset;
		interiorTransform.Find("RightColumn").localPosition += offset;
		interiorTransform.Find("RearPanel").localPosition += offset;
		interiorTransform.Find("Gauges").localPosition += offset;
		interiorTransform.Find("CabHeater").localPosition += offset;
		interiorTransform.Find("Labels").localPosition += offset;
		interiorTransform.Find("Cab").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/DoorR").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/DoorF").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/WindowSlideLF").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/WindowSlideLR").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/WindowSlideRF").localPosition += offset;
		externalInteractablesTransform.Find("DoorsWindows/WindowSlideRR").localPosition += offset;
	}
}

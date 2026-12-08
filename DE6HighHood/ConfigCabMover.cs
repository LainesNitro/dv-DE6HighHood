using CarChanger.Common;
using CarChanger.Common.Components;
using CarChanger.Game;
using DV.ThingTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DE6HighHood;

public static class ConfigCabMover
{
	public static string[] configIDs = [
		"LongNose",
		"HighHood"
		];

	public static Vector3 offset = new(0, 0, -0.9f);

	public static List<string> interiorTransformPaths = [
			"LeftColumn/BrakePipe",
			"LeftColumn/BrakeCylinder",
			"LeftColumn/BrakeMainReservoir",
			"LeftColumn/Horn",
			"LeftColumn/BrakeTrain",
			"LeftColumn/Sand",
			"LeftColumn/Sander",
			"LeftColumn/BrakeIndependent",
			"LeftColumn/BrakeIsolationValveInterior",
			"RightColumn/Tachometer",
			"RightColumn/TMTemperature",
			"RightColumn/Ammeter",
			"RightColumn/Speedometer",
			"RightColumn/Fuel",
			"RightColumn/Oil",
			"RightColumn/Bell",
			"RightColumn/HeadlightsFront",
			"RightColumn/HeadlightsRear",
			"RightColumn/Wipers",
			"RightColumn/Throttle",
			"RightColumn/TMOffline",
			"RightColumn/Wheelslip",
			"RightColumn/BrakeDynamic",
			"RightColumn/FuelCutoff",
			"RightColumn/Reverser",
			"RightColumn/CabFan",
			"RightColumn/CabLights",
			"RightColumn/DashLights",
			"RearPanel/BreakerDoor",
			"RearPanel/BreakerStarter",
			"RearPanel/BreakerTM",
			"RearPanel/BreakerElectrics"
			];
	public static List<string> interactablesTransformPaths = [
			"DoorsWindows/DoorR",
			"DoorsWindows/DoorF",
			"DoorsWindows/WindowSlideLR",
			"DoorsWindows/WindowSlideRR",
			"DoorsWindows/WindowSlideLF",
			"DoorsWindows/WindowSlideRF"
			];

	public static void Register()
	{
		TrainCarLivery livery = Helpers.IdToLivery(Main.liveryID);
		foreach (var id in configIDs)
		{
			if (ChangeManager.TryGetConfig(livery, id, out var config))
			{
				//config.OnConfigApplied += OnConfigApplied;
				config.OnInteriorApplied += OnInteriorApplied;
				config.OnInteractablesApplied += OnInteractablesApplied;

				config.OnInteriorUnapplied += OnInteriorUnapplied;
				config.OnInteractablesUnapplied += OnInteractablesUnapplied;
			}
		}
	}

	private static void OnConfigApplied(ModelConfig config, GameObject car)
	{
		/*
		CarChanger.Common.Configs.LocoDE6860Config DE6Config = (CarChanger.Common.Configs.LocoDE6860Config)config;

		GameObject? bodyPrefab = DE6Config.BodyPrefab;

		if (bodyPrefab == null)
		{
			Main.Error("No BodyPrefab exists for config!");
			return;
		}
		*/
		TrainCar trainCar = TrainCar.Resolve(car);
		Transform interior = trainCar.interior;

		if (interior == null)
		{
			Main.Error("Interior root missing!");
			return;
		}



		//foreach (var mover in holder.GetComponentsInChildren<MoveTransformsOnChange>(true))
		//{
		//	mover.Apply(interior.transform);
		//}
	}

	private static void OnInteriorApplied(ModelConfig config, GameObject interior, bool isExploded)
	{
		foreach (var path in interiorTransformPaths)
		{
			Transform t = interior.transform.Find(path);
			if (t != null)
			{
				MoveControl(t, offset);
			}
		}
	}

	private static void OnInteractablesApplied(ModelConfig config, GameObject interactables, bool isExploded)
	{
		foreach (var path in interactablesTransformPaths)
		{
			Transform t = interactables.transform.Find(path);
			if (t != null)
			{
				MoveControl(t, offset);
			}
		}
	}

	private static void OnInteriorUnapplied(ModelConfig config, GameObject interior)
	{
		foreach (var path in interiorTransformPaths)
		{
			Transform t = interior.transform.Find(path);
			if (t != null)
			{
				MoveControl(t, -offset);
			}
		}
	}

	private static void OnInteractablesUnapplied(ModelConfig config, GameObject interactables)
	{
		foreach (var path in interactablesTransformPaths)
		{
			Transform t = interactables.transform.Find(path);
			if (t != null)
			{
				MoveControl(t, -offset);
			}
		}
	}

	private static void MoveControl(Transform t, Vector3 offset, bool moveAnchor = true)
	{
		// Preserve active state
		bool wasActive = t.gameObject.activeSelf;

		t.gameObject.SetActive(false);
		if (moveAnchor)
		{
			Joint j = t.GetComponentInChildren<Joint>(true);
			if (j != null)
			{
				j.autoConfigureConnectedAnchor = false;
				j.connectedAnchor += offset;
			}
		}
		t.localPosition += offset;

		if (wasActive) t.gameObject.SetActive(true);
	}
}

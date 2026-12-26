using CarChanger.Game;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;

namespace DE6HighHood;

public static class Main
{
	public static UnityModManager.ModEntry? Instance;

	public static string liveryID = "LocoDE6";

	public static string[] interiorTransformPaths = [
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

	public static string[] interactablesTransformPaths = [
			"DoorsWindows/DoorR",
			"DoorsWindows/DoorF",
			"DoorsWindows/WindowSlideLR",
			"DoorsWindows/WindowSlideRR",
			"DoorsWindows/WindowSlideLF",
			"DoorsWindows/WindowSlideRF"
			];

	public static bool Load(UnityModManager.ModEntry modEntry)
	{
		Instance = modEntry;
		try
		{
			var harmony = new Harmony(modEntry.Info.Id);
			harmony.PatchAll(Assembly.GetExecutingAssembly());

			string path = Path.Combine(modEntry.Path, "DE6HighHood.Common.dll");

			Assembly.LoadFrom(path);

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

		if (IsModActive("SkinManagerMod"))
		{
			ConfigTextureHooks.Register();
		}

		ComponentProcessor.Register();

		new ConfigColliderLogic("LocoDE6", "LongLowHood");
		new ConfigColliderLogic("LocoDE6", "LongHighHood");
		new ConfigControlMover("LocoDE6", "LongLowHood",
			new Vector3(0f, 0f, -0.9f), interiorTransformPaths, interactablesTransformPaths);
		new ConfigControlMover("LocoDE6", "LongHighHood",
			new Vector3(0f, 0f, -0.9f), interiorTransformPaths, interactablesTransformPaths);
		new ConfigControlMover("LocoDE6", "LongLowHood",
			new Vector3(1.5f, 0.5f, 0f), [], ["HandbrakeSmall (1)"]);
		new ConfigControlMover("LocoDE6", "LongLowHood",
			new Vector3(-0.68f, 1.28f, -5.745f), [], ["HandbrakeSmall"]);
		new ConfigControlMover("LocoDE6", "LongHighHood",
			new Vector3(1.5f, 0.5f, 0f), [], ["HandbrakeSmall (1)"]);
		new ConfigControlMover("LocoDE6", "LongHighHood",
			new Vector3(-0.68f, 1.28f, -5.745f), [], ["HandbrakeSmall"]);
		new ConfigControlMover("LocoDE6", "RearHandbrake",
			new Vector3(1.5f, 0.5f, 0f), [], ["HandbrakeSmall (1)"]);
		new ConfigControlMover("LocoDE6", "RearHandbrake",
			new Vector3(-0.68f, 1.28f, -5.745f), [], ["HandbrakeSmall"]);

		new ConfigBogieMover("LocoDE6", "FlexicoilBogies", 5.55f, -5.53f);
	}

	public static bool IsModActive(string modId)
	{
		return UnityModManager.modEntries.TryFind(x => x.Info.Id == modId, out var mod) && mod.Active;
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
}

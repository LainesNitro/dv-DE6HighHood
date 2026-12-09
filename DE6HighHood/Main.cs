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
}

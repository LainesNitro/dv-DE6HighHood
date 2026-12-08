using CarChanger.Common;
using CarChanger.Game;
using DV.ThingTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DE6HighHood;

public static class ConfigHandbrakeMover
{
	public static string[] configIDs = [
		"RearHandbrake",
		"LongNose"
		];

	public static Vector3 offset = new(-0.68f, 1.28f, -5.745f);
	public static void Register()
	{
		if (Main.Instance == null) return;

		TrainCarLivery livery = Helpers.IdToLivery(Main.liveryID);
		foreach (var id in configIDs)
		{
			if (ChangeManager.TryGetConfig(livery, id, out var config))
			{
				config.OnInteractablesApplied += OnInteractablesApplied;
				config.OnInteractablesUnapplied += OnInteractablesUnapplied;
			}
		}
	}

	private static void OnInteractablesApplied(ModelConfig config, GameObject interactables, bool exploded)
	{
		Transform t = interactables.transform.Find("HandbrakeSmall");
		if (t != null)
		{
			t.gameObject.SetActive(false);
			t.localPosition += offset;
			t.gameObject.SetActive(true);
		}
	}

	private static void OnInteractablesUnapplied(ModelConfig config, GameObject interactables)
	{
		Transform t = interactables.transform.Find("HandbrakeSmall");
		if (t != null)
		{
			t.gameObject.SetActive(false);
			t.localPosition -= offset;
			t.gameObject.SetActive(true);
		}
	}
}

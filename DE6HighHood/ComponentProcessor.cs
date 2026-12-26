using CarChanger.Common;
using static CarChanger.Common.Components.PaintMaterial;
using CarChanger.Game;
using DE6HighHood.Common;
using DV.Customization.Paint;
using DV.ThingTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace DE6HighHood;

public static class ComponentProcessor
{
	
	public static string[] configIDs = [
		"LongHighHood",
		"LongLowHood",
		"RearHandbrake"
		];


	public static void Register()
	{
		TrainCarLivery livery = Helpers.IdToLivery(Main.liveryID);
		foreach (var id in configIDs)
		{
			if (livery == null || !ChangeManager.TryGetConfig(livery, id, out var config))
			{
				Main.Warning($"Cannot find config '{id}' for livery '{Main.liveryID}'.");
				return;
			}

			config.OnConfigApplied += OnConfigApplied;
			config.OnInteriorApplied += OnInteriorApplied;
		}
	}

	public static void OnConfigApplied(ModelConfig config, GameObject go)
	{
		TrainCar car = TrainCar.Resolve(go);
		if (car == null) return;

		ProcessMaterialPropertyOverrides(go, car);
	}

	public static void OnInteriorApplied(ModelConfig config, GameObject interior, bool exploded)
	{
		TrainCar car = TrainCar.Resolve(interior);
		if (car == null) return;

		ProcessMaterialPropertyOverrides(interior, car);
	}

	public static void ProcessMaterialPropertyOverrides(GameObject rootGO, TrainCar car)
	{
		Main.Log($"Exterior theme is {car.PaintExterior.CurrentTheme.AssetName}"
			+ $"\nInterior theme is {car.PaintInterior.CurrentTheme.AssetName}");

		// Order to make paint dependent comps override generic ones
		var components = rootGO.GetComponentsInChildren<MaterialPropertyOverrides>(true)
			.OrderBy(x => x.UseForPaint);

		foreach (var comp in components)
		{
			if (!comp.UseForPaint)
			{
				comp.Apply();
			}
			else
			{
				TrainCarPaint paint = comp.Area == TargetArea.Exterior
					? car.PaintExterior
					: car.PaintInterior;
				if (paint != null && paint.CurrentTheme != null
					&& comp.Paints.Contains(paint.CurrentTheme.AssetName))
				{
					comp.Apply();
				}
			}
		}
	}
}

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

internal class ConfigBogieMover
{
	TrainCarLivery livery = null!;
	ModelConfig config = null!;
	Vector3? origPosF = null;
	Vector3? origPosR = null;
	Vector3 newPosF = Vector3.zero;
	Vector3 newPosR = Vector3.zero;

	public ConfigBogieMover(string liveryID, string configID, float frontPosZ, float rearPosZ)
	{
		livery = Helpers.IdToLivery(liveryID);

		if (livery == null || !ChangeManager.TryGetConfig(livery, configID, out var config))
		{
			Main.Warning($"Cannot find config '{configID}' for livery '{liveryID}'.");
			return;
		}

		newPosF = new Vector3(0f, 0f, frontPosZ);
		newPosR = new Vector3(0f, 0f, rearPosZ);


		this.config = config;
		config.OnConfigApplied += OnConfigApplied;
		config.OnConfigUnapplied += OnConfigUnapplied;
	}
	private void OnConfigApplied(ModelConfig config, GameObject car)
	{
		TrainCar trainCar = TrainCar.Resolve(car);
		
		Bogie bogieF = trainCar.Bogies[1];
		Bogie bogieR = trainCar.Bogies[0];

		origPosF = bogieF.startingLocalPosition;
		origPosR = bogieR.startingLocalPosition;

		MoveBogie(bogieF, newPosF);
		MoveBogie(bogieR, newPosR);
	}

	private void MoveBogie(Bogie bogie, Vector3 newPosition)
	{
		bogie.gameObject.SetActive(false);

		bogie.startingLocalPosition = newPosition;
		bogie.transform.localPosition = newPosition;

		bogie.initialConnectedAnchor.z = newPosition.z;

		if (!bogie.TryGetComponent<Joint>(out Joint joint))
		{
			Main.Error("Can't find bogie joint!");
			return;
		}
		Vector3 anchor = joint.connectedAnchor;
		anchor.z = newPosition.z;
		joint.connectedAnchor = anchor;

		bogie.gameObject.SetActive(true);
	}

	private void OnConfigUnapplied(ModelConfig config, GameObject car)
	{
		TrainCar trainCar = TrainCar.Resolve(car);

		Bogie bogieF = trainCar.Bogies[1];
		Bogie bogieR = trainCar.Bogies[0];

		if (origPosF != null && origPosR != null)
		{
			MoveBogie(bogieF, origPosF.Value);
			MoveBogie(bogieR, origPosR.Value);
		}
	}
}

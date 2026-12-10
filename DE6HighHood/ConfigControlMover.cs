using CarChanger.Common;
using CarChanger.Game;
using DV.ThingTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityModManagerNet;

namespace DE6HighHood;

public class ConfigControlMover
{
	public Vector3 offset;
	public string[] interiorTransformPaths = [];
	public string[] interactablesTransformPaths = [];
	public TrainCarLivery livery = null!;
	public ModelConfig config = null!;

	public ConfigControlMover(string liveryID, string configID, Vector3 offset, string[] interiorTransformPaths, string[] interactablesTransformPaths)
	{
		this.offset = offset;
		this.interiorTransformPaths = interiorTransformPaths;
		this.interactablesTransformPaths = interactablesTransformPaths;

		livery = Helpers.IdToLivery(Main.liveryID);

		if (ChangeManager.TryGetConfig(livery, configID, out var config))
		{
			this.config = config;
			if (interiorTransformPaths.Length > 0)
			{
				config.OnInteriorApplied += OnInteriorApplied;
				config.OnInteriorUnapplied += OnInteriorUnapplied;
			}
			if (interactablesTransformPaths.Length > 0)
			{
				config.OnInteractablesApplied += OnInteractablesApplied;
				config.OnInteractablesUnapplied += OnInteractablesUnapplied;
			}
		}
	}

	public void Unregister()
	{
		if (config != null)
		{
			if (interiorTransformPaths.Length > 0)
			{
				config.OnInteriorApplied -= OnInteriorApplied;
				config.OnInteriorUnapplied -= OnInteriorUnapplied;
			}
			if (interactablesTransformPaths.Length > 0)
			{
				config.OnInteractablesApplied -= OnInteractablesApplied;
				config.OnInteractablesUnapplied -= OnInteractablesUnapplied;
			}
		}
	}
	private void MoveControl(Transform t, Vector3 offset, bool moveAnchor = true)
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

	private void OnInteriorApplied(ModelConfig config, GameObject interior, bool isExploded)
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

	private void OnInteractablesApplied(ModelConfig config, GameObject interactables, bool isExploded)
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

	private void OnInteriorUnapplied(ModelConfig config, GameObject interior)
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

	private void OnInteractablesUnapplied(ModelConfig config, GameObject interactables)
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
}

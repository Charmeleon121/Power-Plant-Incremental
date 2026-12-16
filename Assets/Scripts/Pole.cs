using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pole : MonoBehaviour {
	public bool isConnected; // TODO: Modify this value based on whether or not the pole is connected directly (or through other poles) to the power collector
							 //		  Only poles where isConnected = true can transmit their local generators' power
	public List<GameObject> generatorsInRange;
	public List<GameObject> connectedPoles;

	private SphereCollider triggerCollider;

	void Awake() {
		generatorsInRange = new();
		connectedPoles = new();

		triggerCollider = GetComponent<SphereCollider>();
	}

	
	void Update() {
		UpdateGeneratorList();
		DrawPowerLine();
	}

	/*
	 * Update the list of generators in range, to catch when any have been moved out of range
	 */
	private void UpdateGeneratorList() {
		int genCount = generatorsInRange.Count;

		for (int i = 0; i < genCount; ++i) {
			try {
				float distance = Vector3.Distance(generatorsInRange[i].transform.position, transform.position);

				if (distance >= triggerCollider.radius) {
					generatorsInRange.Remove(generatorsInRange[i]);
					i -= 1;
					genCount -= 1;
				}
			} catch (MissingReferenceException) {
				generatorsInRange.Remove(generatorsInRange[i]);
				i -= 1;
				genCount -= 1;
			}
		}
	}

	/*
	 * Draw the power line between this pole and neighbouring ones if they're close enough
	 */
	private void DrawPowerLine() {
		// Obtain a list of all the power poles, then remove this one
		List<GameObject> powerPoles = GameObject.FindGameObjectsWithTag("Power Pole").ToList();
		powerPoles.Remove(gameObject);

		/*
		 * ! TODO: Currently only works between two poles, need to fix !
		 * 
		 * Cannot add multiple LineRenderers to a pole, probably need to have an independent script which draws one
		 * big LineRenderer between all poles within range instead of doing it like this?
		 */

		// Draw lines between the poles, excluding already connected ones to prevent duplicate lines being spammed
		LineRenderer powerLine;
		foreach (GameObject pole in powerPoles) {
			if (!connectedPoles.Contains(pole) && !pole.GetComponent<Pole>().connectedPoles.Contains(gameObject)) {
				if (Vector3.Distance(pole.transform.position, transform.position) <= pole.GetComponent<SphereCollider>().radius + triggerCollider.radius) {
					powerLine = gameObject.AddComponent<LineRenderer>();

					Vector3 startpos = transform.position;
					Vector3 endPos = pole.transform.position;
					startpos.y += 3.9f;
					endPos.y += 3.9f;

					powerLine.SetPosition(0, startpos);
					powerLine.SetPosition(1, endPos);
					powerLine.startWidth = 0.05f;
					powerLine.endWidth = 0.05f;
					powerLine.enabled = true;

					connectedPoles.Add(pole);
					pole.GetComponent<Pole>().connectedPoles.Add(gameObject);
				}
			}
		}
	}

	/*
	 * If a generator is within the trigger collider and isn't already recorded as being within range,
	 * record it as such
	 */
	void OnTriggerStay(Collider collider) {
		if (collider.CompareTag("Generator") && !generatorsInRange.Contains(collider.gameObject)) {
			generatorsInRange.Add(collider.gameObject);
		}
	}
}

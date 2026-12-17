using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class PoleHandler : MonoBehaviour {
	private GameObject collector;

	private List<GameObject> powerPoles;

	void Start() {
		collector = GameObject.Find("Power Collector");
	}

	void Update() {
		DrawPowerLines();
	}

	private void DrawPowerLines() {
		powerPoles = GameObject.FindGameObjectsWithTag("Power Pole").ToList();

		Pole poleScript;
		foreach (GameObject pole in powerPoles) {
			poleScript = pole.GetComponent<Pole>();

			// Get the closest two power pole connections to this one
			GameObject prevClosest = null;
			for (int i = 0; i < 2; ++i) {
				poleScript.connectedTo[i] = GetClosestPole(pole, prevClosest);
				prevClosest = poleScript.connectedTo[i];
			}

			if (poleScript.connectedTo[1] == poleScript.connectedTo[0]) {
				poleScript.connectedTo[1] = null;
			}

			// Establish the position of each vertex in the power line
			Vector3 pos = pole.transform.position;
			pos.y += 3.9f;
			poleScript.powerLine.SetPosition(1, pos);

			if (poleScript.connectedTo[0] == null) {
				pos = pole.transform.position;
			} else {
				pos = poleScript.connectedTo[0].transform.position;
			}
			pos.y += 3.9f;
			poleScript.powerLine.SetPosition(0, pos);

			if (poleScript.connectedTo[1] == null) {
				pos = pole.transform.position;
			} else {
				pos = poleScript.connectedTo[1].transform.position;
			}
			pos.y += 3.9f;
			poleScript.powerLine.SetPosition(2, pos);

			// Set the connection status for the pole
			if (poleScript.connectedTo.Contains(collector)) {
				pole.transform.SetParent(collector.transform);
				poleScript.isConnected = true;
			} else {
				if (poleScript.connectedTo[0] != null && poleScript.connectedTo[1] == null) {
					if (poleScript.connectedTo[0].transform.parent == collector.transform) {
						pole.transform.SetParent(collector.transform);
						poleScript.isConnected = true;
					}
				} else if (poleScript.connectedTo[1] != null && poleScript.connectedTo[0] == null) {
					if (poleScript.connectedTo[1].transform.parent == collector.transform) {
						pole.transform.SetParent(collector.transform);
						poleScript.isConnected = true;
					}
				} else if (poleScript.connectedTo[0] != null && poleScript.connectedTo[1] != null) {
					if (poleScript.connectedTo[0].transform.parent == collector.transform || poleScript.connectedTo[1].transform.parent == collector.transform) {
						pole.transform.SetParent(collector.transform);
						poleScript.isConnected = true;
					}
				} else {
					pole.transform.parent = null;
					poleScript.isConnected = false;
				}
			}
		}
	}

	public void ResetPoleNetwork() {
		powerPoles = GameObject.FindGameObjectsWithTag("Power Pole").ToList();

		Pole poleScript;
		foreach (GameObject pole in powerPoles) {
			pole.transform.parent = null;
			poleScript = pole.GetComponent<Pole>();
			poleScript.connectedTo = new GameObject[2];
			poleScript.isConnected = false;
		}
	}

	private GameObject GetClosestPole(GameObject targetPole, GameObject excluded) {
		List<GameObject> availablePoles = new(powerPoles) {
			GameObject.Find("Power Collector")
		};
		availablePoles.Remove(targetPole);
		availablePoles.Remove(excluded);

		GameObject closest = targetPole;
		float minDist = 10000f;

		foreach (GameObject pole in availablePoles) {
			float dist = Vector3.Distance(targetPole.transform.position, pole.transform.position);

			if (dist <= minDist && dist <= (targetPole.GetComponent<Pole>().triggerCollider.radius + pole.GetComponent<Pole>().triggerCollider.radius) * 2f) {
				minDist = dist;
				closest = pole;
			}
		}

		return closest;
	}
}

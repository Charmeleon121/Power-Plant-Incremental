using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pole : MonoBehaviour {
	public bool isConnected;
	public List<GameObject> generatorsInRange;
	private GameObject connectedTo;

	public SphereCollider triggerCollider;
	private LineRenderer powerLine;
	
	private Material powerLineMat, powerLineActiveMat;

	void Awake() {
		generatorsInRange = new();

		triggerCollider = GetComponent<SphereCollider>();
	}
	
	void Start() {
		powerLine = gameObject.AddComponent<LineRenderer>();
		powerLineMat = Resources.Load<Material>("Materials/Power Line");
		powerLineActiveMat = Resources.Load<Material>("Materials/Active Power Line");
		
		Vector3 pos = transform.position;
		pos.y += 3.9f;
		
		powerLine.material = powerLineMat;
		powerLine.SetPosition(0, pos);
		powerLine.SetPosition(1, pos);
		powerLine.startWidth = 0.01f;
		powerLine.endWidth = 0.01f;
		
		DrawPowerLine();
	}

	
	void Update() {
		UpdateGeneratorList();
		
		// If the pole connected to this one is gone, redraw the line
		if (connectedTo == null) {
			DrawPowerLine();
		} else {
			isConnected = connectedTo.GetComponent<Pole>().isConnected;
		}
		
		if (isConnected) {
			powerLine.material = powerLineActiveMat;
		} else {
			powerLine.material = powerLineMat;
		}
	}
	
	/*
	 * Draw a power line between the top of this power pole and the nearest other pole
	 */
	private void DrawPowerLine() {
		GameObject collector = GameObject.Find("Power Collector");
		
		List<GameObject> powerPoles = GameObject.FindGameObjectsWithTag("Power Pole").ToList();
		powerPoles.Remove(gameObject);
		
		Vector3 pos;
		if (Vector3.Distance(transform.position, collector.transform.position) <= collector.GetComponent<Pole>().triggerCollider.radius * 2f) {
			pos = collector.transform.position;
			connectedTo = collector;
			isConnected = true;
		} else {
			GameObject closest = gameObject;
			float minDist = 10000f;
			
			foreach (GameObject pole in powerPoles) {
				float dist = Vector3.Distance(transform.position, pole.transform.position);
				
				if (dist <= minDist && dist <= (triggerCollider.radius + pole.GetComponent<Pole>().triggerCollider.radius) * 2f) {
					minDist = dist;
					closest = pole;
				}
			}
			
			pos = closest.transform.position;
			connectedTo = closest;
		}
		
		pos.y += 3.9f;
		powerLine.SetPosition(1, pos);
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
	 * If a generator is within the trigger collider and isn't already recorded as being within range,
	 * record it as such
	 */
	void OnTriggerStay(Collider collider) {
		if (collider.CompareTag("Generator") && !generatorsInRange.Contains(collider.gameObject)) {
			generatorsInRange.Add(collider.gameObject);
		}
	}
}

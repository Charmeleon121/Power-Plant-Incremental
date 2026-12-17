using System.Collections.Generic;
using UnityEngine;

public class Pole : MonoBehaviour {
	public bool isConnected;
	public List<GameObject> generatorsInRange;
	public GameObject[] connectedTo;

	public SphereCollider triggerCollider;
	public LineRenderer powerLine;
	
	private Material powerLineMat, powerLineActiveMat;

	void Awake() {
		generatorsInRange = new();
		connectedTo = new GameObject[2];

		triggerCollider = GetComponent<SphereCollider>();
	}
	
	void Start() {
		isConnected = false;
		
		powerLine = gameObject.AddComponent<LineRenderer>();
		powerLineMat = Resources.Load<Material>("Materials/Power Line");
		powerLineActiveMat = Resources.Load<Material>("Materials/Active Power Line");
		
		Vector3 pos = transform.position;
		pos.y += 3.9f;
		
		powerLine.positionCount = 3;
		powerLine.material = powerLineMat;
		powerLine.SetPosition(0, pos);
		powerLine.SetPosition(1, pos);
		powerLine.SetPosition(2, pos);
		powerLine.startWidth = 0.01f;
		powerLine.endWidth = 0.01f;
	}

	
	void Update() {
		UpdateGeneratorList();

		if (isConnected) {
			powerLine.material = powerLineActiveMat;
		} else {
			powerLine.material = powerLineMat;
		}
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

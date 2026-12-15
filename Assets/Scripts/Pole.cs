using System.Collections.Generic;
using UnityEngine;

public class Pole : MonoBehaviour {
	public List<GameObject> generatorsInRange;

	void Awake() {
		generatorsInRange = new();
	}

	/*
	 * Update the list of generators in range, to catch when any have been moved out of range
	 */
	void Update() {
		int genCount = generatorsInRange.Count;

		for (int i = 0; i < genCount; ++i) {
			try {
				float distance = Vector3.Distance(generatorsInRange[i].transform.position, transform.position);

				if (distance >= 3f) {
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

using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Pole : MonoBehaviour {
	private PowerConnectionMonitor pcm;
	
	public bool isConnected;
	public List<GameObject> generatorsInRange;
	private GameObject[] connectedTo;

	public SphereCollider triggerCollider;
	private LineRenderer powerLine;
	
	private Material powerLineMat, powerLineActiveMat;

	void Awake() {
		generatorsInRange = new();
		connectedTo = new GameObject[2];

		triggerCollider = GetComponent<SphereCollider>();
	}
	
	void Start() {
		pcm = GameObject.Find("EventSystem").GetComponent<PowerConnectionMonitor>();
		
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
		
		DrawPowerLine();
	}

	
	void Update() {
		UpdateGeneratorList();
		
		if (!CompareTag("Collector")) {
			DrawPowerLine();
			
			if (isConnected) {
				powerLine.material = powerLineActiveMat;
			} else {
				powerLine.material = powerLineMat;
			}
		}
	}
	
	/*
	 * Draw a power line between the top of this power pole and the nearest other pole
	 */
	private void DrawPowerLine() {
		GameObject collector = GameObject.Find("Power Collector");
		
		List<GameObject> powerPoles = GameObject.FindGameObjectsWithTag("Power Pole").ToList();
		powerPoles.Remove(gameObject);
		powerPoles.Add(collector);
		
		for (int i = 0; i < 2; ++i) {
			GameObject closest = gameObject;
			float minDist = 10000f;
		
			foreach (GameObject pole in powerPoles) {
				float dist = Vector3.Distance(transform.position, pole.transform.position);
				
				if (dist <= minDist && dist <= (triggerCollider.radius + pole.GetComponent<Pole>().triggerCollider.radius) * 2f) {
					minDist = dist;
					closest = pole;
				}
			}
			
			connectedTo[i] = closest;
			powerPoles.Remove(closest);
			
			if (powerPoles.Count == 0) {
				connectedTo[1] = null;
				break;
			}
		}
		
		/*
		 * ! TODO: This needs fixing as it currently does not work to disconnect poles that
		 * 			no longer have a path to the collector - perhaps try something where the
		 *			poles are parented to the collector if they're close enough, then everything
		 * 			parented to the collector is considered active?
		 */
		
		if (connectedTo[0] != null) {
			if (pcm.connected.Contains(connectedTo[0])) {
				isConnected = true;
				
				if (!pcm.connected.Contains(gameObject)) {
					pcm.connected.Add(gameObject);
				}
			} else {
				isConnected = false;
				
				if (pcm.connected.Contains(gameObject)) {
					pcm.connected.Remove(gameObject);
				}
			}
		} else if (connectedTo[1] != null) {
			if (pcm.connected.Contains(connectedTo[1])) {
				isConnected = true;
				
				if (!pcm.connected.Contains(gameObject)) {
					pcm.connected.Add(gameObject);
				}
			} else {
				isConnected = false;
				
				if (pcm.connected.Contains(gameObject)) {
					pcm.connected.Remove(gameObject);
				}
			}
		}
		
		Vector3 pos = transform.position;
		pos.y += 3.9f;
		powerLine.SetPosition(1, pos);
		
		if (connectedTo[0] == null) {
			pos = transform.position;
		} else {
			pos = connectedTo[0].transform.position;
		}
		pos.y += 3.9f;
		powerLine.SetPosition(0, pos);
		
		if (connectedTo[1] == null) {
			pos = transform.position;
		} else {
			pos = connectedTo[1].transform.position;
		}
		pos.y += 3.9f;
		powerLine.SetPosition(2, pos);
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

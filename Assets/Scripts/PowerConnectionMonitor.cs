using System.Collections.Generic;
using UnityEngine;

public class PowerConnectionMonitor : MonoBehaviour {
	public List<GameObject> connected;
	private int timer;
	
	private GameObject collector;
	
	void Start() {
		connected = new();
		
		timer = 0;
		
		collector = GameObject.Find("Power Collector");
		connected.Add(collector);
	}
	
	void Update() {
		if (timer >= 30) {
			connected.Clear();
			connected.Add(collector);
			
			timer = 0;
		} else {
			++timer;
		}
	}
}

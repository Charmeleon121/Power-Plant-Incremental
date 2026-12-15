using System;
using System.Collections.Generic;
using UnityEngine;

public class PowerSupplyAndDemandHandler : MonoBehaviour {
	// External scripts
	private Player player;

	// All things relating to power supply and demand
	public float powerSupply, powerDemand;
	private GameObject[] suppliers;

	// All things to do with the amount of money the player gets from generating
	public float moneyDelta;
	private DateTime moneyLastUpdated;

	/*
	 * Start method
	 */
	void Start() {
		player = GameObject.Find("Player").GetComponent<Player>();

		// Initial power demand of 100 W
		powerDemand = 100;
		moneyLastUpdated = DateTime.UtcNow;

		suppliers = GetAllConnectedGenerators();
		UpdatePowerStats();
	}

	/*
	 * Update method
	 */
	void Update() {
		if (player.lookAndMoveActive) {
			UpdatePowerStats();

			// Only update the money every second
			if (DateTime.UtcNow.Subtract(moneyLastUpdated).TotalSeconds >= 1) {
				CalcMoneyDelta();
				player.money += moneyDelta;
				moneyLastUpdated = DateTime.UtcNow;
			}
		}

		suppliers = GetAllConnectedGenerators();
	}

	/*
	 * Update the power supply and demand display
	 */
	private void UpdatePowerStats() {
		powerSupply = 0;
		PowerSupplier psScript;
		foreach (GameObject supplier in suppliers) {
			try {
				psScript = supplier.GetComponent<PowerSupplier>();

				if (psScript.isGeneratorRunning && psScript.currentFuelLevel > 0) {
					powerSupply += psScript.currentlyProducing;
				}
			} catch (MissingReferenceException) {
				// Assume the relevant supplier has been destroyed, likely due to being picked up, so 
				// update the list of suppliers and restart the for loop
				suppliers = GetAllConnectedGenerators();
				break;
			}
		}
	}

	/*
	 * Set the power generation multiplier for every generator of a given type
	 */
	public void SetPowerGenMultiplier(string type, float value) {
		PowerSupplier psScript;
		foreach (GameObject supplier in suppliers) {
			if (supplier.name.Contains(type)) {
				psScript = supplier.GetComponent<PowerSupplier>();
				psScript.powerMultiplier = value;
			}
		}
	}

	/*
	 * Modify the max delta time for updating the fuel for every generator of a given
	 * type - larger values mean longer running between fuel uses
	 */
	public void SetMaxFuelDelta(string type, int value) {
		PowerSupplier psScript;
		foreach (GameObject supplier in suppliers) {
			if (supplier.name.Contains(type)) {
				psScript = supplier.GetComponent<PowerSupplier>();
				psScript.fuelLastUpdatedMaxDelta = value;
			}
		}
	}

	/*
	 * Calculate the amount of money the player should get based on their generating
	 */
	private void CalcMoneyDelta() {
		moneyDelta = 10 * Mathf.Pow(powerSupply / powerDemand, 1.5f) * player.moneyMult;
	}

	/*
	 * Get and return a list of all generators within range of power poles
	 */
	private GameObject[] GetAllConnectedGenerators() {
		GameObject[] powerPoles = GameObject.FindGameObjectsWithTag("Power Pole");

		List<GameObject> connected = new();
		foreach (GameObject pole in powerPoles) {
			connected.AddRange(pole.GetComponent<Pole>().generatorsInRange);
		}

		return connected.ToArray();
	}
}

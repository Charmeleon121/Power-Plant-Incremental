using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using UnityEngine;

public class SaveHandler : MonoBehaviour {
	// External scripts
	private Player playerScript;
	private PowerSupplyAndDemandHandler psad;
	private UIHandler uiHandler;

	// Important GameObjects
	private GameObject player;

	void Start() {
		player = GameObject.Find("Player");
		playerScript = player.GetComponent<Player>();

		psad = GameObject.Find("EventSystem").GetComponent<PowerSupplyAndDemandHandler>();
		uiHandler = GameObject.Find("EventSystem").GetComponent<UIHandler>();
	}

	public async void SaveGame() {
		// Obtain the data required to save the generators
		GameObject[] generators = GameObject.FindGameObjectsWithTag("Generator");

		List<string> gNames = new();
		List<Vector3> gPositions = new();
		List<Quaternion> gRotations = new();
		List<float> fuelLevels = new();
		List<int> fuelUseTimes = new();
		List<float> mults = new();
		List<bool> states = new();

		PowerSupplier psScript;
		foreach (GameObject generator in generators) {
			psScript = generator.GetComponent<PowerSupplier>();

			gNames.Add(generator.name);
			gPositions.Add(generator.transform.position);
			gRotations.Add(generator.transform.rotation);
			fuelLevels.Add(psScript.currentFuelLevel);
			fuelUseTimes.Add(psScript.fuelLastUpdatedMaxDelta);
			mults.Add(psScript.powerMultiplier);
			states.Add(psScript.isGeneratorRunning);
		}

		// Obtain the data required to save the belts
		GameObject[] belts = GameObject.FindGameObjectsWithTag("Belt");

		List<string> bNames = new();
		List<Vector3> bPositions = new();
		List<Quaternion> bRotations = new();

		foreach (GameObject belt in belts) {
			bNames.Add(belt.name);
			bPositions.Add(belt.transform.position);
			bRotations.Add(belt.transform.rotation);
		}

		// Obtain the data required to save the power poles
		GameObject[] poles = GameObject.FindGameObjectsWithTag("Power Pole");

		List<Vector3> pPositions = new();
		List<Quaternion> pRotations = new();

		foreach (GameObject pole in poles) {
			pPositions.Add(pole.transform.position);
			pRotations.Add(pole.transform.rotation);
		}

		// Obtain the data required to save the items
		GameObject[] items = GameObject.FindGameObjectsWithTag("Item");

		List<string> iNames = new();
		List<Vector3> iPositions = new();
		List<Quaternion> iRotations = new();

		foreach (GameObject item in items) {
			iNames.Add(item.name);
			iPositions.Add(item.transform.position);
			iRotations.Add(item.transform.rotation);
		}

		// Obtain the data required to save the purchased upgrades
		List<bool> purchased = new();

		for (int i = 0; i < uiHandler.unlockPanelContent.childCount; ++i) {
			UnlockButton uBtn = uiHandler.unlockPanelContent.GetChild(i).GetComponent<UnlockButton>();
			purchased.Add(uBtn.purchased);
		}

		// Save the collected data to a .json file
		SaveData saveData = new() {
			PlayerPosition = player.transform.position,
			PlayerRotation = player.transform.rotation,
			PlayerMoney = playerScript.money,
			PlayerMoneyMult = playerScript.moneyMult,
			TargetProduction = psad.powerDemand,
			GeneratorNames = gNames,
			GeneratorPositions = gPositions,
			GeneratorRotations = gRotations,
			GeneratorFuelLevels = fuelLevels,
			GeneratorFuelUseTimes = fuelUseTimes,
			GeneratorMults = mults,
			GeneratorStates = states,
			BeltNames = bNames,
			BeltPositions = bPositions,
			BeltRotations = bRotations,
			PolePositions = pPositions,
			PoleRotations = pRotations,
			ItemNames = iNames,
			ItemPositions = iPositions,
			ItemRotations = iRotations,
			UpgradesPurchased = purchased
		};

		await using FileStream createStream = File.Create("save.json");
		await JsonSerializer.SerializeAsync(createStream, saveData, new JsonSerializerOptions {
			IgnoreReadOnlyProperties = true,
			IncludeFields = true
		});

		uiHandler.pauseMenu.transform.GetChild(1).gameObject.SetActive(true);
	}

	public async void LoadGame() {
		// Instantiate all the prefabs needed to spawn in objects
		GameObject manualGenPrefab = Resources.Load<GameObject>("Prefabs/Manual Generator");
		//GameObject woodGenPrefab = Resources.Load<GameObject>("Prefabs/Wood-burning Generator");
		GameObject straightBeltPrefab = Resources.Load<GameObject>("Prefabs/Straight Belt");
		GameObject powerPolePrefab = Resources.Load<GameObject>("Prefabs/Power Pole");

		// Open the .json file
		using FileStream openStream = File.OpenRead("save.json");
		SaveData saveData = await JsonSerializer.DeserializeAsync<SaveData>(openStream);

		// Initialize the player
		player.transform.position = saveData.PlayerPosition;
		player.transform.rotation = saveData.PlayerRotation;
		playerScript.money = saveData.PlayerMoney;
		playerScript.moneyMult = saveData.PlayerMoneyMult;

		// Initialize the power stats
		psad.powerDemand = saveData.TargetProduction;

		// Spawn in the generators
		GameObject generatorInst;
		PowerSupplier genScript;
		for (int i = 0; i < saveData.GeneratorNames.Count; ++i) {
			// ! TODO: Adjust this to account for other generator types when they're implemented !
			if (saveData.GeneratorNames[i].Contains("Manual")) {
				generatorInst = Instantiate(manualGenPrefab, saveData.GeneratorPositions[i], saveData.GeneratorRotations[i]);
				genScript = generatorInst.GetComponent<PowerSupplier>();

				genScript.currentFuelLevel = saveData.GeneratorFuelLevels[i];
				genScript.fuelLastUpdatedMaxDelta = saveData.GeneratorFuelUseTimes[i];
				genScript.powerMultiplier = saveData.GeneratorMults[i];
				genScript.isGeneratorRunning = saveData.GeneratorStates[i];
			}
		}

		// Spawn in the belts
		GameObject beltInst;
		for (int i = 0; i < saveData.BeltPositions.Count; ++i) {
			// ! TODO: Adjust this to account for other belt types when they're implemented !
			if (saveData.BeltNames[i].Contains("Straight")) {
				beltInst = Instantiate(straightBeltPrefab, saveData.BeltPositions[i], saveData.BeltRotations[i]);
			}
		}

		// Spawn in the power poles
		GameObject poleInst;
		for (int i = 0; i < saveData.PolePositions.Count; ++i) {
			poleInst = Instantiate(powerPolePrefab, saveData.PolePositions[i], saveData.PoleRotations[i]);
		}

		// Spawn in all items (will be implemented once different items are implemented)

		// Unlock purchased upgrades
		for (int i = 0; i < uiHandler.unlockPanelContent.childCount; ++i) {
			UnlockButton uBtn = uiHandler.unlockPanelContent.GetChild(i).GetComponent<UnlockButton>();
			uBtn.purchased = saveData.UpgradesPurchased[i];
		}
	}
}

public class SaveData {
	// All of the data which would actually be saved
	public Vector3 PlayerPosition { get; set; }
	public Quaternion PlayerRotation { get; set; }
	public float PlayerMoney { get; set; }
	public float PlayerMoneyMult { get; set; }
	public float TargetProduction { get; set; }
	public List<string> GeneratorNames { get; set; }
	public List<Vector3> GeneratorPositions { get; set; }
	public List<Quaternion> GeneratorRotations { get; set; }
	public List<float> GeneratorFuelLevels { get; set; }
	public List<int> GeneratorFuelUseTimes { get; set; }
	public List<float> GeneratorMults { get; set; }
	public List<bool> GeneratorStates { get; set; }
	public List<string> BeltNames { get; set; }
	public List<Vector3> BeltPositions { get; set; }
	public List<Quaternion> BeltRotations { get; set; }
	public List<Vector3> PolePositions { get; set; }
	public List<Quaternion> PoleRotations { get; set; }
	public List<string> ItemNames { get; set; }
	public List<Vector3> ItemPositions { get; set; }
	public List<Quaternion> ItemRotations { get; set; }
	public List<bool> UpgradesPurchased { get; set; }
}
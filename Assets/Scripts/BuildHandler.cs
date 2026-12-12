using UnityEngine;

public class BuildHandler : MonoBehaviour {
	private Player playerScript;
	
	private GameObject powerPolePrefab, powerPoleGhostPrefab, conveyorPrefab, conveyorGhostPrefab, manualGeneratorPrefab, manualGeneratorGhostPrefab, woodGeneratorPrefab, woodGeneratorGhostPrefab;
	private GameObject activeGhost;

	private float ghostFloorLevel;
	
	public bool snapEnabled = false;

	void Start() {
		playerScript = GameObject.Find("Player").GetComponent<Player>();

		powerPolePrefab = Resources.Load<GameObject>("Prefabs/Power Pole");
		powerPoleGhostPrefab = Resources.Load<GameObject>("Prefabs/Power Pole Ghost");
		conveyorPrefab = Resources.Load<GameObject>("Prefabs/Straight Belt");
		conveyorGhostPrefab = Resources.Load<GameObject>("Prefabs/Straight Belt Ghost");
		manualGeneratorPrefab = Resources.Load<GameObject>("Prefabs/Manual Generator");
		manualGeneratorGhostPrefab = Resources.Load<GameObject>("Prefabs/Manual Generator Ghost");
		
		activeGhost = null;

		ghostFloorLevel = 0f;
	}

	/*
	 * Every frame, if a ghost object currently exists, keep it locked to where the player is looking
	 */
	void Update() {
		if (activeGhost != null && playerScript.lookAndMoveActive) {
			Vector3 playerLookPos = playerScript.GetLookCoords();
			playerLookPos.y = ghostFloorLevel;
			
			if (snapEnabled) {
				playerLookPos.x = Mathf.RoundToInt(playerLookPos.x);
				playerLookPos.z = Mathf.RoundToInt(playerLookPos.z);
			}
			
			activeGhost.transform.position = playerLookPos;
		}
	}

	/*
	 * Enter build mode by spawning in a ghost version of the bought object to allow the player
	 * to place it
	 */
	public void EnterBuildMode(string type) {
		playerScript.inBuildMode = true;
		Vector3 playerLookPos = playerScript.GetLookCoords();

		switch (type) {
			case "Power Pole":
				ghostFloorLevel = 0.25f;
				activeGhost = Instantiate(powerPoleGhostPrefab, playerLookPos, Quaternion.Euler(0f, 0f, 0f));
				break;
			case "Straight Belt":
				ghostFloorLevel = 0.5f;
				activeGhost = Instantiate(conveyorGhostPrefab, playerLookPos, Quaternion.Euler(-90f, 0f, 0f));
				break;
			case "Manual Generator":
				ghostFloorLevel = 1.198f;
				activeGhost = Instantiate(manualGeneratorGhostPrefab, playerLookPos, Quaternion.Euler(0f, 0f, 0f));
				break;
		}
	}
	
	/*
	 * Replace an existing ghost object with its constructed counterpart
	 */
	public void Build() {
		if (activeGhost != null) {
			GameObject targetPrefab = null;

			if (activeGhost.name.Contains("Power Pole")) {
				targetPrefab = powerPolePrefab;
			} else if (activeGhost.name.Contains("Straight Belt")) {
				targetPrefab = conveyorPrefab;
			} else if (activeGhost.name.Contains("Manual Generator")) {
				targetPrefab = manualGeneratorPrefab;
			}

			if (targetPrefab != null) {
				Instantiate(targetPrefab, activeGhost.transform.position, activeGhost.transform.rotation);

				playerScript.inBuildMode = false;
				Destroy(activeGhost);
				activeGhost = null;
			}
		}
	}

	/*
	 * Pick up a placed object by deleting it and, if it was infrastructure, creating a new ghost object
	 * Also handles dropping/placing the item
	 */
	public void PickUp(GameObject targetObject) {
		if (targetObject.CompareTag("Item")) {
			if (activeGhost == null) {
				activeGhost = targetObject;
			} else {
				activeGhost = null;
			}
		} else {
			EnterBuildMode(targetObject.name.Replace("(Clone)", ""));
			Destroy(targetObject);
		}
	}
	
	/*
	 * Rotate the ghost object
	 */
	public void Rotate(int amount) {
		if (activeGhost != null) {
			float xRot = activeGhost.transform.rotation.eulerAngles.x;
			float yRot = activeGhost.transform.rotation.eulerAngles.y;
			float zRot = activeGhost.transform.rotation.eulerAngles.z;
			
			activeGhost.transform.rotation = Quaternion.Euler(
				xRot,
				yRot + amount,
				zRot
			);
		}
	}
	
	/*
	 * Get the current active ghost object
	 */
	public GameObject GetGhostObject() {
		return activeGhost;
	}
}

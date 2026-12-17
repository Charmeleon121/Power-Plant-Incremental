using UnityEngine;

public class BuildHandler : MonoBehaviour {
	private Player playerScript;
	private PoleHandler phScript;

	private GameObject powerPolePrefab, powerPoleGhostPrefab, conveyorPrefab, conveyorGhostPrefab, manualGeneratorPrefab, manualGeneratorGhostPrefab, woodGeneratorPrefab, woodGeneratorGhostPrefab;
	public GameObject heldObject;

	private float ghostFloorLevel;
	
	public bool snapEnabled = false;

	void Start() {
		playerScript = GameObject.Find("Player").GetComponent<Player>();
		phScript = GetComponent<PoleHandler>();

		powerPolePrefab = Resources.Load<GameObject>("Prefabs/Power Pole");
		powerPoleGhostPrefab = Resources.Load<GameObject>("Prefabs/Power Pole Ghost");
		conveyorPrefab = Resources.Load<GameObject>("Prefabs/Straight Belt");
		conveyorGhostPrefab = Resources.Load<GameObject>("Prefabs/Straight Belt Ghost");
		manualGeneratorPrefab = Resources.Load<GameObject>("Prefabs/Manual Generator");
		manualGeneratorGhostPrefab = Resources.Load<GameObject>("Prefabs/Manual Generator Ghost");
		
		heldObject = null;

		ghostFloorLevel = 0f;
	}

	/*
	 * Every frame, handle the position of the currently held item or ghost object
	 */
	void Update() {
		if (heldObject != null && playerScript.lookAndMoveActive) {
			Vector3 playerLookPos = playerScript.GetLookCoords();

			if (ghostFloorLevel > 0) {
				// Make sure the active ghost is locked to appropriate ground level
				playerLookPos.y = ghostFloorLevel;
			} else {
				// The item isn't locked to any y-level, but can't go below ground level
				playerLookPos.y = Mathf.Max(heldObject.transform.lossyScale.y / 2f, playerLookPos.y);
			}
			
			heldObject.transform.position = playerLookPos;
		}
	}

	/*
	 * Enter build mode by spawning in a ghost version of the bought object to allow the player
	 * to place it
	 */
	public void EnterBuildMode(string type, Quaternion existingRotation = default) {
		playerScript.inBuildMode = true;
		Vector3 playerLookPos = playerScript.GetLookCoords();

		Quaternion newRotation;
		if (existingRotation == default) {
			newRotation = Quaternion.Euler(0f, 0f, 0f);
		} else {
			newRotation = existingRotation;
		}

		switch (type) {
			case "Power Pole":
				ghostFloorLevel = 0.25f;
				heldObject = Instantiate(powerPoleGhostPrefab, playerLookPos, newRotation);
				break;
			case "Straight Belt":
				ghostFloorLevel = 0.5f;
				heldObject = Instantiate(conveyorGhostPrefab, playerLookPos, newRotation);
				break;
			case "Manual Generator":
				ghostFloorLevel = 1.198f;
				heldObject = Instantiate(manualGeneratorGhostPrefab, playerLookPos, newRotation);
				break;
		}
	}
	
	/*
	 * Replace an existing ghost object with its constructed counterpart
	 */
	public void Build() {
		if (heldObject != null && heldObject.CompareTag("Ghost")) {
			if (heldObject.GetComponent<Ghost>().isPlaceable) {
				GameObject targetPrefab = null;

				if (heldObject.name.Contains("Power Pole")) {
					targetPrefab = powerPolePrefab;
				} else if (heldObject.name.Contains("Straight Belt")) {
					targetPrefab = conveyorPrefab;
				} else if (heldObject.name.Contains("Manual Generator")) {
					targetPrefab = manualGeneratorPrefab;
				}

				if (targetPrefab != null) {
					Instantiate(targetPrefab, heldObject.transform.position, heldObject.transform.rotation);

					if (targetPrefab == powerPolePrefab) {
						phScript.ResetPoleNetwork();
					}

					playerScript.inBuildMode = false;
					Destroy(heldObject);
					heldObject = null;
				}
			}
		}
	}

	/*
	 * Pick up a placed object by deleting it and, if it was infrastructure, creating a new ghost object
	 * Also handles dropping/placing the item
	 */
	public void PickUp(GameObject targetObject) {
		switch (targetObject.tag) {
			case "Power Pole":
				phScript.ResetPoleNetwork();

				EnterBuildMode(targetObject.name.Replace("(Clone)", ""), targetObject.transform.rotation);
				Destroy(targetObject);

				break;
			case "Generator":
			case "Belt":
				EnterBuildMode(targetObject.name.Replace("(Clone)", ""), targetObject.transform.rotation);
				Destroy(targetObject);

				break;
			case "Item":
				// Toggling build mode when picking up an item allows the player to still see the build controls display
				playerScript.inBuildMode = heldObject == null;

				if (playerScript.inBuildMode) {
					heldObject = targetObject;
					ghostFloorLevel = -1;
				} else {
					heldObject = null;
				}

				break;
		}
	}
	
	/*
	 * Rotate the ghost object
	 */
	public void Rotate(int amount) {
		if (heldObject != null) {
			float xRot = heldObject.transform.rotation.eulerAngles.x;
			float yRot = heldObject.transform.rotation.eulerAngles.y;
			float zRot = heldObject.transform.rotation.eulerAngles.z;
			
			heldObject.transform.rotation = Quaternion.Euler(
				xRot,
				yRot - amount,
				zRot
			);
		}
	}
	
	/*
	 * Get the current active ghost object
	 */
	public GameObject GetGhostObject() {
		return heldObject;
	}
}

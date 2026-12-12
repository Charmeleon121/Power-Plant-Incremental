using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour {
	// External scripts
	private Player player;
	private PowerSupplyAndDemandHandler psadHandler;
	private BuildHandler buildHandler;

	// UI element prefabs
	private GameObject unlockButtonPrefab;

	// UI elements
	public TextMeshProUGUI powerStatsText, objNameText, objInfoText, moneyText, moneyDeltaText, fpsText, snapIndicatorText;
	public GameObject hoverPanel, unlockPanel, pauseMenu, buyMenu, buildKeybindMenu;
	public Transform unlockPanelContent;
	public Button powerPoleButton, conveyorButton, manualGeneratorButton, woodGeneratorButton;

	// Color values
	private readonly Color lockedButtonColor = new(255f, 170f / 255f, 170f / 255f);
	private readonly Color unlockedButtonColor = new(170f / 255f, 255f, 170f / 255f);
	private readonly Color purchasedButtonColor = new(100f / 255f, 100f / 255f, 100f / 255f);
	private readonly Color activePanelColor = new(170f / 255f, 255f, 170f / 255f);
	private readonly Color inactivePanelColor = new(160f / 255f, 160f / 255f, 160f / 255f);

	// Timer values
	private DateTime unlockPanelLastToggled, pauseMenuLastToggled, buyMenuLastToggled;

	/*
	 * Start method
	 */
	void Start() {
		// Initialize the external script variables
		player = GameObject.Find("Player").GetComponent<Player>();
		psadHandler = GetComponent<PowerSupplyAndDemandHandler>();
		buildHandler = GetComponent<BuildHandler>();

		unlockButtonPrefab = Resources.Load<GameObject>("UI Prefabs/Unlock Tree Button");
		
		// Ensure the unlock window begins invisible
		unlockPanel.SetActive(false);
		unlockPanelLastToggled = DateTime.UtcNow;

		// Ensure the hover panel begins invisible
		ToggleHoverPanel(false);
		
		// Ensure the pause menu begins invisible
		pauseMenu.SetActive(false);
		pauseMenuLastToggled = DateTime.UtcNow;
		pauseMenu.transform.GetChild(1).gameObject.SetActive(false);

		// Ensure the buy menu begins invisible
		buyMenu.SetActive(false);
		buyMenuLastToggled = DateTime.UtcNow;

		// Create the buttons for the unlock window
		CreateUnlockPanelButton("Manual", 0, "Improved Gear Ratios", "powerGen", 1.0f, 1.1f);
		CreateUnlockPanelButton("Manual", 1, "Handcrank Lubricant", "fuelDelta", 1000, 1100, new Transform[] {
			unlockPanelContent.GetChild(0)
		});

		// Assign the generic functionality to the unlock window buttons
		AssignGenericFunctionsToUnlockButtons();

		// Assign the functionality to the buy window buttons
		AssignFunctionsToBuyButtons();
		
		// Hide the snap-to-grid indicator
		snapIndicatorText.gameObject.SetActive(false);
		
		// Hide the building keybind menu
		buildKeybindMenu.SetActive(false);

		// Lock the cursor to the window and hide it
		ToggleCursorLockState(true);
	}

	/*
	 * Update method
	 */
	void Update() {
		fpsText.text = $"FPS: {1f / Time.deltaTime:n2}";

		UpdateMoneyText();
		UpdatePowerSatisfaction();

		UpdateUnlockPanel();
		UpdateBuyMenu();
		
		buildKeybindMenu.SetActive(player.inBuildMode);
	}

	/*
	 * Create a button for the unlock window
	 * 
	 * Parameters:
	 * targetType:     Indicates what the button will affect ("Manual" for manual generator, "Player" for the player, etc.)
	 * tier:           Indicates what tier the upgrade is - higher tier means further to the right in the window, more expensive
	 *			           and providing better upgrades
	 * title:          The title displayed at the top of the button
	 * modifierTarget: Indicates what specific aspect of the target is being upgraded ("powerGen", "fuelDelta", etc.)
	 * initValue:      What the value of the target is before being upgraded
	 * newValue:       What the button will upgrade that value to
	 * parents:        The button or buttons directly before this one in the upgrade tree structure - leave blank for starting upgrades
	 */
	private void CreateUnlockPanelButton(string targetType, int tier, string title, string modifierTarget, float initValue, float newValue, Transform[] parents = null) {
		List<Transform> existingButtons = new();
		for (int i = 0; i < unlockPanelContent.childCount; ++i) {
			existingButtons.Add(unlockPanelContent.GetChild(i));
		}
		
		Vector3 position = new(-750f + (tier * 300), 0f, 0f);

		float cost;
		float[] yValues;
		switch (targetType) {
			default:
				// Manual generators covered here
				cost = 1.5f + Mathf.Exp(tier / Mathf.PI);
				yValues = new float[]{ 310f, 380f, 450f };
				break;
		}
		
		bool found = false;		
		UnlockButton ub;
		foreach (Transform btn in existingButtons) {
			ub = btn.gameObject.GetComponent<UnlockButton>();
			if (ub.position[0] == position.x && ub.position[1] == yValues[1]) {
				Vector3 prevBtnPos = new(ub.position[0], yValues[2], 0f);
					
				btn.GetComponent<RectTransform>().anchoredPosition = prevBtnPos;
				ub.position = prevBtnPos;
						
				position = new(position.x, yValues[0], 0f);
				found = true;
				break;
			}
		}

		if (!found) {
			position = new(position.x, yValues[1], 0f);
		}		

		GameObject newBtnObj = Instantiate(unlockButtonPrefab, new(0f, 0f, 0f), Quaternion.Euler(0f, 0f, 0f), unlockPanelContent);
		newBtnObj.GetComponent<RectTransform>().anchoredPosition = position;
		
		UnlockButton ubScript = newBtnObj.GetComponent<UnlockButton>();
		ubScript.position = position;
		ubScript.parents = parents;
		ubScript.unlocked = false;
		ubScript.purchased = false;
		ubScript.cost = cost;

		Button newBtn = newBtnObj.GetComponent<Button>();
		
		newBtn.image.color = lockedButtonColor;
		newBtn.interactable = false;
		newBtn.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = title;
		newBtn.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = $"Cost: ${cost:n2}";

		switch (modifierTarget) {
			case "powerGen":
				newBtn.onClick.AddListener(() => {
					psadHandler.SetPowerGenMultiplier(targetType, newValue);
				});

				newBtn.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"Power production modifier:\n{initValue:n2} → {newValue:n2}";
				break;
			case "fuelDelta":
				newBtn.onClick.AddListener(() => {
					psadHandler.SetMaxFuelDelta(targetType, Mathf.RoundToInt(newValue));
				});

				newBtn.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = $"Time between fuel uses:\n{initValue / 1e3f:n2} → {newValue / 1e3f:n2}";
				break;
		}
	}

	/*
	 * Assign functions to all buttons on the unlock window
	 */
	private void AssignGenericFunctionsToUnlockButtons() {
		for (int i = 0; i < unlockPanelContent.childCount; ++i) {
			Button button = unlockPanelContent.GetChild(i).GetComponent<Button>();
			UnlockButton ubScript = button.GetComponent<UnlockButton>();

			int index = i;
			button.onClick.AddListener(() => {
				player.money -= ubScript.cost;
				ubScript.purchased = true;
				button.image.color = purchasedButtonColor;
				button.interactable = false;
			});
		}
	}

	/*
	 * Assign functions to all buttons on the buy window
	 */
	private void AssignFunctionsToBuyButtons() {
		powerPoleButton.onClick.AddListener(() => {
			player.money -= 2;
			buildHandler.EnterBuildMode("Power Pole");
			ToggleBuyMenu();
		});

		conveyorButton.onClick.AddListener(() => {
			player.money -= 5;
			buildHandler.EnterBuildMode("Straight Belt");
			ToggleBuyMenu();
		});

		manualGeneratorButton.onClick.AddListener(() => {
			player.money -= 10;
			buildHandler.EnterBuildMode("Manual Generator");
			ToggleBuyMenu();
		});
	}

	/*
	 * Update the money and money delta text
	 */
	private void UpdateMoneyText() {
		string moneyString = player.money.ToString("N2");
		moneyText.text = $"${moneyString}";

		if (psadHandler.moneyDelta >= 1f) {
			float divFactor = 1f;
			string prefix = "";
			if (psadHandler.moneyDelta >= 1e3f) {
				divFactor = 1e3f;
				prefix = "k";
			} else if (psadHandler.moneyDelta >= 1e6f) {
				divFactor = 1e6f;
				prefix = "M";
			} else if (psadHandler.moneyDelta >= 1e9f) {
				divFactor = 1e9f;
				prefix = "G";
			}

			moneyDeltaText.text = $"+${psadHandler.moneyDelta / divFactor:n2}{prefix}/s";
		} else {
			moneyDeltaText.text = $"+{psadHandler.moneyDelta * 100f:n2}c/s";
		}

		if (psadHandler.moneyDelta == 0) {
			moneyDeltaText.color = Color.white;
		} else {
			moneyDeltaText.color = Color.green;
		}
	}

	/*
	 * Update the upgrade panel
	 */
	private void UpdateUnlockPanel() {
		for (int i = 0; i < unlockPanelContent.childCount; ++i) {
			Button button = unlockPanelContent.GetChild(i).GetComponent<Button>();
			UnlockButton ubScript = button.GetComponent<UnlockButton>();

			if (player.money >= ubScript.cost && !ubScript.purchased) {
				if (ubScript.parents != null) {
					int unlockedParentCount = 0;

					foreach (Transform parent in ubScript.parents) {
						if (parent.GetComponent<UnlockButton>().purchased) {
							++unlockedParentCount;
						}
					}

					if (unlockedParentCount == ubScript.parents.Length) {
						// All parents unlocked
						ubScript.unlocked = true;
						button.image.color = unlockedButtonColor;
						button.interactable = true;
					}
				} else {
					ubScript.unlocked = true;
					button.image.color = unlockedButtonColor;
					button.interactable = true;
				}
			} else if (player.money < ubScript.cost && !ubScript.purchased) {
				ubScript.unlocked = false;
				button.image.color = lockedButtonColor;
				button.interactable = false;
			} else {
				button.image.color = purchasedButtonColor;
				button.interactable = false;
			}
		}
	}

	/*
	 * Update the buy menu
	 */
	private void UpdateBuyMenu() {
		powerPoleButton.interactable = player.money >= 2f;
		manualGeneratorButton.interactable = player.money >= 10f;
		woodGeneratorButton.interactable = player.money >= 25f;
	}

	/*
	 * Update the power satisfaction display
	 */
	public void UpdatePowerSatisfaction() {
		powerStatsText.text = $"Satisfaction: {psadHandler.powerSupply:n2}/{psadHandler.powerDemand:n2} W\n({(psadHandler.powerSupply * 100f) / psadHandler.powerDemand:n2}%)";
	}

	/*
	 * Toggle visibility and background color of the hover text panel
	 */
	public void ToggleHoverPanel(bool state, bool hoveredObjIsActive = false) {
		if (hoveredObjIsActive) {
			hoverPanel.GetComponent<Image>().color = activePanelColor;
		} else {
			hoverPanel.GetComponent<Image>().color = inactivePanelColor;
		}

		hoverPanel.SetActive(state);
	}

	/*
	 * Update the hover text
	 */
	public void SetHoverText(string name, string state, float currentFuel, float maxFuel, float producing, float modifier) {
		objNameText.text = name;

		string prefix;
		if (producing < 1e3) {
			prefix = "";
		} else if (producing >= 1e3 && producing < 1e6) {
			prefix = "k";
		} else if (producing >= 1e6 && producing < 1e9) {
			prefix = "M";
		} else {
			prefix = "G";
		}

		objInfoText.text = $"{state}\n{currentFuel:n2}/{maxFuel:n2}\n{producing:n2} {prefix}W\n{modifier:n2}x";
	}
	
	/*
	 * Toggle visibility of the unlock panel
	 */
	public void ToggleUnlockPanel(bool forceClose = false) {
		if (forceClose) {
			unlockPanel.SetActive(false);
			player.lookAndMoveActive = true;
			ToggleCursorLockState(true);
		} else {
			double delta = DateTime.UtcNow.Subtract(unlockPanelLastToggled).TotalMilliseconds;

			if (delta >= 150) {
				unlockPanel.SetActive(!unlockPanel.activeSelf);
				player.lookAndMoveActive = !player.lookAndMoveActive;
				ToggleCursorLockState(!unlockPanel.activeSelf);

				unlockPanelLastToggled = DateTime.UtcNow;
			}
		}
	}
	
	/*
	 * Toggle visibility of the pause menu
	 */
	public void TogglePauseMenu(bool forceClose = false) {
		pauseMenu.transform.GetChild(1).gameObject.SetActive(false);

		if (forceClose) {
			pauseMenu.SetActive(false);
			player.lookAndMoveActive = true;
			ToggleCursorLockState(true);
			Time.timeScale = 1f;
		} else {
			double delta = DateTime.UtcNow.Subtract(pauseMenuLastToggled).TotalMilliseconds;

			if (delta >= 150) {
				pauseMenu.SetActive(!pauseMenu.activeSelf);
				player.lookAndMoveActive = !player.lookAndMoveActive;
				ToggleCursorLockState(!pauseMenu.activeSelf);

				if (pauseMenu.activeSelf) {
					Time.timeScale = 0f;
				} else {
					Time.timeScale = 1f;
				}

				pauseMenuLastToggled = DateTime.UtcNow;
			}
		}
	}

	/*
	 * Toggle visibility of the buy menu
	 */
	public void ToggleBuyMenu(bool forceClose = false) {
		if (forceClose) {
			buyMenu.SetActive(false);
			player.lookAndMoveActive = true;
			ToggleCursorLockState(true);
		} else {
			double delta = DateTime.UtcNow.Subtract(buyMenuLastToggled).TotalMilliseconds;

			if (delta >= 150) {
				buyMenu.SetActive(!buyMenu.activeSelf);
				player.lookAndMoveActive = !player.lookAndMoveActive;
				ToggleCursorLockState(!buyMenu.activeSelf);

				buyMenuLastToggled = DateTime.UtcNow;
			}
		}
	}
	
	/*
	 * Toggle visibility of the snap-to-grid indicator
	 */
	public void ToggleSnapToGridIndicator() {
		snapIndicatorText.gameObject.SetActive(!snapIndicatorText.gameObject.activeSelf);
	}

	/*
	 * Return whether any of the windows are currently open
	 */
	public bool WindowsOpen() {
		return unlockPanel.activeSelf || buyMenu.activeSelf || pauseMenu.activeSelf;
	}
	
	/*
	 * Quit the game
	 */
	public void QuitGame() {
		Application.Quit();
	}

	/*
	 * Change the lock state and visibility of the cursor
	 */
	private void ToggleCursorLockState(bool locked) {
		if (locked) {
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		} else {
			Cursor.lockState = CursorLockMode.None;
			Cursor.visible = true;
		}
	}
}

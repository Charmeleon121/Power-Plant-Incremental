using UnityEngine;

public class Ghost : MonoBehaviour {
	public bool isPlaceable;
	private Material ghostMaterial, invalidGhostMaterial;

	void Start() {
		isPlaceable = true;

		ghostMaterial = Resources.Load<Material>("Materials/Ghost");
		invalidGhostMaterial = Resources.Load<Material>("Materials/Invalid Ghost");
	}

	/*
	 * Apply a material to the ghost object, or to its children if it has any
	 */
	private void ApplyMaterial(Material mat) {
		MeshRenderer meshRenderer;
		Material[] newMaterials;

		if (transform.childCount > 0) {
			for (int i = 0; i < transform.childCount; ++i) {
				meshRenderer = transform.GetChild(i).GetComponent<MeshRenderer>();

				newMaterials = meshRenderer.materials;
				for (int j = 0; j < newMaterials.Length; ++j) {
					newMaterials[j] = mat;
				}

				meshRenderer.materials = newMaterials;
			}
		} else {
			meshRenderer = GetComponent<MeshRenderer>();

			newMaterials = meshRenderer.materials;
			for (int i = 0; i < newMaterials.Length; ++i) {
				newMaterials[i] = mat;
			}

			meshRenderer.materials = newMaterials;
		}
	}

	/*
	 * Ensure that the ghost object looks and acts as though it cannot be placed if it's
	 * currently intersecting a collider (not including trigger colliders)
	 */
	void OnTriggerStay(Collider collider) {
		if (!collider.isTrigger) {
			isPlaceable = false;
			ApplyMaterial(invalidGhostMaterial);
		}
	}

	/*
	 * Ensure that the ghost object looks and acts as though it can be placed when it's
	 * not intersecting with any other colliders (not including trigger colliders)
	 */
	void OnTriggerExit(Collider collider) {
		if (!collider.isTrigger) {
			isPlaceable = true;
			ApplyMaterial(ghostMaterial);
		}
	}
}

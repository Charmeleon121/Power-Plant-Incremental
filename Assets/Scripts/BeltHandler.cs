using UnityEngine;

public class BeltHandler : MonoBehaviour {
	private Vector3 startPos, endPos;

	/*
	 * Define the start and end position based on world position
	 */
	void Awake() {
		startPos = transform.position - transform.forward;
		endPos = transform.position + transform.forward;
	}

	/*
	 * While an object is on top of the belt, ensure it's moving towards the end
	 */
	private void OnCollisionStay(Collision collision) {
		Vector3 position = collision.transform.position;
		if (Vector3.Distance(position, startPos) >= -0.1f && Vector3.Distance(position, endPos) > 0f && position[1] >= 1f) {
			collision.gameObject.GetComponent<Rigidbody>().linearVelocity = transform.forward * -1.5f;
		}
	}
}

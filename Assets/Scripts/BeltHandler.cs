using UnityEngine;

public class BeltHandler : MonoBehaviour {
	private float startPos, endPos;

	/*
	 * Define the start and end position based on world position
	 */
	void Awake() {
		startPos = transform.position.x - 1f;
		endPos = transform.position.x + 1f;
	}

	/*
	 * While an object is on top of the belt, ensure it's moving towards the end
	 */
	private void OnCollisionStay(Collision collision) {
		if (collision.transform.position.x < endPos && collision.transform.position.x >= startPos - 0.1f && collision.transform.position.y >= 1f) {
			collision.gameObject.GetComponent<Rigidbody>().linearVelocity = new(3f * Mathf.Sign(endPos - startPos), 0f, 0f);
		}
	}
}

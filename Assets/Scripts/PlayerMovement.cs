using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
	[SerializeField] private float moveSpeed = 5f;

	private void FixedUpdate()
	{
		float horizontal = Input.GetAxis("Horizontal");
		float vertical = Input.GetAxis("Vertical");
		Vector3 inputDirection = new Vector3(horizontal, 0, vertical);

		transform.position += inputDirection * moveSpeed * Time.fixedDeltaTime;
	}
}

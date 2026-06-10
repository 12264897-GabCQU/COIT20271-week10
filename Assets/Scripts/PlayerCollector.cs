using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    private int collectedCount = 0;
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Collectible"))
		{
			collectedCount++;
			Debug.Log($"Collected: {other.gameObject.name} (Total: {collectedCount})");
			Destroy(other.gameObject);
		}
	}
}

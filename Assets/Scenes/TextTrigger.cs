using UnityEngine;

public class TextTrigger : MonoBehaviour
{
    public GameObject poemPrefab; // Assign your poem prefab here
    public float displayDuration = 10f;
    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !triggered)
        {
            triggered = true;

            if (poemPrefab != null)
            {
                // Spawn the poem at the trigger position
                GameObject poemInstance = Instantiate(poemPrefab, transform.position + Vector3.up * 2f, Quaternion.identity);
                poemInstance.SetActive(true);

                // Destroy after duration
                Destroy(poemInstance, displayDuration);
            }
            else
            {
                Debug.LogWarning("PoemTriggerRuntime: poemPrefab not assigned!");
            }
        }
    }
}

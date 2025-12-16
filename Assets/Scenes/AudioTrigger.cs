using UnityEngine;

public class AudioTrigger : MonoBehaviour
{
    [SerializeField]
    private AudioSource audio;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !audio.isPlaying)
            audio.Play();
    }
}

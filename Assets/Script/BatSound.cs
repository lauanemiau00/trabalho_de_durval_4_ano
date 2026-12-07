using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BatSound : MonoBehaviour
{
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
    }

    void OnBecameVisible()
    {
        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    void OnBecameInvisible()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }
}

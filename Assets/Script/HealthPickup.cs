using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class HealthPickup : MonoBehaviour
{
    public int vida = 1;
    public AudioClip somColeta;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // 🔊 CONFIGURAÇÕES DE SOM
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f; // 2D (ESSENCIAL)
        audioSource.volume = 1.5f;     // volume base maior
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth player = collision.GetComponent<PlayerHealth>();

            if (player != null)
            {
                player.Cure(vida);
                TocarSomEColetar();
            }
        }
    }

    void TocarSomEColetar()
    {
        if (somColeta != null)
        {
           
            audioSource.PlayOneShot(somColeta, 2f);

            Destroy(gameObject, somColeta.length);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}

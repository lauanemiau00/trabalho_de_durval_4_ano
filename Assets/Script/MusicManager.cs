using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Audio Sources")]
    public AudioSource baseMusic;       // trilha normal
    public AudioSource bossLayerMusic;  // camada extra do boss

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // volumes iniciais
            baseMusic.volume = 0.3f;
            bossLayerMusic.volume = 0f;

            // COMEÇAM JUNTAS
            baseMusic.Play();
            bossLayerMusic.Play();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AtivarBossLayer()
    {
        Debug.Log("Boss layer ativada");
        bossLayerMusic.volume = 0.5f;
        baseMusic.volume = 0f;
    }

    public void DesativarBossLayer()
    {
        bossLayerMusic.volume = 0f;
    }
}

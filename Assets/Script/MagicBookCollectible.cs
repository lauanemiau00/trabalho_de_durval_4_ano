using UnityEngine;

public class MagicBookCollectible : MonoBehaviour
{
    public float velocidadeFlutuar = 2f;
    public float alturaFlutuar = 0.15f;

    private Vector3 posicaoInicial;
    private AudioSource audioSource;

    void Start()
    {
        posicaoInicial = transform.position;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        float novaAltura = Mathf.Sin(Time.time * velocidadeFlutuar) * alturaFlutuar;
        transform.position = posicaoInicial + new Vector3(0, novaAltura, 0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Coletar();
        }
    }

    void Coletar()
    {
        if (audioSource != null)
        {
            audioSource.Play(); // toca o som que está no Audio Source
            Destroy(gameObject, audioSource.clip.length);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}


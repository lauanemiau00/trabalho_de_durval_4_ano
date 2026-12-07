using UnityEngine;

public class BossMusicTrigger : MonoBehaviour
{
    private bool ativado = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!ativado && collision.CompareTag("Player"))
        {
            ativado = true;
            Debug.Log("Ativando música do boss!");
            MusicManager.instance.AtivarBossLayer();
        }
    }
}

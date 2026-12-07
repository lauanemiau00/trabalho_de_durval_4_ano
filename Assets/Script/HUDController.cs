using UnityEngine;
using TMPro;

public class HUDController : MonoBehaviour
{
    public static HUDController instance;

    public TextMeshProUGUI vidaText;

   void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }


    public void AtualizarVida(int vidaAtual)
    {
        vidaAtual = Mathf.Max(vidaAtual, 0);
        vidaText.text = "Vida: " + vidaAtual;
    }

    public void MostrarDano(int dano)
    {
        Debug.Log("Dano mostrado na tela: " + dano);
    }

    public void MostrarMorte()
    {
        vidaText.text = "Você morreu!";
    }
}

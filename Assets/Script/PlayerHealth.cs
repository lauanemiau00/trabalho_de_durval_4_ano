using UnityEngine;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 5;
    private int currentHealth = 5;

    public float knockbackForce = 15f;
    public float knockbackUpForce = 10f;

    public float invincibleTime = 1f;
    private bool isInvincible = false;

    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        HUDController.instance.AtualizarVida(currentHealth);

        Debug.Log("Vida inicial do Player: " + currentHealth);
    }

    public void TakeDamage(int amount, Vector2 damageSourcePosition)
    {
        if (isInvincible) return;

        currentHealth -= amount;
        HUDController.instance.AtualizarVida(currentHealth);
        HUDController.instance.MostrarDano(amount);

        Debug.Log("Player tomou " + amount + " de dano. Vida atual: " + currentHealth);

        StartCoroutine(Invincibility());

        Vector2 knockDir = ((Vector2)transform.position - damageSourcePosition).normalized;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(knockDir.x * knockbackForce, knockbackUpForce), ForceMode2D.Impulse);

        if (currentHealth <= 0)
            Die();
    }

    IEnumerator Invincibility()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    public void Cure(int amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        HUDController.instance.AtualizarVida(currentHealth);

        Debug.Log("Vida atual do Player: " + currentHealth);
    }

    void Die()
    {
        Debug.Log("O Player morreu");
        HUDController.instance.MostrarMorte();
    }
}


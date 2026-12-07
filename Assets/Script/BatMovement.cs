using UnityEngine;
using System.Collections;

public class BatMovement : MonoBehaviour
{
    public Transform[] points;
    public float speed = 3f;

    [Header("Dano no Player")]
    public int dano = 1;
    public float tempoEntreDanos = 1f;

    private int currentPoint = 0;
    private Vector3 originalScale;
    private bool podeDarDano = true;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        if (points.Length == 0) return;

        Transform target = points[currentPoint];

        Vector2 direction = (target.position - transform.position).normalized;

        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

        // FLIP 
        if (direction.x > 0.05f)
            transform.localScale = new Vector3(Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);
        else if (direction.x < -0.05f)
            transform.localScale = new Vector3(-Mathf.Abs(originalScale.x), originalScale.y, originalScale.z);

        if (Vector2.Distance(transform.position, target.position) < 0.1f)
        {
            currentPoint++;
            if (currentPoint >= points.Length)
                currentPoint = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Player") && podeDarDano)
    {
        PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(dano, transform.position);
            StartCoroutine(CooldownDano());
        }
    }
}


    IEnumerator CooldownDano()
    {
        podeDarDano = false;
        yield return new WaitForSeconds(tempoEntreDanos);
        podeDarDano = true;
    }
}

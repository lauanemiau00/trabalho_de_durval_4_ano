using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 8f;
    public float jumpForce = 10f;

    [Header("Chão")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator anim;

    private bool isGrounded;
    private bool isAttacking;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>(); // Animator no Visual
        originalConstraints = rb.constraints;
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");

        //  FLIP
        if (moveInput > 0)
            transform.localScale = new Vector3(1, 1, 1);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-1, 1, 1);

        // CHECAR CHÃO
        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        //  PULO
        if (isGrounded && Input.GetButtonDown("Jump") && !isAttacking)
        {
            Jump();
        }

        //ATAQUE (TECLA Z)
        if (Input.GetKeyDown(KeyCode.Z) && !isAttacking)
        {
            Atacar();
        }

        //  ANIMAÇÕES
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("Grounded", isGrounded);
        anim.SetBool("Jumping", rb.linearVelocity.y > 0f && !isGrounded);
    }

    void FixedUpdate()
    {
        // BLOQUEIA MOVIMENTO DURANTE ATAQUE
        if (isAttacking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        Move();
    }

    void Move()
    {
        float moveInput = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    void Jump()
    {
        rb.AddForce(Vector2.up * jumpForce * 35, ForceMode2D.Force);
        isGrounded = false;
    }

    // ATAQUE
    void Atacar()
    {
        isAttacking = true;

        rb.constraints = RigidbodyConstraints2D.FreezePositionX |
                        RigidbodyConstraints2D.FreezeRotation;
        anim.SetTrigger("Attack");
    }

    // CHAMADO PELO ANIMATION EVENT
    public void FimDoAtaque()
    {
        isAttacking = false;

        rb.constraints = originalConstraints;
    }
}

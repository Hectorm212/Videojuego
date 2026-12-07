using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BossScript : MonoBehaviour
{
    [Header("Jugador")]
    public Transform player;
    [SerializeField] private float detectionRadius = 8f;

    [Header("Limites de patrullaje")]
    [SerializeField] private Transform leftLimit;
    [SerializeField] private Transform rightLimit;

    [Header("Movimiento")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float speedIncreasePerLostLife = 1.5f;

    [Header("Saltos")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float jumpForce = 9f;
    [SerializeField] private float jumpHeightThreshold = 1.2f;
    [SerializeField] private float jumpHorizontalRange = 5f;
    [SerializeField] private float jumpCooldown = 0.8f;

    [Header("Vidas")]
    [SerializeField] private int maxLives = 3;
    private int lives;
    public int Lives => lives;

    [Header("Daño y pisoton")]
    [SerializeField] private int damageToPlayer = 1;
    [SerializeField] private float stompForce = 7f;

    [Header("Parpadeo")]
    [SerializeField] private float blinkDuration = 0.6f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Recompensa al morir")]
    [SerializeField] private GameObject paperPrefab;
    [SerializeField] private Transform paperSpawnPoint; // Opcional: si queda vacio, aparece donde murio el jefe

    private Rigidbody2D rb;
    private Collider2D bossCollider;
    private SpriteRenderer[] spriteRenderers;

    private bool isDead;
    private bool isGrounded;
    private bool isChasing;

    private int patrolDirection = -1;
    private float nextJumpTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        lives = maxLives;

        if (player == null)
        {
            PlayerScript playerScript =
                FindFirstObjectByType<PlayerScript>();

            if (playerScript != null)
                player = playerScript.transform;
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (player == null)
        {
            PlayerScript playerScript =
                FindFirstObjectByType<PlayerScript>();

            if (playerScript == null)
            {
                Patrol();
                return;
            }

            player = playerScript.transform;
        }

        isGrounded = IsGrounded();

        // Calcular distancia al jugador
        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        // Decidir si perseguir o patrullar
        isChasing = distance <= detectionRadius;

        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    // ==========================
    // PATRULLAJE
    // ==========================

    private void Patrol()
    {
        if (leftLimit == null || rightLimit == null)
            return;

        float x = rb.position.x;

        if (x <= leftLimit.position.x)
            patrolDirection = 1;

        if (x >= rightLimit.position.x)
            patrolDirection = -1;

        Move(patrolDirection);
    }

    // ==========================
    // PERSEGUIR JUGADOR
    // ==========================

    private void ChasePlayer()
    {
        if (leftLimit == null || rightLimit == null)
        {
            Patrol();
            return;
        }

        float targetX = Mathf.Clamp(
            player.position.x,
            leftLimit.position.x,
            rightLimit.position.x
        );

        float differenceX = targetX - rb.position.x;

        int direction = 0;

        if (Mathf.Abs(differenceX) > 0.15f)
        {
            direction = differenceX > 0 ? 1 : -1;
        }

        Move(direction);

        // Si el jugador esta en una plataforma superior, intentar saltar para alcanzarlo
        float heightDifference =
            player.position.y - transform.position.y;

        float horizontalDistance =
            Mathf.Abs(player.position.x - transform.position.x);

        if (
            isGrounded &&
            heightDifference > jumpHeightThreshold &&
            horizontalDistance <= jumpHorizontalRange &&
            Time.time >= nextJumpTime
        )
        {
            Jump();
        }
    }

    // ==========================
    // MOVIMIENTO HORIZONTAL
    // ==========================

    private void Move(int direction)
    {
        float currentSpeed =
            speed + (maxLives - lives) * speedIncreasePerLostLife;

        if (leftLimit != null && rightLimit != null && bossCollider != null)
        {
            float left = Mathf.Min(leftLimit.position.x, rightLimit.position.x)
                + bossCollider.bounds.extents.x;
            float right = Mathf.Max(leftLimit.position.x, rightLimit.position.x)
                - bossCollider.bounds.extents.x;

            float clampedX = Mathf.Clamp(rb.position.x, left, right);
            if (!Mathf.Approximately(clampedX, rb.position.x))
            {
                rb.position = new Vector2(clampedX, rb.position.y);
            }

            if ((direction < 0 && rb.position.x <= left) ||
                (direction > 0 && rb.position.x >= right))
            {
                direction = 0;
            }
        }

        rb.linearVelocity = new Vector2(
            direction * currentSpeed,
            rb.linearVelocity.y
        );

        // Girar el personaje
        if (direction != 0)
        {
            foreach (SpriteRenderer sprite in spriteRenderers)
            {
                sprite.flipX = direction < 0;
            }
        }
    }

    // ==========================
    // SALTO
    // ==========================

    private void Jump()
    {
        rb.linearVelocity = new Vector2(
            rb.linearVelocity.x,
            jumpForce
        );

        nextJumpTime = Time.time + jumpCooldown;
    }

    private bool IsGrounded()
    {
        if (bossCollider == null) return false;

        Vector2 origin = new Vector2(
            bossCollider.bounds.center.x,
            bossCollider.bounds.min.y + 0.05f
        );

        return Physics2D.Raycast(
            origin,
            Vector2.down,
            groundCheckRadius + 0.1f,
            groundLayer
        ).collider != null;
    }

    // ==========================
    // CONTACTO CON JUGADOR
    // ==========================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        PlayerScript playerScript =
            collision.gameObject.GetComponentInParent<PlayerScript>();

        if (playerScript == null) return;

        HandlePlayerContact(
            playerScript,
            collision.rigidbody,
            collision.collider
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        PlayerScript playerScript =
            other.GetComponentInParent<PlayerScript>();

        if (playerScript == null) return;

        HandlePlayerContact(
            playerScript,
            other.attachedRigidbody,
            other
        );
    }

    private void HandlePlayerContact(
        PlayerScript playerScript,
        Rigidbody2D playerRb,
        Collider2D playerCollider
    )
    {
        if (playerRb != null && IsPlayerStomping(playerCollider, playerRb))
        {
            TakeDamage(1, playerRb);
        }
        else
        {
            playerScript.GetDamage(damageToPlayer);
        }
    }

    private bool IsPlayerStomping(
        Collider2D playerCollider,
        Rigidbody2D playerRb
    )
    {
        if (playerCollider == null || bossCollider == null)
            return false;

        bool comingFromAbove =
            playerCollider.bounds.min.y >=
            bossCollider.bounds.max.y - 0.15f;

        bool falling = playerRb.linearVelocity.y <= 0.1f;

        return comingFromAbove && falling;
    }

    // ==========================
    // RECIBIR DAÑO
    // ==========================

    private void TakeDamage(int damage, Rigidbody2D playerRb)
    {
        if (isDead) return;

        lives = Mathf.Max(0, lives - damage);

        // Rebotar al jugador
        playerRb.linearVelocity = new Vector2(
            playerRb.linearVelocity.x,
            stompForce
        );

        if (lives <= 0)
        {
            StartCoroutine(DeathRoutine());
            return;
        }

        StartCoroutine(BlinkEffect());
    }

    // ==========================
    // MUERTE Y RECOMPENSA
    // ==========================

    private IEnumerator DeathRoutine()
    {
        isDead = true;

        // Guardar la posicion antes del parpadeo: el jefe puede caer mientras espera.
        Vector3 rewardPosition = paperSpawnPoint != null
            ? paperSpawnPoint.position
            : transform.position;

        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0f;

        if (bossCollider != null)
            bossCollider.enabled = false;

        // Parpadea antes de desaparecer
        yield return StartCoroutine(BlinkEffect());

        // Instancia el papel al desaparecer el jefe
        if (paperPrefab != null)
        {
            GameObject reward = Instantiate(
                paperPrefab,
                rewardPosition,
                Quaternion.identity
            );

            reward.SetActive(true);
        }
        else
        {
            Debug.LogWarning("BossScript: paperPrefab no está asignado en el Inspector.");
        }

        Destroy(gameObject);
    }

    // ==========================
    // EFECTO DE PARPADEO
    // ==========================

    private IEnumerator BlinkEffect()
    {
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;

            foreach (SpriteRenderer sprite in spriteRenderers)
            {
                sprite.enabled = visible;
            }

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        foreach (SpriteRenderer sprite in spriteRenderers)
        {
            sprite.enabled = true;
        }
    }

    // ==========================
    // VISUALIZAR DETECCION
    // ==========================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }

        if (leftLimit != null && rightLimit != null)
        {
            Gizmos.color = Color.red;

            Gizmos.DrawLine(
                leftLimit.position,
                rightLimit.position
            );
        }
    }
}

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyScript : MonoBehaviour
{
    private Rigidbody2D rb;
    private int direction = 1;
    private bool isDead = false;

    // =====================================
    // MOVIMIENTO
    // =====================================

    [Header("Movimiento")]
    public float speed = 2f;

    // =====================================
    // DETECCIÓN DEL SUELO Y PAREDES
    // =====================================

    [Header("Detección de suelo")]
    public Transform groundCheck;
    public float groundDistance = 0.5f;
    public LayerMask groundLayer;

    [Header("Detección de paredes")]
    public Transform wallCheck;
    public float wallDistance = 0.3f;

    // =====================================
    // DETECCIÓN PARA APLASTAR ENEMIGO
    // =====================================

    [Header("Detección de aplastamiento")]
    public Transform stompCheck;
    public float stompDistance = 0.7f;
    public LayerMask playerLayer;

    [Header("Rebote del jugador")]
    public float stompForce = 7f;

    // =====================================
    // INICIALIZACIÓN
    // =====================================

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // =====================================
    // MOVIMIENTO
    // =====================================

    void FixedUpdate()
    {
        if (isDead || rb == null) return;

        rb.linearVelocity = new Vector2(
            direction * speed,
            rb.linearVelocity.y
        );

        CheckGround();
        CheckWall();
    }

    // =====================================
    // DETECTAR SUELO
    // =====================================

    void CheckGround()
    {
        if (groundCheck == null) return;

        RaycastHit2D hit = Physics2D.Raycast(
            groundCheck.position,
            Vector2.down,
            groundDistance,
            groundLayer
        );

        Debug.DrawRay(
            groundCheck.position,
            Vector2.down * groundDistance,
            Color.green
        );

        if (!hit)
        {
            ChangeDirection();
        }
    }

    // =====================================
    // DETECTAR PAREDES
    // =====================================

    void CheckWall()
    {
        if (wallCheck == null) return;

        RaycastHit2D hit = Physics2D.Raycast(
            wallCheck.position,
            Vector2.right * direction,
            wallDistance,
            groundLayer
        );

        Debug.DrawRay(
            wallCheck.position,
            Vector2.right * direction * wallDistance,
            Color.red
        );

        if (hit)
        {
            ChangeDirection();
        }
    }

    // =====================================
    // CAMBIAR DIRECCIÓN
    // =====================================

    void ChangeDirection()
    {
        direction *= -1;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // =====================================
    // DETECTAR SI EL JUGADOR HA PISADO AL ENEMIGO
    // =====================================

    bool IsPlayerStomping(Collision2D collision)
    {
        Collider2D enemyCollider = GetComponent<Collider2D>();
        Collider2D playerCollider = collision.collider;

        if (enemyCollider == null || playerCollider == null)
            return false;

        // El jugador debe estar sobre la parte superior del enemigo. Se usa la
        // geometría de los colliders en vez de un raycast dependiente del Inspector.
        float playerBottom = playerCollider.bounds.min.y;
        float enemyTop = enemyCollider.bounds.max.y;

        return playerBottom >= enemyTop - 0.2f;
    }

    // =====================================
    // COLISIONES
    // =====================================

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        if (!collision.gameObject.CompareTag("Player") &&
            !collision.collider.CompareTag("Player"))
            return;

        PlayerScript player = collision.gameObject.GetComponentInParent<PlayerScript>();

        Rigidbody2D playerRb =
            collision.rigidbody;

        if (player == null || playerRb == null)
            return;

        // Al entrar en contacto, el solver puede haber reducido la velocidad a
        // cero. La posición relativa de los colliders es la comprobación fiable.
        if (playerRb.linearVelocity.y <= 0.5f &&
            IsPlayerStomping(collision))
        {
            StompEnemy(playerRb);
        }
        else
        {
            // Contacto lateral
            player.GetDamage(1);
        }
    }

    // =====================================
    // ELIMINAR ENEMIGO
    // =====================================

    void StompEnemy(Rigidbody2D playerRb)
    {
        if (isDead) return;

        isDead = true;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        playerRb.linearVelocity = new Vector2(
            playerRb.linearVelocity.x,
            stompForce
        );

        Destroy(gameObject);
    }

    // =====================================
    // DIBUJAR RAYOS EN EL EDITOR
    // =====================================

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(
                groundCheck.position,
                groundCheck.position + Vector3.down * groundDistance
            );
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(
                wallCheck.position,
                wallCheck.position +
                Vector3.right * direction * wallDistance
            );
        }

        if (stompCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(
                stompCheck.position,
                stompCheck.position + Vector3.up * stompDistance
            );
        }
    }
}

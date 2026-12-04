using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BossScript : MonoBehaviour
{
    public Transform player;
    public float detectionRadius = 5.0f;
    public float speed = 5.0f;

    [Header("Vidas")]
    [SerializeField] private int maxLives = 3;
    private int lives;
    public int Lives => lives;

    [Header("Velocidad al recibir daño")]
    [SerializeField] private float speedIncreasePerLostLife = 1.0f;

    [Header("Daño y pisotón")]
    [SerializeField] private int damageToPlayer = 1;
    [SerializeField] private float stompForce = 7.0f;

    [Header("Parpadeo")]
    [SerializeField] private float blinkDuration = 0.6f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Recompensa al morir")]
    [SerializeField] private GameObject paperPrefab;
    [SerializeField] private Transform paperSpawnPoint; // Opcional: si queda vacío, aparece donde murió el jefe

    private Rigidbody2D rb;
    private Collider2D bossCollider;
    private Vector2 movement;
    private bool isDead;
    private SpriteRenderer[] spriteRenderers;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        bossCollider = GetComponent<Collider2D>();
        lives = maxLives;
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>();

        if (player == null)
        {
            PlayerScript playerScript = FindObjectOfType<PlayerScript>();
            if (playerScript != null)
                player = playerScript.transform;
        }
    }

    private void FixedUpdate()
    {
        if (isDead) return;

        if (player == null)
        {
            PlayerScript playerScript = FindObjectOfType<PlayerScript>();
            if (playerScript == null) return;

            player = playerScript.transform;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer < detectionRadius)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            movement = new Vector2(direction.x, 0);
        }
        else
        {
            movement = Vector2.zero;
        }

        float currentSpeed = speed + (maxLives - lives) * speedIncreasePerLostLife;
        rb.MovePosition(rb.position + movement * currentSpeed * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        PlayerScript playerScript = collision.gameObject.GetComponentInParent<PlayerScript>();
        if (playerScript != null)
        {
            HandlePlayerContact(playerScript, collision.rigidbody, collision.collider);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;

        PlayerScript playerScript = other.GetComponentInParent<PlayerScript>();
        if (playerScript != null)
            HandlePlayerContact(playerScript, other.attachedRigidbody, other);
    }

    private void HandlePlayerContact(PlayerScript playerScript, Rigidbody2D playerRb, Collider2D playerCollider)
    {
        if (playerRb != null && IsPlayerStomping(playerCollider))
        {
            TakeDamage(1, playerRb);
        }
        else
        {
            playerScript.GetDamage(damageToPlayer);
        }
    }

    private bool IsPlayerStomping(Collider2D playerCollider)
    {
        if (playerCollider == null || bossCollider == null) return false;

        return playerCollider.bounds.min.y >= bossCollider.bounds.max.y - 0.2f;
    }

    private void TakeDamage(int damage, Rigidbody2D playerRb)
    {
        if (isDead) return;

        lives = Mathf.Max(0, lives - damage);
        playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, stompForce);

        if (lives <= 0)
        {
            StartCoroutine(DeathRoutine());
            return;
        }

        StartCoroutine(BlinkEffect());
    }

    private IEnumerator DeathRoutine()
    {
        isDead = true;
        movement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        if (bossCollider != null)
            bossCollider.enabled = false;

        // Parpadea antes de desaparecer
        yield return StartCoroutine(BlinkEffect());

        // Instancia el papel al desaparecer el jefe
        if (paperPrefab != null)
        {
            Vector3 spawnPos = paperSpawnPoint != null ? paperSpawnPoint.position : transform.position;
            Instantiate(paperPrefab, spawnPos, Quaternion.identity);
        }

        Destroy(gameObject);
    }

    private IEnumerator BlinkEffect()
    {
        float elapsed = 0f;
        bool visible = true;

        while (elapsed < blinkDuration)
        {
            visible = !visible;
            foreach (SpriteRenderer spriteRenderer in spriteRenderers)
                spriteRenderer.enabled = visible;

            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        foreach (SpriteRenderer spriteRenderer in spriteRenderers)
            spriteRenderer.enabled = true;
    }
}
using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private float animationSpeed = 1f;
    [SerializeField] private float deathEffectScale = 1f;
    [SerializeField] private GameObject deathEffectPrefab;
    [SerializeField] private float attackDistance = 0.8f;
    [SerializeField] private int damage = 1;
    [SerializeField] private bool isFlying = false;
    [SerializeField] private float flashDuration = 0.1f;
    
    private bool isDying = false;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine flashCoroutine;
    private EnemySpawner spawner;

    private TowerHealth tower;
    private Transform target;

    private int currentHealth;

    private void Start()
    {
        spawner = FindAnyObjectByType<EnemySpawner>();
        currentHealth = maxHealth;
        tower = FindAnyObjectByType<TowerHealth>();
        target = tower.GetTarget(isFlying);
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        Animator animator = GetComponent<Animator>();

        if (animator != null)
        {
            animator.speed = animationSpeed;
        }
    }

    
    private void Update()
    {
        if (isDying || tower == null || target == null)
            return;

        Vector3 direction;

        if (isFlying)
        {
            direction = target.position - transform.position;
            direction.z = 0f;
        }
        else
        {
            float horizontalDirection =
                Mathf.Sign(target.position.x - transform.position.x);

            direction = new Vector3(horizontalDirection, 0f, 0f);
        }

        // Face the direction of movement.
        Vector3 scale = transform.localScale;

        if (direction.x > 0)
        {
            scale.x = -Mathf.Abs(scale.x);
        }
        else if (direction.x < 0)
        {
            scale.x = Mathf.Abs(scale.x);
        }

        transform.localScale = scale;

        // Move the enemy.
        transform.position +=
            direction.normalized * speed * Time.deltaTime;

        float distance;

        if (isFlying)
        {
            distance = Vector2.Distance(
                transform.position,
                target.position
            );
        }
        else
        {
            distance = Mathf.Abs(
                transform.position.x - target.position.x
            );
        }

        if (distance <= attackDistance)
        {
            tower.TakeDamage(damage);
            Destroy(gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isDying)
        return;

        if (other.GetComponent<Projectile>() != null)
        {
            currentHealth -= 2;
            Destroy(other.gameObject);
            EnemyHitAudio.Instance?.PlayEnemyHit();

            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }

            flashCoroutine = StartCoroutine(FlashWhite());

            if (currentHealth <= 0)
            {
                if (flashCoroutine != null)
                {
                    StopCoroutine(flashCoroutine);
                }

                StartCoroutine(Die());
            }
            else
            {
                if (flashCoroutine != null)
                {
                    StopCoroutine(flashCoroutine);
                }

                flashCoroutine = StartCoroutine(FlashWhite());
            }
        }
    }

    private IEnumerator Die()
    {
        isDying = true;

        Collider2D enemyCollider = GetComponent<Collider2D>();

        if (enemyCollider != null)
            enemyCollider.enabled = false;

        if (spriteRenderer != null)
            spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(0.15f);

        if (deathEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                deathEffectPrefab,
                spriteRenderer.bounds.center,
                Quaternion.identity
            );

            effect.transform.localScale *= deathEffectScale;
        }

        Destroy(gameObject);
    }

    private IEnumerator FlashWhite()
    {
        if (spriteRenderer == null)
            yield break;

        spriteRenderer.color = Color.white;

        yield return new WaitForSeconds(flashDuration);

        spriteRenderer.color = originalColor;
        flashCoroutine = null;
    }

    private void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.EnemyRemoved();
        }
    }
}
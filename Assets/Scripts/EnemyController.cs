using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed;
    [Range(-1, 1)]
    public int direction;
    public float raycastDistance;
    private GameManager gameManager;
    public GameObject deathParticle;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (math.abs(speed) > 0)
        {
            spriteRenderer.flipX = direction < 0;
            transform.Translate(Vector2.right * speed * direction * Time.deltaTime * (gameManager.miniGameIsRunning ? 0.1f : 1));
            if (Physics2D.Raycast(transform.position + Vector3.right * direction * 0.5f + Vector3.down * 0.2f, Vector2.right * direction, raycastDistance))
            {
                direction *= -1;
            }
            animator.speed = gameManager.miniGameIsRunning ? 0.1f : 1f;
        }
        else
        {
            animator.speed = gameManager.miniGameIsRunning ? 0.02f : 0.2f;
        }

        RaycastHit2D raycastHit = Physics2D.Linecast(transform.position + new Vector3(-0.3f, 0.45f), transform.position + new Vector3(0.3f, 0.45f));
        if (raycastHit)
        {
            if (raycastHit.transform.CompareTag("Crate") || raycastHit.transform.CompareTag("Player"))
            {
                raycastHit.collider.attachedRigidbody.linearVelocity = Vector2.up;
                Explode();
            }
        }
    }

    public void Explode()
    {
        gameManager.enemyCount--;
        GameObject particle = Instantiate(deathParticle, transform.position, transform.rotation);
        Destroy(particle, 1f);
        Destroy(gameObject);
    }
}

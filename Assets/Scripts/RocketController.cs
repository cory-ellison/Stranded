using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class RocketController : MonoBehaviour
{
    public float speed;
    public float raycastDistance;
    public float explosionRadius;
    public float explosionForce;
    private float distanceTraveled;
    public GameObject explosionPrefab;
    public GameObject crateExplosionPrefab;
    private GameManager gameManager;
    public AudioClip audioClip;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        audioSource = GameObject.Find("Music").GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed * (gameManager.miniGameIsRunning?0.1f:1f));
        distanceTraveled += Time.deltaTime * speed;

        if (distanceTraveled > 200)
        {
            Destroy(gameObject);
        }

        RaycastHit2D raycastHit = Physics2D.Raycast(transform.position, new Vector2(math.sin(transform.rotation.eulerAngles.z), math.cos(transform.rotation.eulerAngles.z)), raycastDistance);

        if (raycastHit)
        {
            audioSource.PlayOneShot(audioClip);
            if (raycastHit.collider.name == "Wood Crate")
            {
                GameObject crateExplosion = Instantiate(crateExplosionPrefab, raycastHit.transform.position, Quaternion.identity);
                Destroy(crateExplosion, 1f);
                Destroy(raycastHit.collider.gameObject);
            }
            if (raycastHit.collider.CompareTag("Enemy"))
            {
                raycastHit.collider.GetComponent<EnemyController>().Explode();
            }

            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

            foreach (Collider2D collider in colliders)
            {
                Rigidbody2D rb = collider.attachedRigidbody;
                if (collider.CompareTag("Enemy"))
                {
                    if ((collider.transform.position - transform.position).magnitude < explosionRadius * 0.7f)
                    {
                        collider.GetComponent<EnemyController>().Explode();
                    }
                }
                else if (collider.CompareTag("Crate"))
                {
                    rb.AddForce((collider.transform.position - transform.position).normalized * explosionForce, ForceMode2D.Impulse);
                    rb.AddForce(Vector2.up * explosionForce);
                    rb.angularVelocity = UnityEngine.Random.Range(-100, 100);
                }
            }

            GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(explosion, 3f);
            Destroy(gameObject);
        }
    }
}

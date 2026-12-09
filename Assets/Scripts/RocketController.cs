using Unity.Mathematics;
using UnityEngine;

public class RocketController : MonoBehaviour
{
    public float speed;
    public float raycastDistance;
    public float explosionRadius;
    public float explosionForce;
    public GameObject explosionPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed);
        if (Physics2D.Raycast(transform.position, new Vector2(math.sin(transform.rotation.eulerAngles.z), math.cos(transform.rotation.eulerAngles.z)), raycastDistance))
        {
            Collider2D[] crates = Physics2D.OverlapCircleAll(transform.position, explosionRadius);

            foreach (Collider2D crate in crates)
            {
                if (crate.attachedRigidbody != null)
                {
                    crate.attachedRigidbody.AddForce((crate.transform.position - transform.position).normalized * explosionForce, ForceMode2D.Impulse);
                }
            }

            GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(explosion, 1f);
            Destroy(gameObject);
        }
    }
}

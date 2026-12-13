using UnityEngine;

public class CrateManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartSlowMo()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Rigidbody2D rb = transform.GetChild(i).GetComponent<Rigidbody2D>();
            rb.linearVelocity *= 0.1f;
            rb.angularVelocity *= 0.1f;
        }
    }

    public void EndSlowMo()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            Rigidbody2D rb = transform.GetChild(i).GetComponent<Rigidbody2D>();
            rb.linearVelocity *= 10f;
            rb.angularVelocity *= 10f;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawCube(Vector3.down * 8, new Vector3 (50, 3));
    }
}

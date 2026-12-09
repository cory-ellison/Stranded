using Unity.Mathematics;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private GameObject player;
    private GameObject ground;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        ground = GameObject.Find("Ground");
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Camera.main.orthographicSize = math.max(7, (player.transform.position.y - ground.transform.position.y) / 2 + 1);
        transform.position = new Vector3(player.transform.position.x, Camera.main.orthographicSize - 7, -10);
    }
}

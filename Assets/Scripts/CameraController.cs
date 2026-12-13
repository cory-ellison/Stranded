using Unity.Mathematics;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    private GameObject player;
    private GameObject ground;
    private GameObject boxVolume;
    private GameObject stars;
    private GameObject bg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        ground = GameObject.Find("Ground");
        boxVolume = GameObject.Find("Box Volume");
        stars = GameObject.Find("Stars");
        bg = GameObject.Find("Gradient");
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float size = math.max(7, (player.transform.position.y - ground.transform.position.y) / 2 + 1);
        Camera.main.orthographicSize = size;
        transform.position = new Vector3(player.transform.position.x, size - 7, -10);
        stars.transform.localScale = new Vector3(size / 7, size / 7);
        bg.transform.localScale = new Vector3(size / 7, size / 7) * 2;
    }

    public void ShowPostProcess()
    {
        boxVolume.transform.localPosition = Vector3.zero;
    }

    public void HidePostProcess()
    {
        boxVolume.transform.localPosition = Vector3.forward * 5;
    }
}

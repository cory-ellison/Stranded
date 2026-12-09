using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool miniGameIsRunning;
    private PlayerController playerController;
    private MiniGameManager miniGameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        miniGameManager = GameObject.Find("MiniGame").GetComponent<MiniGameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void StartMiniGame()
    {
        miniGameManager.StartMiniGame();
        miniGameIsRunning = true;
    }

    public void EndMiniGame(int boostLevel)
    {
        playerController.Boost(boostLevel);
        miniGameManager.StartCoroutine("EndMiniGame");
        miniGameIsRunning = false;
    }
}

using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int level = 4;
    public int enemyCount = 1;
    public bool miniGameIsRunning;
    public bool starsScreen;
    public int timesBoosted;
    private PlayerController playerController;
    private MiniGameManager miniGameManager;
    private CameraController cameraController;
    private CrateManager crateManager;
    private GameObject player;
    public TextMeshProUGUI enemiesText;
    public GameObject screenInBetween;
    public Sprite[] starSprites;
    public Image starImage;
    private AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GameObject.Find("Music").GetComponent<AudioSource>();
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
        miniGameManager = GameObject.Find("MiniGame").GetComponent<MiniGameManager>();
        cameraController = Camera.main.GetComponent<CameraController>();
        StartCoroutine(LoadLevel(level));
    }

    // Update is called once per frame
    void Update()
    {
        enemiesText.text = enemyCount.ToString();
        if (!miniGameIsRunning && enemyCount == 0 && !starsScreen)
        {
            screenInBetween.SetActive(true);
            starImage.sprite = starSprites[math.clamp(4 - timesBoosted, 0, 4)];
            starsScreen = true;
        }
    }

    public void StartMiniGame()
    {
        audioSource.pitch = 0.8f;
        miniGameManager.StartMiniGame();
        cameraController.ShowPostProcess();
        miniGameIsRunning = true;
        Physics2D.gravity *= 0.02f;
        crateManager.StartSlowMo();
    }

    public void EndMiniGame(int boostLevel)
    {
        audioSource.pitch = 1f;
        cameraController.HidePostProcess();
        miniGameManager.StartCoroutine("FadeOut");
        Physics2D.gravity *= 50f;
        crateManager.EndSlowMo();
        playerController.Boost(boostLevel);
        miniGameIsRunning = false;
    }


    public void UnloadLevel(int level)
    {
        SceneManager.UnloadSceneAsync(level);
    }
    private IEnumerator LoadLevel(int level)
    {
        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);
        SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(level));
        crateManager = GameObject.Find("CrateManager").GetComponent<CrateManager>();
        enemyCount = FindObjectsByType<EnemyController>(FindObjectsSortMode.None).Length;
        starsScreen = false;
    }

    public void Next()
    {
        if (level == 10)
        {
            SceneManager.LoadScene("Credits");
            return;
        }
        UnloadLevel(level);
        level++;
        timesBoosted = 0;
        screenInBetween.SetActive(false);
        playerController.Reset();
        StartCoroutine(LoadLevel(level));
    }

    public void Retry()
    {
        UnloadLevel(level);
        timesBoosted = 0;
        screenInBetween.SetActive(false);
        playerController.Reset();
        StartCoroutine(LoadLevel(level));
    }
}
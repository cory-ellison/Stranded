using System.Collections;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniGameManager : MonoBehaviour
{
    public float pointerSpeed;
    public float pointerSpeedIncrease;
    public int boostLevel;
    private float targetZoneRotation;
    private float pointerRotation = 90;
    private float frameWhenMiniGameStarted;

    private AudioSource audioSource;
    public Material material;

    private GameManager gameManager;

    private RectTransform pointerTransform;
    private RectTransform targetZoneTransform;
    private TextMeshProUGUI boostLevelText;
    public AudioClip[] tones;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        pointerTransform = GameObject.Find("Pointer").GetComponent<RectTransform>();
        targetZoneTransform = GameObject.Find("Target zone").GetComponent<RectTransform>();
        boostLevelText = GameObject.Find("Boost level text").GetComponent<TextMeshProUGUI>();
        audioSource = GetComponent<AudioSource>();
        material.color = Color.clear;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.miniGameIsRunning)
        {
            boostLevelText.text = boostLevel.ToString();

            pointerTransform.Rotate(Vector3.back * Time.deltaTime * (pointerSpeed + boostLevel * pointerSpeedIncrease));
            pointerRotation -= Time.deltaTime * (pointerSpeed + boostLevel * pointerSpeedIncrease);

            if ((Mouse.current.leftButton.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame) && frameWhenMiniGameStarted != Time.frameCount)
            {
                if (math.abs(pointerRotation - targetZoneRotation) <= 23)
                {
                    boostLevel++;
                    audioSource.PlayOneShot(tones[boostLevel - 1]);

                    if (boostLevel == 11)
                    {
                        boostLevelText.text = "11";
                        gameManager.EndMiniGame(boostLevel);
                    }
                    else
                    {
                        targetZoneTransform.Rotate(Vector3.back * 90);
                        targetZoneRotation -= 90;
                    }
                }
                else
                {
                    gameManager.EndMiniGame(boostLevel);
                }
            }

            // Check if the pointer is past the target
            if (pointerRotation < targetZoneRotation - 45)
            {
                gameManager.EndMiniGame(boostLevel);
            }
        }
    }

    public void StartMiniGame()
    {
        material.color = Color.white;
        boostLevelText.color = Color.white;
        boostLevel = 0;
        targetZoneTransform.rotation = Quaternion.Euler(0, 0, 0);
        pointerTransform.rotation = Quaternion.Euler(0, 0, 90);
        pointerRotation = 90;
        targetZoneRotation = 0;
        frameWhenMiniGameStarted = Time.frameCount;
    }

    public IEnumerator FadeOut()
    {
        while (material.color.a > 0)
        {
            material.color -= new Color(0, 0, 0, Time.deltaTime);
            boostLevelText.color -= new Color(0, 0, 0, Time.deltaTime);
            yield return null;
        }
    }
}

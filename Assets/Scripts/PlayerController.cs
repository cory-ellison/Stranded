using System.Collections;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public Vector2 recoilStrength;
    public float raycastDistance;
    public float boostStrengthBase;
    public float boostStrengthIncrease;
    public float maxAmmo;
    private float ammo;
    public float reloadTime;
    private float timeTillReloaded;
    private float flameTimeLeft;
    private float boostCooldown;


    private ParticleSystem jetpackFlame;
    private ParticleSystem smokePuff;
    private GameObject cannon;
    public GameObject rocket;
    private TextMeshProUGUI ammoText;

    private GameManager gameManager;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer cannonRenderer;
    private Keyboard keyboard;
    private Mouse mouse;
    public LayerMask groundMask;
    public Sprite[] cannonSprites;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        jetpackFlame = GameObject.Find("Jetpack Flame").GetComponent<ParticleSystem>();
        smokePuff = GameObject.Find("Smoke Puff").GetComponent<ParticleSystem>();
        ammoText = GameObject.Find("Ammo text").GetComponent<TextMeshProUGUI>();
        cannon = GameObject.Find("Cannon");
        cannonRenderer = cannon.GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.speed = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;

        Vector3 center = new Vector3(GetComponent<CircleCollider2D>().offset.x, GetComponent<CircleCollider2D>().offset.y);
        bool isGrounded = Physics2D.Raycast(transform.position + center, Vector2.down, raycastDistance, groundMask);

        if (isGrounded)
        {
            animator.speed = gameManager.miniGameIsRunning ? 0.1f : 1f;
            ammoText.text = "0";
            cannonRenderer.sprite = cannonSprites[0];
        }
        else
        {
            animator.speed = 0f;
            ammoText.text = ammo.ToString();
            if (timeTillReloaded > 0 && ammo > 0)
            {
                cannonRenderer.sprite = cannonSprites[(int)(4f - timeTillReloaded / reloadTime * 4f)];
                timeTillReloaded -= Time.deltaTime;
            }
            else if (ammo > 0)
            {
                cannonRenderer.sprite = cannonSprites[3];
            }
        }

        if (flameTimeLeft > 0)
        {
            flameTimeLeft -= Time.deltaTime;
            if (flameTimeLeft <= 0)
            {
                jetpackFlame.Stop();
            }
        }

        if (boostCooldown > 0)
        {
            boostCooldown -= Time.deltaTime;
        }

        if (!gameManager.miniGameIsRunning && !gameManager.starsScreen)
        {
            Vector2 vectorToMouse = (Camera.main.ScreenToWorldPoint(mouse.position.ReadValue()) - transform.position).normalized;
            float angleToMouse = math.atan2(vectorToMouse.y, vectorToMouse.x) * math.TODEGREES;
            cannon.transform.rotation = Quaternion.Euler(Vector3.forward * angleToMouse);

            if (angleToMouse < 270 && angleToMouse > 90)
            {
                cannonRenderer.flipY = true;
            }
            else
            {
                cannonRenderer.flipY = false;
            }

            if (isGrounded)
            {
                rb.linearVelocityX = 0f;

                if (keyboard.spaceKey.wasPressedThisFrame && boostCooldown <= 0)
                {
                    gameManager.StartMiniGame();
                }
            }
            else
            {
                if (mouse.leftButton.wasPressedThisFrame && ammo > 0 && timeTillReloaded <= 0)
                {
                    ammo--;
                    timeTillReloaded = reloadTime;
                    cannonRenderer.sprite = cannonSprites[0];
                    Instantiate(rocket, transform.position + new Vector3(vectorToMouse.x, vectorToMouse.y) * 2 + Vector3.back * 1.5f, cannon.transform.rotation);
                    rb.linearVelocityX = -vectorToMouse.x * recoilStrength.x;
                    if (vectorToMouse.y < 0)
                    {
                        rb.linearVelocityY = math.max(-vectorToMouse.y * recoilStrength.y, rb.linearVelocityY);
                    }
                }
            }
        }
    }

    public void Boost(int boostLevel)
    {
        gameManager.timesBoosted ++;
        
        if (boostLevel == 0)
        {
            smokePuff.Play();
            boostCooldown = 2f;
            return;
        }

        rb.linearVelocity = ((boostLevel == 11) ? 1.3f : 1f) * Vector2.up * (boostStrengthBase + boostLevel * boostStrengthIncrease);
        cannonRenderer.sprite = cannonSprites[3];
        timeTillReloaded = 0;
        jetpackFlame.Play();
        flameTimeLeft = -(boostStrengthBase + boostLevel * boostStrengthIncrease) / (rb.gravityScale * Physics2D.gravity.y) / 2;

        if (boostLevel == 11)
        {
            ammo = 11;
        }
        else
        {
            ammo = maxAmmo;
        }
    }

    public void Reset()
    {
        cannonRenderer.sprite = cannonSprites[0];
        transform.position = new Vector3 (-5, 15);
        rb.linearVelocity = Vector2.zero;
        ammo = 0;
        jetpackFlame.Stop();
    }
}
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float recoilStrength;
    public float rayCastDistance;
    public float boostStrengthBase;
    public float boostStrengthIncrease;
    public float maxAmmo;
    private float ammo;
    public float reloadTime;
    private float timeTillReloaded;


    private ParticleSystem jetpackFlame;
    private GameObject cannon;
    public GameObject rocket;
    private TextMeshProUGUI ammoText;

    private GameManager gameManager;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Keyboard keyboard;
    private Mouse mouse;
    public LayerMask groundMask;
    public Sprite[] cannonSprites;
    public InputAction moveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        jetpackFlame = GameObject.Find("Jetpack Flame").GetComponent<ParticleSystem>();
        ammoText = GameObject.Find("Ammo text").GetComponent<TextMeshProUGUI>();
        cannon = GameObject.Find("Cannon");
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        moveAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;
        float moveInput = moveAction.ReadValue<float>();

        bool isGrounded = Physics2D.Raycast(transform.position, Vector2.down, rayCastDistance, groundMask);

        ammoText.text = ammo.ToString();

        if (timeTillReloaded > 0 && ammo > 0)
        {
            cannon.GetComponent<SpriteRenderer>().sprite = cannonSprites[(int)(4f - timeTillReloaded / reloadTime * 4f)];
            timeTillReloaded -= Time.deltaTime;
        }

        if (!gameManager.miniGameIsRunning)
        {
            Vector2 vectorToMouse = (Camera.main.ScreenToWorldPoint(mouse.position.ReadValue()) - transform.position).normalized;
            float angleToMouse = math.atan2(vectorToMouse.y, vectorToMouse.x) * math.TODEGREES;
            cannon.transform.rotation = Quaternion.Euler(Vector3.forward * angleToMouse);

            if (angleToMouse < 270 && angleToMouse > 90)
            {
                cannon.GetComponent<SpriteRenderer>().flipY = true;
            }
            else
            {
                cannon.GetComponent<SpriteRenderer>().flipY = false;
            }

            if (isGrounded)
            {
                if (keyboard.spaceKey.wasPressedThisFrame)
                {
                    gameManager.StartMiniGame();
                }
                
                transform.Translate(Vector2.right * Time.deltaTime * moveInput * speed);

                if (moveInput > 0)
                {
                    spriteRenderer.flipX = false;
                    jetpackFlame.transform.localPosition = new Vector2(-0.43f, -0.22f);
                }
                else if (moveInput < 0)
                {
                    spriteRenderer.flipX = true;
                    jetpackFlame.transform.localPosition = new Vector2(0.43f, -0.22f);
                }
            }
            else
            {
                if (mouse.leftButton.wasPressedThisFrame && ammo > 0 && timeTillReloaded <= 0)
                {
                    ammo--;
                    timeTillReloaded = reloadTime;
                    cannon.GetComponent<SpriteRenderer>().sprite = cannonSprites[0];
                    Instantiate(rocket, transform.position + new Vector3 (vectorToMouse.x, vectorToMouse.y) * 2, cannon.transform.rotation);
                    rb.linearVelocity -= vectorToMouse * recoilStrength;
                }
            }

            if (rb.linearVelocityY > 0.3f)
            {
                jetpackFlame.Play();
            }
            else
            {
                jetpackFlame.Stop();
            }
        }
    }

    public void Boost(int boostLevel)
    {
        rb.linearVelocity = Vector2.up * (boostStrengthBase + boostLevel * boostStrengthIncrease);
        cannon.GetComponent<SpriteRenderer>().sprite = cannonSprites[3];
        timeTillReloaded = 0;

        if (boostLevel == 11)
        {
            ammo = math.INFINITY;
        }
        else
        {
            ammo = maxAmmo;
        }
    }
}

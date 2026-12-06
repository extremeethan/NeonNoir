using System;
using UnityEngine.EventSystems;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float playerSpeed = 5f;
    //public float playerAcceleration = 0.01f;
    private Rigidbody2D rb;

    public float jumpHeight = 7f;
    public float diveSpeed = 14f;
    public float stallTime = 0.5f;
    private float stallTimer = 0f;
    private bool isGrounded = true;

    public int maxLives = 3;
    public int currentLives;
    public float damageCooldown = 1.5f;
    private float damageTimer = 0f;
    public float hurtDuration = 0.5f;
    private float hurtTimer = 0f;
    private bool isDead;
    public float deathDelay = 1f;

    public float blinkInterval = 0.1f;
    private float blinkTimer = 0f;
    private SpriteRenderer spriteRenderer;
    private bool isBlinking = false;
    private Color defaultColor;

    public GameManager gameManager;
    public bool PlayerDead => isDead;

    private Vector2 touchStartPosition;
    public float swipeThreshold = 50f;
    private bool touchStartedOnUI;

    // Animation
    [SerializeField] private Animator animator;

    private const string PARAM_DASH = "IsDash";
    private const string PARAM_DIVE = "IsDive";
    //private const string PARAM_SWIPE_UP = "IsSwipeUp";
    private const string PARAM_HURT = "IsHurt";
    private const string PARAM_SUCCESS = "IsSuccess";

    //Sound
    public AudioSource audioSource;
    //when damaged
    public AudioClip PC_Damaged;
    //when killed
    public AudioClip PC_Death;
    //When flaps / jumps
    public AudioClip PC_Flap;
    //when dive down
    public AudioClip PC_Dive;
    // whem stalls / spins
    public AudioClip PC_Stall;
    public AudioClip PC_Walk;
    public AudioClip PC_Heal;
    public AudioClip PC_BreakObj;
    // food & health pickups
    public AudioClip MunchFood;


    void Start()
    {
        gameObject.SetActive(true);
        rb = GetComponent<Rigidbody2D>();
        currentLives = maxLives;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultColor = spriteRenderer.color;

        animator.SetBool(PARAM_DASH, false);
        animator.SetBool(PARAM_DIVE, false);
        animator.SetBool(PARAM_HURT, false);
        animator.SetBool(PARAM_SUCCESS, false);
   
    }

    // Update is for events called per frame
    void Update()
    {
        if (!gameManager.isGameActive || isDead)
            return;

        // Player Speed increases over time
        //playerSpeed += playerAcceleration * Time.deltaTime;

        // Player moves RIGHT endlessly
        transform.Translate(playerSpeed * Time.deltaTime * Vector2.right);

        if (Input.GetKeyDown(KeyCode.W))
        {
            Jump();
        }

        // Requiring the player to NOT be on the ground in order to dive, hopefully to prevent them from forcing themselves through the floor lol
        if (Input.GetKeyDown(KeyCode.S) && !isGrounded)
        {
            Dive(); 
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Stall();
        }

        // Timer for stall time
        if (stallTimer > 0)
        {
            stallTimer -= Time.deltaTime;
        }

        // End of stall
        if (stallTimer <= 0)
        {
            animator.SetBool(PARAM_DASH, false);
            animator.SetBool(PARAM_SUCCESS, false);
        }

        // Timer for damage cooldown
        if (damageTimer > 0)
        {
            damageTimer -= Time.deltaTime;
            blinkTimer -= Time.deltaTime;

            if (blinkTimer <= 0)
            {
                isBlinking = !isBlinking;

                spriteRenderer.color = isBlinking
                    ? Color.white
                    : new Color(1f, 1f, 1f, 0.5f);

                blinkTimer = blinkInterval;
            }
        }
        else
        {
            spriteRenderer.color = defaultColor;
        }

        // Timer for hurt animation
        if (hurtTimer > 0)
        {
            hurtTimer -= Time.deltaTime;

            if (hurtTimer <= 0)
            {
                animator.SetBool(PARAM_HURT, false);
            }
        }

        // Player has gone below the bottom height limit, KILL THEM
        if (transform.position.y <= -5.55f)
        {
            Die();
        }

        // Mobile Input
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                touchStartPosition = touch.position;

                touchStartedOnUI = EventSystem.current != null &&
                                   EventSystem.current.IsPointerOverGameObject(touch.fingerId);
            }

            Vector2 swipe = touch.position - touchStartPosition;

            if (!touchStartedOnUI)
            {
                // Detect gestures while finger is moving
                if (touch.phase == TouchPhase.Moved)
                {
                    // Swipe Down to Dive
                    if (swipe.y < -swipeThreshold &&
                        Mathf.Abs(swipe.y) > Mathf.Abs(swipe.x))
                    {
                        if (!isGrounded)
                        {
                            Dive();
                        }

                        touchStartedOnUI = true;
                    }

                    // Horizontal Swipe to Stall
                    else if (Mathf.Abs(swipe.x) > swipeThreshold &&
                             Mathf.Abs(swipe.x) > Mathf.Abs(swipe.y))
                    {
                        Stall();
                        touchStartedOnUI = true;
                    }
                }

                // Jump only if no swipe was detected
                if (touch.phase == TouchPhase.Ended)
                {
                    if (swipe.magnitude < swipeThreshold)
                    {
                        Jump();
                    }
                }
            }
        }
    }

    // FixedUpdate is for fixed intervals independent of frame rate
    void FixedUpdate()
    {
        if (!gameManager.isGameActive) 
            return;

        // If we have time to stall, suspend player vertical movement
        if (stallTimer > 0)
        {
            Vector2 velocity = rb.linearVelocity;
            velocity.y = 0f;
            rb.linearVelocity = velocity;
        }
    }

    void Jump()
    {
        stallTimer = 0f;
        isGrounded = false;

        // Set player velocity to jump height 
        Vector2 velocity = rb.linearVelocity;
        velocity.y = jumpHeight;
        rb.linearVelocity = velocity;

        // Play player flap sound
        audioSource.PlayOneShot(PC_Flap);

        // Animation stuff
        animator.SetBool(PARAM_DIVE, false);
        animator.SetBool(PARAM_DASH, false);
        animator.SetBool(PARAM_SUCCESS, false);
    }

    void Dive()
    {
        stallTimer = 0f;

        // Negate player velocity so they go down
        Vector2 velocity = rb.linearVelocity;
        velocity.y = -diveSpeed;
        rb.linearVelocity = velocity;

        // Play player dive sound
        audioSource.PlayOneShot(PC_Dive);

        // Dive Anim
        animator.SetBool(PARAM_DIVE, true);
        animator.SetBool(PARAM_DASH, false);
        animator.SetBool(PARAM_SUCCESS, false);
    }

    void Stall()
    {
        // Set timer
        stallTimer = stallTime;

        // Play player stall sound
        audioSource.PlayOneShot(PC_Stall);

        // Stall Anim
        animator.SetBool(PARAM_DASH, true);
        animator.SetBool(PARAM_DIVE, false);
        animator.SetBool(PARAM_SUCCESS, false);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!gameManager.isGameActive)
            return;

        if (other.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            //animator.SetBool(PARAM_SWIPE_UP, false);
            animator.SetBool(PARAM_DIVE, false);
            audioSource.PlayOneShot(PC_Walk);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!gameManager.isGameActive)
            return;

        if (other.CompareTag("Chunk"))
        {
            ProGen proGen = FindFirstObjectByType<ProGen>();

            if (proGen != null)
            {
                proGen.SpawnChunk();
            }
        }

        if (other.CompareTag("Obstacle"))
        {
            if (damageTimer <= 0)
            {
                Debug.Log("Player Took Damage");

                LoseLife();
                damageTimer = damageCooldown;

                blinkTimer = blinkInterval;
                isBlinking = true;
                spriteRenderer.enabled = true;

                // Damaged Anim
                hurtTimer = hurtDuration;
                animator.SetBool(PARAM_HURT, true);

                Debug.Log("Lives Remaining " + currentLives);
                Debug.Log("Damage Cooldown Active for " + damageCooldown + " seconds");
            }
            else
            {
                Debug.Log("Damage Ignored");
            }

            animator.SetBool(PARAM_DIVE, false);
        }

        if (other.CompareTag("KillBox") && !isDead)
           {
            Die();
           }

        if (other.CompareTag("Food"))
        {
            audioSource.PlayOneShot(MunchFood);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!gameManager.isGameActive)
            return;

        if (other.CompareTag("ChunkParent"))
        {
            Destroy(other.gameObject, 5f);
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (!gameManager.isGameActive)
            return;

        if (stallTimer > 0 && other.CompareTag("Breakable"))
        {

            audioSource.PlayOneShot(PC_BreakObj);
            other.GetComponent<OnBroken>().BreakObject();
            animator.SetBool(PARAM_SUCCESS, true);
        }
    }

    public void RestoreLife()
    {
        if (currentLives < maxLives)
        {
            currentLives++;
            Debug.Log("Player gained a life.");

            // Play player heal sound
            audioSource.PlayOneShot(PC_Heal);
        }
    }

    public void LoseLife()
    {
        currentLives--;

        // Play player damaged sound
        audioSource.PlayOneShot(PC_Damaged);

        if (currentLives <= 0 && !isDead)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        // Freeze player in place
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;

        // Anim
        animator.SetBool(PARAM_HURT, true);

        // Play Death Sound
        audioSource.PlayOneShot(PC_Death);

        // Delay before Game Over
        StartCoroutine(DeathSequence());
    }

    System.Collections.IEnumerator DeathSequence()
    {
        yield return new WaitForSeconds(deathDelay);

        gameObject.SetActive(false);
        gameManager.GameOver();
    }
}


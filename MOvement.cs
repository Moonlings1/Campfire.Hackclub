using Unity.Cinemachine;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PlayerMovement : MonoBehaviour
{
    [Header("Components")]
    public Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator anim;

    [Header("Particle Effects")]
    public GameObject landParticlesObject;
    public GameObject ghostPrefab;
    public float ghostSpawnRate = 0.05f;

    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float jumpForce = 12f;

    [Header("Dash Settings")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1f;

    [Header("Jump Settings")]
    public float lowJumpMultiplier = 2f;
    public float fallMultiplier = 2.5f;
    public int extraJumpsValue = 1;

    [Header("UI References")]
    public CanvasGroup dashPopupGroup;
    public CanvasGroup DoubleJGroup;
    public float fadeSpeed = 2f;
    public float displayDuration = 2f;

    [Header("Time Manipulation")]
    public float slowMotionScale = 0.3f;
    private bool inSlowMotion = false;

    [Header("Post Processing")]
    public Volume volume;
    private Vignette vignette;

    [Header("Screen Shake")]
    public CinemachineImpulseSource landImpulseSource;

    private int extraJumps;
    private bool doubleJumpUnlocked = false;
    private bool dashUnlocked = false;
    private bool hasActionedInAir = false;

    public bool isCutscenePlaying = false;

    [Header("Coyote Time")]
    public float coyoteTime = 0.2f;
    private float coyoteTimeCounter;

    private float horizontalInput;
    private bool isDashing;
    private bool canDash = true;
    private bool isFacingRight = true;
    private float originalGravity;
    private bool wasGrounded;

    private AudioSource walkingSound;

    void Start()
    {
        originalGravity = rb.gravityScale;
        extraJumps = extraJumpsValue;
        walkingSound = GetComponent<AudioSource>(); 

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponent<Animator>();
        if (volume != null && volume.profile.TryGet(out vignette))
        {
            vignette.intensity.value = 0f;
        }
    }

    void Update()
    {
        
        if (isCutscenePlaying)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            anim.SetBool("Walking", false);
            return;
        }
        

        if (isDashing) return;

        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (Mathf.Abs(horizontalInput) > 0f)
        {
            anim.SetBool("Walking", true);
        }
        else
        {
            anim.SetBool("Walking", false);
        }

        bool isGrounded = IsGrounded();

        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
            extraJumps = extraJumpsValue;
            hasActionedInAir = false;

            if (Mathf.Abs(horizontalInput) > 0f)
            {
                if (!walkingSound.isPlaying)
                {
                    walkingSound.Play();
                }
            } else
            {
                if (walkingSound.isPlaying)
                {
                    walkingSound.Stop();
                }
            }

            if (!wasGrounded)
            {
                if (landParticlesObject != null)
                    landParticlesObject.GetComponent<ParticleSystem>().Play();
                anim.SetBool("Grounded", true);

                if (landImpulseSource != null) landImpulseSource.GenerateImpulse();
            }
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
            anim.SetBool("Grounded", false);
            if (walkingSound.isPlaying)
            {
                walkingSound.Stop();
            }
        }

        wasGrounded = isGrounded;

        
        if (Input.GetButtonDown("Jump"))
        {
            if (coyoteTimeCounter > 0f)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                coyoteTimeCounter = 0f;
                anim.SetTrigger("Jumped");
            }
           
            else if (doubleJumpUnlocked && extraJumps > 0 && !hasActionedInAir)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                extraJumps--;
                hasActionedInAir = true;
                StartCoroutine(JumpEffect());
                anim.SetTrigger("Jumped");

                
                if (inSlowMotion)
                {
                    Time.timeScale = 1f;
                    Time.fixedDeltaTime = 0.02f;
                    inSlowMotion = false;
                    if (vignette != null) vignette.intensity.value = 0f;
                }
            }
        }

        if (Input.GetButtonUp("Jump") && Mathf.Abs(rb.linearVelocity.y) > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f);
            coyoteTimeCounter = 0f;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) && canDash && dashUnlocked && !hasActionedInAir)
        {
            hasActionedInAir = true; // Prevents double jump
            StartCoroutine(Dash());
        }

        Flip();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("DashUnlocker"))
        {
            dashUnlocked = true;
            Destroy(collision.gameObject);

            if (dashPopupGroup != null)
            {
                StartCoroutine(ShowDashMessage());
            }
        }
        if (collision.gameObject.CompareTag("DoubleJumpUnlocker"))
        {
            doubleJumpUnlocked = true;
            Destroy(collision.gameObject);

            if (DoubleJGroup != null)
            {
                StartCoroutine(DoubleJMessage());
            }
        }
        if (collision.gameObject.CompareTag("DoubleJumpUnlocker"))
        {
            Time.timeScale = slowMotionScale;
            Time.fixedDeltaTime = 0.02f * Time.timeScale;
            inSlowMotion = true;
            if (vignette != null) vignette.intensity.value = 0.5f;
        }
    }

    void FixedUpdate()
    {
        if (isCutscenePlaying || isDashing) return;

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);

        //if (rb.gravityScale > 0)
        //{
        //    if (rb.linearVelocity.y < -0.1f)
        //    {
        //        rb.gravityScale = originalGravity * fallMultiplier;
        //    }
        //    else if (rb.linearVelocity.y > 0.1f && !Input.GetButton("Jump"))
        //    {
        //        rb.gravityScale = originalGravity * lowJumpMultiplier;
        //    }
        //    else
        //    {
        //        rb.gravityScale = originalGravity;
        //    }
        //}
        //else if (rb.gravityScale < 0) // if negative grav
        //{
        //    if (rb.linearVelocity.y > 0.1f)
        //    {
        //        //rb.gravityScale = originalGravity * fallMultiplier;
        //    }
        //    else if (rb.linearVelocity.y < -0.1f && !Input.GetButton("Jump"))
        //    {
        //        rb.gravityScale = originalGravity * lowJumpMultiplier;
        //    }
        //    else
        //    {
        //        rb.gravityScale = originalGravity;
        //    }
        //}
    }
    private IEnumerator ShowDashMessage()
    {
        while (dashPopupGroup.alpha < 1)
        {
            dashPopupGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        dashPopupGroup.alpha = 1;

        yield return new WaitForSeconds(displayDuration);

        while (dashPopupGroup.alpha > 0)
        {
            dashPopupGroup.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
        dashPopupGroup.alpha = 0;
    }
    private IEnumerator DoubleJMessage()
    {
        while (DoubleJGroup.alpha < 1)
        {
            DoubleJGroup.alpha += Time.deltaTime * fadeSpeed;
            yield return null;
        }
        DoubleJGroup.alpha = 1;

        yield return new WaitForSeconds(displayDuration);

        while (DoubleJGroup.alpha > 0)
        {
            DoubleJGroup.alpha -= Time.deltaTime * fadeSpeed;
            yield return null;
        }
        DoubleJGroup.alpha = 0;
    }

    private IEnumerator JumpEffect()
    {
        for (int i = 0; i < 3; i++)
        {
            GameObject ghost = Instantiate(ghostPrefab, transform.position, transform.rotation);
            ghost.transform.localScale = transform.localScale;
            ghost.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            yield return new WaitForSeconds(0.05f);
        }
    }

    private IEnumerator Dash()
    {
        canDash = false;
        isDashing = true;
        float currentGrav = rb.gravityScale;
        anim.SetBool("Dashing", true);
        rb.gravityScale = 0f;
        float dashDir = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dashDir * dashSpeed, 0f);

        float dashTimer = 0;
        while (dashTimer < dashDuration)
        {
            if (ghostPrefab != null)
            {
                GameObject ghost = Instantiate(ghostPrefab, transform.position, transform.rotation);
                ghost.transform.localScale = transform.localScale;
                ghost.GetComponent<SpriteRenderer>().sprite = spriteRenderer.sprite;
            }

            dashTimer += ghostSpawnRate;
            yield return new WaitForSeconds(ghostSpawnRate);
        }

        rb.gravityScale = currentGrav;
        isDashing = false;
        anim.SetBool("Dashing", false);
        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private void Flip()
    {
        if (rb.gravityScale >= 0f)
        {
            if (isFacingRight && horizontalInput < 0f || !isFacingRight && horizontalInput > 0f)
            {
                isFacingRight = !isFacingRight;
                Vector3 localScale = transform.localScale;
                localScale.x *= -1f;
                transform.localScale = localScale;
            }
        } else
        {
            if (isFacingRight && horizontalInput > 0f || !isFacingRight && horizontalInput < 0f)
            {
                isFacingRight = !isFacingRight;
                Vector3 localScale = transform.localScale;
                localScale.x *= -1f;
                transform.localScale = localScale;
            }
        }
        
    }

    private bool IsGrounded()
    {
        return Mathf.Abs(rb.linearVelocity.y) < 0.01f;
    }
}
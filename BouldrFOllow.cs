using UnityEngine;
using System.Collections;

public class BouldrFOllow : MonoBehaviour
{
    public float chaseSpeed = 5f;
    public Transform player;
    public bool isChasing = false;
    private Rigidbody2D rb;
    private Animator animator;
    public ParticleSystem particles;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        particles.Stop();

        rb.gravityScale = 0; 
        if (animator != null)
        {
            animator.enabled = false;
        }

    }

    void Update()
    {
        //if (isChasing)
        //{
        //    // Move boulder towards player horizontally
        //    float newX = Mathf.MoveTowards(transform.position.x, player.position.x, chaseSpeed * Time.deltaTime);
        //    transform.position = new Vector3(newX, transform.position.y, transform.position.z);
        //}
    }

    void FixedUpdate()
    {
        if (isChasing)
        {
            rb.linearVelocity = new Vector2(chaseSpeed, rb.linearVelocity.y);
        }
    }

    public void StartFalling()
    {
        animator.enabled = true;
        animator.SetTrigger("BoulderFall");

        StartCoroutine(FallAndChaseSequence());
    }

    private IEnumerator FallAndChaseSequence()
    {
        yield return new WaitForSeconds(1f);
        rb.gravityScale = 2.5f;
        yield return new WaitForSeconds(1.3f);
        particles.Play();
        isChasing = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("DespawnZone"))
        {
            isChasing = false;
            gameObject.SetActive(false);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallController : MonoBehaviour
{
    Rigidbody2D rb;
    AudioSource audioSource;

    public float jumpForce = 7f;
    public float moveSpeed = 5f;
    public float leftLimit = -7f;
    public float rightLimit = 7f;

    bool gameStarted = false;

    float moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        audioSource = GetComponent<AudioSource>();

        rb.gravityScale = 0;
    }

    void Update()
    {
        // Input kiri kanan
        moveInput = Input.GetAxisRaw("Horizontal");

        // Tap lompat
        if (
            Input.GetMouseButtonDown(0) ||
            Input.GetKeyDown(KeyCode.Space) ||
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.UpArrow)
            )
        {
            if (!gameStarted)
            {
                gameStarted = true;

                rb.gravityScale = 1;
            }

            Jump();
        }
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void Jump()
        {
    rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

    if (audioSource != null)
    {
        audioSource.Play();
    }
        }


    void LateUpdate()
    {
    Vector3 pos = transform.position;

    pos.x = Mathf.Clamp(pos.x, leftLimit, rightLimit);

    transform.position = pos;
    }
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public Vector2 direction = Vector2.left;
    public float speed = 1f;
    public SpriteRenderer sprite;
    public Rigidbody2D rb;
    public Animator animator;

    public Transform frontCheck;
    public float obstacleDistance = 0.1f;
    public LayerMask obstacleLayer;
    public LayerMask groundLayer;
    public LayerMask wallLayer;

    public Transform player;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if(direction.x > 0)
        {
            Vector3 position = frontCheck.localPosition;
            position.x *= -1;
            frontCheck.localPosition = position;
        }
    }

    void Update()
    {
        DirectionFlip(direction);
        DefenseMode();
    }

    void FixedUpdate()
    {
        DetectTurnAround();
        Move(direction, speed);
    }

    public void Move(Vector2 direction, float speed)
    {
        rb.velocity = direction * speed;
    }

    public void DirectionFlip(Vector2 direction)
    {
        if(direction.x < 0)
        {
            sprite.flipX = false;
        }

        else if(direction.x > 0)
        {
            sprite.flipX = true;
        }
    }

    public void DetectTurnAround()
    {
        RaycastHit2D hitBox = Physics2D.Raycast(frontCheck.position, direction, obstacleDistance, obstacleLayer);

        Vector2 groundCheckPos = frontCheck.position + (Vector3)(direction * 0.2f); 
        RaycastHit2D hitGround = Physics2D.Raycast(groundCheckPos, Vector2.down, 0.5f, groundLayer);

        RaycastHit2D hitWall = Physics2D.Raycast(frontCheck.position, direction, obstacleDistance, wallLayer);

        //Debug.DrawRay(frontCheck.position, direction * obstacleDistance, Color.red);
        //Debug.DrawRay(groundCheckPos, Vector2.down * 0.5f, Color.red);

        if(hitBox.collider != null || hitGround.collider == null || hitWall.collider != null)
        {
            direction.x *= -1;

            Vector3 position = frontCheck.localPosition;
            position.x *= -1;
            frontCheck.localPosition = position;
        }
    }

    private void DefenseMode()
    {
        Vector2 toPlayer = player.position - transform.position;

        float distance = toPlayer.magnitude;

        if(distance <= 3f)
        {
            animator.SetBool("playerClose", true);
        }

        else animator.SetBool("playerClose", false);
    }
}

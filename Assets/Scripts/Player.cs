using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class Player : MonoBehaviour
{
    [SerializeField]
    float speed = 8f;
    [SerializeField]
    float dashDuration = 0.15f;

    [SerializeField]
    float dashDistance = 4f;

    [SerializeField]
    float gravity = 4f;

    CharacterController controller;
    Vector2 moveInput;
    Vector3 velocity;
    float dashTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controller = GetComponent<CharacterController>();
        FindAnyObjectByType<Entree>();
    }



    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnDash(InputValue value)
    {
        if(dashTimer <= 0f)
        {
            dashTimer = dashDuration;
        }
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 move = new Vector3(moveInput.x, 0f, moveInput.y);

        // 1. Le personnage se tourne vers sa direction de déplacement
        if (move.sqrMagnitude > 0.01f && dashTimer <= 0f)
        {
            transform.forward = move.normalized;
        }

        // 2. Ruée vers l'avant (style Overcooked) ou déplacement normal
        if (dashTimer > 0f)
        {
            float dashSpeed = dashDistance / dashDuration;
            controller.Move(transform.forward * dashSpeed * Time.deltaTime);
            dashTimer -= Time.deltaTime;
        }
        else
        {
            controller.Move(move * speed * Time.deltaTime);
        }

        // 3. Gravité
        if (controller.isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }
        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    /*public IEnumerator Dash()
    {
        speed = 5 * ogspeed;
        yield return new WaitForSeconds(0.1f);
        speed = ogspeed;
    }*/
}

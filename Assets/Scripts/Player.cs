using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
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


    [Header("Interactions")]
    [SerializeField]
    Transform pointSaisie; //là ou le jouer tiens l'objet

    [SerializeField]
    float rayonInteraction = 1f;

    public Stack<Item> pile = new Stack<Item>();
    public int maxItems = 3;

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
        if (dashTimer <= 0f)
        {
            dashTimer = dashDuration;
        }
    }

    public void OnInteract(InputValue value)
    {
        Collider[] proches = Physics.OverlapSphere(transform.position, 1.5f);

        Collider plusProche = null;
        float distanceMin = 9999f;

        foreach (Collider c in proches)
        {
            // 1. AJOUT : on garde aussi les stands
            if (c.GetComponent<ItemSource>() == null && c.GetComponent<Item>() == null
                && c.GetComponent<Distributeur>() == null && c.GetComponent<Stand>() == null)
                continue;

            float distance = Vector3.Distance(transform.position, c.transform.position);
            if (distance < distanceMin)
            {
                distanceMin = distance;
                plusProche = c;
            }
        }

        if (plusProche == null)
            return;

        // 2. AJOUT : si c'est un stand, on y pose l'objet du dessus
        Stand stand = plusProche.GetComponent<Stand>();
        if (stand != null)
        {
            stand.Poser(this);
            return;
        }

        Distributeur distrib = plusProche.GetComponent<Distributeur>();
        if (distrib != null)
        {
            distrib.Utiliser(this);
            return;
        }

        ItemSource source = plusProche.GetComponent<ItemSource>();
        if (source != null)
        {
            source.Donner(this);
            return;
        }

        Item item = plusProche.GetComponent<Item>();
        if (item != null)
            Prendre(item);
    }

    public void Prendre(Item item)
    {
        if (pile.Count >= maxItems)
            return;

        item.GetComponent<Collider>().enabled = false;
        item.transform.SetParent(pointSaisie);

        item.transform.localPosition = Vector3.up * 0.5f * pile.Count;
        pile.Push(item);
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

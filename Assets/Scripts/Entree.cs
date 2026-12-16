using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Entree : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;
    public bool dedans = false;

    public bool coold = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.GetComponent<Renderer>().material.color = Color.black;
    }

    // Update is called once per frame
    void Update()
    {
        if (interactAction.action.WasPressedThisFrame() && dedans && !coold)
        {
            FindAnyObjectByType<GameManager>().servir();
            StartCoroutine(GestionCooldown());
        }
    }

    IEnumerator GestionCooldown()
    {
        coold = true;
        yield return new WaitForSeconds(2f);
        coold = false;
    }


    private void OnTriggerEnter(Collider other)
    {
        this.GetComponent<Renderer>().material.color = Color.white;
        dedans = true;
    }

    private void OnTriggerExit(Collider other)
    {
        this.GetComponent<Renderer>().material.color = Color.black;
        dedans = false;
    }


}

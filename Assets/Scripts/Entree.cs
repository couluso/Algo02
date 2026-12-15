using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Entree : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference interactAction;
    bool dedans = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.GetComponent<Renderer>().material.color = Color.black;
    }

    // Update is called once per frame
    void Update()
    {
        if (interactAction.action.WasPressedThisFrame() && dedans)
            FindAnyObjectByType<GameManager>().servir();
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

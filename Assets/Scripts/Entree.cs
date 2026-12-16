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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        this.GetComponent<Renderer>().material.color = Color.black;
    }


}

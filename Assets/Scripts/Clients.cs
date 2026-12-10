using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static Clients;

public class Clients : MonoBehaviour
{

    NavMeshAgent client;

    

    public enum ItemType
    {
        Shirt,
        Pants,
        Caps,
        Sprite,
        Coca,
        Fanta,
        Ramen,
        Takoyaki,
        Onigiri,
        Plushies,
        None
    }
   
    List<int> difficulty = new List<int> ();
    

    ItemType[] items =
    {
        ItemType.Shirt,ItemType.Pants,ItemType.Caps,ItemType.Sprite, ItemType.Coca, ItemType.Fanta,ItemType.Ramen, ItemType.Takoyaki, ItemType.Onigiri

    };
   
    public ItemType objets;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        client = GetComponent<NavMeshAgent>();

        objets = items[Random.Range(0, items.Length)];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void comeHere(Vector3 cible)
    {
        if (client == null)
            client = this.GetComponent<NavMeshAgent>();
        client.SetDestination(cible);
    }

}

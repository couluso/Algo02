using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject clientPrefab;

    [SerializeField]
    Transform cibleStand;

    [SerializeField]
    GameObject cibleSortie;

    Queue<GameObject> npcs;

    public float espace = 1.5f;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        npcs = new Queue<GameObject>();
        StartCoroutine(clientSpawn());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private IEnumerator clientSpawn()
    {
        npcs = new Queue<GameObject>();
        int compte = 1;

        while (compte <= 15)
        {
            for (int i = 0; i < Random.Range(1, 3); i++)
            {
                Color randColor = Random.ColorHSV();
                GameObject go = Instantiate(clientPrefab);
                go.name = "Client " + compte;

                go.GetComponent<Renderer>().material.color = randColor;

                npcs.Enqueue(go);

                go.GetComponent<Clients>().comeHere(cibleStand.transform.position);
                compte++;
            }
            FaireAvancerLaFile();

            yield return new WaitForSeconds(Random.Range(3, 10f));
        }
    }

    void FaireAvancerLaFile()
    {
        int place = 0;

        foreach (GameObject client in npcs)
        {
            // Place 0 = sur "attente", Place 1 = reculé de 1.5m, Place 2 = reculé de 3m...
            Vector3 position = cibleStand.position + (cibleStand.forward * place * espace);

            client.GetComponent<Clients>().comeHere(position);
            place++;


        }

    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using static Unity.VisualScripting.Member;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject clientPrefab;

    [SerializeField]
    Transform cibleGuichet;

    [SerializeField]
    GameObject cibleConvention;

    [SerializeField]
    GameObject cibleStand1;

    [SerializeField]
    GameObject cibleStand2;
    [SerializeField]
    GameObject cibleSortie;

    Queue<GameObject> npcs;

    public float espace = 1.5f;

    Vector3 ogPos = new Vector3(-30, 0, -8);



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        npcs = new Queue<GameObject>();
        StartCoroutine(clientSpawn());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            servir();
        }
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
                GameObject go = Instantiate(clientPrefab, ogPos, Quaternion.identity);
                go.name = "Client " + compte;

                go.GetComponent<Renderer>().material.color = randColor;

                npcs.Enqueue(go);

                go.GetComponent<Clients>().comeHere(cibleGuichet.transform.position);
                compte++;
            }
            FaireAvancerLaFile();

            yield return new WaitForSeconds(Random.Range(3, 10f));
        }
    }

    void servir()
    {
        GameObject prochainClient = npcs.Dequeue();

        if (prochainClient == null) return;

        prochainClient.GetComponent<Clients>().comeHere(cibleConvention.transform.position);

        StartCoroutine(DetruireQuandArriver(prochainClient));

        FaireAvancerLaFile();
    }

    private IEnumerator DetruireQuandArriver(GameObject client)
    {
        NavMeshAgent agent = client.GetComponent<NavMeshAgent>();

        // 1. On laisse une frame à Unity pour calculer le nouveau chemin vers "outside"
        yield return null;

        // 2. Tant que le client n'est pas arrivé (et qu'il existe encore), on attend
        while (agent.pathPending || agent.remainingDistance > agent.stoppingDistance)
        {
            yield return null;
        }

        // 3. Une fois la boucle finie, il est arrivé : on le détruit
        if (client != null)
        {
            Destroy(client);
        }
    }


    void FaireAvancerLaFile()
    {
        int place = 0;

        foreach (GameObject client in npcs)
        {
            // Place 0 = sur "attente", Place 1 = reculé de 1.5m, Place 2 = reculé de 3m...
            Vector3 position = cibleGuichet.position - (cibleGuichet.right * place * espace);

            client.GetComponent<Clients>().comeHere(position);
            place++;


        }

    }
}

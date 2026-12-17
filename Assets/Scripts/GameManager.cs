using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPro.EditorUtilities;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static Unity.VisualScripting.Member;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    GameObject clientPrefab;

    [SerializeField]
    Transform cibleGuichet;

    [SerializeField]
    Transform cibleConvention;

    [SerializeField]
    Stand stand1;

    [SerializeField]
    Stand stand2;

    [SerializeField]
    Transform cibleSortie;

    Queue<GameObject> npcs;

    public float espace = 1.5f;

    Vector3 ogPos = new Vector3(-30, 0, -8);



    [SerializeField] float timer = 450f;
    public float remainingTime;
    public float score;
    public static float scoreFinal;

    [SerializeField] TextMeshProUGUI textTimer;
    [SerializeField] TextMeshProUGUI scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        score = 0;

        npcs = new Queue<GameObject>();
        StartCoroutine(clientSpawn());
        remainingTime = timer;

        if (scoreText == null)
        {
            scoreText = Instantiate(textTimer, textTimer.transform.parent);
            scoreText.name = "scoreText";
            scoreText.rectTransform.anchoredPosition = textTimer.rectTransform.anchoredPosition + new Vector2(0f, -50f);
        }
    }


    private void Update()
    {
        if (remainingTime > 0) remainingTime = remainingTime - Time.deltaTime;
        if (remainingTime <= 0)
        {
            scoreFinal = score;
            FindAnyObjectByType<SceneLoader>().LoadSceneByName("End");
        }


        int secondesTotales = Mathf.CeilToInt(Mathf.Max(remainingTime, 0f));
        int minutes = secondesTotales / 60;
        int secondes = secondesTotales % 60;
        textTimer.text = minutes.ToString("00") + ":" + secondes.ToString("00");

        scoreText.text = Mathf.RoundToInt(score).ToString() + "$";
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
            FaireAvancerLaFile(npcs, cibleGuichet);

            yield return new WaitForSeconds(Random.Range(3, 10f));
        }
    }

    public void servir()
    {
        if (npcs.Count == 0) return;

        GameObject prochainClient = npcs.Dequeue();

        Clients c = prochainClient.GetComponent<Clients>();

        c.rdv(cibleConvention, new Stand[]  { stand1, stand2 }, cibleSortie);
        c.DermarrerParcours();

        FaireAvancerLaFile(npcs, cibleGuichet);
    }


    public void FaireAvancerLaFile(Queue<GameObject> file, Transform depart)
    {
        int place = 0;

        foreach (GameObject client in file)
        {
            // Place 0 = sur "attente", Place 1 = reculé de 1.5m, Place 2 = reculé de 3m...
            Vector3 position = depart.position - (depart.right * place * espace);

            client.GetComponent<Clients>().comeHere(position);
            place++;


        }

    }
}

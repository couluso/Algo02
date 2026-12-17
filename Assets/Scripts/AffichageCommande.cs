using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AffichageCommandes : MonoBehaviour
{
    public GameObject prefabCarte;
    public int maxAffiches = 3;

    public void MettreAJour(Queue<GameObject> file)
    {
        foreach (Transform carte in transform)
            Destroy(carte.gameObject);

        int affichees = 0;

        foreach (GameObject go in file)
        {
            if (affichees >= maxAffiches)
                break;

            Clients client = go.GetComponent<Clients>();
            if (!client.waitOrder)
                continue; //pas encore arrivé dans la file, pas encore de commande

            CreerCarte(client);
            affichees++;
        }
    }

    void CreerCarte(Clients client)
    {
        GameObject carte = Instantiate(prefabCarte, transform);

        string texte = "";
        for (int i = 0; i < client.objets.Count; i++)
        {
            if (i > 0)
                texte += " + ";
            texte += client.objets[i];
        }

        carte.GetComponentInChildren<TextMeshProUGUI>().text = texte;
    }
}

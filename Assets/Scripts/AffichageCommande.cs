using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AffichageCommandes : MonoBehaviour
{
    public GameObject prefabCarte;

    Dictionary<Clients, GameObject> cartes = new Dictionary<Clients, GameObject>();

    public void Ajouter(Clients client)
    {
        GameObject carte = Instantiate(prefabCarte, transform);
        carte.transform.SetAsFirstSibling(); // la nouvelle commande va à gauche

        string texte = "";
        for (int i = 0; i < client.objets.Count; i++)
        {
            if (i > 0)
                texte += " + ";
            texte += client.objets[i];
        }

        carte.GetComponentInChildren<TextMeshProUGUI>().text = texte;

        cartes.Add(client, carte);
    }

    public void Retirer(Clients client)
    {
        if (!cartes.ContainsKey(client))
            return;

        Destroy(cartes[client]);
        cartes.Remove(client);
    }
}
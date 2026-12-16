using NUnit.Framework;
using System.Collections;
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

    int[] difficulty = new int[4] { 1, 2, 3, 4 };

    ItemType[] items =
    {
        ItemType.Shirt,ItemType.Pants,ItemType.Caps,ItemType.Sprite, ItemType.Coca, ItemType.Fanta,ItemType.Ramen, ItemType.Takoyaki, ItemType.Onigiri, ItemType.Plushies

    };

    public List<ItemType> objets = new List<ItemType>();
    public int x;

    Transform cibleConvention;
    Stand[] stands;
    Transform cibleSortie;

    public bool waitOrder;
    public bool servi;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        client = GetComponent<NavMeshAgent>();
    }

    public void rdv(Transform convention, Stand[] listestands, Transform sortie)
    {
        cibleConvention = convention;
        stands = listestands;
        cibleSortie = sortie;
    }

    public void DermarrerParcours()
    {
        StartCoroutine(Parcours());
    }

    IEnumerator Parcours()
    {
        while (true)
        {
            // 1. Aller à la convention et y rester x secondes
            comeHere(cibleConvention.position);
            yield return new WaitForSeconds(Random.Range(10f, 25f));

            // 2. Choisir un stand au hasard
            Stand stand = stands[Random.Range(0, stands.Length)];
            stand.Rejoindre(this);
            yield return AttendreArrivee();

            // 3. Générer la commande et attendre d'être servi
            CreateCommande();
            servi = false;
            waitOrder = true;
            yield return new WaitUntil(() => servi);
            waitOrder = false;

            // 4. Vider la commande
            objets.Clear();

            // 5. 75 % sortie / 25 % retour convention
            if (Random.value < 0.75f)
            {
                comeHere(cibleSortie.position);
                yield return AttendreArrivee();
                Destroy(gameObject);
                yield break;
            }
            // sinon : la boucle recommence et il retourne à la convention
        }
    }

    public void Servir()
    {
        if (waitOrder)
            servi = true;
    }

    void CreateCommande()
    {
        objets.Clear();
        x = difficulty[Random.Range(0, difficulty.Length)];

        for (int i = 0; i < x; i++)
        {
            objets.Add(items[Random.Range(0, items.Length)]);
        }
        FindAnyObjectByType<AffichageCommandes>().Ajouter(this);

    }

    IEnumerator AttendreArrivee()
    {
        yield return null; // laisse Unity calculer le chemin
        while (client.pathPending || client.remainingDistance > client.stoppingDistance)
            yield return null;
    }
    public void comeHere(Vector3 cible)
    {
        if (client == null)
            client = this.GetComponent<NavMeshAgent>();
        if (!client.SetDestination(cible))
            Debug.Log(name + " ne peut pas aller à " + cible);
    }
}

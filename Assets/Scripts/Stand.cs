using System.Collections.Generic;
using UnityEngine;

public class Stand : MonoBehaviour
{
    public Transform pointPose; //Où on empile les objets
    public Transform pointFile; //où est le 1st client

    Stack<Item> pile = new Stack<Item>();
    Queue<GameObject> file = new Queue<GameObject>();

    GameManager gm;

    public AffichageCommandes affichage;

    private void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if(file.Count == 0) return;

        Clients premier = file.Peek().GetComponent<Clients>(); //On récupère la commande du client ici

        if(premier.waitOrder && CommandeOK(premier.objets))
        {
            //SI il y a un client qui attent et que sa commande == comptoir
            premier.Servir(); //On le sert
            file.Dequeue(); //il sort de la file
            MettreAJourAffichage(); //on enlève son affiche
            Vider(); //on enlève tout sur le stand
            gm.FaireAvancerLaFile(file, pointFile); //on fait avancer les autres clients
            gm.score += Random.Range(8f, 22f);
        }
    }

    public void Rejoindre(Clients client)
    {
        file.Enqueue(client.gameObject); //le client rejoint la file
        gm.FaireAvancerLaFile(file, pointFile); //Il se place à sa place dans la file
    }

    public void MettreAJourAffichage()
    {
        affichage.MettreAJour(file);
    }

    public void Poser(Player joueur)
    {
        // On empile les objets sur le comptoir

        if(joueur.pile.Count ==  0) return;

        Item item = joueur.pile.Pop();
        item.transform.SetParent(pointPose);
        item.transform.localPosition = Vector3.up * 0.5f * pile.Count;
        pile.Push(item);
    }

    bool CommandeOK(List<Clients.ItemType> commande)
    {
        List<Clients.ItemType> reste = new List<Clients.ItemType>(commande);

        foreach(Item item in pile)
        {
            if (!reste.Remove(item.type))
                return false;// renvoie false si la commande a des objets en trop ou pas commander
        }

        return reste.Count == 0; //tout est cocher
    }

    void Vider()
    {
        foreach (Item item in pile)
            Destroy(item.gameObject);
        pile.Clear();
    }

    public void Utiliser(Player joueur)
    {
        if (joueur.pile.Count > 0)
            Poser(joueur);
        else
            Reprendre(joueur);
    }

    void Reprendre(Player joueur)
    {
        if (pile.Count == 0)
            return; // rien sur le comptoir

        joueur.Prendre(pile.Pop());
    }
}

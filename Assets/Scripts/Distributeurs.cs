using System.Collections;
using UnityEngine;

public class Distributeur : MonoBehaviour
{
    public Clients.ItemType boisson;   // Coca, Fanta ou Sprite
    public Color couleur;              // couleur du couvercle une fois rempli
    public float delai = 3f;
    public Transform pointPose;        // où le gobelet est posé

    Item gobelet;                      // null = distributeur vide
    bool pret = false;

    public void Utiliser(Player joueur)
    {
        // Distributeur vide : on y pose le gobelet du dessus de la pile
        if (gobelet == null)
        {
            if (joueur.pile.Count == 0)
                return;
            if (joueur.pile.Peek().type != Clients.ItemType.None)
                return; // ce n'est pas un gobelet vide

            gobelet = joueur.pile.Pop();
            gobelet.transform.SetParent(pointPose);
            gobelet.transform.localPosition = Vector3.zero;
            StartCoroutine(Remplir());
        }
        // Gobelet rempli : le joueur le reprend
        else if (pret && joueur.pile.Count < joueur.maxItems)
        {
            joueur.Prendre(gobelet);
            gobelet = null;
            pret = false;
        }
    }

    IEnumerator Remplir()
    {
        yield return new WaitForSeconds(delai);
        gobelet.type = boisson;
        gobelet.transform.Find("couvercle").GetComponent<Renderer>().material.color = couleur;
        pret = true;
    }
}
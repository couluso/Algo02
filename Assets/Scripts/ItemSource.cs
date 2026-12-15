using UnityEngine;
using UnityEngine.SearchService;

public class ItemSource : MonoBehaviour
{
    public Item prefab; //objet que la source donne

    public void Donner(Player joueur)
    {
        if (joueur.pile.Count < joueur.maxItems)
        {
            Item nouveau = Instantiate(prefab);
            joueur.Prendre(nouveau);
        }
    }
}

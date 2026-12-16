using System.Collections.Generic;
using Unity.Jobs;
using UnityEngine;

public class Bloc : MonoBehaviour
{
    Stack<Item> pile = new Stack<Item>();

    public void Utiliser(Player player)
    {
        if (player.pile.Count > 0)
            Poser(player);
        else
            Reprendre(player);
    }

    void Poser(Player player)
    {
        if (pile.Count >= 1)
            return;

        Item item = player.pile.Pop();
        item.transform.SetParent(transform);
        item.transform.rotation = Quaternion.identity;

        item.transform.position = transform.position + Vector3.up * (0.75f + 0.5f * pile.Count);

        pile.Push(item);
    }

    void Reprendre(Player player)
    {
        if (pile.Count == 0) return;

        player.Prendre(pile.Pop());
    }
}

using UnityEngine;

public class Poubelle : MonoBehaviour
{
    public void Jeter(Player player)
    {
        if (player.pile.Count == 0) return;

        Item item = player.pile.Pop();
        Destroy(item.gameObject);
    }
}

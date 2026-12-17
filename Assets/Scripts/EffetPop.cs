using System.Collections;
using UnityEngine;

// Fait "rebondir" un objet : il grossit puis revient à sa taille normale.
public class EffetPop : MonoBehaviour
{
    Vector3 tailleBase;

    void Awake()
    {
        tailleBase = transform.localScale; // retenue une seule fois
    }

    public static void Sur(Component cible, float force)
    {
        EffetPop pop = cible.GetComponent<EffetPop>();
        if (pop == null)
            pop = cible.gameObject.AddComponent<EffetPop>();
        pop.Jouer(force);
    }

    public void Jouer(float force)
    {
        StopAllCoroutines();
        StartCoroutine(Animation(force));
    }

    IEnumerator Animation(float force)
    {
        float duree = 0.25f;
        float temps = 0f;

        while (temps < duree)
        {
            temps += Time.deltaTime;
            float k = 1f + force * Mathf.Sin(temps / duree * Mathf.PI);
            transform.localScale = tailleBase * k;
            yield return null;
        }

        transform.localScale = tailleBase;
    }
}

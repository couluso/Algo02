using UnityEngine;

public class Surbrillance : MonoBehaviour
{
    Renderer rend;
    Color couleurOrigine;
    int nbJoueurs = 0;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        couleurOrigine = rend.material.color; // retenue une seule fois
    }

    public void Allumer()
    {
        nbJoueurs++;
        rend.material.color = Color.Lerp(couleurOrigine, Color.white, 0.5f);
    }

    public void Eteindre()
    {
        nbJoueurs--;
        if (nbJoueurs <= 0)
        {
            nbJoueurs = 0;
            rend.material.color = couleurOrigine;
        }
    }
}

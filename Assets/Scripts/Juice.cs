using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

// Ajoute les effets (sons, rebonds, textes) en OBSERVANT le jeu, sans modifier les autres scripts.
// Il s'installe tout seul dans chaque scène qui contient un GameManager : rien à placer dans la scène.
public class Juice : MonoBehaviour
{
    // ---------- Installation automatique ----------

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Demarrer()
    {
        SceneManager.sceneLoaded -= QuandSceneChargee;
        SceneManager.sceneLoaded += QuandSceneChargee;
        Installer();
    }

    static void QuandSceneChargee(Scene scene, LoadSceneMode mode)
    {
        Installer();
    }

    static void Installer()
    {
        if (FindAnyObjectByType<Juice>() != null)
            return;
        if (FindAnyObjectByType<GameManager>() == null)
            return; // pas une scène de jeu (ex : écran de fin)

        new GameObject("Juice").AddComponent<Juice>();
    }

    // ---------- Ce qu'on observe ----------

    GameManager gm;

    float dernierScore;
    float dernierGain;
    TextMeshProUGUI scoreTexte;
    Color couleurScore;

    Dictionary<Clients, bool> clientsServis = new Dictionary<Clients, bool>();
    Dictionary<Player, int> pilesJoueurs = new Dictionary<Player, int>();
    Dictionary<Distributeur, float> debutRemplissage = new Dictionary<Distributeur, float>();
    Dictionary<Distributeur, TextMeshPro> textesDistrib = new Dictionary<Distributeur, TextMeshPro>();

    void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
        dernierScore = gm.score;
    }

    void Update()
    {
        if (gm == null)
            return;

        VerifierScore();
        VerifierClients();
        VerifierJoueurs();
        VerifierDistributeurs();
    }

    // ---------- Score : rebond + flash vert ----------

    void VerifierScore()
    {
        if (scoreTexte == null)
        {
            foreach (TextMeshProUGUI t in FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
            {
                if (t.name == "scoreText")
                {
                    scoreTexte = t;
                    couleurScore = t.color;
                }
            }
        }

        if (gm.score > dernierScore)
        {
            dernierGain = gm.score - dernierScore;

            if (scoreTexte != null)
            {
                EffetPop.Sur(scoreTexte, 0.5f);
                StopCoroutine("FlashScore");
                StartCoroutine("FlashScore");
            }
        }

        dernierScore = gm.score;
    }

    IEnumerator FlashScore()
    {
        scoreTexte.color = new Color(0.3f, 1f, 0.3f);
        yield return new WaitForSeconds(0.35f);
        scoreTexte.color = couleurScore;
    }

    // ---------- Clients servis : rebond + son + "+15$" ----------

    void VerifierClients()
    {
        Dictionary<Clients, bool> maintenant = new Dictionary<Clients, bool>();

        foreach (Clients c in FindObjectsByType<Clients>(FindObjectsSortMode.None))
        {
            bool avant = false;
            clientsServis.TryGetValue(c, out avant);

            if (c.servi && !avant)
            {
                EffetPop.Sur(c.transform, 0.45f);
                Sons.Jouer("servi", 0.8f);

                string gain = dernierGain > 0 ? "+" + Mathf.RoundToInt(dernierGain) + "$" : "Merci !";
                TexteFlottant.Creer(gain, c.transform.position + Vector3.up * 2.5f, new Color(0.3f, 1f, 0.3f));
            }

            maintenant[c] = c.servi;
        }

        clientsServis = maintenant;
    }

    // ---------- Joueurs : son quand on prend / pose ----------

    void VerifierJoueurs()
    {
        Dictionary<Player, int> maintenant = new Dictionary<Player, int>();

        foreach (Player p in FindObjectsByType<Player>(FindObjectsSortMode.None))
        {
            int nb = p.pile.Count;
            int avant;

            if (pilesJoueurs.TryGetValue(p, out avant))
            {
                if (nb > avant)
                    Sons.Jouer("prendre", 0.6f);
                else if (nb < avant)
                    Sons.Jouer("poser", 0.6f);
            }

            maintenant[p] = nb;
        }

        pilesJoueurs = maintenant;
    }

    // ---------- Distributeurs : compte à rebours au-dessus du gobelet ----------

    void VerifierDistributeurs()
    {
        foreach (Distributeur d in FindObjectsByType<Distributeur>(FindObjectsSortMode.None))
        {
            if (d.pointPose == null)
                continue;

            bool occupe = d.pointPose.childCount > 0;

            // Un gobelet vient d'être posé
            if (occupe && !debutRemplissage.ContainsKey(d))
            {
                debutRemplissage[d] = Time.time;
                textesDistrib[d] = CreerTexteDistrib(d);
                Sons.Jouer("remplissage", 0.5f);
            }

            // Le gobelet a été repris
            if (!occupe && debutRemplissage.ContainsKey(d))
            {
                debutRemplissage.Remove(d);
                if (textesDistrib[d] != null)
                    Destroy(textesDistrib[d].gameObject);
                textesDistrib.Remove(d);
                continue;
            }

            if (!occupe)
                continue;

            TextMeshPro texte = textesDistrib[d];
            float restant = d.delai - (Time.time - debutRemplissage[d]);

            if (restant > 0f)
            {
                texte.text = restant.ToString("0.0") + "s";
                texte.color = Color.Lerp(new Color(1f, 0.35f, 0.2f), new Color(1f, 0.9f, 0.2f), 1f - restant / d.delai);
            }
            else if (texte.text != "OK !")
            {
                texte.text = "OK !";
                texte.color = new Color(0.3f, 1f, 0.3f);
                EffetPop.Sur(texte.transform, 0.6f);
                Sons.Jouer("pret", 0.7f);
            }

            if (Camera.main != null)
                texte.transform.rotation = Camera.main.transform.rotation;
        }
    }

    TextMeshPro CreerTexteDistrib(Distributeur d)
    {
        GameObject go = new GameObject("CompteARebours");
        go.transform.position = d.pointPose.position + Vector3.up * 1.2f;

        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.fontSize = 5;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.outlineWidth = 0.2f;
        t.outlineColor = Color.black;
        return t;
    }
}

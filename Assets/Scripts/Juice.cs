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
    Dictionary<Distributeur, Transform> barres = new Dictionary<Distributeur, Transform>();
    HashSet<Distributeur> prets = new HashSet<Distributeur>();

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

    // ---------- Distributeurs : barre qui se remplit au-dessus du gobelet ----------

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
                barres[d] = CreerBarre(d);
                Sons.Jouer("remplissage", 0.5f);
            }

            // Le gobelet a été repris
            if (!occupe && debutRemplissage.ContainsKey(d))
            {
                debutRemplissage.Remove(d);
                prets.Remove(d);
                if (barres[d] != null)
                    Destroy(barres[d].gameObject);
                barres.Remove(d);
                continue;
            }

            if (!occupe)
                continue;

            Transform barre = barres[d];
            Transform remplissage = barre.Find("Remplissage");

            float progres = Mathf.Clamp01((Time.time - debutRemplissage[d]) / d.delai);

            // La barre grandit depuis la gauche
            remplissage.localScale = new Vector3(progres, 0.7f, 1.2f);
            remplissage.localPosition = new Vector3(-(1f - progres) / 2f, 0f, -0.1f);

            Renderer rend = remplissage.GetComponent<Renderer>();
            if (progres < 1f)
            {
                rend.material.color = Color.Lerp(new Color(1f, 0.35f, 0.2f), new Color(1f, 0.9f, 0.2f), progres);
            }
            else if (!prets.Contains(d))
            {
                prets.Add(d);
                rend.material.color = new Color(0.3f, 1f, 0.3f);
                EffetPop.Sur(barre, 0.4f);
                Sons.Jouer("pret", 0.7f);
            }

            if (Camera.main != null)
                barre.rotation = Camera.main.transform.rotation;
        }
    }

    Transform CreerBarre(Distributeur d)
    {
        GameObject barre = new GameObject("BarreRemplissage");
        barre.transform.position = d.pointPose.position + Vector3.up * 1.2f;
        barre.transform.localScale = new Vector3(1f, 0.2f, 0.05f);

        GameObject fond = CreerMorceau("Fond", barre.transform, new Color(0.15f, 0.15f, 0.15f));
        fond.transform.localScale = Vector3.one;

        CreerMorceau("Remplissage", barre.transform, new Color(1f, 0.35f, 0.2f));

        return barre.transform;
    }

    GameObject CreerMorceau(string nom, Transform parent, Color couleur)
    {
        GameObject morceau = GameObject.CreatePrimitive(PrimitiveType.Cube);
        morceau.name = nom;
        Destroy(morceau.GetComponent<Collider>()); // ne doit pas gêner le joueur
        morceau.transform.SetParent(parent, false);

        Renderer rend = morceau.GetComponent<Renderer>();
        rend.material.color = couleur;
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return morceau;
    }
}

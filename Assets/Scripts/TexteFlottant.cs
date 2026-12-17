using TMPro;
using UnityEngine;

// Un petit texte dans le monde ("+15$") qui monte puis disparaît.
public class TexteFlottant : MonoBehaviour
{
    TextMeshPro texte;
    float vie = 1f;
    float temps = 0f;

    public static void Creer(string message, Vector3 position, Color couleur)
    {
        GameObject go = new GameObject("TexteFlottant");
        go.transform.position = position;

        TextMeshPro t = go.AddComponent<TextMeshPro>();
        t.text = message;
        t.fontSize = 6;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        t.color = couleur;
        t.outlineWidth = 0.2f;
        t.outlineColor = Color.black;

        go.AddComponent<TexteFlottant>().texte = t;
    }

    void Update()
    {
        temps += Time.deltaTime;

        transform.position += Vector3.up * 1.5f * Time.deltaTime;

        if (Camera.main != null)
            transform.rotation = Camera.main.transform.rotation;

        Color c = texte.color;
        c.a = 1f - temps / vie;
        texte.color = c;

        if (temps >= vie)
            Destroy(gameObject);
    }
}

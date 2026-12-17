using UnityEngine;

// Joue un son rangé dans Assets/Resources/Sons/ (par son nom de fichier, sans extension).
// Si le son n'existe pas, il ne se passe rien.
public class Sons : MonoBehaviour
{
    public static void Jouer(string nom, float volume)
    {
        AudioClip clip = Resources.Load<AudioClip>("Sons/" + nom);
        if (clip == null)
            return;

        GameObject go = new GameObject("Son " + nom);
        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.pitch = Random.Range(0.92f, 1.08f); // petite variation pour que ça ne sonne pas répétitif
        source.Play();

        Destroy(go, clip.length / source.pitch + 0.1f);
    }
}

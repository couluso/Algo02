using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public GameObject winScreen;
    public GameObject looseScreen;
    public TextMeshProUGUI scoreText;
    private void Start()
    {
        scoreText.text = Mathf.RoundToInt(GameManager.scoreFinal).ToString() + "$";
        if(GameManager.scoreFinal <= 1700)
        {
            winScreen.SetActive(false);
            looseScreen.SetActive(true);

        }
        else
        {
            winScreen.SetActive(true);
            looseScreen.SetActive(false);
        }
    }
}

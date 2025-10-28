using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public TextMeshProUGUI textoPontos;
    public GameObject painelGameOver;
    public TextMeshProUGUI textoPontosFinal;
    public TextMeshProUGUI textoRecorde;

    private int pontos = 0;
    private int recorde = 0;
    private bool jogoAcabou = false;

    void Awake()
    {
        if (instance == null)
            instance = this;
    }

    void Start()
    {
        recorde = PlayerPrefs.GetInt("Recorde", 0);

        if (painelGameOver != null)
            painelGameOver.SetActive(false);

        AtualizarPontos();
    }

    public void AdicionarPonto()
    {
        if (jogoAcabou) return;

        pontos++;
        AtualizarPontos();
    }

    void AtualizarPontos()
    {
        if (textoPontos != null)
            textoPontos.text = pontos.ToString();
    }

    public void GameOver()
    {
        Debug.Log("GameOver chamado!");

        if (jogoAcabou)
            return;

        jogoAcabou = true;

        if (pontos > recorde)
        {
            recorde = pontos;
            PlayerPrefs.SetInt("Recorde", recorde);
            PlayerPrefs.Save();
        }

        if (textoPontosFinal != null)
            textoPontosFinal.text = "Pontos: " + pontos;

        if (textoRecorde != null)
            textoRecorde.text = "Recorde: " + recorde;

        Debug.Log("Painel Game Over é null? " + (painelGameOver == null));  // ← ADICIONE

        if (painelGameOver != null)
        {
            Debug.Log("Ativando painel...");  // ← ADICIONE
            painelGameOver.SetActive(true);
            Debug.Log("Painel ativado!");  // ← ADICIONE
        }

        Time.timeScale = 0f;
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
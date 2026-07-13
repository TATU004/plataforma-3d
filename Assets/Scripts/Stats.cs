using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Stats : MonoBehaviour
{
    public int monedas = 0;
    public int monedasParaGanar = 8;

    [Header("TextUI")]
    public TextMeshProUGUI monedastxt;

    [Header("Paneles de Menú")]
    public GameObject panelVictoria;
    private bool juegoTerminado = false;

    private void Start()
    {
        if (panelVictoria != null) panelVictoria.SetActive(false);
    }

    private void Update()
    {
        monedastxt.text = "MONEDAS: " + monedas.ToString() + " / " + monedasParaGanar.ToString();

        if (monedas >= monedasParaGanar && !juegoTerminado)
        {
            GanarPartida();
        }
    }

    private void GanarPartida()
    {
        juegoTerminado = true;
        if (panelVictoria != null) panelVictoria.SetActive(true); 
        Time.timeScale = 0f; 
    }


    public void BotonReintentar()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
    }

    public void BotonSalir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); 
    }
}
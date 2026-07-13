using UnityEngine;
using TMPro;
public class Stats : MonoBehaviour
{
    public int monedas = 0;
    public int vidas = 10;

    [Header("TextUI")]
    public TextMeshProUGUI monedastxt;
    private void Update()
    {
        monedastxt.text = "MONEDAS: " + monedas.ToString();
    }
}   

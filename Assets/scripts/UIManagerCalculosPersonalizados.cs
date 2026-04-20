using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManagerCalculosPersonalizados : MonoBehaviour
{
    public TMP_InputField input_Num1;
    public TMP_InputField input_Num2;
    public TextMeshProUGUI txt_ResultadoSuma;
    public TextMeshProUGUI txt_ResultadoResta;
    public TextMeshProUGUI txt_ResultadoMultiplicacion;
    public TextMeshProUGUI txt_ResultadoDivision;
    float num1;
    float num2;

    // Start is called before the first frame update
    void Start()
    {
        txt_ResultadoSuma.gameObject.SetActive(false);
        txt_ResultadoResta.gameObject.SetActive(false);
        txt_ResultadoMultiplicacion.gameObject.SetActive(false);
        txt_ResultadoDivision.gameObject.SetActive(false);
    }

    public void ShowOperationsResults()
    {
        num1 = float.Parse(input_Num1.text);
        num2 = float.Parse(input_Num2.text);

        txt_ResultadoSuma.gameObject.SetActive(true);
        txt_ResultadoResta.gameObject.SetActive(true);
        txt_ResultadoMultiplicacion.gameObject.SetActive(true);
        txt_ResultadoDivision.gameObject.SetActive(true);

        txt_ResultadoSuma.text = "El resultado de la suma entre " + num1 + " y " + num2 + " es " + (num1 + num2).ToString();
        txt_ResultadoResta.text = "El resultado de la resta entre " + num1 + " y " + num2 + " es " + (num1 - num2).ToString();
        txt_ResultadoMultiplicacion.text = "El resultado de la multiplicacion entre " + num1 + " y " + num2 + " es " + (num1 * num2).ToString();
        txt_ResultadoDivision.text = "El resultado de la division entre " + num1 + " y " + num2 + " es " + (num1 / num2).ToString();
    }
}

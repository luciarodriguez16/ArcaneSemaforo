using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ControlSemaforo : MonoBehaviour
{
    [Header("Luces del semáforo")]
    public Image luzArriba;
    public Image luzMedio;
    public Image luzAbajo;

    [Header("Texto de estado")]
    public TMP_Text textoEstado;

    [Header("Colores")]
    public Color colorApagado = new Color(0.3f, 0.3f, 0.3f);
    public Color colorRojo = Color.red;
    public Color colorAmbar = new Color(1f, 0.75f, 0f);
    public Color colorVerde = Color.green;

    [Header("Modo automático")]
    public float tiempoVerde = 4f;
    public float tiempoAmbar = 1.5f;
    public float tiempoRojo = 4f;
    public TMP_Text textoBotonAuto;

    // Guarda el ciclo automático mientras está funcionando
    private Coroutine cicloAuto;

    // Se ejecuta una vez al empezar la escena
    void Start()
    {
        ApagarTodas();
        textoEstado.text = "Semáforo apagado";
    }

    // Pone las tres luces en gris
    void ApagarTodas()
    {
        luzArriba.color = colorApagado;
        luzMedio.color = colorApagado;
        luzAbajo.color = colorApagado;
    }

    // Para los botones manuales: primero para el automático
    public void EncenderLuz(int numeroLuz)
    {
        PararAuto();
        PonerLuz(numeroLuz);
    }

    // Enciende una luz: 0 = roja, 1 = ámbar, 2 = verde
    void PonerLuz(int numeroLuz)
    {
        ApagarTodas();

        if (numeroLuz == 0)
        {
            luzArriba.color = colorRojo;
            textoEstado.text = "ROJO";
        }
        else if (numeroLuz == 1)
        {
            luzMedio.color = colorAmbar;
            textoEstado.text = "ÁMBAR";
        }
        else if (numeroLuz == 2)
        {
            luzAbajo.color = colorVerde;
            textoEstado.text = "VERDE";
        }

        Debug.Log("Luz encendida: " + numeroLuz);
    }

    // El botón AUTO llama a esta función
    public void CambiarModoAuto()
    {
        if (cicloAuto == null)
        {
            // No estaba funcionando: lo arrancamos
            cicloAuto = StartCoroutine(CicloAutomatico());
            textoBotonAuto.text = "PARAR";
        }
        else
        {
            // Ya estaba funcionando: lo paramos
            PararAuto();
        }
    }

    // Detiene el modo automático si está en marcha
    void PararAuto()
    {
        if (cicloAuto != null)
        {
            StopCoroutine(cicloAuto);
            cicloAuto = null;
            textoBotonAuto.text = "AUTO";
        }
    }

    // Corrutina que cambia las luces sola: verde, ámbar, rojo
    IEnumerator CicloAutomatico()
    {
        while (true)
        {
            PonerLuz(2);
            yield return new WaitForSeconds(tiempoVerde);

            PonerLuz(1);
            yield return new WaitForSeconds(tiempoAmbar);

            PonerLuz(0);
            yield return new WaitForSeconds(tiempoRojo);
        }
    }
}
    

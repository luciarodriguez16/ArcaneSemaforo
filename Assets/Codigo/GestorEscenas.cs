using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorEscenas : MonoBehaviour
{
    // Carga la escena cuyo nombre le pasemos desde el botón
    public void IrAEscena(string nombreEscena)
    {
        Time.timeScale = 1f;
        Debug.Log("Cargando la escena: " + nombreEscena);
        SceneManager.LoadScene(nombreEscena);
    }
}
using UnityEngine;

public class MenuPausa : MonoBehaviour
{
    public GameObject panelMenu;

    // Al empezar, el menú está cerrado
    void Start()
    {
        panelMenu.SetActive(false);
    }

    // Si está cerrado lo abre, y si está abierto lo cierra
    public void AbrirCerrarMenu()
    {
        bool abrir = !panelMenu.activeSelf;
        panelMenu.SetActive(abrir);

        // Con el menú abierto el tiempo se para
        if (abrir)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }
    }

    // Cierra el juego (solo funciona en el juego exportado)
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego");
        Application.Quit();
    }
}
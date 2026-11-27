using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    public GameObject optionsPanel;

    // 0 = Primer personaje, 1 = Segundo, 2 = Tercero, 3 = Cuarto
    private int personajeSeleccionado = 0;

    // Esta función la llamarán tus botones de personaje
    public void SeleccionarPersonaje(int indicePersonaje)
    {
        personajeSeleccionado = indicePersonaje;
        Debug.Log("Personaje seleccionado: " + personajeSeleccionado);
    }

    public void PlayGame()
    {
        // Guardamos la elección para leerla en GameScene
        PlayerPrefs.SetInt("PersonajeElegido", personajeSeleccionado);
        PlayerPrefs.Save();

        SceneManager.LoadScene("GameScene");
    }

    public void ExitGame()
    {
        Application.Quit();
        Debug.Log("Saliendo del juego...");
    }
}
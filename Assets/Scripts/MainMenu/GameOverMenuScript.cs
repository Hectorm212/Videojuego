using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Si usas TextMeshPro. Quita esta línea si usas UI Text normal.

public class GameOverMenuScript : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject optionsPanel;

    [Header("Texto que parpadea")]
    public CanvasGroup textoParpadeante;      // Asigna aquí el CanvasGroup del texto "Presiona ENTER..."
    // Si no usas CanvasGroup, puedes usar:
    // public GameObject textoParpadeante;    // y alternar SetActive

    [Header("Textos de los botones")]
    public TMP_Text[] textosBotones = new TMP_Text[2];

    [Header("Configuración de parpadeo")]
    [Tooltip("Intervalo en segundos entre cada cambio de visibilidad (parpadeo lento = 0.8 - 1.2)")]
    public float intervaloParpadeo = 1.0f;

    private float temporizadorParpadeo = 0f;
    private bool parpadeoVisible = true;

    private void Start()
    {
        // Aseguramos que el texto empiece visible
        if (textoParpadeante != null)
            textoParpadeante.alpha = 1f;

        EstablecerVisibilidadTextosBotones(true);
    }

    private void Update()
    {
        // 🔹 Volver al Nivel 1 al presionar ENTER
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            RestartGame();
        }

        // 🔹 Parpadeo lento del texto
        ActualizarParpadeo();
    }

    private void ActualizarParpadeo()
    {
        if (textoParpadeante == null && (textosBotones == null || textosBotones.Length == 0))
            return;

        temporizadorParpadeo += Time.deltaTime;

        if (temporizadorParpadeo >= intervaloParpadeo)
        {
            temporizadorParpadeo = 0f;
            parpadeoVisible = !parpadeoVisible;

            // Opción A: con CanvasGroup (recomendado, sin desactivar el objeto)
            if (textoParpadeante != null)
                textoParpadeante.alpha = parpadeoVisible ? 1f : 0f;

            EstablecerVisibilidadTextosBotones(parpadeoVisible);

            // Opción B: si usas GameObject en lugar de CanvasGroup
            // textoParpadeante.SetActive(parpadeoVisible);
        }
    }

    private void EstablecerVisibilidadTextosBotones(bool visible)
    {
        foreach (TMP_Text textoBoton in textosBotones)
        {
            if (textoBoton != null)
                textoBoton.alpha = visible ? 1f : 0f;
        }
    }

    public void RestartGame()
    {
        // El GameManager sobrevive al cambio de escena, así que hay que
        // restablecer sus datos antes de volver a cargar el primer nivel.
        if (GameManager.Instance != null)
            GameManager.Instance.ResetGameData(3);

        SceneManager.LoadScene("Nivel1");
        Debug.Log("Reiniciando el juego nivel 1...");
    }

    public void ReturnMenu()
    {
        SceneManager.LoadScene("Menu");
        Debug.Log("Regresando al menú principal...");
    }
}
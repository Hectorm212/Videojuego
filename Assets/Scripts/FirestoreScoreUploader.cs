using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class FirestoreScoreUploader : MonoBehaviour
{
    [Header("Configuración de Firestore")]
    [Tooltip("Ejemplo: mi-proyecto-id")]
    [SerializeField] private string projectId = "TU_PROJECT_ID";
    [SerializeField] private string collectionName = "scores";
    [Tooltip("Opcional: si usas Web API Key en URLs o reglas públicas")]
    [SerializeField] private string apiKey = "";

    [Header("UI para el nombre del jugador")]
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_Text statusText; // Opcional: muestra "Enviando..." o "¡Guardado!"

    private bool isSending = false;

    public void SendScore()
    {
        if (isSending) return;

        if (GameManager.Instance == null)
        {
            SetStatus("No se encontró GameManager.");
            return;
        }

        string playerName = playerNameInput != null ? playerNameInput.text.Trim() : "";
        if (string.IsNullOrEmpty(playerName))
        {
            playerName = "Jugador";
        }

        int lives = GameManager.Instance.lives;
        int coins = GameManager.Instance.coins;
        float elapsedTime = GameManager.Instance.elapsedTime;

        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        string formattedTime = string.Format("{0:00}:{1:00}", minutes, seconds);

        StartCoroutine(PostScoreCoroutine(playerName, lives, coins, elapsedTime, formattedTime));
    }

    private IEnumerator PostScoreCoroutine(string playerName, int lives, int coins, float elapsedTime, string formattedTime)
    {
        isSending = true;
        SetStatus("Enviando puntuación...");

        string url = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents/{collectionName}";
        if (!string.IsNullOrEmpty(apiKey))
        {
            url += $"?key={apiKey}";
        }

        // Formato REST de Firestore
        string jsonPayload = BuildFirestoreJson(playerName, lives, coins, elapsedTime, formattedTime);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            isSending = false;

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Score enviado a Firestore correctamente.");
                SetStatus("¡Score guardado!");
            }
            else
            {
                Debug.LogError($"Error al enviar a Firestore: {request.error} | {request.downloadHandler.text}");
                SetStatus("Error al guardar score.");
            }
        }
    }

    private string EscapeJson(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        return value.Replace("\\", "\\\\").Replace("\"", "\\\"");
    }

    private string BuildFirestoreJson(string playerName, int lives, int coins, float elapsedTime, string formattedTime)
    {
        string safeName = EscapeJson(playerName);
        string safeTime = EscapeJson(formattedTime);
        string timeInvariant = elapsedTime.ToString(System.Globalization.CultureInfo.InvariantCulture);
        string timestamp = DateTime.UtcNow.ToString("o");

        return "{"
            + "\"fields\": {"
            + $"\"playerName\": {{ \"stringValue\": \"{safeName}\" }},"
            + $"\"lives\": {{ \"integerValue\": \"{lives}\" }},"
            + $"\"coins\": {{ \"integerValue\": \"{coins}\" }},"
            + $"\"elapsedTime\": {{ \"doubleValue\": {timeInvariant} }},"
            + $"\"formattedTime\": {{ \"stringValue\": \"{safeTime}\" }},"
            + $"\"createdAt\": {{ \"timestampValue\": \"{timestamp}\" }}"
            + "}"
            + "}";
    }

    private void SetStatus(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
    }
}
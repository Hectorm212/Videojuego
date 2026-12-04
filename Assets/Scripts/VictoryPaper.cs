using UnityEngine;

public class VictoryPaper : MonoBehaviour
{
    [Header("UI de Victoria")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private bool pauseTimeOnWin = true;

    private bool collected = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected) return;

        PlayerScript player = other.GetComponentInParent<PlayerScript>();
        if (player != null || other.CompareTag("Player"))
        {
            collected = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.StopTimer();
            }

            // Si no está asignado en el Inspector, lo busca en la escena (incluso si está desactivado)
            if (victoryPanel == null)
            {
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas != null)
                {
                    Transform panelTransform = canvas.transform.Find("VictoryPanel");
                    if (panelTransform != null)
                    {
                        victoryPanel = panelTransform.gameObject;
                    }
                }
            }

            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }
            else
            {
                Debug.LogWarning("No se encontró VictoryPanel dentro del Canvas.");
            }

            if (pauseTimeOnWin)
            {
                Time.timeScale = 0f;
            }

            Destroy(gameObject);
        }
    }
}
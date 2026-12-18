using UnityEngine;

public class TriggerCanvas : MonoBehaviour
{
    [Header("Настройки Canvas")]
    public Canvas targetCanvas;  // Canvas, который нужно показать при касании триггера (назначьте в инспекторе)

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в триггер вошел игрок (по тегу "Player" — назначьте тег игроку в инспекторе)
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок коснулся триггера! Показываем Canvas.");
            
            // Показываем Canvas (активируем его)
            if (targetCanvas != null)
            {
                targetCanvas.gameObject.SetActive(true);
            }
            else
            {
                Debug.LogWarning("targetCanvas не назначен! Назначьте Canvas в инспекторе.");
            }
        }
    }
}


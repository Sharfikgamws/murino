using UnityEngine;
using UnityEngine.UI; // Для Button
using System.Collections; // Для Coroutine

public class CanvasSwitcher : MonoBehaviour
{
    [Header("Canvas'ы")]
    [SerializeField] private GameObject currentCanvas; // Canvas, который нужно скрыть
    [SerializeField] private GameObject targetCanvas; // Canvas, который нужно включить

    [Header("Игрок и управление")]
    [SerializeField] private GameObject player; // GameObject игрока
    [SerializeField] private MonoBehaviour playerMovementScript; // Скрипт движения игрока (например, PlayerMovement)
    [SerializeField] private Vector3 teleportPosition; // Координаты для телепортации (X, Y, Z)

    [Header("Параметры повторных попыток телепорта")]
    [SerializeField] private int maxTeleportAttempts = 50; // Максимальное количество попыток телепорта
    [SerializeField] private float teleportTolerance = 0.1f; // Допустимая погрешность расстояния (в юнитах) для успеха телепорта
    [SerializeField] private float delayBetweenAttempts = 0.05f; // Задержка между попытками (в секундах)

    // Метод, вызываемый при нажатии кнопки
    public void SwitchCanvasAndTeleport()
    {
        // Разблокируем курсор (делаем его видимым и не заблокированным)
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
        // Выключаем управление игрока
        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        // Запускаем корутину для телепорта с повторными попытками
        StartCoroutine(PerformTeleportWithRetry());
    }

    // Корутина для телепорта с повторными попытками
    private IEnumerator PerformTeleportWithRetry()
    {
        if (player == null)
        {
            Debug.LogError("Player GameObject не назначен!");
            yield break;
        }

        for (int attempt = 0; attempt < maxTeleportAttempts; attempt++)
        {
            // Устанавливаем позицию
            player.transform.position = teleportPosition;

            // Проверяем, успешно ли телепортировался (расстояние до целевой позиции меньше tolerance)
            float distance = Vector3.Distance(player.transform.position, teleportPosition);
            if (distance <= teleportTolerance)
            {
                // Телепорт успешен
                Debug.Log($"Телепорт успешен на попытке {attempt + 1}");
                
                // Включаем управление игрока
                if (playerMovementScript != null)
                    playerMovementScript.enabled = true;

                // Скрываем текущий Canvas
                if (currentCanvas != null)
                    currentCanvas.SetActive(false);

                // Включаем целевой Canvas
                if (targetCanvas != null)
                    targetCanvas.SetActive(true);

                yield break;  // Выходим из корутины
            }
            else
            {
                // Телепорт не удался, ждем перед следующей попыткой
                Debug.LogWarning($"Попытка {attempt + 1} не удалась. Расстояние: {distance}. Повтор через {delayBetweenAttempts} сек.");
                yield return new WaitForSeconds(delayBetweenAttempts);
            }
        }

        // Если все попытки исчерпаны
        Debug.LogError($"Не удалось телепортировать после {maxTeleportAttempts} попыток. Текущая позиция: {player.transform.position}");

        // Все равно включаем управление, чтобы игрок не застрял
        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        // Скрываем текущий Canvas и включаем целевой, даже если телепорт провалился
        if (currentCanvas != null)
            currentCanvas.SetActive(false);
        if (targetCanvas != null)
            targetCanvas.SetActive(true);
    }
}



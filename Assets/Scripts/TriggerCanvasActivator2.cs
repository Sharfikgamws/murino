using UnityEngine;
using UnityEngine.UI;  // Для работы с Button
using System.Collections; // Для Coroutine

public class TriggerCanvasActivator2 : MonoBehaviour
{
    public Canvas targetCanvas;
    public GameObject trigger;  // Если нужно, но обычно скрипт на самом триггере

    // Новые поля для перемещения объекта
    public GameObject objectToMove;  // Объект, который нужно переместить
    public Vector3 targetPosition;    // Координаты, куда переместить объект

    // Поле для скрипта движения игрока (назначьте в Inspector)
    public MonoBehaviour movementScript;  // Ссылка на скрипт движения (например, PlayerController)

    [Header("Параметры телепорта с повторными попытками")]
    [SerializeField] private int maxTeleportAttempts = 50; // Максимальное количество попыток телепорта
    [SerializeField] private float teleportTolerance = 0.1f; // Допустимая погрешность расстояния (в юнитах) для успеха телепорта
    [SerializeField] private float delayBetweenAttempts = 0.05f; // Задержка между попытками (в секундах)

    // Активация при входе в 3D триггер, если это игрок
    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, коснулся ли игрок триггера (предполагаем, что игрок имеет тег "Player")
        if (other.CompareTag("Player"))
        {
            if (targetCanvas != null)
            {
                targetCanvas.gameObject.SetActive(true);
                // Делаем курсор видимым и разблокируем его, чтобы он не пропадал после нажатия на экран
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }

            // Отключаем скрипт движения игрока при входе в триггер
            if (movementScript != null)
            {
                movementScript.enabled = false;
            }
        }
    }

    // Активация при выходе из 3D триггера, если это игрок
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Включаем скрипт движения игрока при выходе из триггера (на случай, если телепортация не произошла)
            if (movementScript != null)
            {
                movementScript.enabled = true;
            }
        }
    }

    // Метод для кнопки: перемещает объект и скрывает Canvas
    public void MoveObjectAndHideCanvas()
    {
        if (objectToMove != null)
        {
            // Отключаем скрипт движения перед телепортацией (на всякий случай, если он был включён)
            if (movementScript != null)
            {
                movementScript.enabled = false;
            }

            // Запускаем корутину для телепорта с повторными попытками
            StartCoroutine(PerformTeleportWithRetry());
        }
        else
        {
            // Если objectToMove не назначен, просто скрываем Canvas
            if (targetCanvas != null)
            {
                targetCanvas.gameObject.SetActive(false);
            }
        }
    }

    // Корутина для телепорта с повторными попытками
    private IEnumerator PerformTeleportWithRetry()
    {
        if (objectToMove == null)
        {
            Debug.LogError("ObjectToMove не назначен!");
            // Fallback: включаем управление и скрываем Canvas
            if (movementScript != null)
                movementScript.enabled = true;
            if (targetCanvas != null)
                targetCanvas.gameObject.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            yield break;
        }

        for (int attempt = 0; attempt < maxTeleportAttempts; attempt++)
        {
            // Устанавливаем позицию
            objectToMove.transform.position = targetPosition;

            // Проверяем, успешно ли телепортировался (расстояние до целевой позиции меньше или равно tolerance)
            float distance = Vector3.Distance(objectToMove.transform.position, targetPosition);
            if (distance <= teleportTolerance)
            {
                // Телепорт успешен
                Debug.Log($"Телепорт успешен на попытке {attempt + 1}");

                // Включаем скрипт движения после телепортации
                if (movementScript != null)
                {
                    movementScript.enabled = true;
                }

                // Скрываем Canvas
                if (targetCanvas != null)
                {
                    targetCanvas.gameObject.SetActive(false);
                }

                // Блокируем курсор обратно (предполагаем, что игра в FPS-режиме)
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                yield break; // Выходим из корутины
            }
            else
            {
                // Телепорт не удался, ждем перед следующей попыткой
                Debug.LogWarning($"Попытка {attempt + 1} не удалась. Расстояние: {distance}. Повтор через {delayBetweenAttempts} сек.");
                yield return new WaitForSeconds(delayBetweenAttempts);
            }
        }

        // Если все попытки исчерпаны
        Debug.LogError($"Не удалось телепортировать после {maxTeleportAttempts} попыток. Текущая позиция: {objectToMove.transform.position}");

        // Все равно включаем управление, чтобы игрок не застрял
        if (movementScript != null)
        {
            movementScript.enabled = true;
        }

        // Скрываем Canvas и блокируем курсор, даже если телепорт провалился
        if (targetCanvas != null)
        {
            targetCanvas.gameObject.SetActive(false);
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}





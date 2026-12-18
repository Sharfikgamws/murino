using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TeleportCommand : MonoBehaviour
{
    public TMP_InputField commandInput;
    public PlayerController PlayerController;
    public TextMeshProUGUI logOutput; 
    public MonoBehaviour playerMovement; 
    public List<Vector3> locationPoints;

    [Header("Настройки лога")]
    public int maxLines = 5; // Сколько строк текста показывать одновременно
    private Queue<string> logMessages = new Queue<string>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (!string.IsNullOrEmpty(commandInput.text))
            {
                ExecuteCommand(commandInput.text);
            }
        }
    }

    void AddLog(string message, Color color)
    {
        if (logOutput == null) return;

        // Форматируем текст цветом
        string hexColor = ColorUtility.ToHtmlStringRGB(color);
        string formattedMessage = $"<color=#{hexColor}>{message}</color>";

        // Добавляем в очередь
        logMessages.Enqueue(formattedMessage);

        // Если строк слишком много — удаляем самую старую (сверху)
        while (logMessages.Count > maxLines)
        {
            logMessages.Dequeue();
        }

        // Обновляем текст в UI (соединяем все строки из очереди через перенос строки)
        logOutput.text = string.Join("\n", logMessages);

        Debug.Log(message);
    }

    void ExecuteCommand(string input)
    {
        string rawInput = input.Trim();

        if (rawInput.StartsWith("/tp coordinate "))
        {
            string[] coords = rawInput.Substring(15).Trim().Split(' ');

            if (coords.Length == 3 &&
                float.TryParse(coords[0], out float x) &&
                float.TryParse(coords[1], out float y) &&
                float.TryParse(coords[2], out float z))
            {
                StartCoroutine(TeleportRoutine(new Vector3(x, y, z)));
                AddLog($"Телепорт на: {x} {y} {z}", Color.green);
            }
            else AddLog("Ошибка! Формат: /tp coordinate X Y Z", Color.red);
        }
        else if (rawInput.StartsWith("/tp locate "))
        {
            if (int.TryParse(rawInput.Substring(11).Trim(), out int index))
            {
                int actualIndex = index - 1;
                if (actualIndex >= 0 && actualIndex < locationPoints.Count)
                {
                    StartCoroutine(TeleportRoutine(locationPoints[actualIndex]));
                    AddLog($"Телепорт в локацию #{index}", Color.green);
                }
                else AddLog($"Локация #{index} не найдена!", Color.red);
            }
        }
        else if (rawInput.StartsWith("/help"))
        {
           AddLog("Команды: /tp locate (number), /tp coordinate (coordinate vector 3), /ch speed (number) /ch myltiofrun (number) /mycoordinate", Color.yellow);
        }
        else if (rawInput.StartsWith("/ch speed "))
        {
            string valuePart = rawInput.Substring(10).Trim();
            if (float.TryParse(valuePart, out float value))
            {
                AddLog($"Скорость изменена на: {value}", Color.cyan);
                PlayerController.moveSpeed = value;
            }
            else AddLog("Ошибка: введите число!", Color.red);
        }

                else if (rawInput.StartsWith("/ch myltiofrun "))
        {
            string valuePart = rawInput.Substring(15).Trim();
            if (float.TryParse(valuePart, out float value))
            {
                AddLog($"Скорость изменена на: {value}", Color.cyan);
                PlayerController.sprintMultiplier = value;
            }
            else AddLog("Ошибка: введите число!", Color.red);
        }

            else if (rawInput == "/mycoordinate")
        {
            {
                AddLog($"Игрок на координатах: {transform.position}", Color.yellow);
            }
        }







        else
        {
            AddLog("Неизвестная команда. Введите /help", Color.gray);
        }

        commandInput.text = "";
        commandInput.ActivateInputField();
    }

    IEnumerator TeleportRoutine(Vector3 targetPos)
    {
        if (playerMovement != null) playerMovement.enabled = false;
        transform.position = targetPos;
        yield return new WaitForSeconds(0.5f);
        if (playerMovement != null) playerMovement.enabled = true;
    }
}


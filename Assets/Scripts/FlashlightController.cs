using UnityEngine;

public class FlashlightController : MonoBehaviour
{
    private Light flashlight;

    void Start()
    {
        flashlight = GetComponent<Light>();
        flashlight.enabled = false; // Выключаем фонарик по умолчанию
    }

    void Update()
    {
        // Проверяем нажатие клавиши F для включения/выключения фонарика
        if (Input.GetKeyDown(KeyCode.F))
        {
            flashlight.enabled = !flashlight.enabled;
        }
    }
}


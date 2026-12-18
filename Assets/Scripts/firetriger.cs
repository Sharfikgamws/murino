using UnityEngine;
using System.Collections;

public class firetriger : MonoBehaviour 
{
    public FallDamage fallDamageScript; 
    public GameObject fireEffect;       
    public AudioSource damageSound;     // Перетащите сюда объект со звуком
    public AudioClip damageClip;        // ПЛАШКА ДЛЯ АУДИО-ФАЙЛА
    public float burnAfterExitTime = 5.0f; // Сколько секунд гореть после выхода

    private Coroutine damageRoutine;
    private bool isInside = false;

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player")) 
        {
            isInside = true;
            // Если игрок уже горел (догорал), перезапускаем цикл как основной
            if (damageRoutine == null)
            {
                damageRoutine = StartCoroutine(ApplyDamageOverTime());
            }
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.CompareTag("Player")) 
        {
            isInside = false;
            // Корутина сама остановится через пару секунд благодаря проверке внутри
        }
    }

    IEnumerator ApplyDamageOverTime() 
    {
        if (fireEffect != null) fireEffect.SetActive(true);

        float exitTimer = 0;

        // Цикл работает, пока игрок внутри ИЛИ пока не вышло время догорания
        while (isInside || exitTimer < burnAfterExitTime) 
        {
            // Наносим урон
            if (fallDamageScript != null)
            {
                fallDamageScript.hp -= 5;
            }

            // Играем звук из плашки через AudioSource
            if (damageSound != null && damageClip != null && !damageSound.isPlaying)
            {
                damageSound.PlayOneShot(damageClip);
            }

            // Если игрок вышел, начинаем отсчет таймера догорания
            if (!isInside)
            {
                exitTimer += 0.5f; // Увеличиваем таймер на шаг ожидания
            }
            else
            {
                exitTimer = 0; // Сбрасываем таймер, если игрок зашел обратно
            }

            yield return new WaitForSeconds(0.5f); // Интервал урона (полсекунды)
        }

        // Выключаем эффекты после завершения цикла
        if (fireEffect != null) fireEffect.SetActive(false);
        damageRoutine = null;
    }
}

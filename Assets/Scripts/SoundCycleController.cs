using UnityEngine;
using System.Collections;

public class SoundCycleController : MonoBehaviour
{
    [Header("Настройки звука")]
    [SerializeField] public AudioSource audioSource; // AudioSource, который будет управлять звуком
    [SerializeField] public float waitTimeBeforePlay = 15f; // Время ожидания перед воспроизведением (сек)
    [SerializeField] public float playDuration = 30f; // Длительность воспроизведения (сек)
    [Range(0, 100)]
    [SerializeField] public float chanceToPlay = 50f; // Вероятность воспроизведения, %
    [SerializeField] public Animator animation;

    private void Start()
    {
        StartCoroutine(SoundCycle());
    }

    private IEnumerator SoundCycle()
    {
        // Перед началом цикла делаем начальную задержку
        yield return new WaitForSeconds(waitTimeBeforePlay);

        while (true)
        {
            // Определяем, воспроизводить ли звук в этом цикле
            float randomValue = Random.Range(0f, 100f);

            if (randomValue >= chanceToPlay)
            {
                // Воспроизводим звук
                if (audioSource != null)
                {
                    audioSource.Play();
                }

                if (animation != null)
                {
                animation.enabled = true;   
                }

                // Ждем продолжительность воспроизведения
                yield return new WaitForSeconds(playDuration);

                // Останавливаем звук
                if (audioSource != null)
                {
                    audioSource.Stop();
                }
                 
                if (animation != null)
                {
                    animation.enabled = true;
                    
                }
            }

            // После каждого цикла (воспроизведения или пропуска) делаем задержку перед следующим
            yield return new WaitForSeconds(waitTimeBeforePlay);
        }
    }
}

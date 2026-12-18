using UnityEngine;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    [Header("Анимация Двери")]
    [SerializeField] private Animator doorAnimator;
    [SerializeField] private string openAnimationBool = "Door";

    [Header("Анимация Игрока")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private string playerAnimationBool = "IsInteracting";
    [SerializeField] private string playerAnimationBool2 = "IsInteracting2"; // Предположим разные имена
    [SerializeField] private string playerAnimationBool3 = "IsInteracting3";

    [Header("Управление игроком")]
    [SerializeField] private MonoBehaviour playerMovementScript;
    [SerializeField] private GameObject player;

    [Header("Настройки телепорта")]
    [SerializeField] private Vector3 teleportPosition;
    [SerializeField] private float animationDuration = 1f;
    [SerializeField] private int maxTeleportAttempts = 50;
    [SerializeField] private float teleportTolerance = 0.1f;
    [SerializeField] private float delayBetweenAttempts = 0.05f;

    [Header("UI и Объекты")]
    [SerializeField] private GameObject interactionCanvas;
    [SerializeField] private GameObject targetGameObject;

    private bool isPlayerInRange = false;
    private bool isInteracting = false;

    public TabScript tabnik; 
    public KeySelector1 KeySelector1; 


    private void Awake()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player");
        if (interactionCanvas != null) interactionCanvas.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
       
        if (other.CompareTag("Player") && !isInteracting)
        {
            isPlayerInRange = true;
            if (interactionCanvas != null) interactionCanvas.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (interactionCanvas != null) interactionCanvas.SetActive(false);
        }
    }
private void Update()
{
    // 1. Проверяем нажатие кнопки и нахождение игрока
    if (isPlayerInRange && !isInteracting && Input.GetKeyDown(interactKey))
    {
        // 2. Ваша проверка: скрипты не пустые и ключ совпадает с выбранным слотом
        if (tabnik.key == KeySelector1.currentSlot) 
        {
            StartCoroutine(InteractionSequence());
        }
        else
        {
            Debug.Log("Ключ не подходит или не выбран нужный слот!");
            // Тут можно добавить UI текст "Нужен другой ключ"
        }
    }
}


    // Вынес KeyCode для удобства, так как в Update он надежнее
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private void ResetAllAnimations()
    {
        if (playerAnimator == null) return;
        
        // Включаем, чтобы применить сброс
        playerAnimator.enabled = true;
        
        // Сбрасываем все используемые bool
        playerAnimator.SetBool(playerAnimationBool, false);
        playerAnimator.SetBool(playerAnimationBool2, false);
        playerAnimator.SetBool(playerAnimationBool3, false);
        
        // Сброс двери
        if (doorAnimator != null) doorAnimator.SetBool(openAnimationBool, false);
    }

    private IEnumerator InteractionSequence()
    {
        KeySelector1.keyObject.SetActive(false);
        if (tabnik.key == 1) {tabnik.but41 = 0;} else if (tabnik.key == 2) {tabnik.but81 = 0;}
        isInteracting = true;
        if (interactionCanvas != null) interactionCanvas.SetActive(false);

        // 1. Подготовка
        ResetAllAnimations();
        if (playerMovementScript != null) playerMovementScript.enabled = false;

        // 2. Начало анимации взаимодействия
        playerAnimator.SetBool(playerAnimationBool, true);
        
        // 3. Анимация двери
        if (doorAnimator != null) doorAnimator.SetBool(openAnimationBool, true);
        
        yield return new WaitForSeconds(animationDuration);

        // 4. Завершение анимации двери и выключение аниматора игрока для телепорта
        if (doorAnimator != null) doorAnimator.SetBool(openAnimationBool, false);
        playerAnimator.SetBool(playerAnimationBool, false);
        playerAnimator.enabled = false; 

        // 5. Телепортация (Цикл с попытками)
        for (int attempt = 0; attempt < maxTeleportAttempts; attempt++)
        {
            player.transform.position = teleportPosition;
            yield return null; 
            
            if (Vector3.Distance(player.transform.position, teleportPosition) <= teleportTolerance)
                break;

            yield return new WaitForSeconds(delayBetweenAttempts);
        }

        // 6. Логика FallDamage и деактивация объекта
        FallDamage fd = player.GetComponent<FallDamage>() ?? FindObjectOfType<FallDamage>();
        fd.hp -= Random.Range(30, 50);
        
        if (targetGameObject != null) targetGameObject.SetActive(false);

        // 7. Финальная анимация после телепорта (например, подъем или Idle)
        playerAnimator.enabled = true;
        playerAnimator.SetBool(playerAnimationBool3, true);
        playerAnimator.Play("Idle", 0, 0f);

        yield return new WaitForSeconds(3f);

        // 8. Полный сброс в исходное состояние
        ResetAllAnimations();
        if (playerMovementScript != null) playerMovementScript.enabled = true;
        
        // Важно: выключаем аниматор в конце, если ваша система передвижения управляет им сама
        // Если у вас стандартный контроллер, лучше оставить enabled = true всегда.
        playerAnimator.enabled = false; 
        
        isInteracting = false;
    }
}


using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class MenuS : MonoBehaviour
{
    [Header("Анимации и Движение")]
    public Animator playerAnimator;
    public MonoBehaviour movementScript;  
    public MonoBehaviour movementScript2;  

    [Header("Интерфейс (Canvas)")]
    public Canvas canwalsok; 
    public Canvas targetCanvas;  
    public GameObject targetGameObject; 
    public GameObject dieCanvas1; 
    public GameObject dieCanvas2; 
    public GameObject dieCanvas3;

    [Header("Текст и Кнопки")]
    public Button button;  
    public TextMeshProUGUI text;
    public TextMeshProUGUI Dialogtext;
    public TextMeshProUGUI Dialogtextbutton;
    public TextMeshProUGUI Dialogtextpodskazka;

    [Header("Состояния")]
    public bool a = false;
    public bool b = true;
    public bool dialog = true;
    
    private int dialogStep = 0; // Счетчик шагов диалога

    private void Update()
    {
        // Проверка активных экранов смерти
        bool anyCanvasActive = dieCanvas1.activeSelf || dieCanvas2.activeSelf || dieCanvas3.activeSelf;

        if (anyCanvasActive)
        {
            button.interactable = false;
            text.color = Color.gray;
        }
        else
        {
            button.interactable = true;
            text.color = Color.black;
        }
    }

    private void Start()
    {
        movementScript2.enabled = false;
        if (targetCanvas != null && targetGameObject != null)
        {
            targetGameObject.SetActive(!targetCanvas.gameObject.activeSelf);
        }
    }

    private IEnumerator WaitAndContinue()
    {
        playerAnimator.enabled = true;
        yield return new WaitForSeconds(2f);
        Debug.Log("Прошло 2 секунды");
        playerAnimator.enabled = false;
    }

    public void HideCanvasAndEnableControl()
    {
        if (Time.timeScale == 0f)
{
    Time.timeScale = 1f;
}

        targetCanvas.gameObject.SetActive(false);
        movementScript2.enabled = true;

        if (dialog == false && b == true)
        {
            StartCoroutine(WaitAndContinue());
            b = false;
        }

        if (dialog == true  && b == true)
        {
            b = false;
            StartCoroutine(WaitAndContinue());
            canwalsok.gameObject.SetActive(true);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            movementScript.enabled = false;
            
            // Начальная фраза
            Dialogtextpodskazka.text = "  ";
            Dialogtext.text = "[?] о, очнулся...";
            Dialogtextbutton.text = "[? - я] кто вы? где я?";
            a = true;
            dialogStep = 0; // Сброс шагов при открытии
        }
        else
        {
            canwalsok.gameObject.SetActive(false);
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            movementScript.enabled = true;
        }
        targetGameObject.SetActive(true);
    }

    public void ShowCanvasAndDisableControl()
    {
        targetCanvas.gameObject.SetActive(true); 
        movementScript.enabled = false;
        targetGameObject.SetActive(false);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        movementScript2.enabled = false;
    }

    // Метод, который висит на кнопке диалога
    public void click()
    {
        // Шаг 1: Ответ на "Кто вы?"
        if (a == true && dialogStep == 0)
        {
            Dialogtext.text = "[?] мы? если бы мы сами знали…. а находимся мы, похоже, на стройке. Ты сам это прекрасно видешь.";
            Dialogtextbutton.text = "[? - я] я увидел, что тебя зовут ч-1 на твоей карточке, почему ты врешь?";
            dialogStep = 1;
            return; // Выходим, чтобы не сработал следующий шаг за один клик
        }

        // Шаг 2: Ответ на вопрос про карточку
        if (dialogStep == 1)
        {
            Dialogtext.text = "[ч-1] потому что это не имя я это знаю. а какое моё настоящие имя я не знаю. судя по карточке ты наш бригадир Ч.";
            Dialogtextbutton.text = "[ч -я] я?";
            dialogStep = 2;
            return;
        }
                if (dialogStep == 2)
        {
            Dialogtext.text = "[ч-1] да да а кто ещё";
            Dialogtextbutton.text = "[ч –я] я тут не долго, а уже хочу сбежать почему вы не сбежали!";
            dialogStep = 3;
            return;
        }

                        if (dialogStep == 3)
        {
            Dialogtext.text = "[ч-1] ну там есть дверь открой если получится";
            Dialogtextbutton.text = "[ч –я] хорошо";
            Dialogtextpodskazka.text = "SISTEM Нажмите TAB чтобы увидеть инвентарь и перенесите ключ в руку (нажмите на клетку с ключом а потом на клетку руки и нажмите на 1 или 2 в зависимости от клетки руки)";
            dialogStep = 4;
            return;
        }

        // Шаг 3: Завершение диалога
        if (dialogStep == 4)
        {
            // Закрываем диалог и возвращаем управление
            canwalsok.gameObject.SetActive(false);
            movementScript.enabled = true;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
            dialog = false;
            a = false;
            dialogStep = 0; // Сбрасываем для следующего раза
        }
    }
}







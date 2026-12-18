using UnityEngine;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class triggerlift : MonoBehaviour 
{
    public GameObject player;
    public Transform teleportPoint;
    public Transform teleportPoint2;
    public MonoBehaviour playerControllerScript;
    public GameObject hintUI;
    public Button button;
    public TextMeshProUGUI text;
    
    private int liftwork = 0; // 0 - свободен, 1 - в процессе
    private bool isInside = false;

    private void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject == player) 
        {
            isInside = true;
            if (liftwork == 0) hintUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other) 
    {
        if (other.gameObject == player) 
        {
            isInside = false;
            hintUI.SetActive(false);
        }
    }

    private void Update() 
    {
        // Проверяем, что игрок внутри, нажал E и лифт не занят
        if (isInside && Input.GetKeyDown(KeyCode.E) && liftwork == 0) 
        {
            StartCoroutine(LiftProcess());
        }
    }

    IEnumerator LiftProcess() 
    {
        liftwork = 1;
        hintUI.SetActive(false);
        
        if (button != null) button.interactable = false;
        if (text != null) text.color = Color.gray;

        // Первый этап перемещения
        playerControllerScript.enabled = false;
        player.transform.position = teleportPoint.position;
        yield return new WaitForSeconds(0.5f);
        playerControllerScript.enabled = true;

        // Ожидание поездки
        yield return new WaitForSeconds(10f);

        // Второй этап перемещения
        playerControllerScript.enabled = false;
        player.transform.position = teleportPoint2.position;
        yield return new WaitForSeconds(0.5f);
        playerControllerScript.enabled = true;

        // Сброс состояний
        liftwork = 0;
        if (button != null) button.interactable = true;
        if (text != null) text.color = Color.black;
        
        // Если игрок всё ещё в триггере после перемещения, показать подсказку снова
        if (isInside) hintUI.SetActive(true);
    }
}





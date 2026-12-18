using UnityEngine;
using System.Collections;

public class podbor : MonoBehaviour 
{
    public GameObject player;
    public TabScript tabnik;
    public GameObject hintUI;
    public GameObject hintUI2;
    public GameObject gun;
    public GameObject trigger;

    private bool isInside = false;

    private void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject == player) 
        {
            isInside = true;
            hintUI.SetActive(true); 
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
        // Проверяем нажатие кнопки E, если игрок внутри триггера
        if (isInside && Input.GetKeyDown(KeyCode.E))
        {
            // Больше не используем StartCoroutine для LiftProcess, так как это обычный метод
            LiftProcess();
        }
    }

    private void LiftProcess()
    {

        if (tabnik.but11 == 0) { tabnik.but11 = 3;  }
        else if (tabnik.but21 == 0) { tabnik.but21 = 3;  }
        else if (tabnik.but31 == 0) { tabnik.but31 = 3;  }
        else if (tabnik.but51 == 0) { tabnik.but51 = 3;  }
        else if (tabnik.but61 == 0) { tabnik.but61 = 3;  }
        else if (tabnik.but71 == 0) { tabnik.but71 = 3; }
        // Если все слоты заняты
        else if (tabnik.but11 != 0 && tabnik.but21 != 0 && tabnik.but31 != 0 && 
                 tabnik.but51 != 0 && tabnik.but61 != 0 && tabnik.but71 != 0)   
        {
            if (!hintUI2.activeSelf) StartCoroutine(ShowHint()); return;
        }
        {
            hintUI.SetActive(false); 
            isInside = false;
            gun.SetActive(false);
            trigger.SetActive(false);
        }
    }


    private IEnumerator ShowHint()
    {
        hintUI2.SetActive(true);
        yield return new WaitForSeconds(5f);
        hintUI2.SetActive(false);
    }
}

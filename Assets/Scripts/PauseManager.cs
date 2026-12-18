using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public Canvas pauseCanvas;            
    public MonoBehaviour movementScript;  
    private bool eneb; 
    public MonoBehaviour cameraRotationScript;
    public MonoBehaviour Script; 
    public Canvas targetCanvas;         
    public Canvas additionalCanvas;       
    public GameObject targetGameObject; 
    public GameObject targetGameObject2;

    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Нажата клавиша E");
            if ((targetCanvas != null && targetCanvas.gameObject.activeSelf) || 
                (additionalCanvas != null && additionalCanvas.gameObject.activeSelf))
            {
                return;
            }

            TogglePause();
        }
    }

    private void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Debug.Log("Ставим паузу");
            Time.timeScale = 0f; 
            eneb = movementScript.enabled;
            movementScript.enabled = false;
            cameraRotationScript.enabled = false;
            pauseCanvas.gameObject.SetActive(true);
            targetGameObject.SetActive(false);
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            Script.enabled = false;
            targetGameObject2.SetActive(false);
        }
        else
        {
            Debug.Log("Возобновляем игру");
            Time.timeScale = 1f; 
            movementScript.enabled = eneb;
            cameraRotationScript.enabled = true;
            pauseCanvas.gameObject.SetActive(false);
            targetGameObject.SetActive(true);
            Script.enabled = true;
        }
    }

    public void ContinueGame()
    {
        Debug.Log("ContinueGame вызван");
        Script.enabled = true;
        if (isPaused)

        {
            TogglePause();
        }
    }

    public void Menu()
    {
        Debug.Log("BackToMenu вызван");
        Time.timeScale = 1f;
        movementScript.enabled = false;
        cameraRotationScript.enabled = true;
        pauseCanvas.gameObject.SetActive(false);
        targetCanvas.gameObject.SetActive(true);
        Invoke("ShowAndUnlockCursor", 0.01f);
         
    }
    private void ShowAndUnlockCursor()
    {
    if (movementScript.enabled == false)
    {   
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Debug.Log("Курсор виден");
    }
    else
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("Курсор скрыт");
    }
        

    }
}


using UnityEngine;

public class QuitGame : MonoBehaviour
{
    // Метод для выхода из игры
    public void Quit()
    {
        // Выход из игры (работает в билде)
        Application.Quit();

        // Для тестирования в редакторе Unity: выход из режима Play
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
        #endif
    }
}

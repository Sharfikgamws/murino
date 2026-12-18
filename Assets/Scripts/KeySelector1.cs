using UnityEngine;

public class KeySelector1 : MonoBehaviour 
{ 
    [Header("Ссылки")] 
    public TabScript tabnik; 
    public GameObject keyObject; 
    public GameObject fonaricObject; 

    [Header("Выбранный слот")] 
    public int currentSlot; // По умолчанию выбран 1 слот

    void Update() 
    { 
        // 1. Считываем данные из инвентаря
        int keyslot = tabnik.key;        // В каком слоте лежит ключ (например, 1)
        int inventorySlot = tabnik.fonarik; // В каком слоте лежит фонарик (например, 2)

        // 2. Управление выбором слота (общий для всех предметов)
        if (Input.GetKeyDown(KeyCode.Alpha1)) currentSlot = 1;
        if (Input.GetKeyDown(KeyCode.Alpha2)) currentSlot = 2;

        // 3. Логика КЛЮЧА
        // Ключ виден, если он вообще есть (не 0) И нажата кнопка его слота
        if (keyslot != 0 && currentSlot == keyslot)
        {
            keyObject.SetActive(true); 
        }
        else
        {
            keyObject.SetActive(false); 
        }

        // 4. Логика ФОНАРИКА
        // Фонарик виден, если он есть (не 0) И нажата кнопка его слота
        if (inventorySlot != 0 && currentSlot == inventorySlot)
        {
           fonaricObject.SetActive(true);  
        }
        else
        {
            fonaricObject.SetActive(false); 
        }

        
    } 
}




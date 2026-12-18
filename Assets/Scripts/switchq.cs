using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class switchq : MonoBehaviour
{
    
public Canvas Canvas2;           
public Canvas Canvas1;     
public GameObject objekt;  

    public void switchcanwals()
    {
       Canvas1.gameObject.SetActive(true);
       objekt.gameObject.SetActive(false);
       Cursor.visible = true;
       Cursor.lockState = CursorLockMode.None;
    }

}

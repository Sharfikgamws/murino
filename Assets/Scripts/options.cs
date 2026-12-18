using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class options : MonoBehaviour
{
    public GameObject myameObject;
    public Canvas myCanvas;

        private void Start()
    {
       myameObject.SetActive(false);
    }
    public void open()
    {
       myameObject.SetActive(true);
       myCanvas.enabled = false;
    }

        public void clouse()
    {
        myameObject.SetActive(false);
    }
}


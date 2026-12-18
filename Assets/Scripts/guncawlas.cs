using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class guncawlas : MonoBehaviour
{
    public GameObject gun;
    public GameObject canwals;
    public bool start;
    void Update()
    {
        start = gun.activeSelf;
        canwals.SetActive(start);
        
    }
}

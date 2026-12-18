using UnityEngine;

public class TabScript : MonoBehaviour
{
    public int fonarik = 1;
    public int key = 1;
    public int currentSlot2 = 1; // Текущий активный слот (1 или 2)
    public int potron = 21; // Общее количество патронов
    public GameObject canwals; 
    public GameObject img11; public GameObject img12; public GameObject img13; public GameObject img14;
    public GameObject img21; public GameObject img22; public GameObject img23; public GameObject img24;
    public GameObject img31; public GameObject img32; public GameObject img33; public GameObject img34;
    public GameObject img41; public GameObject img42; public GameObject img43; public GameObject img44;
    public GameObject img51; public GameObject img52; public GameObject img53; public GameObject img54;
    public GameObject img61; public GameObject img62; public GameObject img63; public GameObject img64;
    public GameObject img71; public GameObject img72; public GameObject img73; public GameObject img74;
    public GameObject img81; public GameObject img82; public GameObject img83; public GameObject img84;

    public int but11 = 0; public int but21 = 0; public int but31 = 0; public int but41 = 0;
    public int but51 = 0; public int but61 = 0; public int but71 = 0; public int but81 = 0;
    
    public int butclick = 0;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            canwals.SetActive(!canwals.activeSelf);

            if (canwals.activeSelf)
            {
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
            else
            {
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                if (butclick != 0)
                {  
                    if (but11 == 0)
                    {
                        but11 = butclick;
                    }
                    else if (but21 == 0)
                    {
                       but21 = butclick; 
                    } 
                    else if (but31 == 0)
                    {
                        but31 = butclick;
                    }
                    else if (but41 == 0)
                    {
                        but41 = butclick;
                    }
                    else if (but51 == 0)
                    {
                        but51 = butclick;
                    }
                    else if (but61 == 0)
                    {
                        but61 = butclick;
                    }
                    else if (but71 == 0)
                    {
                        but71 = butclick;
                    }
                    else if (but81 == 0)
                    {
                        but81 = butclick;
                    }
                    butclick = 0;
                }
            }
        }

        // Группа 1
        if (but11 == 0) { img11.SetActive(false); img12.SetActive(false); img13.SetActive(false); img14.SetActive(false); }
        if (but11 == 1) { img11.SetActive(true); img12.SetActive(false); img13.SetActive(false); img14.SetActive(false); }
        if (but11 == 2) { img12.SetActive(true); img11.SetActive(false); img13.SetActive(false); img14.SetActive(false); }
        if (but11 == 3) { img13.SetActive(true); img12.SetActive(false); img11.SetActive(false); img14.SetActive(false); }
        if (but11 == 4) { img14.SetActive(true); img12.SetActive(false); img13.SetActive(false); img11.SetActive(false); }

        // Группа 2
        if (but21 == 0) { img21.SetActive(false); img22.SetActive(false); img23.SetActive(false); img24.SetActive(false); }
        if (but21 == 1) { img21.SetActive(true); img22.SetActive(false); img23.SetActive(false); img24.SetActive(false); }
        if (but21 == 2) { img22.SetActive(true); img21.SetActive(false); img23.SetActive(false); img24.SetActive(false); }
        if (but21 == 3) { img23.SetActive(true); img22.SetActive(false); img21.SetActive(false); img24.SetActive(false); }
        if (but21 == 4) { img24.SetActive(true); img22.SetActive(false); img23.SetActive(false); img21.SetActive(false); }

        // Группа 3
        if (but31 == 0) { img31.SetActive(false); img32.SetActive(false); img33.SetActive(false); img34.SetActive(false); }
        if (but31 == 1) { img31.SetActive(true); img32.SetActive(false); img33.SetActive(false); img34.SetActive(false); }
        if (but31 == 2) { img32.SetActive(true); img31.SetActive(false); img33.SetActive(false); img34.SetActive(false); }
        if (but31 == 3) { img33.SetActive(true); img32.SetActive(false); img31.SetActive(false); img34.SetActive(false); }
        if (but31 == 4) { img34.SetActive(true); img32.SetActive(false); img33.SetActive(false); img31.SetActive(false); }

        // Группа 4
        if (but41 == 0) { img41.SetActive(false); img42.SetActive(false); img43.SetActive(false); img44.SetActive(false); }
        if (but41 == 1) { img41.SetActive(true); img42.SetActive(false); img43.SetActive(false); img44.SetActive(false); }
        if (but41 == 2) { img42.SetActive(true); img41.SetActive(false); img43.SetActive(false); img44.SetActive(false); }
        if (but41 == 3) { img43.SetActive(true); img42.SetActive(false); img41.SetActive(false); img44.SetActive(false); }
        if (but41 == 4) { img44.SetActive(true); img42.SetActive(false); img43.SetActive(false); img41.SetActive(false); }

        // Группа 5
        if (but51 == 0) { img51.SetActive(false); img52.SetActive(false); img53.SetActive(false); img54.SetActive(false); }
        if (but51 == 1) { img51.SetActive(true); img52.SetActive(false); img53.SetActive(false); img54.SetActive(false); }
        if (but51 == 2) { img52.SetActive(true); img51.SetActive(false); img53.SetActive(false); img54.SetActive(false); }
        if (but51 == 3) { img53.SetActive(true); img52.SetActive(false); img51.SetActive(false); img54.SetActive(false); }
        if (but51 == 4) { img54.SetActive(true); img52.SetActive(false); img53.SetActive(false); img51.SetActive(false); }

        // Группа 6
        if (but61 == 0) { img61.SetActive(false); img62.SetActive(false); img63.SetActive(false); img64.SetActive(false); }
        if (but61 == 1) { img61.SetActive(true); img62.SetActive(false); img63.SetActive(false); img64.SetActive(false); }
        if (but61 == 2) { img62.SetActive(true); img61.SetActive(false); img63.SetActive(false); img64.SetActive(false); }
        if (but61 == 3) { img63.SetActive(true); img62.SetActive(false); img61.SetActive(false); img64.SetActive(false); }
        if (but61 == 4) { img64.SetActive(true); img62.SetActive(false); img63.SetActive(false); img61.SetActive(false); }

        // Группа 7
        if (but71 == 0) { img71.SetActive(false); img72.SetActive(false); img73.SetActive(false); img74.SetActive(false); }
        if (but71 == 1) { img71.SetActive(true); img72.SetActive(false); img73.SetActive(false); img74.SetActive(false); }
        if (but71 == 2) { img72.SetActive(true); img71.SetActive(false); img73.SetActive(false); img74.SetActive(false); }
        if (but71 == 3) { img73.SetActive(true); img72.SetActive(false); img71.SetActive(false); img74.SetActive(false); }
        if (but71 == 4) { img74.SetActive(true); img72.SetActive(false); img73.SetActive(false); img71.SetActive(false); }

        // Группа 8
        if (but81 == 0) { img81.SetActive(false); img82.SetActive(false); img83.SetActive(false); img84.SetActive(false); }
        if (but81 == 1) { img81.SetActive(true); img82.SetActive(false); img83.SetActive(false); img84.SetActive(false); }
        if (but81 == 2) { img82.SetActive(true); img81.SetActive(false); img83.SetActive(false); img84.SetActive(false); }
        if (but81 == 3) { img83.SetActive(true); img82.SetActive(false); img81.SetActive(false); img84.SetActive(false); }
        if (but81 == 4) { img84.SetActive(true); img82.SetActive(false); img83.SetActive(false); img81.SetActive(false); }

        if (but81 == 3) {currentSlot2 = 2;}
        if (but41 == 3) {currentSlot2 = 1;} 
        if (but81 != 3 && but41 != 3) {currentSlot2 = 0;}

        if (but81 == 1) {key = 2;}
        if (but41 == 1) {key = 1;} 
        if (but81 != 1 && but41 != 1) {key = 0;}

        if (but81 == 2) {fonarik = 2;}
        if (but41 == 2) {fonarik = 1;} 
        if (but81 != 2 && but41 != 2) {fonarik = 0;}

    }

    public void but1() { if (butclick == 0) {butclick = but11; but11 = 0; } else if (but11 == 0) {but11 = butclick; butclick = 0;  } }
    public void but2() { if (butclick == 0) {butclick = but21; but21 = 0; } else if (but21 == 0) {but21 = butclick; butclick = 0;  } }
    public void but3() { if (butclick == 0) {butclick = but31; but31 = 0; } else if (but31 == 0) {but31 = butclick; butclick = 0;  } }
    public void but4() { if (butclick == 0) {butclick = but41; but41 = 0; } else if (but41 == 0) {but41 = butclick; butclick = 0;  } }
    public void but5() { if (butclick == 0) {butclick = but51; but51 = 0; } else if (but51 == 0) {but51 = butclick; butclick = 0;  } }
    public void but6() { if (butclick == 0) {butclick = but61; but61 = 0; } else if (but61 == 0) {but61 = butclick; butclick = 0;  } }
    public void but7() { if (butclick == 0) {butclick = but71; but71 = 0; } else if (but71 == 0) {but71 = butclick; butclick = 0;  } }
    public void but8() { if (butclick == 0) {butclick = but81; but81 = 0; } else if (but81 == 0) {but81 = butclick; butclick = 0;  } }
}

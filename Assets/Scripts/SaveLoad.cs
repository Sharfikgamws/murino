using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SaveLoad : MonoBehaviour
{
 public Canvas myCanvas;
 public GameObject myGameObject22;
 public Canvas myCanvas2;
 public Canvas myCanvas6;
 public GameObject mypanel1;
 public GameObject player;
 public GameObject flashlight;
 public Vector3 pos1;
 public bool flashlightaktive1;
 public FallDamage fallDamageScript;
 public MenuS MenuScript;
 public TabScript TabScript;
 public MonoBehaviour playercontroler;
 public float hp21;
 public bool canwals;
 public bool dialog21;
 public Animator playerAnimator;
 public GameObject myCanvas5;
 public GameObject myCanvas4;
 public float hp22;
 public bool canwals2;
 public bool dialog22;
 public Vector3 pos2;
 public bool flashlightaktive2;
 public GameObject mypanel2;
 public int but121;
 public int but221;
 public int but321;
 public int but421;
 public int but521;
 public int but621;
 public int but721;
 public int but821;
 public int but122;
 public int but222;
 public int but322;
 public int but422;
 public int but522;
 public int but622;
 public int but722;
 public int but822;
 public GameObject tragetobject11;
 public GameObject tragetobject111;
 public int tragetint11;
 public int tragetint21;
 public GameObject misen11;
 public int intmisen11;
 public int intmisen21;
 public GameObject fonaric_object;
 public int intfonaric11;
 public int intfonaric21;
 public GameObject key_object;
 public int intkey11;
 public int intkey21;
 public GameObject gun_object;
 public int intgun11;
 public int intgun21;
 public int potron11;
 public int potron21;
 public float stamin21;
 public float stamin22;
 
 public void open()
 {
 myCanvas.enabled = true;
 myGameObject22.SetActive(false);
 }
 
 public void close()
 {
 myCanvas.enabled = false;
 myCanvas2.enabled = false;
 myCanvas6.enabled = false;
 }
 
 void Start()
 {
 myCanvas6.enabled = false;
 myCanvas.enabled = false;
 myCanvas2.enabled = false;
 mypanel1.GetComponent<Image>().color = Color.green;
 mypanel2.GetComponent<Image>().color = Color.green;
 pos1 = new Vector3(31.92f, 1.412f, 11.74f);
 flashlightaktive1 = false;
 hp21 = 100f;
 pos2 = new Vector3(31.92f, 1.412f, 11.74f);
 flashlightaktive2 = false;
 hp22 = 100f;
 dialog22 = false;
 
 if (PlayerPrefs.HasKey("slot1_exists"))
 {
 pos1 = new Vector3(
 PlayerPrefs.GetFloat("s1_x"),
 PlayerPrefs.GetFloat("s1_y"),
 PlayerPrefs.GetFloat("s1_z")
 );
 flashlightaktive1 = PlayerPrefs.GetInt("s1_flash") == 1;
 hp21 = PlayerPrefs.GetFloat("s1_hp");
 dialog21 = PlayerPrefs.GetInt("s1_dial") == 1;
 canwals = PlayerPrefs.GetInt("s1_canwals") == 1;
 tragetint11 = PlayerPrefs.GetInt("t11");
 intmisen11 = PlayerPrefs.GetInt("m11");
 but121 = PlayerPrefs.GetInt("s11");
 but221 = PlayerPrefs.GetInt("s21");
 but321 = PlayerPrefs.GetInt("s31");
 but421 = PlayerPrefs.GetInt("s41");
 but521 = PlayerPrefs.GetInt("s51");
 but621 = PlayerPrefs.GetInt("s61");
 but721 = PlayerPrefs.GetInt("s71");
 but821 = PlayerPrefs.GetInt("s81");
 intkey11 = PlayerPrefs.GetInt("ko11");
 intgun11 = PlayerPrefs.GetInt("go11");
 intfonaric11 = PlayerPrefs.GetInt("fo11");
 potron11 = PlayerPrefs.GetInt("p11", TabScript.potron);
 PlayerPrefs.Save();
 stamin21 = PlayerPrefs.GetInt("stamin21");
 }
 
 if (PlayerPrefs.HasKey("slot2_exists"))
 {
 pos2 = new Vector3(
 PlayerPrefs.GetFloat("s2_x"),
 PlayerPrefs.GetFloat("s2_y"),
 PlayerPrefs.GetFloat("s2_z")
 );
 flashlightaktive2 = PlayerPrefs.GetInt("s2_flash") == 1;
 hp22 = PlayerPrefs.GetFloat("s2_hp");
 dialog22 = PlayerPrefs.GetInt("s2_dial") == 1;
 canwals2 = PlayerPrefs.GetInt("s2_canwals") == 1;
 but122 = PlayerPrefs.GetInt("s12");
 but222 = PlayerPrefs.GetInt("s22");
 but322 = PlayerPrefs.GetInt("s32");
 but422 = PlayerPrefs.GetInt("s42");
 but522 = PlayerPrefs.GetInt("s52");
 but622 = PlayerPrefs.GetInt("s62");
 but722 = PlayerPrefs.GetInt("s72");
 but822 = PlayerPrefs.GetInt("s82");
 tragetint21 = PlayerPrefs.GetInt("t21");
 intmisen21 = PlayerPrefs.GetInt("m21");
 stamin22 = PlayerPrefs.GetInt("stamin22");
 intkey21 = PlayerPrefs.GetInt("ko21");
 intgun21 = PlayerPrefs.GetInt("go21");
 intfonaric21 = PlayerPrefs.GetInt("fo21");
 potron21 = PlayerPrefs.GetInt("p21", TabScript.potron);
 PlayerPrefs.Save();
 }
 
 UpdatePanelColor(1, mypanel1);
 UpdatePanelColor(2, mypanel2);
 }
 
 private void UpdatePanelColor(int slot, GameObject panel)
 {
 if (PlayerPrefs.HasKey("slot" + slot + "_exists"))
 panel.GetComponent<Image>().color = Color.red;
 else
 panel.GetComponent<Image>().color = Color.green;
 }
 
 public void save1()
 {
 pos1 = player.transform.position;
 flashlightaktive1 = flashlight.activeSelf;
 mypanel1.GetComponent<Image>().color = Color.red;
 hp21 = fallDamageScript.hp;
 dialog21 = MenuScript.dialog;
 but121 = TabScript.but11;
 but221 = TabScript.but21;
 but321 = TabScript.but31;
 but421 = TabScript.but41;
 but521 = TabScript.but51;
 but621 = TabScript.but61;
 but721 = TabScript.but71;
 but821 = TabScript.but81;
 tragetint11 = tragetobject11 != null && tragetobject11.activeSelf ? 1 : 0;
 intmisen11 = misen11 != null && misen11.activeSelf ? 1 : 0;
 intkey11 = key_object != null && key_object.activeSelf ? 1 : 0;
 intgun11 = gun_object != null && gun_object.activeSelf ? 1 : 0;
 intfonaric11 = fonaric_object != null && fonaric_object.activeSelf ? 1 : 0;
 potron11 = TabScript.potron;
 PlayerPrefs.SetInt("fo11",intfonaric11);
 PlayerPrefs.SetInt("go11", intgun11);
 PlayerPrefs.SetInt("ko11", intkey11);
 PlayerPrefs.SetInt("p11", potron11);
 PlayerPrefs.SetInt("m11", intmisen11);
 PlayerPrefs.SetInt("t11", tragetint11);
 PlayerPrefs.SetInt("s11", but121);
 PlayerPrefs.SetInt("s21", but221);
 PlayerPrefs.SetInt("s31", but321);
 PlayerPrefs.SetInt("s41", but421);
 PlayerPrefs.SetInt("s51", but521);
 PlayerPrefs.SetInt("s61", but621);
 PlayerPrefs.SetInt("s71", but721);
 PlayerPrefs.SetInt("s81", but821);
 PlayerPrefs.SetFloat("s1_x", pos1.x);
 PlayerPrefs.SetFloat("s1_y", pos1.y);
 PlayerPrefs.SetFloat("s1_z", pos1.z);
 PlayerPrefs.SetInt("s1_flash", flashlightaktive1 ? 1 : 0);
 PlayerPrefs.SetFloat("s1_hp", hp21);
 PlayerPrefs.SetInt("s1_dial", dialog21 ? 1 : 0);
 PlayerPrefs.SetInt("s1_canwals", canwals ? 1 : 0);
 PlayerPrefs.SetInt("slot1_exists", 1);
 PlayerPrefs.Save();
 myCanvas2.enabled = false;
 UpdatePanelColor(1, mypanel1);
 }
 
 public void load1(){
 StartCoroutine(LoadRoutine1());}
 private IEnumerator LoadRoutine1(){
 for (int i = 0; i < 2; i++)
 {
 playercontroler.enabled = false;
 Time.timeScale = 1f;
 if (myCanvas4.activeSelf || myCanvas5.activeSelf)
 {
 playerAnimator.enabled = false;
 myCanvas5.SetActive(false);
 myCanvas4.SetActive(false);
 }
 misen11.SetActive(intmisen11 == 1);
 tragetobject111.SetActive(tragetint11 == 1);
 tragetobject11.SetActive(tragetint11 == 1);
 player.transform.position = pos1;
 flashlight.SetActive(flashlightaktive1);
 fallDamageScript.hp = hp21;
 key_object.SetActive(intkey11 == 1);
 gun_object.SetActive(intgun11 == 1);
 fonaric_object.SetActive(intfonaric11 == 1);
 TabScript.potron = potron11;
 MenuScript.dialog = dialog21;
 myCanvas2.enabled = false;
 TabScript.but11 = but121;
 TabScript.but21 = but221;
 TabScript.but31 = but321;
 TabScript.but41 = but421;
 TabScript.but51 = but521;
 TabScript.but61 = but621;
 TabScript.but71 = but721;
 TabScript.but81 = but821;
 Debug.Log("Загрузка 1, повтор: " + i);
 yield return new WaitForSeconds(0.1f);
 playercontroler.enabled = true;
 Time.timeScale = 0f;
 }}
 
 public void opensave1()
 {
 myCanvas2.enabled = true;
 }
 
 public void delite1()
 {
 but121 = 2;
 but221 = 2;
 pos1 = new Vector3(31.92f, 1.412f, 11.74f);
 flashlightaktive1 = false;
 mypanel1.GetComponent<Image>().color = Color.green;
 hp21 = 100f;
 dialog21 = false;
 PlayerPrefs.DeleteKey("p11");
 PlayerPrefs.DeleteKey("ko11");
 PlayerPrefs.DeleteKey("go11");
 PlayerPrefs.DeleteKey("fo11");
 PlayerPrefs.DeleteKey("m11");
 PlayerPrefs.DeleteKey("t11");
 PlayerPrefs.DeleteKey("s11");
 PlayerPrefs.DeleteKey("s21");
 PlayerPrefs.DeleteKey("s31");
 PlayerPrefs.DeleteKey("s41");
 PlayerPrefs.DeleteKey("s51");
 PlayerPrefs.DeleteKey("s61");
 PlayerPrefs.DeleteKey("s71");
 PlayerPrefs.DeleteKey("s81");
 PlayerPrefs.DeleteKey("s1_x");
 PlayerPrefs.DeleteKey("s1_y");
 PlayerPrefs.DeleteKey("s1_z");
 PlayerPrefs.DeleteKey("s1_flash");
 PlayerPrefs.DeleteKey("s1_hp");
 PlayerPrefs.DeleteKey("s1_dial");
 PlayerPrefs.DeleteKey("s1_canwals");
 PlayerPrefs.DeleteKey("slot1_exists");
 PlayerPrefs.Save();
 myCanvas2.enabled = false;
 UpdatePanelColor(1, mypanel1);
 }
public void save2() { 
 pos2 = player.transform.position; 
 flashlightaktive2 = flashlight.activeSelf; 
 mypanel2.GetComponent<Image>().color = Color.red; 
 hp22 = fallDamageScript.hp; 
 dialog22 = MenuScript.dialog; 
 but122 = TabScript.but11; 
 but222 = TabScript.but21; 
 but322 = TabScript.but31; 
 but422 = TabScript.but41; 
 but522 = TabScript.but51; 
 but622 = TabScript.but61; 
 but722 = TabScript.but71; 
 but822 = TabScript.but81; 
 tragetint21 = tragetobject11 != null && tragetobject11.activeSelf ? 1 : 0; 
 intmisen21 = misen11 != null && misen11.activeSelf ? 1 : 0; 
 intkey21 = key_object != null && key_object.activeSelf ? 1 : 0; 
 intgun21 = gun_object != null && gun_object.activeSelf ? 1 : 0; 
 intfonaric21 = fonaric_object != null && fonaric_object.activeSelf ? 1 : 0; 
 potron21 = TabScript.potron; 
 PlayerPrefs.SetInt("fo21",intfonaric21); 
 PlayerPrefs.SetInt("go21", intgun21); 
 PlayerPrefs.SetInt("ko21", intkey21); 
 PlayerPrefs.SetInt("p21", potron21); 
 PlayerPrefs.SetInt("m21", intmisen21); 
 PlayerPrefs.SetInt("t21", tragetint21); 
 PlayerPrefs.SetInt("s12", but122); 
 PlayerPrefs.SetInt("s22", but222); 
 PlayerPrefs.SetInt("s32", but322); 
 PlayerPrefs.SetInt("s42", but422); 
 PlayerPrefs.SetInt("s52", but522); 
 PlayerPrefs.SetInt("s62", but622); 
 PlayerPrefs.SetInt("s72", but722); 
 PlayerPrefs.SetInt("s82", but822); 
 PlayerPrefs.SetFloat("s2_x", pos2.x); 
 PlayerPrefs.SetFloat("s2_y", pos2.y); 
 PlayerPrefs.SetFloat("s2_z", pos2.z); 
 PlayerPrefs.SetInt("s2_flash", flashlightaktive2 ? 1 : 0); 
 PlayerPrefs.SetFloat("s2_hp", hp22); 
 PlayerPrefs.SetInt("s2_dial", dialog22 ? 1 : 0); 
 PlayerPrefs.SetInt("s2_canwals", canwals2 ? 1 : 0); 
 PlayerPrefs.SetInt("slot2_exists", 1); 
 PlayerPrefs.Save(); 
 myCanvas6.enabled = false; 
 UpdatePanelColor(2, mypanel2); 
 }
 
public void load2(){ 
 StartCoroutine(LoadRoutine2());}
 
private IEnumerator LoadRoutine2(){ 
 for (int i = 0; i < 2; i++) 
 { 
 playercontroler.enabled = false; 
 Time.timeScale = 1f; 
 if (myCanvas4.activeSelf || myCanvas5.activeSelf) 
 { 
 playerAnimator.enabled = false; 
 myCanvas5.SetActive(false); 
 myCanvas4.SetActive(false); 
 } 
 key_object.SetActive(intkey21 == 1); 
 gun_object.SetActive(intgun21 == 1); 
 fonaric_object.SetActive(intfonaric21 == 1); 
 TabScript.potron = potron21; 
 misen11.SetActive(intmisen21 == 1); 
 tragetobject111.SetActive(tragetint21 == 1); 
 tragetobject11.SetActive(tragetint21 == 1); 
 TabScript.but11 = but122; 
 TabScript.but21 = but222; 
 TabScript.but31 = but322; 
 TabScript.but41 = but422; 
 TabScript.but51 = but522; 
 TabScript.but61 = but622; 
 TabScript.but71 = but722; 
 TabScript.but81 = but822; 
 player.transform.position = pos2; 
 flashlight.SetActive(flashlightaktive2); 
 fallDamageScript.hp = hp22; 
 MenuScript.dialog = dialog22; 
 myCanvas6.enabled = false; 
 Debug.Log("Загрузка 2, повтор: " + i); 
 yield return new WaitForSeconds(0.1f); 
 playercontroler.enabled = true; 
 Time.timeScale = 0f;   
 }}
 
 public void opensave2() 
 { 
 myCanvas6.enabled = true; 
 } 
 
 public void delite2() 
 { 
 but122 = 1; 
 but222 = 2; 
 pos2 = new Vector3(31.92f, 1.412f, 11.74f); 
 flashlightaktive2 = false; 
 mypanel2.GetComponent<Image>().color = Color.green; 
 hp22 = 100f; 
 dialog22 = false;
 PlayerPrefs.DeleteKey("p21"); 
 PlayerPrefs.DeleteKey("ko21"); 
 PlayerPrefs.DeleteKey("go21"); 
 PlayerPrefs.DeleteKey("fo21"); 
 PlayerPrefs.DeleteKey("m21"); 
 PlayerPrefs.DeleteKey("t21"); 
 PlayerPrefs.DeleteKey("s12"); 
 PlayerPrefs.DeleteKey("s22"); 
 PlayerPrefs.DeleteKey("s32"); 
 PlayerPrefs.DeleteKey("s42"); 
 PlayerPrefs.DeleteKey("s52"); 
 PlayerPrefs.DeleteKey("s62"); 
 PlayerPrefs.DeleteKey("s72"); 
 PlayerPrefs.DeleteKey("s82"); 
 PlayerPrefs.DeleteKey("s2_x"); 
 PlayerPrefs.DeleteKey("s2_y"); 
 PlayerPrefs.DeleteKey("s2_z"); 
 PlayerPrefs.DeleteKey("s2_flash"); 
 PlayerPrefs.DeleteKey("s2_hp"); 
 PlayerPrefs.DeleteKey("s2_dial"); 
 PlayerPrefs.DeleteKey("s2_canwals"); 
 PlayerPrefs.DeleteKey("slot2_exists"); 
 PlayerPrefs.Save(); 
 myCanvas6.enabled = false; 
 UpdatePanelColor(2, mypanel2); 
 }}

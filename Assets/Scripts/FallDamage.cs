using UnityEngine;
using TMPro;
using System.Collections;

public class FallDamage : MonoBehaviour
{
    private CharacterController controller;
    private float lastVerticalVelocity;
    private string playerAnimationBool = "lyg";
    private string playerAnimationBool2 = "vstal";
    private string playerAnimationBool3 = "otkryt";
    private string playerAnimationBool4 = "vstal2";
    public Animator playerAnimator;
    public MonoBehaviour playerMovementScript;
    public GameObject canwals;

    public AudioClip heltSound;
    public AudioSource audioSource;

    public float hp = 100f;           
    public float minFallSpeed = 10f;  
    public float damageMultiplier = 5f; 
    public bool true1 = true; 

    public TextMeshProUGUI healthText; 
    private IEnumerator WaitAndContinue()
    {
        playerAnimator.enabled = true;
        yield return new WaitForSeconds(1.45f);
        playerAnimator.enabled = false;
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        UpdateUI(0); 
    }

    void Update()
    {   
        if (hp <= 100 && hp > 70)
        {
         healthText.color = Color.green;
        }
        if (hp <= 70 && hp > 40)
        {
         healthText.color = Color.yellow;
        }
        if (hp <= 40 && hp > 0)
        {
         healthText.color = Color.red;
        }
        healthText.text = "HP: " + Mathf.RoundToInt(hp).ToString();

        if (hp < 0f) hp = 0f;
        if (hp > 0f) true1 = true;
        if (true1 == true)
        {
            if (hp <= 0f)
            {
                playerAnimator.SetBool(playerAnimationBool2, false);
                playerAnimator.SetBool(playerAnimationBool2, false);
                playerAnimator.SetBool(playerAnimationBool4, false);
                playerAnimator.SetBool(playerAnimationBool, true);
                playerMovementScript.enabled = false;
                StartCoroutine(WaitAndContinue());
                canwals.SetActive(true);
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                true1 = false;
            }
            
            
        }

        if (!controller.isGrounded)
        {
            lastVerticalVelocity = -controller.velocity.y; 
        }
        else
        {

            if (lastVerticalVelocity > minFallSpeed)
            {
                float damage = (lastVerticalVelocity - minFallSpeed) * damageMultiplier;
                ApplyDamage(damage); 
            }
            lastVerticalVelocity = 0;
        }
    }

void ApplyDamage(float damageAmount) 
{
    hp -= damageAmount;
    if (hp < 0) hp = 0;

    // ВОТ ТУТ ДОБАВЛЕН ЗВУК
    if (audioSource != null && heltSound != null)
    {
        audioSource.PlayOneShot(heltSound);
    }

    UpdateUI(damageAmount);
}
    void UpdateUI(float lastDamage)
    {

        if (healthText != null)
        {
            healthText.text = "HP: " + Mathf.RoundToInt(hp).ToString();
        }


    }
    
}

       
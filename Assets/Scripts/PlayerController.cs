using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5.0f;
    public float sprintMultiplier = 2.5f;
    public float crouchSpeedMultiplier = 0.5f; // Скорость в приседе (в 2 раза медленнее)
    public float airControlReduction = 0.5f;
    public float exhaustedSpeedMultiplier = 0.5f;
    public float gravity = 9.81f;
    public float jumpForce = 5.0f;

    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float currentStamina;
    public float staminaDrainSprint = 25f;
    public float staminaDrainWalk = 5f;
    public float staminaJumpCost = 15f;
    public float staminaRegen = 10f;
    public float regenDelay = 10f;

    [Header("Crouch Settings")]
    public float crouchHeight = 1.0f;
    public float standHeight = 2.0f;
    public float crouchTransitionSpeed = 10f;

    [Header("Head Bobbing")]
    public Transform playerCamera; 
    public float bobSpeed = 5f;         
    public float baseBobAmount = 0.1f;  
    public float maxBobMultiplier = 5f; 
    public float tiltAmount = 2f;       
    private float defaultPosX;          
    private float timer = 0;            

    [Header("Audio & UI")]
    public TextMeshProUGUI staminaText;
    public AudioClip breathingSound;
    public AudioSource audioSource;

    private float regenTimer;
    private bool isExhausted = false;
    private bool isCrouching = false;
    private CharacterController controller;
    private float verticalVelocity;
    private Vector3 moveDirection;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        
            audioSource.clip = breathingSound;
            audioSource.loop = true;
            audioSource.volume = 0f; 
            audioSource.Play();      
        

        currentStamina = maxStamina;
        defaultPosX = playerCamera.localPosition.x;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        UpdateUI();
        HandleBreathingSound();
        HandleCrouch();

        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        bool isMoving = Mathf.Abs(horizontalInput) > 0.1f || Mathf.Abs(verticalInput) > 0.1f;

        Vector3 inputDirection = transform.forward * verticalInput + transform.right * horizontalInput;
        if (inputDirection.magnitude > 1) inputDirection.Normalize();

        if (currentStamina <= 0) isExhausted = true;
        if (isExhausted && currentStamina >= 20f) isExhausted = false;

        // Бег невозможен в приседе
        bool canSprint = Input.GetKey(KeyCode.LeftShift) && !isExhausted && !isCrouching && currentStamina > 0 && verticalInput > 0 && controller.isGrounded;

        // Трата стамины
        if (canSprint) 
        { 
            currentStamina -= staminaDrainSprint * Time.deltaTime; 
            regenTimer = regenDelay; 
        }
        else if (isMoving && controller.isGrounded && !isCrouching) 
        { 
            currentStamina -= staminaDrainWalk * Time.deltaTime; 
            regenTimer = regenDelay; 
        }

        // Регенерация
        if (!canSprint && (!isMoving || isCrouching))
        {
            if (regenTimer > 0) regenTimer -= Time.deltaTime;
            else currentStamina = Mathf.MoveTowards(currentStamina, maxStamina, staminaRegen * Time.deltaTime);
        }
        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        // Расчет итоговой скорости
        float currentSpeed = moveSpeed;
        if (canSprint) currentSpeed *= sprintMultiplier;
        else if (isCrouching) currentSpeed *= crouchSpeedMultiplier; 
        else if (isExhausted) currentSpeed *= exhaustedSpeedMultiplier;

        if (!controller.isGrounded) currentSpeed *= airControlReduction;

        // Шатание камеры
        HandleHeadBob(isMoving, currentSpeed);

        moveDirection = inputDirection * currentSpeed;

        // Прыжок
        if (controller.isGrounded)
        {
            verticalVelocity = -0.5f;
            if (Input.GetButtonDown("Jump") && !isExhausted && !isCrouching && currentStamina >= staminaJumpCost)
            {
                verticalVelocity = jumpForce;
                currentStamina -= staminaJumpCost;
                regenTimer = regenDelay;
            }
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        moveDirection.y = verticalVelocity;
        controller.Move(moveDirection * Time.deltaTime);
    }

    void HandleCrouch()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl)) isCrouching = true;
        if (Input.GetKeyUp(KeyCode.LeftControl)) isCrouching = false;

        float targetHeight = isCrouching ? crouchHeight : standHeight;
        controller.height = Mathf.Lerp(controller.height, targetHeight, Time.deltaTime * crouchTransitionSpeed);
    }

    void HandleHeadBob(bool isMoving, float speed)
    {
        if (playerCamera == null) return;

        // Получаем углы Эйлера из кватерниона один раз, это стабильнее
        Vector3 camAngles = playerCamera.localRotation.eulerAngles;

        if (isMoving && controller.isGrounded)
        {
            float staminaPerc = currentStamina / maxStamina;
            float intensity = Mathf.Lerp(2.0f, 1f, staminaPerc);
            
            if (isCrouching) intensity *= 0.5f;

            timer += Time.deltaTime * bobSpeed * (speed / moveSpeed);
            
            float newX = defaultPosX + Mathf.Sin(timer) * (baseBobAmount * intensity);
            playerCamera.localPosition = new Vector3(newX, playerCamera.localPosition.y, playerCamera.localPosition.z);
            
            float tilt = Mathf.Sin(timer) * (tiltAmount * intensity);
            
            playerCamera.localRotation = Quaternion.Euler(camAngles.x, camAngles.y, tilt);
        }
        else
        {
            timer = 0;
            
            playerCamera.localPosition = Vector3.Lerp(playerCamera.localPosition, new Vector3(defaultPosX, playerCamera.localPosition.y, playerCamera.localPosition.z), Time.deltaTime * bobSpeed);
            
            float currentZ = camAngles.z;
            if (currentZ > 180) currentZ -= 360; 
            
            float targetTilt = Mathf.MoveTowards(currentZ, 0, Time.deltaTime * bobSpeed * 10f);
            playerCamera.localRotation = Quaternion.Euler(camAngles.x, camAngles.y, targetTilt);
        }
    }

    void UpdateUI()
    {
        if (staminaText == null) return;
        staminaText.text = "Stamina: " + Mathf.RoundToInt(currentStamina).ToString();
        if (currentStamina > 60) staminaText.color = Color.blue;
        else if (currentStamina > 20) staminaText.color = Color.yellow;
        else staminaText.color = Color.red;
    }

    void HandleBreathingSound()
    {
        if (audioSource == null) return;
        float targetVolume = isExhausted ? 1.0f : 0.0f;
        audioSource.volume = Mathf.MoveTowards(audioSource.volume, targetVolume, Time.deltaTime * 2f);
    }
}

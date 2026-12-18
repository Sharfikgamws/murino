using UnityEngine;
using TMPro;
using System.Collections;

public class Pistol : MonoBehaviour // Название класса лучше с большой буквы
{
    [Header("Настройки слота")]
    public int myAssignedSlot = 1; 
    public TabScript tabnik;

    [Header("Оружие")]
    public GameObject gunObject;
    public Camera playerCamera;
    public float range = 100f;
    public int damage = 10;
    public float fireRate = 0.2f;

    [Header("Патроны")]
    public int ammoInMag = 7;
    public int maxMagSize = 7;
    public int totalAmmo = 21;

    [Header("Текст")]
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI statusText;

    [Header("Заклинивание")]
    [Range(0, 100)]
    public float jamChance = 10f;

    [Header("Звуки и Визуал")]
    public AudioSource audioSource;
    public AudioClip shootSound, emptySound, reloadSound, jamSound, unjamSound;
    public GameObject muzzleFlash;

    [Header("Отдача")]
    public Vector3 recoilRotation = new Vector3(-5f, 0f, 0f);
    public float recoilDuration = 0.1f;

    [Header("Цели (Квест)")]
    public GameObject targetObject;
    public GameObject triggerObject;

    private bool isReloading = false;
    private bool isJammed = false;
    private bool isWeaponActive = false;
    private float lastShotTime;
    private Quaternion originalRotation;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (gunObject != null) gunObject.SetActive(false);
        if (muzzleFlash != null) muzzleFlash.SetActive(false);

        UpdateAmmoText();
    }

    void Update()
{

    if (Input.GetKeyDown(KeyCode.Alpha1)) myAssignedSlot = 1;
    if (Input.GetKeyDown(KeyCode.Alpha2)) myAssignedSlot = 2;


    if (tabnik == null) return;

    // Считываем активный слот из табника
    int currentActiveSlot = tabnik.currentSlot2;

    // Проверяем: должен ли ЭТОТ пистолет быть в руках?
    bool shouldBeActive = (currentActiveSlot == myAssignedSlot);

    // Если текущее состояние (вкл/выкл) не совпадает с тем, что должно быть — меняем
    if (isWeaponActive != shouldBeActive)
    {
        isWeaponActive = shouldBeActive;
        
        if (gunObject != null) 
        {
            gunObject.SetActive(isWeaponActive);
        }

        // Если оружие убрали, очищаем текст статуса
        if (!isWeaponActive) 
        {
            UpdateStatus("");
            // Сбрасываем флаги, чтобы при возврате к оружию оно не "висело"
            isReloading = false; 
        }
        else 
        {
            // Если достали — обновляем патроны
            UpdateAmmoText();
        }
    }

    // Если пистолет в кобуре (не активен) — дальше код не читаем
    if (!isWeaponActive) return;

    // Логика стрельбы и перезарядки (оставляем как есть)
    if (Input.GetKeyDown(KeyCode.R))
    {
        if (isJammed) StartCoroutine(ClearJam());
        else if (!isReloading && totalAmmo > 0 && ammoInMag < maxMagSize) StartCoroutine(Reload());
    }

    if (isReloading || isJammed) return;

    if (Input.GetButton("Fire1") && Time.time >= lastShotTime + fireRate)
    {
        Shoot();
        lastShotTime = Time.time;
    }
}


    void Shoot()
    {
        if (ammoInMag <= 0)
        {
            UpdateStatus("нет патронов");
            PlaySound(emptySound);
            return;
        }

        if (Random.Range(0f, 100f) < jamChance)
        {
            isJammed = true;
            UpdateStatus("заклинило (R)");
            PlaySound(jamSound);
            return;
        }

        ammoInMag--;
        UpdateAmmoText();
        PlaySound(shootSound);
        
        StartCoroutine(MuzzleFlashRoutine());
        StartCoroutine(HandleRecoil());

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            if (triggerObject != null && hit.transform.gameObject == triggerObject)
            {
                if (targetObject != null) targetObject.SetActive(false);
            }
        }
    }

    IEnumerator HandleRecoil()
    {
        if (playerCamera == null) yield break;
        originalRotation = playerCamera.transform.localRotation;
        Quaternion recoilRot = Quaternion.Euler(originalRotation.eulerAngles + recoilRotation);
        float elapsed = 0f;
        while (elapsed < recoilDuration)
        {
            playerCamera.transform.localRotation = Quaternion.Slerp(originalRotation, recoilRot, elapsed / recoilDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        elapsed = 0f;
        while (elapsed < recoilDuration)
        {
            playerCamera.transform.localRotation = Quaternion.Slerp(recoilRot, originalRotation, elapsed / recoilDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        playerCamera.transform.localRotation = originalRotation;
    }

    IEnumerator Reload()
    {
        isReloading = true;
        UpdateStatus("перезарядка...");
        PlaySound(reloadSound);
        yield return new WaitForSeconds(1.5f);
        int needed = maxMagSize - ammoInMag;
        int toAdd = Mathf.Min(needed, totalAmmo);
        ammoInMag += toAdd;
        totalAmmo -= toAdd;
        isReloading = false;
        UpdateStatus("");
        UpdateAmmoText();
    }

    IEnumerator ClearJam()
    {
        isReloading = true; 
        UpdateStatus("чистка...");
        PlaySound(unjamSound);
        yield return new WaitForSeconds(0.8f);
        isJammed = false;
        isReloading = false;
        UpdateStatus("");
    }

    IEnumerator MuzzleFlashRoutine()
    {
        if (muzzleFlash != null)
        {
            muzzleFlash.SetActive(true);
            yield return new WaitForSeconds(0.05f);
            muzzleFlash.SetActive(false);
        }
    }

    void PlaySound(AudioClip clip) { if (audioSource != null && clip != null) audioSource.PlayOneShot(clip); }
    void UpdateAmmoText() { if (ammoText != null) ammoText.text = $"{ammoInMag} / {totalAmmo}"; }
    void UpdateStatus(string message) { if (statusText != null) statusText.text = message; }
}


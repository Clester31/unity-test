using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Weapon : MonoBehaviour
{
    [Header("Weapon Info")]
    [SerializeField] protected string weaponName = "Weapon";

    [Header("Fire Settings")]
    [SerializeField] protected float fireRate = 0.2f;
    [SerializeField] protected int magazineSize = 10;
    [SerializeField] protected float reloadTime = 1.5f;
    [SerializeField] protected float spreadAngle = 0f;
    [SerializeField] protected FireMode fireMode = FireMode.Single;

    [Header("Damage Settings")]
    [SerializeField] protected float damage = 10f;
    [SerializeField] protected float range = 50f;

    [Header("References")]
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip fireSound;
    [SerializeField] protected AudioClip reloadSound;
    [SerializeField] protected ParticleSystem muzzleFlash;

    protected int currentAmmo;
    protected bool isReloading = false;
    protected bool canFire = true;
    protected float nextFireTime = 0f;
    protected Camera mainCamera;
    public enum FireMode { Single, Burst, Auto };

    private bool _hasShotThisTrigger = false;

// public events for UI and other systems to subscribe to
    public event System.Action<int, int> OnAmmoChanged;
    public event System.Action OnReloadStart;
    public event System.Action OnReloadComplete;
    public event System.Action OnFire;
    public event System.Action OnWeaponEmpty;

    protected virtual void Awake()
    {
        currentAmmo = magazineSize;
        mainCamera = Camera.main;
    }

    protected virtual void OnEnable()
    {
        isReloading = false;
        canFire = true;
    }

    protected virtual void Update()
    {
        // Reset single shot lock as soon as the physical button is released
        if (fireMode == FireMode.Single && Mouse.current.leftButton.wasReleasedThisFrame)
            _hasShotThisTrigger = false;

        // Auto fire only while button is physically held
        if (fireMode == FireMode.Auto && Mouse.current.leftButton.isPressed)
            TryFire();
    }

    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
            TryFire();
    }

    public void OnReload(InputValue value)
    {
        if (value.isPressed)
            TryReload();
    }

    // ─── Public Interface ────────────────────────────────────────────────────────

    public void TryFire()
    {
        // if i can't fire, i'm reloading
        if (!canFire || isReloading || Time.time < nextFireTime) return;

        if (currentAmmo <= 0)
        {
            TryReload();
            return;
        }

        // switch statement to
        switch (fireMode)
        {
            case FireMode.Single:
                ExecuteShot();
                break;

            case FireMode.Auto:
                ExecuteShot();
                break;
        }
    }

    // this code will handle the shooting. Our next fire time is determined by the fire rate
    public void ExecuteShot()
    {
        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        Fire();
    }

    public void TryReload()
    {
        if (isReloading || currentAmmo == magazineSize) return;
        StartCoroutine(ReloadRoutine());
    }

    protected Vector2 GetMouseDirection(float spreadAngle = 0f)
    {
        Vector2 mouseWorld = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direction = (mouseWorld - (Vector2)firePoint.position).normalized;

        float randomSpread = Random.Range(-spreadAngle, spreadAngle);
        return Quaternion.Euler(0f, 0f, randomSpread) * direction;
    }

    // ─── Abstract / Virtual ──────────────────────────────────────────────────────

    protected abstract void Fire();

    protected virtual void OnReloadCompleteInternal()
    {
        currentAmmo = magazineSize;
    }

    // ─── Helpers ─────────────────────────────────────────────────────────────────

    private System.Collections.IEnumerator ReloadRoutine()
    {
        isReloading = true;
        canFire = false;
        OnReloadStart?.Invoke();

        if (audioSource && reloadSound)
            audioSource.PlayOneShot(reloadSound);

        yield return new WaitForSeconds(reloadTime);

        OnReloadCompleteInternal();
        isReloading = false;
        canFire = true;
        OnReloadComplete?.Invoke();
        OnAmmoChanged?.Invoke(currentAmmo, magazineSize);
    }

    // ─── Accessors ───────────────────────────────────────────────────────────────

    public int CurrentAmmo => currentAmmo;
    public int MagazineSize => magazineSize;
    public bool IsReloading => isReloading;
    public string WeaponName => weaponName;
}
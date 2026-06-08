using UnityEngine;

public class Pistol : Weapon
{
    [Header("Pistol Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private float bulletLifetime = 2f;

    protected override void Fire()
    {
        if (!bulletPrefab || !firePoint) return;

        Vector2 direction = GetMouseDirection(spreadAngle);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.Euler(0f, 0f, angle));

        if (bullet.TryGetComponent<Rigidbody2D>(out var rb))
            rb.linearVelocity = direction * bulletSpeed;

        Destroy(bullet, bulletLifetime);
    }
}
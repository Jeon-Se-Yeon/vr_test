using UnityEngine;

public class Fire : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;

    public void FireBullet()
    {
        GameObject spawnBullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        spawnBullet.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * bulletSpeed;
        Destroy(spawnBullet, 5f);
    }
}

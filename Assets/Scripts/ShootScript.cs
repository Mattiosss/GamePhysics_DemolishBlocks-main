using System.IO;
using UnityEngine;

public class ShootScript : MonoBehaviour
{
    public float launchForce = 1000f;
    public float range = 100f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame

    void Start()
    {
        if(cam == null)
        {
            cam = Camera.main;
        }
    }
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if(Physics.Raycast(ray, out hit))
        {
            Vector3 targetPoint = hit.point;

            Vector3 direction = targetPoint - firePoint.position;
            GameObject projectile = Instantiate(bulletPrefab, firePoint.transform.position, firePoint.transform.rotation);
            projectile.transform.LookAt(targetPoint);

            Rigidbody rb = projectile.GetComponent<Rigidbody>();
            if(rb != null)
            {
                rb.AddForce(direction.normalized * launchForce, ForceMode.Impulse);
            }

            Destroy(projectile, 2f);
        }

        else
        {
            Vector3 targetPointFar = ray.GetPoint(100f);

            Vector3 direction = targetPointFar - firePoint.position;

            GameObject projectile = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
            Rigidbody rb = projectile.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(direction.normalized * launchForce, ForceMode.Impulse);
            }

            Destroy(projectile, 5f);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Blocks"))
        {
            Debug.Log("Hit!");
        }
    }
}

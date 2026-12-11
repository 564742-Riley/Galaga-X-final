using UnityEngine;

public class ProjectileShoot : MonoBehaviour
{
    public GameObject ProjectilePrefab;

    public void Shoot()
    {
        Instantiate(ProjectilePrefab, transform.position, Quaternion.identity);

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX("Shoot");
        }
        else
        {
            Debug.LogWarning("AudioManager instance not found!");
        }
    }
}
using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    public float Damage = 30;

    public Vector3 Spread = Vector3.zero;

    [SerializeField] private int maxAmmo = 10;
    public int currentAmmo = 0;

    private void Start()
    {
        currentAmmo = maxAmmo;
    }

    public void ShootAtTarget(Transform target)
    {
        if(currentAmmo <= 0)
        {
            return;
        }

        currentAmmo--;

        Vector3 _dirToTarget = target.position - transform.position;

        if(Physics.Raycast(transform.position, _dirToTarget, out RaycastHit hit))
        {
            Debug.Log($"Le he dado a {hit.collider}");
        }

        Debug.DrawRay(transform.position, _dirToTarget, Color.firebrick);
    }

    public void Reload()
    {
        currentAmmo = maxAmmo;
    }
}

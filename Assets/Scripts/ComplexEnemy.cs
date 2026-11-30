using UnityEngine;

public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    [SerializeField] private float combatRange = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDrawGizmos()
    {
        if(target != null)
        {
            Gizmos.color = Color.firebrick;
            Gizmos.DrawWireSphere(target.position, combatRange);
        }
    }
}

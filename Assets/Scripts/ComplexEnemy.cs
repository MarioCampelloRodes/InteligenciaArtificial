using UnityEngine;
using UnityEngine.AI;

public class ComplexEnemy : MonoBehaviour
{
    [SerializeField] private Transform target;
    [Header("COMBAT")]
    [SerializeField] private float combatRange = 3;
    [SerializeField] private int[] rotationAroundValues = new int[] {-5, 5, -10, 10, -15, 15, -30, 30, -60, 60};
    [SerializeField] private float lookAtTargetSpeed = 4;

    //Tiempo que espera antes de moverse alrededor del objetivo
    [SerializeField] private Vector2 moveAroundTimeInterval = new Vector2(1.5f, 2);

    private float timeToMoveAround;

    private NavMeshAgent agent;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        //No queremos que el agente mire a donde se mueve mientras está en combate
        agent.updateRotation = false;
    }

    // Update is called once per frame
    void Update()
    {
        MoveAroundTarget();
        LookAtTarget();
    }

    void LookAtTarget()
    {
        Vector3 dirToTarget = target.position - transform.position;
        dirToTarget.y = 0;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dirToTarget.normalized), Time.deltaTime * lookAtTargetSpeed);
    }

    Vector3 CalculatePositionAround()
    {
        Vector3 dirFromTarget = transform.position - target.position;
        dirFromTarget.y = 0;
        //Calcular una rotación aleatoria dentro de los valores posibles
        int rotationAmount = rotationAroundValues[Random.Range(0, rotationAroundValues.Length)];

        //Rotar la dirección para calcular una nueva posición alrededor del objetivo
        dirFromTarget = Quaternion.Euler(0, rotationAmount, 0) * dirFromTarget;
        Vector3 positionAround = dirFromTarget.normalized * Random.Range(combatRange - 1, combatRange);

        //Añadirle la posición del objetivo para que sea respecto a él y no respecto al 0,0,0
        positionAround += target.position;

        return positionAround;
    }

    void MoveAroundTarget()
    {
        if(Time.time >= timeToMoveAround)
        {
            timeToMoveAround = Time.time + Random.Range(moveAroundTimeInterval.x, moveAroundTimeInterval.y);
        }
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

using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class MoveController : MonoBehaviour
{
    [SerializeField] private Transform targetObject;

    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.destination = targetObject.position;
    }

    private void Update()
    {
        // Update the target position if it has moved
        if (targetObject.hasChanged)
        {
            agent.destination = targetObject.position;
            targetObject.hasChanged = false;
        }
    }
}

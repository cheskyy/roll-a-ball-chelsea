using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Transform player;

    private NavMeshAgent agent;
    private float nextRepath;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        var filter = new NavMeshQueryFilter { agentTypeID = agent.agentTypeID, areaMask = agent.areaMask };
        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit spawn, 1f, filter))
        {
            Debug.LogError("Posisi awal drone berada di luar NavMesh arena.", this);
            return;
        }

        // NavMeshSurface registers its baked data in OnEnable before this agent starts.
        transform.position = spawn.position;
        agent.enabled = true;
    }

    private void Update()
    {
        if (player == null || !agent.enabled || !agent.isOnNavMesh || Time.time < nextRepath)
            return;

        nextRepath = Time.time + 0.12f;
        if (NavMesh.SamplePosition(player.position, out NavMeshHit hit, 2f, agent.areaMask))
            agent.SetDestination(hit.position);
    }
}

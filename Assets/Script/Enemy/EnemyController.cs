using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : NetworkBehaviour
{
    [SerializeField] private float retargetInterval = 0.25f;

    private NavMeshAgent agent;
    private Transform target;
    private float nextRetargetTime;

    void Awake() => agent = GetComponent<NavMeshAgent>();

    public override void OnNetworkSpawn() => agent.enabled = IsServer;

    void Update()
    {
        if (!IsServer)
            return;

        if (Time.time < nextRetargetTime)
            return;

        nextRetargetTime = Time.time + retargetInterval;

        target = FindClosestPlayer();
        if (target != null)
            agent.SetDestination(target.position);
        else
            agent.ResetPath();
    }

    private Transform FindClosestPlayer()
    {
        Transform closest = null;
        float closestSqrDist = float.MaxValue;

        foreach (GameObject player in GameObject.FindGameObjectsWithTag("Player"))
        {
            float sqrDist = (player.transform.position - transform.position).sqrMagnitude;
            if (sqrDist < closestSqrDist)
            {
                closestSqrDist = sqrDist;
                closest = player.transform;
            }
        }

        return closest;
    }
}
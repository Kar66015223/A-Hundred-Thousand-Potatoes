using Unity.Netcode;
using UnityEngine;
public class Projectile : NetworkBehaviour
{
    [SerializeField] private float radius = 0.1f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private LayerMask hitMask;

    private Vector3 velocity;
    private float gravity;
    private float damage;
    private float despawnTime;

    public void Init(Vector3 startVelocity, float gravity, float damage)
    {
        velocity = startVelocity;
        this.gravity = gravity;
        this.damage = damage;
        despawnTime = Time.time + lifeTime;
    }

    void FixedUpdate()
    {
        if (!IsServer || !IsSpawned)
            return;

        velocity += gravity * Time.fixedDeltaTime * Vector3.down;
        Vector3 step = velocity * Time.fixedDeltaTime;

        if (Physics.SphereCast(transform.position, radius, step.normalized, out RaycastHit hit, step.magnitude, hitMask))
        {
            hit.collider.GetComponentInParent<IDamageable>()?.TakeDamage(damage);
            NetworkObject.Despawn();
            return;
        }

        transform.SetPositionAndRotation(transform.position + step, Quaternion.LookRotation(velocity));
        if (Time.time >= despawnTime)
            NetworkObject.Despawn();
    }
}
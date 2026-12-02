using Unity.Netcode;
using UnityEngine;

public class EnemyHealth : NetworkBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 30f;
    public NetworkVariable<float> Health = new();

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            Health.Value = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (!IsServer || Health.Value <= 0f)
            return;

        Health.Value -= amount;
        if (Health.Value <= 0f)
            NetworkObject.Despawn();
    }
}
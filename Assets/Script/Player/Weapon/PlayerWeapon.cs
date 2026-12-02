using UnityEngine;
using Unity.Netcode;
using System.Security.Cryptography;
using UnityEngine.UIElements;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerWeapon : NetworkBehaviour
{
    public const int SlotCount = 2;

    [SerializeField] private WeaponDatabase database;
    [SerializeField] private Transform handSocket;

    private NetworkList<int> slotIds;
    private NetworkVariable<int> equippedSlot =
        new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    private readonly WeaponInstance[] instance = new WeaponInstance[SlotCount];

    private PlayerInputHandler inputHandler;
    private Transform aim;
    private bool attackHeld;
    private GameObject heldModel;

    public WeaponInstance Equipped => instance[equippedSlot.Value];

    void Awake()
    {
        inputHandler = GetComponent<PlayerInputHandler>();
        slotIds = new(new[] { -1, -1 });
    }

    void OnEnable()
    {
        inputHandler.OnAttackInput += SetAttackInput;
        inputHandler.OnReloadInput += HandleReload;
        inputHandler.OnSelectSlotInput += HandleSelectSlot;
    }

    void OnDisable()
    {
        inputHandler.OnAttackInput -= SetAttackInput;
        inputHandler.OnReloadInput -= HandleReload;
        inputHandler.OnSelectSlotInput -= HandleSelectSlot;
    }

    public override void OnNetworkSpawn()
    {
        slotIds.OnListChanged += OnSlotsChanged;
        equippedSlot.OnValueChanged += OnEquippedChanged;
        if (IsOwner)
            aim = Camera.main.transform;

        Refresh();
    }

    public override void OnNetworkDespawn()
    {
        slotIds.OnListChanged -= OnSlotsChanged;
        equippedSlot.OnValueChanged -= OnEquippedChanged;
    }

    void Update()
    {
        if (!IsOwner || Equipped == null)
            return;

        Equipped.Tick();
        if (attackHeld && Equipped.TryAttack())
            AttackRpc(equippedSlot.Value, aim.position, aim.forward);
    }

    private void SetAttackInput(bool input) => attackHeld = input;
    private void HandleReload() => Equipped?.Reload();

    private void HandleSelectSlot(int slot)
    {
        if (slot == equippedSlot.Value || instance[slot] == null)
            return;

        Equipped?.OnUnequipped();
        equippedSlot.Value = slot;
    }

    public void RequestPickup(NetworkObject pickup) => PickupRpc(pickup);

    [Rpc(SendTo.Server)]
    private void AttackRpc(int slot, Vector3 origin, Vector3 direction)
    {
        if (slot < 0 || slot >= SlotCount)
            return;

        WeaponData data = database.Get(slotIds[slot]);
        if (data != null)
            data.ServerAttack(this, origin, direction.normalized);
    }

    [Rpc(SendTo.Server)]
    private void PickupRpc(NetworkObjectReference pickupRef)
    {
        if (!pickupRef.TryGet(out NetworkObject pickupObj) ||
            !pickupObj.TryGetComponent(out WeaponPickup pickup))
            return;

        int id = database.IdOf(pickup.Data);
        if (id < 0)
            return;

        int slot = slotIds.IndexOf(-1);
        if (slot < 0)
            slot = equippedSlot.Value;

        slotIds[slot] = id;
        pickupObj.Despawn();
    }

    private void OnSlotsChanged(NetworkListEvent<int> change) => Refresh();
    public void OnEquippedChanged(int previous, int current) => Refresh();

    private void Refresh()
    {
        if (IsOwner)
        {
            for (int i = 0; i < SlotCount; i++)
            {
                WeaponData data = database.Get(slotIds[i]);
                if (instance[i]?.Data != data)
                    instance[i] = data != null ? data.CreateWeaponInstance() : null;
            }
        }

        if (heldModel != null)
            Destroy(heldModel);

        WeaponData held = database.Get(slotIds[equippedSlot.Value]);
        if (held != null && held.heldModelPrefab != null)
            heldModel = Instantiate(held.heldModelPrefab, handSocket);
    }
}
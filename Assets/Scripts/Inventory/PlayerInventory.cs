using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour, IGameSystem
{
    public static PlayerInventory Instance;

    private int inventorySize = 9;

    private List<InventorySlot> inventorySlots = new List<InventorySlot>();

    private int currentSlotIndex = 0;

    public event Action<Holdable, int> OnPickedUpItem;

    public event Action<int> OnDroppedItem;

    public event Action<int> OnSlotSelected;

    private void Awake()
    {
        Instance = this;
    }

    private void Initialize()
    {
        for(int i = 0; i< inventorySize; i++)
        {
            InventorySlot slot = new InventorySlot(i);
            inventorySlots.Add(slot);
        }

        BindInputs();
    }

    public bool TryPickUpItem(Holdable item)
    {
        if (IsInventoryFull())
            return false;

        int index = currentSlotIndex;

        if (!IsSlotEmpty(index))
        {
            index = GetLowerEmptySlot();
        }

        PickUpItem(item, index);

        OnPickedUpItem?.Invoke(item, index);

        return true;
    }

    public void PickUpItem(Holdable item, int index)
    {
        inventorySlots[index].SetSlotItem(item);

        RegisterCurrencyContainer(item);

        item.inventorySlotIndex = index;

        currentSlotIndex = index;

        Player.Instance.PickUpItem(item);

        SelectSlot(index);
    }

    // Store recovered items without changing the player's selected item.
    public bool TryStoreItem(Holdable item)
    {
        if (item == null || Player.Instance == null || ContainsItem(item))
            return false;

        int index = inventorySlots.FindIndex(slot => slot.IsEmpty());
        if (index < 0)
            return false;

        inventorySlots[index].SetSlotItem(item);
        RegisterCurrencyContainer(item);
        item.StoreInInventory(Player.Instance);
        OnPickedUpItem?.Invoke(item, index);
        // An empty selected slot must stay in sync with the held-item controller.
        if (index == currentSlotIndex)
            SelectSlot(index);
        return true;
    }

    /// <summary>Grants a free object without purchase/unlock checks. Overflow is recoverable in the world.</summary>
    public bool TryGrantItem(Holdable prefab)
    {
        if (prefab == null || Player.Instance == null || inventorySlots.Count == 0) return false;
        var player = Player.Instance;
        var item = Instantiate(prefab, player.transform.position + player.transform.forward + Vector3.up,
            Quaternion.identity);
        item.inventorySlotIndex = -1;
        if (!IsInventoryFull()) item.PickUpItem(player);
        return true;
    }

    public void DropItem(int index)
    {
        Holdable droppedItem = inventorySlots[index].DropItem();

        if (droppedItem == null)
            return;

        droppedItem.inventorySlotIndex = -1;

        UnregisterCurrencyContainer(droppedItem);

        OnDroppedItem?.Invoke(index);

        Player.Instance.UnequipItem(true);
    }

    public void DropItem(Holdable item)
    {
        if (item == null)
            return;

        if (!ContainsItem(item))
            return;

        DropItem(GetIndexOfItem(item));
    }

    public bool RemoveForMount(TurretModule turretModule)
    {
        if (turretModule == null || !ContainsItem(turretModule) || !turretModule.isHeld) 
            return false;

        int index = GetIndexOfItem(turretModule);

        Player.Instance.UnequipItem(false);

        Holdable mountedItem = inventorySlots[index].DropItem();

        UnregisterCurrencyContainer(mountedItem);

        mountedItem.inventorySlotIndex = -1;

        OnDroppedItem?.Invoke(index);

        return true;
    }

    private static void RegisterCurrencyContainer(Holdable item)
    {
        if (item is IPlayerCurrencyContainer container)
            PlayerEconomy.Instance.RegisterOwnedContainer(container);
    }

    private static void UnregisterCurrencyContainer(Holdable item)
    {
        if (item is IPlayerCurrencyContainer container && PlayerEconomy.Instance != null)
            PlayerEconomy.Instance.UnregisterOwnedContainer(container);
    }

    private bool IsSlotEmpty(int index)
    {
        return inventorySlots[index].IsEmpty();
    }

    public bool IsInventoryFull()
    {
        for(int i = 0; i < inventorySize; i++)
        {
            if(inventorySlots[i].IsEmpty())
                return false;
        }

        return true;
    }

    private int GetLowerEmptySlot()
    {
        for(int i =0; i< inventorySize; i++)
        {
            if (inventorySlots[i].IsEmpty())
            {
                return i;
            }
        }

        return -1;
    }

    private void EquipCurrentSlot()
    {
        Player.Instance.EquipItem(GetItemAtSlot(currentSlotIndex));
    }

    private Holdable GetItemAtSlot(int index)
    {
        return inventorySlots[index].GetSlotItem();
    }

    public Holdable GetSelectedItem()
    {
        return GetItemAtSlot(currentSlotIndex);
    }

    private int GetIndexOfItem(Holdable item)
    {
        return inventorySlots.FirstOrDefault(x => x.ContainsItem(item)).GetSlotIndex();
    }

    private bool ContainsItem(Holdable item)
    {
        return inventorySlots.Any(x => x.ContainsItem(item));
    }

    public List<InventoryItem> GetInventoryWeapons()
    {
        List<InventoryItem > weapons = new List<InventoryItem>();

        for(int i = 0; i < inventorySize; i++)
        {
            Holdable item = GetItemAtSlot(i);

            if (item == null)
                continue;

            HandWeapon weapon = item as HandWeapon;

            if (weapon == null)
                continue;

            InventoryItem weaponItem = new InventoryItem()
            {
                slotIndex = i,
                item = weapon
            };

            weapons.Add(weaponItem);
        }

        return weapons;
    }

    /// <summary>Prefer the held copy when multiple instances share a definition.</summary>
    public HandWeapon FindWeapon(HandWeaponDefinition definition)
    {
        HandWeapon found = null;
        foreach (var slot in inventorySlots)
        {
            if (slot.GetSlotItem() is not HandWeapon weapon || weapon.GetHandWeaponDefinition() != definition) continue;
            if (weapon.isHeld) return weapon;
            if (found == null) found = weapon;
        }
        return found;
    }

    public bool TryEquipItem(Holdable item)
    {
        if (item == null || Player.Instance == null || !ContainsItem(item)) return false;
        if (!item.isHeld) SelectSlot(GetIndexOfItem(item));
        return true;
    }

    #region Inputs

    private void BindInputs()
    {
        InputManager.Instance.Actions.Player.Drop.performed += DropRequest;

        InputManager.Instance.Actions.Player.InventorySlot1.performed += HandleSelectSlot1;
        InputManager.Instance.Actions.Player.InventorySlot2.performed += HandleSelectSlot2;
        InputManager.Instance.Actions.Player.InventorySlot3.performed += HandleSelectSlot3;
        InputManager.Instance.Actions.Player.InventorySlot4.performed += HandleSelectSlot4;
        InputManager.Instance.Actions.Player.InventorySlot5.performed += HandleSelectSlot5;
        InputManager.Instance.Actions.Player.InventorySlot6.performed += HandleSelectSlot6;
        InputManager.Instance.Actions.Player.InventorySlot7.performed += HandleSelectSlot7;
        InputManager.Instance.Actions.Player.InventorySlot8.performed += HandleSelectSlot8;
        InputManager.Instance.Actions.Player.InventorySlot9.performed += HandleSelectSlot9;
    }

    private void DropRequest(InputAction.CallbackContext ctx)
    {
        DropItem(currentSlotIndex);
    }

    private void SelectSlot(int index, bool inputSource = false)
    {
        //Input source permite evitar reequipar el item que ya estaba equipado, posibles problemas son cancelar recargas de fpsWeapons
        if (inputSource)
        {
            if (index == currentSlotIndex)
                return;
        }

        currentSlotIndex = index;

        EquipCurrentSlot();

        OnSlotSelected?.Invoke(currentSlotIndex);
    }

    private void HandleSelectSlot1(InputAction.CallbackContext ctx)
    {
        SelectSlot(0, true);
    }

    private void HandleSelectSlot2(InputAction.CallbackContext ctx)
    {
        SelectSlot(1, true);
    }
    private void HandleSelectSlot3(InputAction.CallbackContext ctx)
    {
        SelectSlot(2, true);
    }
    private void HandleSelectSlot4(InputAction.CallbackContext ctx)
    {
        SelectSlot(3, true);
    }
    private void HandleSelectSlot5(InputAction.CallbackContext ctx)
    {
        SelectSlot(4, true);
    }
    private void HandleSelectSlot6(InputAction.CallbackContext ctx)
    {
        SelectSlot(5, true);
    }
    private void HandleSelectSlot7(InputAction.CallbackContext ctx)
    {
        SelectSlot(6, true);
    }
    private void HandleSelectSlot8(InputAction.CallbackContext ctx)
    {
        SelectSlot(7, true);
    }
    private void HandleSelectSlot9(InputAction.CallbackContext ctx)
    {
        SelectSlot(8, true);
    }

    Task IGameSystem.Initialize()
    {
        Initialize();

        return Task.CompletedTask;
    }

    public Task InitializeWorld()
    {
        return Task.CompletedTask;
    }

    public Task StartGame()
    {
        SelectSlot(0);

        return Task.CompletedTask;
    }

    #endregion
}

public struct InventoryItem
{
    public int slotIndex;

    public Holdable item;
}

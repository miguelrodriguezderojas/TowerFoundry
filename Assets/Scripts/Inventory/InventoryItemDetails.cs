using System;

// Presentation adapters reuse each instance's events without coupling the slot to item types.
internal abstract class InventoryItemDetails : IDisposable
{
    public abstract string Text { get; }
    public abstract void Dispose();

    public static InventoryItemDetails Bind(Holdable item, Action changed)
    {
        if (item is HandWeapon weapon) return new WeaponDetails(weapon, changed);
        if (item is IPlayerCurrencyContainer container) return new CurrencyDetails(container, changed);
        return null;
    }

    private sealed class WeaponDetails : InventoryItemDetails
    {
        private readonly HandWeapon weapon;
        private readonly Action changed;

        public WeaponDetails(HandWeapon weapon, Action changed)
        {
            this.weapon = weapon;
            this.changed = changed;
            weapon.OnWeaponUpdated += HandleChanged;
        }

        public override string Text => $"{weapon.GetAmmoInMagazine()} / {weapon.GetAmmoInReserve()}";
        private void HandleChanged(HandWeapon _) => changed();
        public override void Dispose() => weapon.OnWeaponUpdated -= HandleChanged;
    }

    private sealed class CurrencyDetails : InventoryItemDetails
    {
        private readonly IPlayerCurrencyContainer container;
        private readonly Action changed;

        public CurrencyDetails(IPlayerCurrencyContainer container, Action changed)
        {
            this.container = container;
            this.changed = changed;
            container.OnCurrencyChanged += changed;
        }

        public override string Text => container.CurrentAmount.ToString();
        public override void Dispose() => container.OnCurrencyChanged -= changed;
    }
}

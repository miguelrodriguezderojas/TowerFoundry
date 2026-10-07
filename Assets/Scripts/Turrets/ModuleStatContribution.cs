// Runtime binding: shared stat assets never store references to individual items.
public sealed class ModuleStatContribution
{
    private readonly StatContribution definition;
    public TurretModule Source { get; }

    public ModuleStatContribution(StatContribution definition, TurretModule turretModule)
    {
        this.definition = definition;
        Source = turretModule;
    }

    public float GetCurrentFlatValue() => definition.GetCurrentFlatAmount(Source);
    public float GetCurrentValueModifier() => definition.GetCurrentValueModifier(Source);
}

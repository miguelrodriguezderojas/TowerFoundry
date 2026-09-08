// Runtime binding: shared stat assets never store references to individual items.
public sealed class ModuleStatContribution
{
    private readonly StatContribution definition;
    public BuiltModule Source { get; }

    public ModuleStatContribution(StatContribution definition, BuiltModule source)
    {
        this.definition = definition;
        Source = source;
    }

    public int GetCurrentFlatValue() => definition.GetCurrentFlatValue(Source);
    public float GetCurrentValueModifier() => definition.GetCurrentValueModifier(Source);
}

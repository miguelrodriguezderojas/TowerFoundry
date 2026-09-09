using System.Collections.Generic;

public sealed class TurretCombatCapabilities
{
    private readonly List<HitType> types = new();
    private readonly List<HitEffect> effects = new();
    public IEnumerable<HitType> HitTypes => types;
    public IEnumerable<HitEffect> HitEffects => effects;

    public void Rebuild(IEnumerable<BuiltModule> modules)
    {
        types.Clear();
        effects.Clear();
        var typeIds = new HashSet<HitTypeType>();
        var effectIds = new HashSet<HitEffectType>();
        foreach (var module in modules)
        {
            if (module == null || module.Instance.State != ModuleState.Mounted) continue;
            var definition = module.GetModuleDefinition();
            if (definition.hitTypes != null)
                foreach (var type in definition.hitTypes)
                    if (type != null && type.Type != HitTypeType.None && typeIds.Add(type.Type)) types.Add(type);
            if (definition.hitEffects != null)
                foreach (var effect in definition.hitEffects)
                    if (effect != null && effectIds.Add(effect.Type)) effects.Add(effect);
        }
    }
}

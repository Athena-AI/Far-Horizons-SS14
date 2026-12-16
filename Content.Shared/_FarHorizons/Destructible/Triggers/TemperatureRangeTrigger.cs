using Content.Shared.Damage.Components;
using Content.Shared.Destructible;
using Content.Shared.Destructible.Thresholds.Triggers;
using Content.Shared.Temperature.Components;
using Robust.Shared.Serialization;

namespace Content.Shared._FarHorizons.Destructible.Thresholds.Triggers;

/// <summary>
/// A trigger that will activate when a defined temperature is reached whether it be a min or max.
/// </summary>
[Serializable, NetSerializable]
[DataDefinition]
public sealed partial class TemperatureRangeTrigger : IThresholdTrigger
{
    /// <summary>
    /// The max temperature for this threshold to trigger
    /// </summary>
    [DataField]
    public float Max = float.MaxValue;

    /// <summary>
    /// The min temperature for this threshold to trigger
    /// </summary>
    [DataField]
    public float Min = float.MinValue; 

    public bool Reached(Entity<DamageableComponent> damageable, SharedDestructibleSystem system)
    {
        var _entityManager = IoCManager.Resolve<IEntityManager>();

        if(!_entityManager.TryGetComponent<TemperatureComponent>(damageable.Owner, out var tempComp))
            return false;

        return tempComp.CurrentTemperature <= Min || tempComp.CurrentTemperature >= Max;
    }
}

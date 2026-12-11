using Content.Shared._FarHorizons.DirectionalOverride;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;

namespace Content.Client._FarHorizons.DirectionalOverride;

public sealed partial class DirectionalOverrideSystem : EntitySystem
{
    [Dependency] private IEyeManager _eye = default!;
    [Dependency] private SpriteSystem _sprite = default!;
    [Dependency] private TransformSystem _transform = default!;

    private EntityQuery<SpriteComponent> _spriteQuery;
    private Angle _lastEyeRotation;

    public override void Initialize()
    {
        base.Initialize();
        _spriteQuery = GetEntityQuery<SpriteComponent>();
    }

    [SubscribeLocalEvent]

    private void OnStartup(Entity<DirectionalOverrideComponent> ent, ref ComponentStartup args)
    {
        ent.Comp.CurrDirection = null;
        Refresh(ent, _eye.CurrentEye.Rotation);
    }

    [SubscribeLocalEvent]
    private void OnMove(Entity<DirectionalOverrideComponent> ent, ref MoveEvent args)
    {
        if (!args.ParentChanged && args.OldRotation.EqualsApprox(args.NewRotation))
            return;

        Refresh(ent, _eye.CurrentEye.Rotation);
    }

    public override void FrameUpdate(float frameTime)
    {
        base.FrameUpdate(frameTime);

        var eyeRot = _eye.CurrentEye.Rotation;
        if (eyeRot.EqualsApprox(_lastEyeRotation))
            return;

        _lastEyeRotation = eyeRot;

        var query = EntityQueryEnumerator<DirectionalOverrideComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            Refresh((uid, comp), eyeRot);
        }
    }

    private void Refresh(Entity<DirectionalOverrideComponent> ent, Angle eyeRot)
    {
        if (!_spriteQuery.TryComp(ent, out var sprite))
            return;

        var dir = (_transform.GetWorldRotation(ent) + eyeRot).GetCardinalDir();
        if (dir == ent.Comp.CurrDirection)
            return;

        ent.Comp.CurrDirection = dir;

        if (ent.Comp.Offsets.TryGetValue(dir, out var offset))
            _sprite.SetOffset((ent, sprite), offset);

        if (ent.Comp.DrawDepths.TryGetValue(dir, out var depth))
            _sprite.SetDrawDepth((ent, sprite), (int) depth);
    }
}
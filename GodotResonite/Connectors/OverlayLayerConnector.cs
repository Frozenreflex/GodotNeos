using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors;

public class OverlayLayerConnector : ComponentConnector<OverlayLayer>, IUpdater
{
    public override void ApplyChanges()
    {
        SlotConnector.ForceLayer = (byte) (Owner.Enabled ? LayerMask.Overlay : 0);
        SlotConnector.Owner.MarkChangeDirty();
    }

    public override void Destroy(bool destroyingWorld)
    {
        if (!destroyingWorld)
        {
            SlotConnector.ForceLayer = 0;
            SlotConnector.Owner?.MarkChangeDirty();
        }
        base.Destroy(destroyingWorld);
    }

    public void TickUpdate(float delta)
    {
        var node = SlotConnector.ForceGetNode3D();
        node.Position = Vector3.Zero;
        node.Rotation = Vector3.Zero;
        node.Basis = new Basis(node.Basis.GetRotationQuaternion()).Scaled(Vector3.One);
    }
}
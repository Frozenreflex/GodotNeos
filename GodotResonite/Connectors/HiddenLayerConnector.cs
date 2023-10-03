using FrooxEngine;

namespace GodotNeos.Connectors;

public class HiddenLayerConnector : ComponentConnector<HiddenLayer>
{
    public override void ApplyChanges()
    {
        SlotConnector.ForceLayer = (byte) (Owner.Enabled ? LayerMask.Hidden : 0);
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
}
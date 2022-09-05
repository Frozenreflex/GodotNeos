using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class ComponentConnector<T> : Connector<T> where T : ImplementableComponent<IConnector>
    {
        protected SlotConnector slotConnector { get; private set; }
        protected Spatial attachedSpatial { get; private set; }
        public override void Initialize()
        {
            slotConnector = (SlotConnector)Owner.Slot.Connector;
            attachedSpatial = slotConnector.RequestSpatial();
        }
        public override void ApplyChanges()
        {
        }
        public override void Destroy(bool destroyingWorld)
        {
            if (slotConnector != null && !destroyingWorld) slotConnector.FreeSpatial();
            slotConnector = null;
            attachedSpatial = null;
        }
    }
}
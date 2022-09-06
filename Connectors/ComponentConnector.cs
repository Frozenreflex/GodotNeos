using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class ComponentConnector<T> : Connector<T> where T : ImplementableComponent<IConnector>
    {
        protected SlotConnector SlotConnector { get; private set; }
        protected Spatial AttachedSpatial { get; private set; }
        public override void Initialize()
        {
            SlotConnector = (SlotConnector)Owner.Slot.Connector;
            AttachedSpatial = SlotConnector.RequestSpatial();
        }
        public override void ApplyChanges()
        {
        }
        public override void Destroy(bool destroyingWorld)
        {
            if (SlotConnector != null && !destroyingWorld) SlotConnector.FreeSpatial();
            SlotConnector = null;
            AttachedSpatial = null;
        }
    }
}
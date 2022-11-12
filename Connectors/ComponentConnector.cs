using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class ComponentConnector<T> : Connector<T> where T : ImplementableComponent<IConnector>
    {
        protected SlotConnector SlotConnector { get; private set; }
        protected Node3D AttachedNode3D { get; private set; }

        public override void Initialize()
        {
            SlotConnector = (SlotConnector) Owner.Slot.Connector;
            AttachedNode3D = SlotConnector.RequestNode3D();
        }

        public override void ApplyChanges()
        {
        }

        public override void Destroy(bool destroyingWorld)
        {
            if (SlotConnector != null && !destroyingWorld) SlotConnector.FreeNode3D();
            SlotConnector = null;
            AttachedNode3D = null;
        }
    }
}
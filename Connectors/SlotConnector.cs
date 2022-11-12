using FrooxEngine;
using Godot;
using Object = Godot.Object;

namespace GodotNeos.Connectors
{
    public class SlotConnector : Connector<Slot>, ISlotConnector, IConnector
    {
        internal byte forceLayer;
        public byte Layer;
        private Slot _lastParent;
        private ushort Node3DRequests;
        private SlotConnector parentConnector;
        private bool shouldDestroy;
        public WorldConnector WorldConnector => (WorldConnector) World.Connector;

        public Node3D GeneratedNode3D { get; private set; }

        //public int Layer => GeneratedNode3D?.layer ?? 0;
        public Node3D ForceGetNode3D() => GeneratedNode3D ?? ReturnGenerateNode3D();

        public Node3D RequestNode3D()
        {
            Node3DRequests++;
            return ForceGetNode3D();
        }

        public void FreeNode3D()
        {
            Node3DRequests--;
            TryDestroy();
        }

        private void TryDestroy(bool destroyingWorld = false)
        {
            if (!shouldDestroy || Node3DRequests != 0)
                return;
            if (!destroyingWorld)
            {
                if (Object.IsInstanceValid(GeneratedNode3D)) GeneratedNode3D.QueueFree();
                parentConnector?.FreeNode3D();
            }

            GeneratedNode3D = null;
            _lastParent = null;
            parentConnector = null;
        }

        private Node3D ReturnGenerateNode3D()
        {
            GenerateNode3D();
            return GeneratedNode3D;
        }

        private void GenerateNode3D()
        {
            GeneratedNode3D = new Node3D();
            GeneratedNode3D.Name = Owner.Name.GetUniqueName();
            UpdateParent();
            UpdateLayer();
            SetData();
        }

        private void UpdateParent()
        {
            if (_lastParent == Owner.Parent && !Owner.IsRootSlot) return;
            _lastParent = Owner.Parent;
            parentConnector?.FreeNode3D();
            Node3D Node3D;
            if (Owner.Parent != null)
            {
                parentConnector = (SlotConnector) Owner.Parent.Connector;
                Node3D = parentConnector.RequestNode3D();
                GeneratedNode3D?.GetParent()?.RemoveChild(GeneratedNode3D);
            }
            else
                Node3D = ((WorldConnector) Owner.World.Connector).SlotRoot;

            Node3D.AddChild(GeneratedNode3D);
        }

        private void UpdateLayer()
        {
            var num = forceLayer <= 0 ? parentConnector?.Layer : forceLayer;
            if (num != null && num.Value != Layer)
            {
                //todo:???
                //SetHiearchyLayer(GeneratedNode3D, num);
                Layer = num.Value;
            }
        }

        private void SetData()
        {
            GeneratedNode3D.Visible = Owner.ActiveSelf;
            GeneratedNode3D.Position = Owner.Position_Field.Value.ToGodot();
            GeneratedNode3D.Rotation = Owner.Rotation_Field.Value.ToGodot().GetEuler();
            GeneratedNode3D.Scale = Owner.Scale_Field.Value.ToGodot();
        }

        private void UpdateData()
        {
            if (Owner.ActiveSelf_Field.GetWasChangedAndClear()) GeneratedNode3D.Visible = Owner.ActiveSelf;
            if (Owner.Position_Field.GetWasChangedAndClear())
                GeneratedNode3D.Position = Owner.Position_Field.Value.ToGodot();
            if (Owner.Rotation_Field.GetWasChangedAndClear())
                GeneratedNode3D.Rotation = Owner.Rotation_Field.Value.ToGodot().GetEuler();
            if (Owner.Scale_Field.GetWasChangedAndClear()) GeneratedNode3D.Scale = Owner.Scale_Field.Value.ToGodot();
        }

        public override void Initialize()
        {
        }

        public override void ApplyChanges()
        {
            if (GeneratedNode3D == null || !Object.IsInstanceValid(GeneratedNode3D)) return;
            var parent = Owner.Parent;
            if (parent?.Connector != parentConnector && parent != null) UpdateParent();
            UpdateLayer();
            UpdateData();
        }

        public override void Destroy(bool destroyingWorld)
        {
            shouldDestroy = true;
            TryDestroy(destroyingWorld);
        }
    }
}
using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors;

public class SlotConnector : Connector<Slot>, ISlotConnector
{
    internal byte ForceLayer;
    public byte Layer;
    private Slot _lastParent;
    private ushort _node3DRequests;
    private SlotConnector _parentConnector;
    private bool _shouldDestroy;
    public WorldConnector WorldConnector => (WorldConnector) World.Connector;

    public Node3D GeneratedNode3D { get; private set; }

    //public int Layer => GeneratedNode3D?.layer ?? 0;
    public Node3D ForceGetNode3D() => GeneratedNode3D ?? ReturnGenerateNode3D();

    public Node3D RequestNode3D()
    {
        _node3DRequests++;
        return ForceGetNode3D();
    }

    public void FreeNode3D()
    {
        _node3DRequests--;
        TryDestroy();
    }

    private void TryDestroy(bool destroyingWorld = false)
    {
        if (!_shouldDestroy || _node3DRequests != 0)
            return;
        if (!destroyingWorld)
        {
            if (GodotObject.IsInstanceValid(GeneratedNode3D)) GeneratedNode3D.QueueFree();
            _parentConnector?.FreeNode3D();
        }

        GeneratedNode3D = null;
        _lastParent = null;
        _parentConnector = null;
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
        _parentConnector?.FreeNode3D();
        Node3D Node3D;
        if (Owner.Parent != null)
        {
            _parentConnector = (SlotConnector) Owner.Parent.Connector;
            Node3D = _parentConnector.RequestNode3D();
            GeneratedNode3D?.GetParent()?.RemoveChild(GeneratedNode3D);
        }
        else
            Node3D = ((WorldConnector) Owner.World.Connector).SlotRoot;

        Node3D.AddChild(GeneratedNode3D);
    }

    private void UpdateLayer()
    {
        byte num;
        if (ForceLayer <= 0)
        {
            num = _parentConnector?.Layer ?? 0;
        }
        else
        {
            num = ForceLayer;
        }
        Layer = num;
    }

    private void SetData()
    {
        GeneratedNode3D.Visible = Owner.ActiveSelf;
        GeneratedNode3D.Position = Owner.Position_Field.Value.ToGodotPosition();
        GeneratedNode3D.Rotation = Owner.Rotation_Field.Value.ToGodot().Normalized().GetEuler();
        GeneratedNode3D.Scale = Owner.Scale_Field.Value.ToGodot();
    }

    private void UpdateData()
    {
        if (Owner.ActiveSelf_Field.GetWasChangedAndClear()) GeneratedNode3D.Visible = Owner.ActiveSelf;
        if (Owner.Position_Field.GetWasChangedAndClear())
            GeneratedNode3D.Position = Owner.Position_Field.Value.ToGodotPosition();
        if (Owner.Rotation_Field.GetWasChangedAndClear())
            GeneratedNode3D.Rotation = Owner.Rotation_Field.Value.ToGodot().Normalized().GetEuler();
        if (Owner.Scale_Field.GetWasChangedAndClear()) GeneratedNode3D.Scale = Owner.Scale_Field.Value.ToGodot();
    }

    public override void Initialize()
    {
    }

    public override void ApplyChanges()
    {
        if (GeneratedNode3D == null || !GodotObject.IsInstanceValid(GeneratedNode3D)) return;
        var parent = Owner.Parent;
        if (parent?.Connector != _parentConnector && parent != null) UpdateParent();
        UpdateLayer();
        UpdateData();
    }

    public override void Destroy(bool destroyingWorld)
    {
        _shouldDestroy = true;
        TryDestroy(destroyingWorld);
    }
}
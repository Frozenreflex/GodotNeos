using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
	public class SlotConnector : Connector<Slot>, ISlotConnector, IConnector
	{
		internal byte forceLayer;
		private Slot _lastParent;
		private ushort spatialRequests;
		private SlotConnector parentConnector;
		private bool shouldDestroy;
		public WorldConnector WorldConnector => (WorldConnector)World.Connector;
		public Spatial GeneratedSpatial { get; private set; }
		//public int Layer => GeneratedSpatial?.layer ?? 0;
		public Spatial ForceGetSpatial()
		{
			if (GeneratedSpatial == null) GenerateSpatial();
			return GeneratedSpatial;
		}
		public Spatial RequestSpatial()
		{
			spatialRequests++;
			return ForceGetSpatial();
		}
		public void FreeSpatial()
		{
			spatialRequests--;
			TryDestroy();
		}
		private void TryDestroy(bool destroyingWorld = false)
		{
			if (!shouldDestroy || spatialRequests != 0)
				return;
			if (!destroyingWorld)
			{
				if (Object.IsInstanceValid(GeneratedSpatial))
				{
					GeneratedSpatial.QueueFree();
				}
				parentConnector?.FreeSpatial();
			}
			GeneratedSpatial = null;
			_lastParent = null;
			parentConnector = null;
		}
		private void GenerateSpatial()
		{
			GeneratedSpatial = new Spatial();
			GeneratedSpatial.Name = Owner.Name.GetUniqueName();
			UpdateParent();
			UpdateLayer();
			SetData();
		}
		private void UpdateParent()
		{
			if (_lastParent == Owner.Parent && !Owner.IsRootSlot) return;
			_lastParent = Owner.Parent;
			parentConnector?.FreeSpatial();
			Spatial spatial;
			if (Owner.Parent != null)
			{
				parentConnector = (SlotConnector)Owner.Parent.Connector;
				spatial = parentConnector.RequestSpatial();
				GeneratedSpatial?.GetParent()?.RemoveChild(GeneratedSpatial);
			}
			else
				spatial = ((WorldConnector) Owner.World.Connector).SlotRoot;
			spatial.AddChild(GeneratedSpatial);
		}
		private void UpdateLayer()
		{
			/*
			int num = ((forceLayer <= 0) ? _transform.parent.Spatial.layer : forceLayer);
			if (num != GeneratedSpatial.layer)
			{
				SetHiearchyLayer(GeneratedSpatial, num);
			}
			*/
		}
		private void SetData()
		{
			GeneratedSpatial.Visible = Owner.ActiveSelf;
			GeneratedSpatial.Translation = Owner.Position_Field.Value.ToGodot();
			GeneratedSpatial.Rotation = Owner.Rotation_Field.Value.ToGodot().GetEuler();
			GeneratedSpatial.Scale = Owner.Scale_Field.Value.ToGodot();
		}
		private void UpdateData()
		{
			if (Owner.ActiveSelf_Field.GetWasChangedAndClear()) GeneratedSpatial.Visible = Owner.ActiveSelf;
			if (Owner.Position_Field.GetWasChangedAndClear())
				GeneratedSpatial.Translation = Owner.Position_Field.Value.ToGodot();
			if (Owner.Rotation_Field.GetWasChangedAndClear())
				GeneratedSpatial.Rotation = Owner.Rotation_Field.Value.ToGodot().GetEuler();
			if (Owner.Scale_Field.GetWasChangedAndClear()) GeneratedSpatial.Scale = Owner.Scale_Field.Value.ToGodot();
		}
		
		public override void Initialize()
		{
		}
		public override void ApplyChanges()
		{
			if (GeneratedSpatial == null || !Object.IsInstanceValid(GeneratedSpatial)) return;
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

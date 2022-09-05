using FrooxEngine;
using Godot;
using World = FrooxEngine.World;

namespace GodotNeos.Connectors
{
	public class WorldConnector : IWorldConnector
	{
		public World Owner { get; private set; }
		public Spatial WorldRoot { get; private set; }
		
		public void Initialize(World owner)
		{
			Owner = owner;
			var worldManagerConnector = Owner.WorldManager.Connector as WorldManagerConnector;
			WorldRoot = new Spatial();
			WorldRoot.Hide();
			worldManagerConnector.Root.AddChild(WorldRoot);
			WorldRoot.Transform = Transform.Identity;
		}

		public void ChangeFocus(World.WorldFocus focus)
		{
			switch (focus)
			{
				case World.WorldFocus.Focused:
				case World.WorldFocus.Overlay:
					WorldRoot.Show();
					break;
				case World.WorldFocus.PrivateOverlay:
					WorldRoot.Show();
					//SetLayerRecursively(WorldRoot.transform, LayerMask.NameToLayer("Private"));
					break;
				case World.WorldFocus.Background:
					WorldRoot.Hide();
					break;
			}
		}
		/*
		private static void SetLayerRecursively(Transform transform, int layer)
		{
			transform.gameObject.layer = layer;
			for (int i = 0; i < transform.childCount; i++)
			{
				SetLayerRecursively(transform.GetChild(i), layer);
			}
		}
		*/
		public void Destroy()
		{
			if (!Object.IsInstanceValid(WorldRoot)) return;
			WorldRoot.QueueFree();
			WorldRoot = null;
			Owner = null;
		}
		
		
	}
}

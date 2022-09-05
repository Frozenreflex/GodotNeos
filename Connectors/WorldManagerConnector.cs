using System.Numerics;
using System.Threading.Tasks;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using Vector3 = System.Numerics.Vector3;
using World = FrooxEngine.World;

namespace GodotNeos.Connectors
{
	public class WorldManagerConnector : IWorldManagerConnector
	{
		public Spatial Root { get; private set; }

		public async Task Initialize(WorldManager owner)
		{
			Root = new Spatial();
			Root.Name = "NEOS";
			GodotFrooxEngineRunner.Root.CallDeferred("add_child", Root);;
			Root.Transform = Transform.Identity;
		}

		public void WorldAdded(World world)
		{
		}

		public void WorldRemoved(World world)
		{
		}
	}
}

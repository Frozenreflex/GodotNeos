using System.Threading.Tasks;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using World = FrooxEngine.World;

namespace GodotNeos.Connectors
{
    public class WorldManagerConnector : IWorldManagerConnector
    {
        public Node3D Root { get; private set; }

        public Task Initialize(WorldManager owner)
        {
            Root = new Node3D();
            Root.Name = "NEOS";
            //GodotFrooxEngineRunner.Root.AddChild(Root);
            GodotFrooxEngineRunner.Root.CallDeferred("add_child", Root);
            Root.Transform = Transform3D.Identity;
            return Task.CompletedTask;
        }

        public void WorldAdded(World world)
        {
        }

        public void WorldRemoved(World world)
        {
        }
    }
}
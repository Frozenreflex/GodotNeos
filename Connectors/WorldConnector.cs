using System.Linq;
using FrooxEngine;
using Godot;
using Object = Godot.Object;
using World = FrooxEngine.World;

namespace GodotNeos.Connectors
{
    public class WorldConnector : IWorldConnector
    {
        public World Owner { get; private set; }

        //the main root of the world, only SlotRoot and MiscRoot get parented under this
        public Node3D WorldRoot { get; private set; }

        //all slots and most associated connectors get parented under here, this Node3D gets moved with the camera
        public Node3D SlotRoot { get; private set; }

        //any misc connectors that need to use global transforms go under here so they don't get moved by the camera
        public Node3D MiscRoot { get; private set; }

        public void Initialize(World owner)
        {
            Owner = owner;
            var worldManagerConnector = Owner.WorldManager.Connector as WorldManagerConnector;
            WorldRoot = new Node3D();
            WorldRoot.Name = $"World {owner.Name}".GetUniqueName();
            //WorldRoot.Hide();
            worldManagerConnector.Root.AddChild(WorldRoot);
            SlotRoot = new Node3D();
            SlotRoot.Name = $"Slots".GetUniqueName();
            WorldRoot.CallDeferred("add_child", SlotRoot);
            MiscRoot = new Node3D();
            MiscRoot.Name = $"Misc".GetUniqueName();
            WorldRoot.CallDeferred("add_child", MiscRoot);
            //WorldRoot.Transform = Transform.Identity;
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
                    foreach (MeshInstance3D mesh in WorldRoot.GetChildren().Where(i => i is MeshInstance3D))
                    {
                        //mesh.SetLayerMaskValue();
                    }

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
            MiscRoot = null;
            SlotRoot = null;
            Owner = null;
        }
    }
}
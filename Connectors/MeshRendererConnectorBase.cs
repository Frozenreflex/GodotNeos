using System;
using System.Linq;
using System.Threading.Tasks;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using Material = Godot.Material;

namespace GodotNeos.Connectors;

[Flags]
public enum LayerMask
{
    Main = 1,
    Hidden = 2,
    Overlay = 4,
}
public class MeshRendererConnectorBase<T> : ComponentConnector<T>, IUpdater where T : MeshRenderer
{
    public MeshInstance3D Instance;
    private Material[] _materials;
    protected bool meshWasChanged { get; private set; }
    protected int materialCount { get; private set; }

    public override void ApplyChanges()
    {
        if (Owner.Mesh.IsAssetAvailable)
        {
            if (Instance == null || !GodotObject.IsInstanceValid(Instance))
            {
                Instance = new MeshInstance3D();
                AttachedNode3D.AddChild(Instance);
                //todo: what layer should be used for private overlays?
                if (Owner.World.Focus == World.WorldFocus.PrivateOverlay)
                    Instance.SetLayerMaskValue(20, false);
                OnAttachRenderer();
                Instance.Mesh = Owner.Mesh.Asset.GetGodot();
            }

            meshWasChanged = Owner.Mesh.GetWasChangedAndClear();
            if (meshWasChanged) Instance.Mesh = Owner.Mesh.Asset.GetGodot();
            if (Owner.MaterialsChanged || meshWasChanged)
            {
                Owner.MaterialsChanged = false;
                materialCount = 1;
                var mat = GodotFrooxEngineRunner.PlaceholderMaterial;
                //Material material = (Owner.IsLocalElement ? MaterialConnector.InvisibleMaterial : MaterialConnector.NullMaterial);
                if (Owner.Materials.Count > 0 && Instance.Mesh != null)
                {
                    if (Instance.GetSurfaceOverrideMaterialCount() > 0)
                    {
                        for (var i = 0; i < Owner.Materials.Count; i++)
                        {
                            var m = Owner.Materials[i]?.Asset.GetGodot(mat);
                            Instance.SetSurfaceOverrideMaterial(i, m);
                            if (Owner.Materials[i] is TextUnlitMaterial)
                            {
                                GD.Print(Owner.Slot.ParentHierarchyToString());
                                GD.Print(Instance.Name);
                                GD.Print(m == mat);
                            }
                        }

                        materialCount = Owner.Materials.Count;
                    }
                }
            }

            //material property blocks are NOT supported
            var enabled = Owner.Enabled;
            Instance.Visible = enabled;
            if (Owner.SortingOrder.GetWasChangedAndClear())
            {
                //MeshRenderer.sortingOrder = base.Owner.SortingOrder.Value;
            }

            if (Owner.ShadowCastMode.GetWasChangedAndClear())
                Instance.CastShadow = Owner.ShadowCastMode.Value.ToGodot();
            if (Owner.MotionVectorMode.GetWasChangedAndClear())
            {
                //MeshRenderer.motionVectorGenerationMode = base.Owner.MotionVectorMode.Value.ToUnity();
            }
        }
        else CleanupRenderer(false);
    }

    public override void Destroy(bool destroyingWorld)
    {
        CleanupRenderer(destroyingWorld);
        Instance = null;
        base.Destroy(destroyingWorld);
    }

    private void CleanupRenderer(bool destroyingWorld)
    {
        if (!destroyingWorld && GodotObject.IsInstanceValid(Instance))
        {
            Instance.QueueFree();
            Instance = null;
        }

        OnCleanupRenderer();
    }

    protected virtual void OnAttachRenderer()
    {
    }

    protected virtual void OnCleanupRenderer()
    {
    }

    public virtual void TickUpdate(float delta)
    {
        var layer = SlotConnector.Layer;
        
    }
}
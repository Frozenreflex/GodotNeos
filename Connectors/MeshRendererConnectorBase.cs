using System.Threading.Tasks;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;
using Material = Godot.Material;

namespace GodotNeos.Connectors
{
	public class MeshRendererConnectorBase<T> : ComponentConnector<T> where T : MeshRenderer
	{
		public MeshInstance3D Instance;
		private Material[] _materials;
		protected bool meshWasChanged { get; private set; }
		protected int materialCount { get; private set; }

		public override void ApplyChanges()
		{
			if (Owner.Mesh.IsAssetAvailable)
			{
				if (Instance == null || !Object.IsInstanceValid(Instance))
				{
					Instance = new MeshInstance3D();
					AttachedNode3D.AddChild(Instance);
					//gameObject.layer = base.attachedGameObject.layer;
					OnAttachRenderer();
					Instance.Mesh = Owner.Mesh.Asset.GetGodot();
				}
				meshWasChanged = Owner.Mesh.GetWasChangedAndClear();
				if (meshWasChanged) Instance.Mesh = Owner.Mesh.Asset.GetGodot();
				var flag = false;
				if (Owner.MaterialsChanged || meshWasChanged)
				{
					Owner.MaterialsChanged = false;
					flag = true;
					materialCount = 1;
					var mat = GodotFrooxEngineRunner.PlaceholderMaterial;
					//Material material = (Owner.IsLocalElement ? MaterialConnector.InvisibleMaterial : MaterialConnector.NullMaterial);
					if (Owner.Materials.Count > 0 && Instance.Mesh != null)
					{
						if (Instance.GetSurfaceOverrideMaterialCount() > 0)
						{
							for (var i = 0; i < Owner.Materials.Count; i++)
							{
								Instance.CallDeferred("set_surface_material", i, mat);
								//Instance.SetSurfaceMaterial(i, mat);
								//unityMaterials[i] = base.Owner.Materials[i]?.Asset.GetUnity(material);
							}
							materialCount = Owner.Materials.Count;
						}
					}
				}
				/*
				if (base.Owner.MaterialPropertyBlocksChanged || flag)
				{
					base.Owner.MaterialPropertyBlocksChanged = false;
					if (base.Owner.MaterialPropertyBlocks.Count > 0)
					{
						for (int j = 0; j < materialCount; j++)
						{
							if (j < base.Owner.MaterialPropertyBlocks.Count)
							{
								MeshRenderer.SetPropertyBlock(base.Owner.MaterialPropertyBlocks[j]?.Asset.GetUnity(), j);
							}
							else
							{
								MeshRenderer.SetPropertyBlock(null, j);
							}
						}
						usesMaterialPropertyBlocks = true;
					}
					else if (usesMaterialPropertyBlocks)
					{
						for (int k = 0; k < materialCount; k++)
						{
							MeshRenderer.SetPropertyBlock(null, k);
						}
						usesMaterialPropertyBlocks = false;
					}
				}
				*/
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
			if (!destroyingWorld && Object.IsInstanceValid(Instance))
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
	}
}

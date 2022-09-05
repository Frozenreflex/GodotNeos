using System;
using BaseX;
using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class SkinnedMeshRendererConnector : MeshRendererConnectorBase<SkinnedMeshRenderer>
    {
        private SkinnedMeshRendererConnector _proxySource;
        public Skeleton BoneSource;
        private bool _sendingBoundsUpdate;
        private SkinnedBounds _currentBoundsMethod = (SkinnedBounds)(-1);
        public bool LocalBoundingBoxAvailable { get; internal set; }
        public BoundingBox LocalBoundingBox { get; internal set; }
        public event Action BoundsUpdated;
        public override void ApplyChanges()
        {
            base.ApplyChanges();
            if (!Owner.Mesh.IsAssetAvailable) return;
            var flag = meshWasChanged;
            var bonesChanged = Owner.BonesChanged;
            var blendShapeWeightsChanged = Owner.BlendShapeWeightsChanged;
            var num = bonesChanged || flag;
            blendShapeWeightsChanged = blendShapeWeightsChanged || flag;
            if (BoneSource == null)
            {
                BoneSource = new Skeleton();
                ((WorldConnector)World.Connector).WorldRoot.AddChild(BoneSource);
                Instance.Skeleton = BoneSource.GetPath();
            }
            if (num)
            {
                Owner.BonesChanged = false;
                var num2 = Owner.Mesh.Asset?.Data?.BoneCount;
                var num3 = Owner.Mesh.Asset?.Data?.BlendShapeCount;
                var flag2 = num2 == 0 && num3 > 0;
                //TODO: the bone positions need to be constantly updated somewhere, we can't just parent them to a spatial
                BoneSource.ClearBones();
                for (var i = 0; i < num2; i++)
                {
                    BoneSource.AddBone(i.ToString());
                }
            }
            if (blendShapeWeightsChanged)
            {
                Owner.BlendShapeWeightsChanged = false;
                /*
                var valueOrDefault = (Owner.Mesh.Asset?.Data?.BlendShapeCount).GetValueOrDefault();
                var j = 0;
                var blendShapeWeights = Owner.BlendShapeWeights;
                for (var num6 = MathX.Min(valueOrDefault, blendShapeWeights.Count); j < num6; j++)
                {
                    base.MeshRenderer.SetBlendShapeWeight(j, blendShapeWeights[j]);
                }
                for (; j < valueOrDefault; j++)
                {
                    base.MeshRenderer.SetBlendShapeWeight(j, 0f);
                }
                */
            }
        }
        public override void Destroy(bool destroyingWorld)
        {
            BoneSource.QueueFree();
            base.Destroy(destroyingWorld);
        }
    }
}
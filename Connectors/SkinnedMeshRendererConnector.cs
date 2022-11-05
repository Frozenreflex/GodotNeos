using System;
using System.Linq;
using BaseX;
using FrooxEngine;
using Godot;
using GodotNeos.Scripts;

namespace GodotNeos.Connectors
{
    public class SkinnedMeshRendererConnector : MeshRendererConnectorBase<SkinnedMeshRenderer>, ISkinnedMeshRendererConnector, IUpdater
    {
        private SkinnedMeshRendererConnector _proxySource;
        public Skeleton3D BoneSource;
        private bool _sendingBoundsUpdate;
        private SkinnedBounds _currentBoundsMethod = (SkinnedBounds)(-1);
        public bool LocalBoundingBoxAvailable { get; internal set; }
        public BoundingBox LocalBoundingBox { get; internal set; }
        private int _boneCount;
        public event Action BoundsUpdated;
        
        public override void Initialize()
        {
            base.Initialize();
            BoneSource = new Skeleton3D();
            ((WorldConnector)World.Connector).MiscRoot.AddChild(BoneSource);
            BoneSource.Name = $"{Owner.Slot.Name} SkinnedMeshRendererConnectorBones".GetUniqueName();
            GodotFrooxEngineRunner.AddUpdater(this);
        }
        public override void ApplyChanges()
        {
            base.ApplyChanges();
            if (!Owner.Mesh.IsAssetAvailable) return;
            Instance.Skeleton ??= BoneSource.GetPath();
            var flag = meshWasChanged;
            var bonesChanged = Owner.BonesChanged;
            var blendShapeWeightsChanged = Owner.BlendShapeWeightsChanged;
            var num = bonesChanged || flag;
            blendShapeWeightsChanged = blendShapeWeightsChanged || flag;
            if (num)
            {
                Owner.BonesChanged = false;
                var num2 = Owner.Mesh.Asset?.Data?.BoneCount;
                var num3 = Owner.Mesh.Asset?.Data?.BlendShapeCount;
                var flag2 = num2 == 0 && num3 > 0;
                BoneSource.ClearBones();
                _boneCount = 0;
                if (num2.HasValue)
                {
                    var poses = ((MeshConnector) Owner.Mesh.Asset.Connector).BindPoses;
                    for (var i = 0; i < num2; i++)
                    {
                        BoneSource.AddBone(i.ToString());
                        if (i < poses.Count) BoneSource.SetBoneRest(i, poses[i]);
                        _boneCount++;
                    }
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
            GodotFrooxEngineRunner.RemoveUpdater(this);
            BoneSource?.QueueFree();
            base.Destroy(destroyingWorld);
        }
        public void TickUpdate(float delta)
        {
            var bones = Owner.Bones;
            var max = bones.Count;
            for (var i = 0; i < _boneCount; i++)
            {
                if (i > max) break;
                //todo: this is bad
                var transform = ((SlotConnector) Owner.Bones[i]?.Connector)?.ForceGetNode3D().GlobalTransform ?? ((WorldConnector)Owner.World.Connector).SlotRoot.Transform;
                BoneSource.SetBoneGlobalPoseOverride(i, transform, 1);
            }
        }
    }
}
using System;
using System.Collections.Generic;
using BaseX;
using FrooxEngine;
using Godot;

namespace GodotNeos.Connectors
{
    public class MeshConnector : AssetConnector, IMeshConnector
    {
        private ArrayMesh _mesh;
        private MeshUploadHint _uploadHint;
        private BoundingBox _bounds;
        private Action _uploadAction;
        private AssetIntegrated _onLoaded;
        public static volatile int MeshDataCount;
        public List<Transform3D> BindPoses = new();
        public ArrayMesh Mesh => _mesh;

        public void UpdateMeshData(MeshX meshx, MeshUploadHint uploadHint, BoundingBox bounds, AssetIntegrated onLoaded)
        {
            _mesh ??= new ArrayMesh();
            meshx.ToGodot(ref _mesh, ref BindPoses);
            _uploadAction = _uploadAction ?? Upload;
            _uploadHint = uploadHint;
            _bounds = bounds;
            _onLoaded = onLoaded;
        }

        private void Upload()
        {
            /*
            if (_mesh != null && !_mesh.isReadable)
            {
                if ((bool)_mesh)
                {
                    UnityEngine.Object.DestroyImmediate(_mesh, allowDestroyingAssets: true);
                }
                _mesh = null;
            }
            bool environmentInstanceChanged = false;
            if (_mesh == null)
            {
                _mesh = new UnityEngine.Mesh();
                environmentInstanceChanged = true;
                if (_uploadHint[MeshUploadHint.Flag.Dynamic])
                {
                    _mesh.MarkDynamic();
                }
            }
            meshGenData.Assign(_mesh, _uploadHint);
            _mesh.bounds = _bounds.ToGodot();
            _mesh.UploadMeshData(!_uploadHint[MeshUploadHint.Flag.Readable]);
            _onLoaded(environmentInstanceChanged);
            _onLoaded = null;
            */
            Engine.MeshUpdated();
        }

        public override void Unload()
        {
            _mesh = null;
        }
    }
}
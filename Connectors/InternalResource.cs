using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using FrooxEngine;
using Godot;
using Environment = System.Environment;
using File = System.IO.File;
using Path = System.IO.Path;

namespace GodotNeos.Connectors
{
    public class InternalResource : Node, IInternalResource
    {
        private struct LoadRequest
        {
            public string path;
            public TaskCompletionSource<System.IO.Stream> stream;
            public TaskCompletionSource<string> text;
        }

        private Queue<LoadRequest> loadRequests = new Queue<LoadRequest>();

        private bool hasRequests;

        public override void _Process(float delta)
        {
            if (!hasRequests)
            {
                return;
            }
            lock (loadRequests)
            {
                while (loadRequests.Count > 0)
                {
                    var loadRequest = loadRequests.Dequeue();
                    var path = Path.Combine(Environment.CurrentDirectory, loadRequest.path);
                    if (!File.Exists(path))
                    {
                        loadRequest.stream?.SetResult(null);
                        loadRequest.text?.SetResult(null);
                    }
                    if (loadRequest.stream != null)
                    {
                        var bytes = File.ReadAllBytes(path);
                        loadRequest.stream.SetResult(new MemoryStream(bytes));
                    }
                    else
                    {
                        var text = File.ReadAllText(path);
                        loadRequest.text.SetResult(text);
                    }
                }
                hasRequests = false;
            }
        }

        public Task<System.IO.Stream> ReadBinaryResource(string path)
        {
            var item = default(LoadRequest);
            item.path = path;
            item.stream = new TaskCompletionSource<System.IO.Stream>();
            lock (loadRequests)
            {
                loadRequests.Enqueue(item);
                hasRequests = true;
            }
            return item.stream.Task;
        }

        public Task<string> ReadTextResource(string path)
        {
            var item = default(LoadRequest);
            item.path = path;
            item.text = new TaskCompletionSource<string>();
            lock (loadRequests)
            {
                loadRequests.Enqueue(item);
                hasRequests = true;
            }
            return item.text.Task;
        }
    }
}
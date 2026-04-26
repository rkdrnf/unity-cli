using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using Object = UnityEngine.Object;

namespace UnityCliConnector.TestRunner
{
    /// <summary>
    /// Survives domain reloads via [InitializeOnLoad].
    /// Re-registers TestRunnerApi callbacks after PlayMode domain reload
    /// so RunFinished still fires and results are written to file.
    /// </summary>
    [InitializeOnLoad]
    public static class TestRunnerState
    {
        static TestRunnerState()
        {
            AssemblyReloadEvents.afterAssemblyReload += OnAfterAssemblyReload;
        }

        public static void MarkPending(int port, string filter)
        {
            var pending = new { port, filter = filter ?? "" };
            try
            {
                Directory.CreateDirectory(RunTests.StatusDir);
                File.WriteAllText(PendingFilePath(port), JsonConvert.SerializeObject(pending));
            }
            catch { }
        }

        public static void ClearPending(int port)
        {
            try
            {
                var path = PendingFilePath(port);
                if (File.Exists(path)) File.Delete(path);
            }
            catch { }
        }

        public struct PendingEntry
        {
            public int Port;
            public string Filter;
        }

        public static List<PendingEntry> ListPending()
        {
            var result = new List<PendingEntry>();
            try
            {
                if (!Directory.Exists(RunTests.StatusDir)) return result;
                foreach (var file in Directory.GetFiles(RunTests.StatusDir, "test-pending-*.json"))
                {
                    try
                    {
                        var json = File.ReadAllText(file);
                        var pending = JObject.Parse(json);
                        result.Add(new PendingEntry
                        {
                            Port   = pending["port"]?.Value<int>() ?? 0,
                            Filter = pending["filter"]?.Value<string>() ?? "",
                        });
                    }
                    catch { }
                }
            }
            catch { }
            return result;
        }

        public static int PurgeAllPending()
        {
            var deleted = 0;
            try
            {
                if (!Directory.Exists(RunTests.StatusDir)) return 0;
                foreach (var file in Directory.GetFiles(RunTests.StatusDir, "test-pending-*.json"))
                {
                    try { File.Delete(file); deleted++; } catch { }
                }
            }
            catch { }
            return deleted;
        }

        static void OnAfterAssemblyReload()
        {
            try
            {
                Directory.CreateDirectory(RunTests.StatusDir);
                foreach (var file in Directory.GetFiles(RunTests.StatusDir, "test-pending-*.json"))
                {
                    var json = File.ReadAllText(file);
                    var pending = JObject.Parse(json);
                    var port   = pending["port"]?.Value<int>() ?? 0;
                    var filter = pending["filter"]?.Value<string>();

                    if (port == 0) continue;

                    ReattachCallbacks(port, filter);
                }
            }
            catch { }
        }

        static void ReattachCallbacks(int port, string filter)
        {
            var passed  = new List<string>();
            var failed  = new List<string>();
            var skipped = new List<string>();

            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            var callbacks = new RunTests.TestCallbacks(
                onResult: r => RunTests.CollectResult(r, passed, failed, skipped),
                onFinished: _ =>
                {
                    Object.DestroyImmediate(api);
                    ClearPending(port);
                    RunTests.WriteResultsFile(port, passed, failed, skipped);
                }
            );

            api.RegisterCallbacks(callbacks);
        }

        static string PendingFilePath(int port) =>
            Path.Combine(RunTests.StatusDir, $"test-pending-{port}.json");
    }
}

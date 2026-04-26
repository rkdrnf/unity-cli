using UnityCliConnector.TestRunner;
using UnityEditor;
using UnityEngine;

namespace UnityCliConnector
{
    public class ConnectorStatusWindow : EditorWindow
    {
        [MenuItem("Tools/Unity CLI/Server Status")]
        static void Open() => GetWindow<ConnectorStatusWindow>("Unity CLI Server");

        void OnEnable() => EditorApplication.update += Repaint;
        void OnDisable() => EditorApplication.update -= Repaint;

        void OnGUI()
        {
            var running = HttpServer.IsRunning;
            var state = Heartbeat.CurrentState;

            EditorGUILayout.Space(6);

            // Status row
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Status", GUILayout.Width(60));
            var dot = running ? "●" : "○";
            var color = running ? Color.green : Color.gray;
            var prev = GUI.color;
            GUI.color = color;
            GUILayout.Label(dot, GUILayout.Width(18));
            GUI.color = prev;
            GUILayout.Label(running ? "Running" : "Stopped");
            EditorGUILayout.EndHorizontal();

            if (running)
            {
                EditorGUILayout.BeginHorizontal();
                GUILayout.Label("Port", GUILayout.Width(60));
                GUILayout.Label(HttpServer.Port.ToString());
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                GUILayout.Label("State", GUILayout.Width(60));
                GUILayout.Label(state);
                EditorGUILayout.EndHorizontal();
            }

            var pendingCommands = HttpServer.PendingCount;
            var pendingTests = TestRunnerState.ListPending();

            EditorGUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Queued", GUILayout.Width(60));
            GUILayout.Label(pendingCommands.ToString());
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            GUILayout.Label("Pending tests", GUILayout.Width(90));
            GUILayout.Label(pendingTests.Count.ToString());
            EditorGUILayout.EndHorizontal();

            foreach (var entry in pendingTests)
            {
                var detail = string.IsNullOrEmpty(entry.Filter)
                    ? $"port {entry.Port}"
                    : $"port {entry.Port} — {entry.Filter}";
                EditorGUILayout.LabelField("    " + detail);
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();

            if (running)
            {
                if (GUILayout.Button("Stop"))
                    HttpServer.ManualStop();
                if (GUILayout.Button("Restart"))
                {
                    HttpServer.ManualStop();
                    HttpServer.ManualStart();
                }
            }
            else
            {
                if (GUILayout.Button("Start"))
                    HttpServer.ManualStart();
            }

            using (new EditorGUI.DisabledScope(pendingCommands == 0 && pendingTests.Count == 0))
            {
                if (GUILayout.Button("Purge"))
                {
                    var faulted = HttpServer.PurgePending();
                    var deleted = TestRunnerState.PurgeAllPending();
                    Debug.Log($"[UnityCliConnector] Purged {faulted} pending command(s), {deleted} pending test file(s)");
                }
            }

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(4);
        }
    }
}

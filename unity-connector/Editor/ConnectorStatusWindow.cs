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

            EditorGUILayout.EndHorizontal();
            EditorGUILayout.Space(4);
        }
    }
}

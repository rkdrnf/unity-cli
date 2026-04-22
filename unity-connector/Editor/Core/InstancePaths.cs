using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace UnityCliConnector
{
    internal static class InstancePaths
    {
        static readonly string s_Dir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".unity-cli", "instances");

        static string s_ProjectPath;
        static string s_ProjectKey;

        public static string DirectoryPath => s_Dir;

        public static string ProjectPath
        {
            get
            {
                if (s_ProjectPath != null) return s_ProjectPath;
                s_ProjectPath = Application.dataPath.Replace("/Assets", "");
                return s_ProjectPath;
            }
        }

        static string ProjectKey
        {
            get
            {
                if (s_ProjectKey != null) return s_ProjectKey;

                using var md5 = MD5.Create();
                var hash = BitConverter.ToString(md5.ComputeHash(Encoding.UTF8.GetBytes(ProjectPath)))
                    .Replace("-", "").Substring(0, 16).ToLower();
                s_ProjectKey = hash;
                return s_ProjectKey;
            }
        }

        public static string GetStatusFilePath() => Path.Combine(s_Dir, $"{ProjectKey}.json");

        public static string GetPortFilePath() => Path.Combine(s_Dir, $"{ProjectKey}.port");
    }
}

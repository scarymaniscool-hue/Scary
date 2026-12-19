using System.Text;
using System.Threading;
using UnityEngine;
using UnityEditor;
using UnityEditor.PackageManager;

public static class ProtectPackMan
{
    public static bool isMathematicsInstalled;
    public static bool isSystemInstalled;
    public static string currentVersionHash = "c89e3f1522ee3224db9584d79340ceaffd878c4add7a3821b59f2690ebc61aaf";
    [InitializeOnLoadMethod]
    private static void InitializeOnLoad()
    {
        if (isMathematicsInstalled && isSystemInstalled) return;
        var listRequest = Client.List(true);
        while (!listRequest.IsCompleted)
            Thread.Sleep(100);
        var packages = listRequest.Result;
        foreach (var package in packages)
        {
            if (package.source == PackageSource.Registry && package.name.Contains("com.unity.mathematics"))
            {
                isMathematicsInstalled = true;
                if (isSystemInstalled) return;
            }
        }
        if (!isMathematicsInstalled)
        {
            Client.Add("com.unity.mathematics");
            isMathematicsInstalled = true;
        }
        if (!System.IO.File.Exists("Assets/DexProtect/Editor/DexProtectEditor.dll"))
        {
            AssetDatabase.ImportPackage("Assets/DexProtect/AutoInstall.unitypackage", false);
            isSystemInstalled = true;
        }
        else
        {
            var sha = new System.Security.Cryptography.SHA256Managed();
            var stream = System.IO.File.OpenRead("Assets/DexProtect/Editor/DexProtectEditor.dll");
            var checksum = sha.ComputeHash(stream);
            stream.Close();
            if (!(currentVersionHash.Equals(System.BitConverter.ToString(checksum).Replace("-", ""), System.StringComparison.OrdinalIgnoreCase)))
            {
                Debug.Log("DexProtect: Replaced old Editor plugin");
                AssetDatabase.ImportPackage("Assets/DexProtect/AutoInstall.unitypackage", false);
                isSystemInstalled = true;
            }
        }
    }
}
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using TTSDK.Tool;

/// <summary>Observe the configured SDK output only; install TD after the exporter becomes idle.</summary>
[InitializeOnLoad]
public static class TikTokTDAutoInstall
{
    private static double s_nextCheck, s_stableSince;
    private static string s_stamp, s_checkedStamp;
    static TikTokTDAutoInstall() { EditorApplication.update += Check; }
    private static void Check()
    {
        double now=EditorApplication.timeSinceStartup;
        if (now < s_nextCheck) return;
        s_nextCheck=now+1;
        if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling ||
            EditorApplication.isUpdating || BuildPipeline.isBuildingPlayer) return;
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL ||
            !Array.Exists(PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL).Split(';'), x=>x=="WEB_TIKTOK")) return;
        var settings=StarkBuilderSettings.Instance;
        string folder=settings.webglPackagePath;
        if (string.IsNullOrEmpty(folder) || !File.Exists(Path.Combine(folder,"game.js")))
            folder=string.IsNullOrEmpty(settings.OutputDir) ? null : Path.Combine(settings.OutputDir,"tt-minigame");
        if (string.IsNullOrEmpty(folder)) return;
        string[] names={"game.js","game.json","webgl.framework.js"};
        string stamp=Path.GetFullPath(folder);
        foreach (string name in names) {
            string file=Path.Combine(folder,name);
            if (!File.Exists(file)) return;
            var info=new FileInfo(file);
            stamp+="|"+info.LastWriteTimeUtc.Ticks+":"+info.Length;
        }
        if (stamp == s_checkedStamp) return;
        if (stamp != s_stamp) { s_stamp=stamp; s_stableSince=now; return; }
        if (now-s_stableSince < 3d) return;
        s_checkedStamp=stamp;
        try {
            // A normal SDK export replaces game.js and removes our marker. No package scan or vendor patch.
            if (File.ReadAllText(Path.Combine(folder,"game.js")).StartsWith("// <golf-td-bootstrap>")) return;
            TikTokTDExport.Install(folder,settings.appId,PlayerSettings.bundleVersion);
            Debug.Log("[GolfTD] Automatically installed TD after the TikTok SDK export.");
        } catch (Exception ex) { Debug.LogWarning("[GolfTD] Automatic export installation needs attention: "+ex.Message); }
    }
}

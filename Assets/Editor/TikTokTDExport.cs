using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;
using TTSDK.Tool;

/// <summary>Runs the vendor exporter first, then installs early TD without editing vendor binaries.</summary>
public static class TikTokTDExport
{
    private const string Begin = "// <golf-td-bootstrap>";
    private const string End = "// </golf-td-bootstrap>";
    [MenuItem("Golf/TikTok TD/Build TikTok with TD")]
    public static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Exit Play before exporting.");
        if (!Array.Exists(PlayerSettings.GetScriptingDefineSymbolsForGroup(BuildTargetGroup.WebGL).Split(';'), x => x == "WEB_TIKTOK"))
            throw new InvalidOperationException("Select the TikTok platform (WEB_TIKTOK) before building.");
        var settings = StarkBuilderSettings.Instance;
        string output = settings.OutputDir;
        if (string.IsNullOrEmpty(output)) throw new InvalidOperationException("Set TikTok OutputDir first.");
        Directory.CreateDirectory(output);
        bool cancelled = false;
        // BuildWebGL includes the vendor PackageWebGLPackage conversion on success.
        if (!Builder.BuildWebGL(settings, output, out cancelled, null) || cancelled)
            throw new InvalidOperationException("TikTok export did not complete; TD installation skipped.");
        string project = settings.webglPackagePath;
        if (string.IsNullOrEmpty(project) || !File.Exists(Path.Combine(project,"game.js"))) project = Path.Combine(output,"tt-minigame");
        Install(project, settings.appId, PlayerSettings.bundleVersion);
    }
    [MenuItem("Golf/TikTok TD/Install TD into selected export")]
    public static void InstallSelected()
    {
        string folder = EditorUtility.OpenFolderPanel("Select TikTok export containing game.js", StarkBuilderSettings.Instance.webglPackagePath, "");
        if (!string.IsNullOrEmpty(folder)) Install(folder, StarkBuilderSettings.Instance.appId, PlayerSettings.bundleVersion);
    }
    public static void Install(string project, string platformAppId, string version)
    {
        string game = Path.Combine(project,"game.js");
        if (!File.Exists(game) || !File.Exists(Path.Combine(project,"game.json"))) throw new InvalidOperationException("Select the TikTok mini-game directory, containing game.js and game.json.");
        string text = File.ReadAllText(game);
        // Remove our own previous block only. Refuse unknown engine templates before writing anything.
        text = Regex.Replace(text, Regex.Escape(Begin) + @"[\s\S]*?" + Regex.Escape(End) + @"\r?\n?", "");
        text = Regex.Replace(text, @"\r?\n/\* <golf-td-progress> \*/[\s\S]*?/\* </golf-td-progress> \*/\r?\n?", "");
        const string needle = "gameManager.onLaunchProgress((e) => {";
        if (!text.Contains(needle)) throw new InvalidOperationException("Unknown TikTok game.js loader template; nothing written.");
        if (string.IsNullOrWhiteSpace(platformAppId) || !text.Contains(platformAppId)) throw new InvalidOperationException("Export App ID differs from TikTok settings; nothing written.");
        RequireNativeBridge(project);
        string gameName = ResolveGameName(PlayerSettings.productName);
        var config = new {game=gameName, gameId="KLT-1010", channel=19, channelName="TikTok", version,
            platformAppId, backendUrl="https://www.kltct.com/kltgame", appId="651402d82a254e1096444a144df78f74", serverUrl="https://global-receiver-ta.thinkingdata.cn"};
        string header = Begin + "\ntry { require('./golf-td/golf-td.js').start(" + JsonConvert.SerializeObject(config) + "); } catch (_) { console.warn('[GolfTD] Early startup failed; game continues'); }\n" + End + "\n";
        string progress = "\n/* <golf-td-progress> */\ntry { var r = typeof GameGlobal !== 'undefined' ? GameGlobal : globalThis; var pct = e.type === launchEventType.loadWasm ? 25 : e.type === launchEventType.compileWasm ? 50 : e.type === launchEventType.loadAssets ? 75 : 0; if (r.__golfTD && pct) r.__golfTD.milestone(pct); } catch (_) {}\n/* </golf-td-progress> */\n";
        text = header + text.Replace(needle, needle + progress);
        string source = Path.Combine(Application.dataPath,"TikTokTD"), dest = Path.Combine(project,"golf-td");
        foreach (string file in new[] {"golf-td.js","tdanalytics.mg.tt.min.js","LICENSE.txt"})
            if (!File.Exists(Path.Combine(source,file))) throw new FileNotFoundException("TD source missing", file);
        Directory.CreateDirectory(dest);
        foreach (string file in new[] {"golf-td.js","tdanalytics.mg.tt.min.js","LICENSE.txt"}) File.Copy(Path.Combine(source,file),Path.Combine(dest,file),true);
        File.WriteAllText(game, text, new UTF8Encoding(false));
        Validate(project);
        Debug.Log("[GolfTD] Installed and validated early TD: " + project);
    }
    public static void Validate(string project)
    {
        RequireNativeBridge(project);
        string text=File.ReadAllText(Path.Combine(project,"game.js"));
        if (Regex.Matches(text, Regex.Escape(Begin)).Count != 1 || !text.StartsWith(Begin) ||
            Regex.Matches(text,"/\\* <golf-td-progress> \\*/").Count != 1) throw new InvalidOperationException("TD loader validation failed.");
        var configMatch = Regex.Match(text, @"\.start\((\{[^\r\n]*\})\);");
        if (!configMatch.Success) throw new InvalidOperationException("TD export configuration missing.");
        var config = Newtonsoft.Json.Linq.JObject.Parse(configMatch.Groups[1].Value);
        if ((string)config["game"] != ResolveGameName(PlayerSettings.productName))
            throw new InvalidOperationException("TD export game differs from Unity Product Name; reinstall TD for this skin.");
        foreach (string file in new[] {"golf-td.js","tdanalytics.mg.tt.min.js","LICENSE.txt"})
            if (File.ReadAllText(Path.Combine(project,"golf-td",file)) != File.ReadAllText(Path.Combine(Application.dataPath,"TikTokTD",file)))
                throw new InvalidOperationException("TD runtime differs from project source: " + file);
    }
    public static string ResolveGameName(string productName)
    {
        if (string.IsNullOrWhiteSpace(productName)) throw new InvalidOperationException("Set Unity Product Name before exporting TD.");
        return productName.Trim();
    }
    public static void RequireNativeBridge(string project)
    {
        string framework=Path.Combine(project,"webgl.framework.js");
        if (!File.Exists(framework)) throw new InvalidOperationException("TD requires a rebuilt export containing webgl.framework.js; nothing installed.");
        string text=File.ReadAllText(framework);
        foreach (string symbol in new[] {"GolfTD_Command", "GolfTD_Poll", "GolfTD_Free", "GolfTD_RecoveryRequested"})
            if (!text.Contains(symbol)) throw new InvalidOperationException("Export is missing " + symbol + ". Rebuild Golf before installing TD.");
    }
}

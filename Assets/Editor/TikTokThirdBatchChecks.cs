using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Game;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

public static class TikTokThirdBatchChecks
{
    private const BindingFlags PrivateStatic=BindingFlags.Static|BindingFlags.NonPublic;
    private const BindingFlags PrivateInstance=BindingFlags.Instance|BindingFlags.NonPublic;
    private static int s_checks;
    private static void Check(bool valid,string label) { if (!valid) throw new InvalidOperationException("Third batch: "+label); s_checks++; }
    private static int Count(string name) => TikTokAnalytics.LocalEvents.Select(JObject.Parse).Count(e=>(string)e["name"]==name);
    [MenuItem("Golf/TikTok TD/Run Third Batch Checks")]
    public static void RunMenu() { Debug.Log(Run()); }
    public static string Run()
    {
        if (Application.isPlaying) throw new InvalidOperationException("Run outside Play.");
        s_checks=0;
        var singleton=typeof(ApplicationManager).GetProperty("singleton",PrivateStatic);
        var previous=singleton.GetValue(null,null);
        var preview=typeof(TikTokRuntimeConfig).GetField("s_editorPreview",PrivateStatic);
        object previousPreview=preview.GetValue(null);
        var root=new GameObject("__TDChecks");root.SetActive(false);root.hideFlags=HideFlags.HideAndDontSave;
        var app=root.AddComponent<ApplicationManager>();
        var data=ScriptableObject.CreateInstance<GameDatas>();
        var config=ScriptableObject.CreateInstance<GameConfig>();config.application=new GameConfig.ApplicationConfig();config.game=new GameConfig.GameSettings();
        try {
            typeof(ApplicationManager).GetField("m_gameDatas",PrivateInstance).SetValue(app,data);
            typeof(ApplicationManager).GetField("m_gameConfig",PrivateInstance).SetValue(app,config);
            typeof(ApplicationManager).GetField("m_gameAssets",PrivateInstance).SetValue(app,AssetDatabase.LoadAssetAtPath<GameAssets>("Assets/ScriptableObjects/GameAssets.asset"));
            singleton.SetValue(null,app,null);preview.SetValue(null,true);
            typeof(TikTokAnalytics).GetMethod("Reset",PrivateStatic).Invoke(null,null);
            // Legacy analytics disabled must not disable TD capture.
            config.application.enableAnalytics=false;
            TikTokAnalytics.Track("upgrade",new {source="coin"});Check(Count("upgrade")==1,"independent of legacy analytics flag");
            TikTokAnalytics.LoadDone();TikTokAnalytics.LoadDone();
            Check(TikTokAnalytics.LocalEvents.Select(JObject.Parse).Count(e=>(string)e["op"]=="load_done")==1,"ready once");
            data.lifetimeShots=1;TikTokAnalytics.BeginRound();TikTokAnalytics.EndRound(500,250,100);TikTokAnalytics.EndRound(500,250,100);
            Check(Count("shot_end")==1 && Count("record_break")==1,"round and record deduplicated");
            var end=TikTokAnalytics.LocalEvents.Select(JObject.Parse).Single(e=>(string)e["name"]=="shot_end");
            Check((int)end["props"]["distance_ft"]==500 && (int)end["props"]["coins"]==250,"round payload uses game result");
            TikTokAnalytics.Deliver("no-grant",()=>{});
            Check(!TikTokAnalytics.LocalEvents.Select(JObject.Parse).Any(e=>(string)e["op"]=="ad_reward"),"completed video without business grant is not a reward");
            data.coins=100;TikTokAnalytics.Deliver("coin",()=>{data.coins+=200;});TikTokAnalytics.Reward("coin","coins",200);
            var rewards=TikTokAnalytics.LocalEvents.Select(JObject.Parse).Where(e=>(string)e["op"]=="ad_reward").ToArray();
            Check(rewards.Length==1 && (double)rewards[0]["amount"]==200,"actual delta and repeated grant dedup");
            TikTokAnalytics.EntryVisible(app,true,"R6","entry");TikTokAnalytics.EntryVisible(app,true,"R6","entry");
            Check(Count("rewarded_entry_show")==1,"continuous exposure once");
            TikTokAnalytics.EntryVisible(app,false,"R6","entry");TikTokAnalytics.EntryVisible(app,true,"R6","entry");
            Check(Count("rewarded_entry_show")==2,"new visible interval counts again");
            Check(TikTokAnalytics.LocalEvents.Length<256,"local capture bounded");
            string folder=Path.GetFullPath("Temp/GolfTDExportChecks");Directory.CreateDirectory(folder);
            string existing=Path.GetFullPath("tt-minigame/tt-minigame/game.js");string original=File.ReadAllText(existing);
            File.WriteAllText(Path.Combine(folder,"game.js"),original);File.WriteAllText(Path.Combine(folder,"game.json"),"{}");
            File.Copy(Path.GetFullPath("tt-minigame/tt-minigame/webgl.framework.js"),Path.Combine(folder,"webgl.framework.js"),true);
            TikTokTDExport.Install(folder,"7713758210221606913",PlayerSettings.bundleVersion);string once=File.ReadAllText(Path.Combine(folder,"game.js"));
            TikTokTDExport.Install(folder,"7713758210221606913",PlayerSettings.bundleVersion);
            Check(once==File.ReadAllText(Path.Combine(folder,"game.js")),"export install idempotent");
            Check(TikTokTDExport.ResolveGameName(" Golf King ")=="Golf King" && TikTokTDExport.ResolveGameName("Golf Master")=="Golf Master","skin game names follow product name");
            bool emptyNameRejected=false;try { TikTokTDExport.ResolveGameName(" "); } catch(InvalidOperationException) {emptyNameRejected=true;}
            Check(emptyNameRejected,"empty product name cannot silently create unlabeled events");
            var exportMatch=System.Text.RegularExpressions.Regex.Match(once,@"\.start\((\{[^\r\n]*\})\);");
            Check(exportMatch.Success && (string)JObject.Parse(exportMatch.Groups[1].Value)["game"]==PlayerSettings.productName.Trim(),"installed loader uses this product name");
            Check(File.ReadAllText(existing)==original,"existing planner test package untouched");
            string bad=Path.Combine(folder,"invalid");Directory.CreateDirectory(bad);File.WriteAllText(Path.Combine(bad,"game.js"),"bad template");File.WriteAllText(Path.Combine(bad,"game.json"),"{}");
            bool rejected=false;try { TikTokTDExport.Install(bad,"7713758210221606913","test"); } catch(InvalidOperationException){rejected=true;}
            Check(rejected && File.ReadAllText(Path.Combine(bad,"game.js"))=="bad template","unknown exporter template rejected without writes");
            string legacy=Path.Combine(folder,"legacy");Directory.CreateDirectory(legacy);
            File.WriteAllText(Path.Combine(legacy,"game.js"),original);File.WriteAllText(Path.Combine(legacy,"game.json"),"{}");
            File.WriteAllText(Path.Combine(legacy,"webgl.framework.js"),"function oldPackage() {}");
            rejected=false;try { TikTokTDExport.Install(legacy,"7713758210221606913","test"); } catch(InvalidOperationException){rejected=true;}
            Check(rejected && File.ReadAllText(Path.Combine(legacy,"game.js"))==original && !Directory.Exists(Path.Combine(legacy,"golf-td")),"old package without native bridge rejected before installation");
            return "PASS: "+s_checks+" third-batch runtime/export checks; no network or save writes. Isolated export: "+folder;
        } finally {
            singleton.SetValue(null,previous,null);preview.SetValue(null,previousPreview);
            typeof(ApplicationManager).GetMethod("ReleaseSeasonalGameAssets",PrivateInstance).Invoke(app,null);
            UnityEngine.Object.DestroyImmediate(root);UnityEngine.Object.DestroyImmediate(data);UnityEngine.Object.DestroyImmediate(config);
            typeof(TikTokAnalytics).GetMethod("Reset",PrivateStatic).Invoke(null,null);
        }
    }
}

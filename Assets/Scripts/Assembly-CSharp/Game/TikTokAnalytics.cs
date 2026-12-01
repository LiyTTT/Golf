using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Game.UI;

namespace Game
{
    /// <summary>Independent of legacy analytics and backend login. Editor captures locally only.</summary>
    public static class TikTokAnalytics
    {
        public static event Action<string, JObject> LocalEvent;
        private static readonly Queue<string> s_local = new Queue<string>();
        public static string[] LocalEvents => s_local.ToArray();
        private static readonly Dictionary<string, Action<string, bool, bool>> s_ads = new Dictionary<string, Action<string, bool, bool>>();
        private static readonly string s_prefix = Guid.NewGuid().ToString("N").Substring(0, 12);
        private static int s_sequence;
        private static TikTokAnalyticsPump s_pump;
        private static bool s_round, s_roundTrial, s_loaded;
        private static int s_golfer;
        private static bool s_premium;
        private static string s_entryPlacement, s_entryId;
        private static float s_entryAt;
        private static readonly HashSet<string> s_granted = new HashSet<string>();
        public static string CurrentRewardRequest { get; private set; }
        internal static string PendingRewardRequest { get; private set; }
        public static bool Enabled => TikTokRuntimeConfig.IsActive;

#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
        [DllImport("__Internal")] private static extern void GolfTD_Command(string json);
        [DllImport("__Internal")] private static extern IntPtr GolfTD_Poll();
        [DllImport("__Internal")] private static extern void GolfTD_Free(IntPtr ptr);
        [DllImport("__Internal")] private static extern int GolfTD_RecoveryRequested();
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            s_local.Clear(); s_ads.Clear(); s_granted.Clear(); s_pump = null;
            s_round = s_loaded = false; s_sequence = 0; CurrentRewardRequest = PendingRewardRequest = null;
            LocalEvent = null;
            s_entryPlacement = s_entryId = null;
        }
        private static void Send(object value)
        {
            if (!Enabled) return;
            try {
                string json = JsonConvert.SerializeObject(value);
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
                GolfTD_Command(json);
#elif UNITY_EDITOR
                if (s_local.Count == 256) s_local.Dequeue();
                s_local.Enqueue(json);
                var obj = JObject.Parse(json);
                LocalEvent?.Invoke((string)obj["name"] ?? (string)obj["op"], obj);
#endif
            } catch (Exception) { Debug.LogWarning("[GolfTD] Local bridge unavailable; gameplay continues."); }
        }
        public static void Track(string name, object props = null, bool first = false) => Send(new {op="track", name, props, first});
        public static void Identity(string openid, bool? isNew) => Send(new {op="identity", success=!string.IsNullOrEmpty(openid), openid, isNew});
        public static void LoadDone() { if (s_loaded || !Enabled) return; s_loaded = true; Send(new {op="load_done"}); }
        public static void Config(string version) => Send(new {op="config", props=new {cfg_version=version, cfg_version_source="effective_hash"}});
        public static void Skip(string placement, string reason) => Track("ad_skip", new {placement, reason});
        public static void EntryClick(string placement, string entry)
        {
            if (!Enabled) return;
            s_entryPlacement=placement; s_entryId=entry; s_entryAt=Time.unscaledTime;
            Track("rewarded_entry_click", new {placement, entry_id=entry});
        }
        public static void EntryVisible(Component owner, bool visible, string placement, string entry)
        {
            if (!Enabled || owner == null) return;
            var marker = owner.GetComponent<TikTokRewardedEntry>();
            if (!visible && marker == null) return;
            if (marker == null) marker = owner.gameObject.AddComponent<TikTokRewardedEntry>();
            marker.SetVisible(visible, placement, entry);
        }
        public static void BeginRound()
        {
            if (!Enabled) return;
            s_round = true; s_roundTrial = ApplicationManager.GolferTrial.Active;
            s_golfer = ApplicationManager.ActiveGolferId; s_premium = ApplicationManager.ActiveGolferIsPremium;
            Track("first_shot", new {golfer_id=s_golfer, is_trial=s_roundTrial}, true);
        }
        public static void EndRound(int distance, int coins, int previousBest)
        {
            if (!s_round) return; s_round = false;
            string name = GolferName(s_golfer, s_premium);
            Track("shot_end", new {shot_idx=ApplicationManager.datas.lifetimeShots, distance_ft=distance,
                coins, is_trial=s_roundTrial, golfer_id=s_golfer, golfer_name=name, is_premium=s_premium});
            if (distance > previousBest) Track("record_break", new {distance_ft=distance, prev_ft=previousBest});
        }
        private static string GolferName(int id, bool premium)
        {
            var list = premium ? ApplicationManager.assets.premiumGolfers : ApplicationManager.assets.golfers;
            return list != null && id >= 0 && id < list.Length ? list[id].name : "unknown";
        }
        public static void GolferSelected(int id, bool premium, bool isTrial = false) => Track("golfer_select", new {golfer_id=id, golfer_name=GolferName(id,premium), is_premium=premium, is_trial=isTrial});
        public static void GolferUnlocked(int id, string source, bool premium = false) => Track("golfer_unlock", new {golfer_id=id, golfer_name=GolferName(id,premium), is_premium=premium, source});
        public static void Upgrade(UIShopButton.UpgradeType type, int level, string source) => Track("upgrade", new {
            type=type == UIShopButton.UpgradeType.Strength ? "power" : type == UIShopButton.UpgradeType.Speed ? "speed" : "bounce", level, source});

        public static string BeginAd(string placement, string type, Action<string, bool, bool> callback = null)
        {
            if (!Enabled) return null;
            string id = s_prefix + "-" + (++s_sequence);
            s_ads[id] = callback;
            if (type == "rewarded") PendingRewardRequest = id;
            string entry = s_entryPlacement == placement && Time.unscaledTime-s_entryAt < 120f ? s_entryId : placement;
            s_entryPlacement=s_entryId=null;
            Send(new {op="ad_begin", id, placement, entry_id=entry, ad_type=type});
            if (s_pump == null) {
                s_pump = new GameObject("Golf TD Ad Observer").AddComponent<TikTokAnalyticsPump>();
                UnityEngine.Object.DontDestroyOnLoad(s_pump.gameObject);
            }
            s_pump.enabled = true;
            return id;
        }
        public static void Pump()
        {
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
            for (int i=0; i<32; i++) {
                IntPtr ptr = GolfTD_Poll(); if (ptr == IntPtr.Zero) break;
                try {
                    var data = JObject.Parse(Marshal.PtrToStringAnsi(ptr));
                    Action<string,bool,bool> cb;
                    if (s_ads.TryGetValue((string)data["request_id"], out cb))
                        cb?.Invoke((string)data["type"], (bool?)data["ended"] == true, (bool?)data["shown"] == true);
                } catch (Exception) { Debug.LogWarning("[GolfTD] Ad observer callback failed."); }
                finally { GolfTD_Free(ptr); }
            }
#endif
            if (s_ads.Count == 0 && s_pump != null) s_pump.enabled = false;
        }
        public static void ObserveAd(string id, Action<string,bool,bool> callback)
        {
            if (id != null && s_ads.ContainsKey(id)) s_ads[id] = callback;
        }
        public static bool ConsumeLoginRecovery()
        {
#if UNITY_WEBGL && WEB_TIKTOK && !UNITY_EDITOR
            try { return GolfTD_RecoveryRequested() != 0; } catch (Exception) { return false; }
#else
            return false;
#endif
        }
        public static void EndAd(string id, bool ended, bool failed = false)
        {
            if (id == null) return;
            Send(new {op=failed ? "ad_fail" : "ad_close", id, ended, reason="sdk_error_or_timeout"});
            s_ads.Remove(id);
            if (PendingRewardRequest == id) PendingRewardRequest = null;
        }
        public static void Reward(string id, string type, double amount)
        {
            if (string.IsNullOrEmpty(id) || amount <= 0 || s_granted.Contains(id)) return;
            // Bound memory over long sessions; native side independently deduplicates per request.
            if (s_granted.Count > 128) s_granted.Clear();
            s_granted.Add(id);
            Send(new {op="ad_reward", id, reward_type=type, amount});
        }
        public struct RewardSnapshot
        {
            private int coins, gems, trial, balls;
            private bool gold, vip;
            public static RewardSnapshot Capture()
            {
                var d = ApplicationManager.datas;
                return new RewardSnapshot {coins=d.coins, gems=d.diamonds, trial=ApplicationManager.GolferTrial.RemainingShots,
                    balls=d.GetBallCount(1)+d.GetBallCount(2)+d.GetBallCount(3)+d.GetBallCount(4)+d.GetBallCount(5), gold=d.IsBallUnlocked(1), vip=d.vip};
            }
            public void Report(string id)
            {
                var d = ApplicationManager.datas;
                if (d.coins > coins) Reward(id,"coins",(double)d.coins-coins);
                else if (d.diamonds > gems) Reward(id,"gems",(double)d.diamonds-gems);
                else if (ApplicationManager.GolferTrial.RemainingShots > trial) Reward(id,"trial_rounds",ApplicationManager.GolferTrial.RemainingShots-trial);
                else if (!vip && d.vip) Reward(id,"vip_entitlement",1);
                else if (!gold && d.IsBallUnlocked(1)) Reward(id,"golden_ball_unlock",1);
                else { int count=d.GetBallCount(1)+d.GetBallCount(2)+d.GetBallCount(3)+d.GetBallCount(4)+d.GetBallCount(5)-balls; if (count>0) Reward(id,"balls",count); }
            }
        }
        public static void Deliver(string id, Action callback, bool reportSnapshot = true)
        {
            if (!Enabled || ApplicationManager.datas == null) { callback?.Invoke(); return; }
            RewardSnapshot snapshot = default(RewardSnapshot);
            bool captured = false;
            try { snapshot=RewardSnapshot.Capture(); captured=true; } catch (Exception) { Debug.LogWarning("[GolfTD] Reward snapshot unavailable."); }
            string previous=CurrentRewardRequest; CurrentRewardRequest=id;
            try { callback?.Invoke(); } finally {
                CurrentRewardRequest=previous;
                if (reportSnapshot && captured) {
                    try { snapshot.Report(id); } catch (Exception) { Debug.LogWarning("[GolfTD] Reward reporting unavailable."); }
                }
            }
        }
    }
    public sealed class TikTokAnalyticsPump : MonoBehaviour
    {
        private float m_nextPoll;
        private void Update() { if (Time.unscaledTime < m_nextPoll) return; m_nextPoll=Time.unscaledTime+0.05f; TikTokAnalytics.Pump(); }
    }
    public sealed class TikTokRewardedEntry : MonoBehaviour
    {
        private bool m_visible;
        public void SetVisible(bool visible, string placement, string entry)
        {
            if (visible && !m_visible) TikTokAnalytics.Track("rewarded_entry_show", new {placement, entry_id=entry});
            m_visible=visible;
        }
        private void OnDisable() { m_visible=false; }
    }
}

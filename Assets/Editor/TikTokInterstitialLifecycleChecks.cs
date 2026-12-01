#if UNITY_WEBGL && WEB_TIKTOK
using System;
using System.Reflection;
using Game;
using LBT.AdFrame;
using TTSDK;
using UnityEditor;
using UnityEngine;

public static class TikTokInterstitialLifecycleChecks
{
	private sealed class FakeAd : TTInterstitialAd
	{
		public event AdCloseDelegate OnClose;
		public event AdErrorDelegate OnError;
		public void Show() { }
		public void Destroy() { }
		public void Close() { OnClose?.Invoke(); }
		public void Fail() { OnError?.Invoke(-1, "regression fixture"); }
	}
	[MenuItem("Golf/TikTok TD/Run Interstitial Lifecycle Checks")]
	public static void RunMenu() { Debug.Log(Run()); }
	public static string Run()
	{
		if (Application.isPlaying) throw new InvalidOperationException("Run outside Play.");
		const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
		var root = new GameObject("__InterstitialLifecycleChecks"); root.SetActive(false); root.hideFlags=HideFlags.HideAndDontSave;
		try {
			var sdk = root.AddComponent<TikTokSdk>(); var type=typeof(TikTokSdk);
			var bind=type.GetMethod("BindInterstitialCallbacks",flags);
			int count=0, shown=0;
			Action<bool> complete=success=>{count++;if(success)shown++;};
			var ad=new FakeAd();bind.Invoke(sdk,new object[]{ad,complete});
			ad.Close();ad.Close();
			if(count!=1 || shown!=1)throw new Exception("Native close without TD show must count exactly once.");
			ad=new FakeAd();bind.Invoke(sdk,new object[]{ad,complete});ad.Fail();ad.Close();
			if(count!=2 || shown!=1)throw new Exception("Error then late close must not count as display.");
			ad=new FakeAd();bind.Invoke(sdk,new object[]{ad,complete});type.GetMethod("CancelInterstitial",flags).Invoke(sdk,null);ad.Close();
			if(count!=3 || shown!=1)throw new Exception("Cancel/timeout before display must not count.");
			ad=new FakeAd();bind.Invoke(sdk,new object[]{ad,complete});type.GetField("m_interstitialShown",flags).SetValue(sdk,true);ad.Fail();ad.Close();
			if(count!=4 || shown!=2)throw new Exception("Error after a confirmed display must still consume cooldown once.");
			var policyType=typeof(TikTokInterstitialSettings).Assembly.GetType("Game.TikTokInterstitialPolicy");
			var policy=Activator.CreateInstance(policyType,flags,null,new object[]{20261201,0},null);
			policyType.GetMethod("MarkLobbyReady",flags).Invoke(policy,new object[]{0d});
			var settings=new TikTokInterstitialSettings();
			ad=new FakeAd();bind.Invoke(sdk,new object[]{ad,new Action<bool>(success=>{if(success)policyType.GetMethod("RecordImpression",flags).Invoke(policy,new object[]{100d,20261201});})});ad.Close();ad.Close();
			var state=policyType.GetMethod("GetDebugState",flags).Invoke(policy,new object[]{settings,63,100d,100d,double.NegativeInfinity,20261201});
			if((double)state.GetType().GetField("seconds").GetValue(state)!=30d || (double)state.GetType().GetField("clubSeconds").GetValue(state)!=45d)
				throw new Exception("Native close must reset HUD timers to 30 / 45 seconds.");
			if((int)policyType.GetProperty("dailyImpressions",flags).GetValue(policy,null)!=1)throw new Exception("Duplicate close must not consume quota twice.");
			return "PASS: 6 interstitial lifecycle/cooldown checks; no network, ads or save writes.";
		} finally { UnityEngine.Object.DestroyImmediate(root); }
	}
}
#endif

using UnityEngine;

namespace Game
{
	public partial class ApplicationManager
	{
		public static GolferTrialSession GolferTrial { get; } = new GolferTrialSession();
		private static bool s_trialExpiredNotice;
		public static int ActiveGolferId => GolferTrial.Active ? GolferTrial.GolferId : datas.selectedCharacterId;
		public static bool ActiveGolferIsPremium => GolferTrial.Active ? GolferTrial.IsPremium : datas.isSelectedCharacterPremium;
		public static int TrialShotCount => TikTokRuntimeConfig.IsActive ? TikTokRuntimeConfig.Current.Int("rewarded.golfer_trial.shots") : 1;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void ResetGolferTrialSession()
		{
			GolferTrial.Cancel();
			s_trialExpiredNotice = false;
			hasPremiumCharacterTry = false;
			freeTryTargetIsPremium = false;
		}

		public static bool CanTryGolfer(int id, bool premium)
		{
			if (!TikTokRuntimeConfig.IsActive) return true;
			var list = premium ? assets.premiumGolfers : assets.golfers;
			return TikTokRuntimeConfig.IsRewardEnabled("R4") && list != null && id >= 0 && id < list.Length &&
				list[id].prefab != null && !(premium ? datas.vip : datas.IsCharacterUnlocked(id)) && !GolferTrial.IsTarget(id, premium);
		}

		// Called only on reset back to tee, after the result has applied permanent unlocks.
		public static bool FinishGolferTrialRound()
		{
			if (!GolferTrial.Active) return false;
			GolferTrial.AbandonRound();
			if (GolferTrial.IsPremium ? datas.vip : datas.IsCharacterUnlocked(GolferTrial.GolferId)) {
				datas.selectedCharacterId = GolferTrial.GolferId;
				datas.isSelectedCharacterPremium = GolferTrial.IsPremium;
				GolferTrial.Cancel();
				datas.SaveDatas();
				return true;
			}
			if (GolferTrial.RemainingShots > 0) return false;
			GolferTrial.Cancel();
			s_trialExpiredNotice = true;
			return true;
		}
		public static bool TakeTrialExpiredNotice()
		{
			bool result = s_trialExpiredNotice; s_trialExpiredNotice = false; return result;
		}
		public static void NormalizeOwnedGolferSelection()
		{
			if (!TikTokRuntimeConfig.IsActive) return;
			var list = datas.isSelectedCharacterPremium ? assets.premiumGolfers : assets.golfers;
			int id = datas.selectedCharacterId;
			if (list == null || id < 0 || id >= list.Length || list[id].prefab == null ||
				(datas.isSelectedCharacterPremium ? !datas.vip : !datas.IsCharacterUnlocked(id))) {
				datas.selectedCharacterId = 0;
				datas.isSelectedCharacterPremium = false;
			}
		}
	}
}

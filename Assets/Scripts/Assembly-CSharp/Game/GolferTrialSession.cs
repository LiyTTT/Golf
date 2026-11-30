using System;

namespace Game
{
	/// <summary>Memory-only entitlement. A complete drive/putt round consumes one use.</summary>
	public sealed class GolferTrialSession
	{
		public bool Active { get; private set; }
		public int GolferId { get; private set; }
		public bool IsPremium { get; private set; }
		public int TotalShots { get; private set; }
		public int RemainingShots { get; private set; }
		private bool m_roundStarted;
		public event Action Changed;
		public bool IsTarget(int id, bool premium) => Active && GolferId == id && IsPremium == premium;
		public bool Begin(int id, bool premium, int shots)
		{
			if (id < 0 || shots < 1 || IsTarget(id, premium)) return false;
			Active = true; GolferId = id; IsPremium = premium;
			TotalShots = RemainingShots = shots; m_roundStarted = false;
			Changed?.Invoke();
			return true;
		}
		public void BeginRound() { if (Active && RemainingShots > 0) m_roundStarted = true; }
		public bool CompleteRound()
		{
			if (!Active || !m_roundStarted || RemainingShots <= 0) return false;
			m_roundStarted = false;
			RemainingShots--;
			Changed?.Invoke();
			return true;
		}
		public void AbandonRound() { m_roundStarted = false; }
		public void Cancel()
		{
			bool notify = Active;
			Active = false; RemainingShots = TotalShots = 0; m_roundStarted = false;
			if (notify) Changed?.Invoke();
		}
	}
}

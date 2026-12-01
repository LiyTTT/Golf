using UnityEngine;

namespace Game
{
	public partial class ApplicationManager
	{
		private const int SantaGolferSlot = 17;
		private GameAssets m_seasonalGameAssets;

		private GameAssets GetActiveGameAssets()
		{
			if (!TikTokRuntimeConfig.IsActive || m_gameAssets == null) return m_gameAssets;
			if (m_seasonalGameAssets != null) return m_seasonalGameAssets;
			var original = m_gameAssets.golfers;
			if (original == null || original.Length <= SantaGolferSlot) return m_gameAssets;

			// Swap complete presentation records, leaving save IDs and shared assets unchanged.
			m_seasonalGameAssets = Instantiate(m_gameAssets);
			m_seasonalGameAssets.name = m_gameAssets.name + " (TikTok Santa default)";
			m_seasonalGameAssets.hideFlags = HideFlags.DontSave;
			var golfers = (GameAssets.GolferData[])original.Clone();
			golfers[0] = original[SantaGolferSlot];
			golfers[SantaGolferSlot] = original[0];
			m_seasonalGameAssets.golfers = golfers;
			return m_seasonalGameAssets;
		}

		private void ReleaseSeasonalGameAssets()
		{
			if (m_seasonalGameAssets == null) return;
			if (Application.isPlaying) Destroy(m_seasonalGameAssets);
			else DestroyImmediate(m_seasonalGameAssets);
			m_seasonalGameAssets = null;
		}
	}
}

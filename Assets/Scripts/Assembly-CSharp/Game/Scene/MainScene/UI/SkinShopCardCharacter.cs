using UnityEngine;

namespace Game.Scene.MainScene.UI
{
	public class SkinShopCardCharacter : AShopCard
	{
		public override void Configure(int skinId, bool isPremium = false)
		{
			m_isPremium = isPremium;
			m_id = skinId;
			State state = State.Locked;
			if (isPremium)
			{
				m_skinImage.sprite = ResolveGolferIcon(ApplicationManager.assets.premiumGolfers[m_id]);
				if (ApplicationManager.datas.selectedCharacterId == m_id && ApplicationManager.datas.isSelectedCharacterPremium)
				{
					state = State.Selected;
				}
				else if (ApplicationManager.datas.vip)
				{
					state = State.Unlocked;
				}
			}
			else
			{
				m_skinImage.sprite = ResolveGolferIcon(ApplicationManager.assets.golfers[m_id]);
				if (ApplicationManager.datas.selectedCharacterId == m_id && !ApplicationManager.datas.isSelectedCharacterPremium)
				{
					state = State.Selected;
				}
				else if (ApplicationManager.datas.IsCharacterUnlocked(m_id))
				{
					state = State.Unlocked;
				}
			}
			if (m_skinImage != null)
			{
				m_skinImage.preserveAspect = true;
				m_skinImage.enabled = m_skinImage.sprite != null;
			}
			SetState(state);
		}

		/// <summary>
		/// Prefer shopHead for the round portrait and shopPreview for the large preview.
		/// </summary>
		private static Sprite ResolveGolferIcon(Game.GameAssets.GolferData data)
		{
			if (data == null)
			{
				return null;
			}
			if (IsSpriteRenderable(data.shopHead))
			{
				return data.shopHead;
			}
			if (IsSpriteRenderable(data.shopPreview))
			{
				return data.shopPreview;
			}
			return data.shopHead != null ? data.shopHead : data.shopPreview;
		}

		private static bool IsSpriteRenderable(Sprite sprite)
		{
			if (sprite == null)
			{
				return false;
			}
			try
			{
				Texture2D tex = sprite.texture;
				return tex != null;
			}
			catch
			{
				return false;
			}
		}
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Game.UI;
using Homebrew;
using I2.Loc;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Game.Scene.MainScene.UI
{
	public sealed class ClubHousePanel : AUIPanel
	{
		[SerializeField]
		private RectTransform m_motherPanel;

		[SerializeField]
		private bool m_usePortraitLayout;

		[SerializeField]
		private Text m_coinCountText;

		[SerializeField]
		private Text m_diamondCountText;

		[SerializeField]
		private RectTransform m_shopButtonsOutline;

		[SerializeField]
		private Text m_missionText;

		[SerializeField]
		private PushButton m_shopButton;

		[SerializeField]
		private PushButton m_buyButton;

		[SerializeField]
		private PushButton m_tryButton;

		[SerializeField]
		private GridLayoutGroup[] m_grids;

		[SerializeField]
		private LayoutElement[] m_selectorLayouts;

		[Foldout("Character", true)]
		[SerializeField]
		private PushButton m_characterShopButton;

		[SerializeField]
		private SkinShopCardCharacter m_characterCardPrefab;

		[SerializeField]
		private GameObject m_characterPanel;

		[SerializeField]
		private Text m_characterProgressionText;

		[SerializeField]
		private Image m_characterProgressionFillBar;

		[SerializeField]
		private Image m_characterSelectedImage;

		[SerializeField]
		private ScrollRect m_characterScrollRect;

		[FormerlySerializedAs("m_FreeTryButton")]
		[SerializeField]
		private PushButton m_freeTryButton;

		private readonly List<SkinShopCardCharacter> m_characterCards = new List<SkinShopCardCharacter>();

		private readonly List<SkinShopCardCharacter> m_premiumCharacterCards = new List<SkinShopCardCharacter>();

		[Foldout("World", true)]
		[SerializeField]
		private PushButton m_worldShopButton;

		[SerializeField]
		private GameObject m_worldCardPrefab;

		[SerializeField]
		private GameObject m_soonWorldCardPrefab;

		[SerializeField]
		private GameObject m_worldPanel;

		[SerializeField]
		private Text m_worldProgressionText;

		[SerializeField]
		private Image m_worldProgressionFillBar;

		[SerializeField]
		private Image m_worldSelectedImage;

		[SerializeField]
		private ScrollRect m_worldScrollRect;

		private readonly List<SkinShopCardWorld> m_worldCards = new List<SkinShopCardWorld>();

		[Foldout("Ball", true)]
		[SerializeField]
		private PushButton m_ballShopButton;

		[SerializeField]
		private GameObject m_ballCardPrefab;

		[SerializeField]
		private GameObject m_ballPanel;

		[SerializeField]
		private Image m_ballSelectedImage;

		[SerializeField]
		private Image m_teeImage;

		[SerializeField]
		private ScrollRect m_ballScrollRect;

		private readonly List<SkinShopCardBall> m_ballCards = new List<SkinShopCardBall>();

		private GameObject m_currentPanel;

		private int m_worldSelectedCard;

		private int m_characterSelectedCard;

		private bool m_isCharacterSelectedCardPremium;

		private int m_ballSelectedCard;

		private Sprite m_defaultWorldBackground;

		private new MainSceneUIManager UIManager
		{
			get
			{
				return base.UIManager as MainSceneUIManager;
			}
		}

		protected override void Awake()
		{
			if (m_worldSelectedImage != null)
			{
				m_defaultWorldBackground = m_worldSelectedImage.sprite;
			}
			m_characterShopButton.onClick += InitializeCharacterPanel;
			m_worldShopButton.onClick += InitializeWorldPanel;
			m_ballShopButton.onClick += InitializeBallPanel;
			m_shopButton.gameObject.SetActive(true);
			m_tryButton.onClick += OnFreeTryBallButtonPressed;
			m_buyButton.onClick += OnBuyBallClick;
			m_freeTryButton.onClick += OnFreeTryButtonPressed;
			base.Awake();
		}

		private void Start()
		{
			TikTokRuntimeConfig.Changed += RefreshTrialEntry;
			m_shopButton.onClick += UIManager.sceneManager.ClaimDiamondsByRewarded;
			if (!m_usePortraitLayout && m_grids.Length > 0)
			{
				StartCoroutine(ResizeElements());
			}
		}

		protected override void OnDestroy()
		{
			TikTokRuntimeConfig.Changed -= RefreshTrialEntry;
			m_characterShopButton.onClick -= InitializeCharacterPanel;
			m_worldShopButton.onClick -= InitializeWorldPanel;
			m_ballShopButton.onClick -= InitializeBallPanel;
			m_tryButton.onClick -= OnFreeTryBallButtonPressed;
			m_buyButton.onClick -= OnBuyBallClick;
			m_freeTryButton.onClick -= OnFreeTryButtonPressed;
			m_shopButton.onClick -= UIManager.sceneManager.ClaimDiamondsByRewarded;
			base.OnDestroy();
		}

		private IEnumerator ResizeElements()
		{
			yield return new WaitForEndOfFrame();
			Vector2 cellSize = ((!(m_motherPanel.sizeDelta.y < 0f)) ? new Vector2(650f, 650f) : new Vector2(480f, 480f));
			for (int i = 0; i < m_grids.Length; i++)
			{
				m_grids[i].cellSize = cellSize;
			}
			float prefHeight = ((!(m_motherPanel.sizeDelta.y < 0f)) ? 2230 : 1500);
			for (int j = 0; j < m_selectorLayouts.Length; j++)
			{
				m_selectorLayouts[j].preferredHeight = prefHeight;
			}
		}

		public void Init()
		{
			m_currentPanel = m_characterPanel;
			InitializeShops();
		}

		private SkinShopCardCharacter CreateCharacterCard()
		{
			SkinShopCardCharacter card = Instantiate(m_characterCardPrefab, m_characterScrollRect.content);
			if (m_usePortraitLayout)
			{
				// The original material does not support rectangular UI clipping.
				card.UseDefaultLockedMaterial();
			}
			return card;
		}

		private void InitializeShops()
		{
			for (int i = 0; i < ApplicationManager.assets.premiumGolfers.Length; i++)
			{
				if (ApplicationManager.assets.premiumGolfers[i].enabled)
				{
					SkinShopCardCharacter skinShopCardCharacter = CreateCharacterCard();
					m_premiumCharacterCards.Add(skinShopCardCharacter);
					skinShopCardCharacter.Configure(i, true);
					skinShopCardCharacter.onSelect = (Action<int, bool>)Delegate.Combine(skinShopCardCharacter.onSelect, new Action<int, bool>(OnCharacterSelect));
				}
			}
			for (int j = 0; j < ApplicationManager.assets.golfers.Length; j++)
			{
				if (ApplicationManager.assets.golfers[j].enabled)
				{
					SkinShopCardCharacter skinShopCardCharacter2 = CreateCharacterCard();
					m_characterCards.Add(skinShopCardCharacter2);
					skinShopCardCharacter2.Configure(j);
					skinShopCardCharacter2.onSelect = (Action<int, bool>)Delegate.Combine(skinShopCardCharacter2.onSelect, new Action<int, bool>(OnCharacterSelect));
				}
			}
			for (int k = 0; k < ApplicationManager.assets.balls.Length; k++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(m_ballCardPrefab, m_ballScrollRect.content);
				m_ballCards.Add(gameObject.GetComponent<SkinShopCardBall>());
				m_ballCards[k].Configure(k);
				SkinShopCardBall skinShopCardBall = m_ballCards[k];
				skinShopCardBall.onSelect = (Action<int, bool>)Delegate.Combine(skinShopCardBall.onSelect, new Action<int, bool>(OnBallSelect));
			}
			if (m_ballCards.Count > 0)
			{
				m_ballCards[0].gameObject.SetActive(false);
			}
			for (int l = 0; l < ApplicationManager.assets.planets.Length; l++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(m_worldCardPrefab, m_worldScrollRect.content);
				m_worldCards.Add(gameObject2.GetComponent<SkinShopCardWorld>());
				m_worldCards[l].Configure(l);
				SkinShopCardWorld skinShopCardWorld = m_worldCards[l];
				skinShopCardWorld.onSelect = (Action<int, bool>)Delegate.Combine(skinShopCardWorld.onSelect, new Action<int, bool>(OnWorldSelect));
			}
			// Skip the Soon placeholder card.
			// if (m_soonWorldCardPrefab != null)
			// {
			// 	UnityEngine.Object.Instantiate(m_soonWorldCardPrefab, m_worldScrollRect.content);
			// }
			m_ballPanel.SetActive(false);
			base.gameObject.SetActive(false);
		}

		private void OnEnable()
		{
			UpdateCoins();
			UpdateDiamonds();
			m_worldPanel.SetActive(false);
			RestoreDefaultWorldBackground();
			StartCoroutine(WaitToInitializePanel());
		}

		private void RestoreDefaultWorldBackground()
		{
			if (m_worldSelectedImage != null)
			{
				m_worldSelectedImage.DOKill();
				m_worldSelectedImage.sprite = m_defaultWorldBackground;
				Color color = m_worldSelectedImage.color;
				color.a = 1f;
				m_worldSelectedImage.color = color;
			}
		}

		private void ShowWorldPreview(int worldId)
		{
			if (m_worldSelectedImage == null || ApplicationManager.assets == null || ApplicationManager.assets.planets == null)
			{
				return;
			}
			if (worldId < 0 || worldId >= ApplicationManager.assets.planets.Length)
			{
				return;
			}
			Sprite preview = ApplicationManager.assets.planets[worldId].shopPreview;
			if (preview == null)
			{
				preview = m_defaultWorldBackground;
			}
			if (m_worldSelectedImage.sprite == preview)
			{
				return;
			}
			m_worldSelectedImage.DOKill();
			Color color = m_worldSelectedImage.color;
			color.a = 0f;
			m_worldSelectedImage.color = color;
			m_worldSelectedImage.sprite = preview;
			m_worldSelectedImage.preserveAspect = true;
			m_worldSelectedImage.DOFade(1f, 0.25f).SetEase(Ease.OutSine);
		}

		private void SelectWorldCard(int worldId)
		{
			if (m_worldSelectedCard >= 0 && m_worldSelectedCard < m_worldCards.Count)
			{
				if (ApplicationManager.datas.IsWorldUnlocked(m_worldSelectedCard))
				{
					m_worldCards[m_worldSelectedCard].SetState(AShopCard.State.Unlocked);
				}
				else
				{
					m_worldCards[m_worldSelectedCard].SetState(AShopCard.State.Locked);
				}
			}
			if (worldId >= 0 && worldId < m_worldCards.Count)
			{
				if (ApplicationManager.datas.IsWorldUnlocked(worldId))
				{
					m_worldCards[worldId].SetState(AShopCard.State.Selected);
				}
				else
				{
					m_worldCards[worldId].SetState(AShopCard.State.LockedSelected);
				}
				if (m_usePortraitLayout)
				{
					MoveScrollBar(m_worldScrollRect, (RectTransform)m_worldCards[worldId].transform);
				}
			}
			ShowWorldPreview(worldId);
			m_worldSelectedCard = worldId;
		}

		private IEnumerator WaitToInitializePanel()
		{
			yield return new WaitForEndOfFrame();
			InitializeCharacterPanel();
		}

		private void OnFreeTryButtonPressed()
		{
			TikTokAnalytics.EntryClick("R4", "golfer_trial");
			int characterId = m_characterSelectedCard;
			bool isPremium = m_isCharacterSelectedCardPremium;
			if (!ApplicationManager.CanTryGolfer(characterId, isPremium)) return;
			int shots = ApplicationManager.TrialShotCount;
			UIManager.sceneManager.ShowRewardedClaim(
				"Free Trial",
				$"Watch an ad to try this golfer for {shots} round{(shots == 1 ? "" : "s")}.",
				delegate
				{
					GrantCharacterFreeTry(characterId, isPremium);
				},
				"Trial started.", placement: "R4");
		}

		private void RefreshTrialEntry()
		{
			if (!TikTokRuntimeConfig.IsActive) return;
			m_freeTryButton.gameObject.SetActive(ApplicationManager.CanTryGolfer(m_characterSelectedCard, m_isCharacterSelectedCardPremium));
			m_freeTryButton.isInteractable = ApplicationManager.canWatchRewardedVideo;
			TikTokAnalytics.EntryVisible(m_freeTryButton, m_freeTryButton.gameObject.activeInHierarchy, "R4", "golfer_trial");
		}

		private void GrantCharacterFreeTry(int characterId, bool isPremium)
		{
			if (isPremium)
			{
				if (characterId < 0 || characterId >= m_premiumCharacterCards.Count)
				{
					return;
				}
				if (m_isCharacterSelectedCardPremium && m_characterSelectedCard >= 0 && m_characterSelectedCard < m_premiumCharacterCards.Count && m_characterSelectedCard != characterId)
				{
					m_premiumCharacterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
				}
				else if (!m_isCharacterSelectedCardPremium && m_characterSelectedCard >= 0 && m_characterSelectedCard < m_characterCards.Count)
				{
					if (ApplicationManager.datas.IsCharacterUnlocked(m_characterSelectedCard))
					{
						m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Unlocked);
					}
					else
					{
						m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
					}
				}
				ApplicationManager.BeginCharacterFreeTry(characterId, true);
				m_premiumCharacterCards[characterId].SetState(AShopCard.State.Selected);
				m_characterSelectedImage.sprite = ApplicationManager.assets.premiumGolfers[characterId].shopPreview;
			}
			else
			{
				if (characterId < 0 || characterId >= m_characterCards.Count)
				{
					return;
				}
				if (ApplicationManager.datas.IsCharacterUnlocked(characterId))
				{
					return;
				}
				if (m_isCharacterSelectedCardPremium && m_characterSelectedCard >= 0 && m_characterSelectedCard < m_premiumCharacterCards.Count)
				{
					m_premiumCharacterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
				}
				else if (!m_isCharacterSelectedCardPremium && m_characterSelectedCard >= 0 && m_characterSelectedCard < m_characterCards.Count && m_characterSelectedCard != characterId)
				{
					if (ApplicationManager.datas.IsCharacterUnlocked(m_characterSelectedCard))
					{
						m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Unlocked);
					}
					else
					{
						m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
					}
				}
				ApplicationManager.BeginCharacterFreeTry(characterId, false);
				m_characterCards[characterId].SetState(AShopCard.State.Selected);
				m_characterSelectedImage.sprite = ApplicationManager.assets.golfers[characterId].shopPreview;
			}
			m_characterSelectedCard = characterId;
			m_isCharacterSelectedCardPremium = isPremium;
			m_freeTryButton.gameObject.SetActive(false);
			m_missionText.gameObject.SetActive(false);
			UIManager.sceneManager.UpdateGolfer();
			TikTokAnalytics.GolferSelected(characterId, isPremium, true);
			TikTokAnalytics.Reward(TikTokAnalytics.CurrentRewardRequest, "trial_rounds", ApplicationManager.GolferTrial.RemainingShots);
		}

		private void GrantPremiumCharacterFreeTry(int characterId)
		{
			GrantCharacterFreeTry(characterId, true);
		}

		private void OnCharacterSelect(int characterId, bool isPremium)
		{
			if (m_characterSelectedCard >= m_characterCards.Count || characterId >= m_characterCards.Count || (characterId == m_characterSelectedCard && isPremium == m_isCharacterSelectedCardPremium))
			{
				return;
			}
			if (!m_isCharacterSelectedCardPremium)
			{
				if (ApplicationManager.datas.IsCharacterUnlocked(m_characterSelectedCard))
				{
					m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Unlocked);
				}
				else
				{
					m_characterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
				}
			}
			else if (ApplicationManager.datas.vip)
			{
				m_premiumCharacterCards[m_characterSelectedCard].SetState(AShopCard.State.Unlocked);
			}
			else
			{
				m_premiumCharacterCards[m_characterSelectedCard].SetState(AShopCard.State.Locked);
			}
			if (!isPremium)
			{
				if (ApplicationManager.datas.IsCharacterUnlocked(characterId))
				{
					m_freeTryButton.gameObject.SetActive(false);
					ApplicationManager.CancelPremiumCharacterTryFlag();
					ApplicationManager.datas.selectedCharacterId = characterId;
					ApplicationManager.datas.isSelectedCharacterPremium = false;
					m_characterCards[ApplicationManager.datas.selectedCharacterId].SetState(AShopCard.State.Selected);
					UIManager.sceneManager.UpdateGolfer();
					m_missionText.gameObject.SetActive(false);
				}
				else
				{
					m_characterCards[characterId].SetState(AShopCard.State.LockedSelected);
					m_missionText.gameObject.SetActive(true);
					SetLockedCharacterMissionText(characterId);
					m_freeTryButton.gameObject.SetActive(true);
				}
				m_characterSelectedCard = characterId;
				m_characterSelectedImage.sprite = ApplicationManager.assets.golfers[m_characterSelectedCard].shopPreview;
				MoveScrollBar(m_characterScrollRect, (RectTransform)m_characterCards[m_characterSelectedCard].transform);
			}
			else
			{
				m_missionText.gameObject.SetActive(false);
				if (ApplicationManager.datas.vip)
				{
					ApplicationManager.CancelPremiumCharacterTryFlag();
					ApplicationManager.datas.selectedCharacterId = characterId;
					ApplicationManager.datas.isSelectedCharacterPremium = true;
					m_premiumCharacterCards[ApplicationManager.datas.selectedCharacterId].SetState(AShopCard.State.Selected);
					UIManager.sceneManager.UpdateGolfer();
					m_freeTryButton.gameObject.SetActive(false);
				}
				else
				{
					m_premiumCharacterCards[characterId].SetState(AShopCard.State.LockedSelected);
					m_freeTryButton.gameObject.SetActive(true);
				}
				m_characterSelectedCard = characterId;
				m_characterSelectedImage.sprite = ApplicationManager.assets.premiumGolfers[m_characterSelectedCard].shopPreview;
				MoveScrollBar(m_characterScrollRect, (RectTransform)m_premiumCharacterCards[m_characterSelectedCard].transform);
			}
			m_isCharacterSelectedCardPremium = isPremium;
			if (isPremium ? ApplicationManager.datas.vip : ApplicationManager.datas.IsCharacterUnlocked(characterId))
				TikTokAnalytics.GolferSelected(characterId, isPremium);
			RefreshTrialEntry();
		}

		private void InitializeCharacterPanel()
		{
			RestoreDefaultWorldBackground();
			m_ballSelectedImage.gameObject.SetActive(false);
			m_teeImage.gameObject.SetActive(false);
			m_characterSelectedImage.gameObject.SetActive(true);
			m_missionText.gameObject.SetActive(false);
			m_freeTryButton.gameObject.SetActive(false);
			m_currentPanel.SetActive(false);
			m_characterPanel.SetActive(true);
			m_currentPanel = m_characterPanel;
			m_shopButtonsOutline.position = m_characterShopButton.transform.position;
			m_characterProgressionText.text = string.Format("{0} / {1}", ApplicationManager.datas.unlockedCharacterCount, m_characterCards.Count);
			m_characterProgressionFillBar.fillAmount = (float)ApplicationManager.datas.unlockedCharacterCount / (float)m_characterCards.Count;
			RefreshDefaultCharacterMissionText();
			m_missionText.color = Color.black;
			for (int i = 0; i < m_characterCards.Count; i++)
			{
				m_characterCards[i].Configure(i);
			}
			for (int j = 0; j < m_premiumCharacterCards.Count; j++)
			{
				m_premiumCharacterCards[j].Configure(j, true);
			}
			m_characterSelectedCard = ApplicationManager.ActiveGolferId;
			m_isCharacterSelectedCardPremium = ApplicationManager.ActiveGolferIsPremium;
			if (m_isCharacterSelectedCardPremium)
			{
				m_characterSelectedImage.sprite = ApplicationManager.assets.premiumGolfers[m_characterSelectedCard].shopPreview;
			}
			else
			{
				m_characterSelectedImage.sprite = ApplicationManager.assets.golfers[m_characterSelectedCard].shopPreview;
				if (!ApplicationManager.datas.IsCharacterUnlocked(m_characterSelectedCard))
				{
					m_missionText.gameObject.SetActive(true);
					SetLockedCharacterMissionText(m_characterSelectedCard);
					m_freeTryButton.gameObject.SetActive(true);
				}
			}
			var cards = m_usePortraitLayout && m_isCharacterSelectedCardPremium ? m_premiumCharacterCards : m_characterCards;
			RectTransform selectedCard = cards.Count > 0
				? (RectTransform)cards[Mathf.Clamp(m_characterSelectedCard, 0, cards.Count - 1)].transform
				: null;
			MoveScrollBar(m_characterScrollRect, selectedCard, rebuildLayout: true);
			RefreshTrialEntry();
		}

		private void RefreshDefaultCharacterMissionText()
		{
			float[] distances = ApplicationManager.config.game.characterUnlockDistance;
			int currentGoal = ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId);
			if (distances == null || distances.Length == 0)
			{
				m_missionText.text = string.Empty;
				return;
			}
			if (currentGoal >= distances.Length)
			{
				if (!UIManager.sceneManager.IsLastPlanet() && !ApplicationManager.datas.IsWorldUnlocked(ApplicationManager.datas.selectedWorldId + 1))
				{
					m_missionText.text = ScriptLocalization.mission_orbit;
				}
				else
				{
					m_missionText.text = "Open the World Tab to travel to an other planet !";
				}
				return;
			}
			string arg = ((int)distances[Mathf.Min(currentGoal, distances.Length - 1)]).ToString();
			if (currentGoal == UIManager.sceneManager.GetMaxCharacterUnlock())
			{
				m_missionText.text = string.Format(ScriptLocalization.mission_new_planet, arg);
			}
			else
			{
				m_missionText.text = string.Format(ScriptLocalization.mission_new_golfer, arg);
			}
		}

		/// <summary>
		/// Show each locked golfer's distance milestone in list order.
		/// </summary>
		private void SetLockedCharacterMissionText(int characterId)
		{
			float[] distances = ApplicationManager.config.game.characterUnlockDistance;
			if (distances == null || distances.Length == 0)
			{
				m_missionText.text = string.Empty;
				return;
			}
			int currentGoal = ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId);
			int maxCharGoal = UIManager.sceneManager.GetMaxCharacterUnlock();
			if (currentGoal >= distances.Length)
			{
				RefreshDefaultCharacterMissionText();
				return;
			}
			int lockedBefore = 0;
			int golferCount = ApplicationManager.assets.golfers != null ? ApplicationManager.assets.golfers.Length : 0;
			for (int i = 0; i < characterId && i < golferCount; i++)
			{
				if (!ApplicationManager.datas.IsCharacterUnlocked(i))
				{
					lockedBefore++;
				}
			}
			int goalIndex = currentGoal + lockedBefore;
			if (goalIndex >= maxCharGoal)
			{
				if (currentGoal < maxCharGoal)
				{
					string planetDist = ((int)distances[maxCharGoal]).ToString();
					m_missionText.text = string.Format(ScriptLocalization.mission_new_planet, planetDist);
				}
				else
				{
					RefreshDefaultCharacterMissionText();
				}
				return;
			}
			string arg = ((int)distances[goalIndex]).ToString();
			m_missionText.text = string.Format(ScriptLocalization.mission_new_golfer, arg);
		}

		private void MoveScrollBar(ScrollRect scrollRect, RectTransform card, bool rebuildLayout = false)
		{
			RectTransform content = scrollRect.content;
			RectTransform viewport = scrollRect.viewport;
			if (!m_usePortraitLayout)
			{
				if (card != null)
				{
					float maxScroll = Mathf.Max(0f, content.rect.height - viewport.rect.height);
					float targetY = Mathf.Clamp(-card.anchoredPosition.y - viewport.rect.height * 0.5f, 0f, maxScroll);
					content.DOAnchorPosY(targetY, 0.5f);
				}
				return;
			}
			if (rebuildLayout)
			{
				LayoutRebuilder.ForceRebuildLayoutImmediate(content);
			}
			Rect visibleRect = viewport.rect;
			float maxOffset = Mathf.Max(0f, content.rect.height - visibleRect.height);
			float offset = 0f;
			if (maxOffset > 0f && card != null && card.gameObject.activeInHierarchy)
			{
				Bounds cardBounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, card);
				offset = content.anchoredPosition.y;
				if (cardBounds.max.y > visibleRect.yMax)
				{
					offset += visibleRect.yMax - cardBounds.max.y;
				}
				else if (cardBounds.min.y < visibleRect.yMin)
				{
					offset += visibleRect.yMin - cardBounds.min.y;
				}
			}
			scrollRect.StopMovement();
			content.anchoredPosition = new Vector2(0f, Mathf.Clamp(offset, 0f, maxOffset));
		}

		private void OnWorldSelect(int worldId, bool isPremium)
		{
			if (worldId == m_worldSelectedCard)
			{
				return;
			}
			SelectWorldCard(worldId);
			if (ApplicationManager.datas.IsWorldUnlocked(worldId) && ApplicationManager.datas.selectedWorldId != worldId)
			{
				UIManager.sceneManager.OpenPlanetQuitPopup(worldId);
			}
		}

		public void OnWorldUpdate()
		{
			if (m_worldSelectedCard != ApplicationManager.datas.selectedWorldId)
			{
				if (ApplicationManager.datas.IsWorldUnlocked(m_worldSelectedCard))
				{
					m_worldCards[m_worldSelectedCard].SetState(AShopCard.State.Unlocked);
				}
				else
				{
					m_worldCards[m_worldSelectedCard].SetState(AShopCard.State.Locked);
				}
				m_worldSelectedCard = ApplicationManager.datas.selectedWorldId;
				m_worldCards[m_worldSelectedCard].SetState(AShopCard.State.Selected);
				ShowWorldPreview(ApplicationManager.datas.selectedWorldId);
				UpdateCoins();
			}
		}

		private void InitializeWorldPanel()
		{
			m_missionText.gameObject.SetActive(true);
			m_ballSelectedImage.gameObject.SetActive(false);
			m_teeImage.gameObject.SetActive(false);
			m_characterSelectedImage.gameObject.SetActive(false);
			m_currentPanel.SetActive(false);
			m_worldPanel.SetActive(true);
			m_currentPanel = m_worldPanel;
			m_shopButtonsOutline.position = m_worldShopButton.transform.position;
			m_worldSelectedCard = ApplicationManager.datas.selectedWorldId;
			m_worldProgressionText.text = string.Format("{0} / {1}", ApplicationManager.datas.unlockedWorldCount, ApplicationManager.assets.planets.Length);
			m_worldProgressionFillBar.fillAmount = (float)ApplicationManager.datas.unlockedWorldCount / (float)ApplicationManager.assets.planets.Length;
			if (ApplicationManager.datas.GetWorldCurrentGoal(ApplicationManager.datas.selectedWorldId) >= ApplicationManager.config.game.characterUnlockDistance.Length)
			{
				m_missionText.text = ScriptLocalization.free_play;
			}
			else
			{
				m_missionText.text = ScriptLocalization.mission_orbit_clubhouse;
			}
			m_missionText.color = Color.black;
			for (int i = 0; i < m_worldCards.Count; i++)
			{
				m_worldCards[i].Configure(i);
			}
			ShowWorldPreview(m_worldSelectedCard);
			if (m_usePortraitLayout)
			{
				RectTransform selectedCard = m_worldSelectedCard >= 0 && m_worldSelectedCard < m_worldCards.Count
					? (RectTransform)m_worldCards[m_worldSelectedCard].transform
					: null;
				MoveScrollBar(m_worldScrollRect, selectedCard, rebuildLayout: true);
			}
		}

		private void OnBallSelect(int ballId, bool isPremium)
		{
			if (ballId == m_ballSelectedCard)
			{
				return;
			}
			m_tryButton.gameObject.SetActive(false);
			m_buyButton.gameObject.SetActive(false);
			if (IsBallOwned(m_ballSelectedCard))
			{
				m_ballCards[m_ballSelectedCard].SetState(AShopCard.State.Unlocked);
			}
			else
			{
				m_ballCards[m_ballSelectedCard].SetState(AShopCard.State.Locked);
			}
			if (ballId >= 0 && ballId < ApplicationManager.config.game.ballCosts.Length)
			{
				m_buyButton.text = ApplicationManager.config.game.ballCosts[ballId].gemPrice.ToString();
			}
			m_ballCards[ballId].SetState(AShopCard.State.Selected);
			if (IsBallOwned(ballId))
			{
				ApplicationManager.datas.selectedBallId = ballId;
				UIManager.sceneManager.UpdateBall();
				// Show the permanent unlock option for temporary balls.
				if (!ApplicationManager.datas.IsBallUnlocked(ballId) && ApplicationManager.datas.GetBallCount(ballId) > 0)
				{
					m_buyButton.gameObject.SetActive(true);
				}
			}
			else if (ballId == 1)
			{
				// Offer the VIP trial if the Golden Ball is locked.
				m_tryButton.gameObject.SetActive(true);
				m_ballCards[ballId].SetState(AShopCard.State.LockedSelected);
				TikTokAnalytics.EntryVisible(m_tryButton, m_tryButton.gameObject.activeInHierarchy, "R2", "club_golden_ball_unlock");
			}
			else
			{
				m_buyButton.gameObject.SetActive(true);
				m_ballCards[ballId].SetState(AShopCard.State.LockedSelected);
			}
			m_ballSelectedCard = ballId;
			m_ballSelectedImage.sprite = ApplicationManager.assets.balls[m_ballSelectedCard].ballSprite;
			m_missionText.text = LocalizationManager.GetTermTranslation(ApplicationManager.assets.balls[ballId].ballTooltip);
			m_missionText.color = ApplicationManager.assets.balls[m_ballSelectedCard].ballColor;
			MoveScrollBar(m_ballScrollRect, (RectTransform)m_ballCards[m_ballSelectedCard].transform);
		}

		private static bool IsBallOwned(int ballId)
		{
			if (ApplicationManager.datas == null)
			{
				return false;
			}
			if (ApplicationManager.datas.IsBallUnlocked(ballId))
			{
				return true;
			}
			if (ApplicationManager.datas.GetBallCount(ballId) > 0)
			{
				return true;
			}
			return ballId == 1 && ApplicationManager.datas.vip;
		}

		private void InitializeBallPanel()
		{
			RestoreDefaultWorldBackground();
			m_ballSelectedImage.gameObject.SetActive(true);
			m_teeImage.gameObject.SetActive(true);
			m_characterSelectedImage.gameObject.SetActive(false);
			m_missionText.gameObject.SetActive(true);
			m_currentPanel.SetActive(false);
			m_ballPanel.SetActive(true);
			m_currentPanel = m_ballPanel;
			m_shopButtonsOutline.position = m_ballShopButton.transform.position;
			if (!ApplicationManager.canWatchRewardedVideo)
			{
				m_tryButton.isInteractable = false;
			}
			m_tryButton.gameObject.SetActive(false);
			m_buyButton.gameObject.SetActive(false);
			for (int i = 0; i < m_ballCards.Count; i++)
			{
				m_ballCards[i].Configure(i);
			}
			m_ballSelectedCard = ApplicationManager.datas.selectedBallId;
			if (m_ballSelectedCard < 0 || m_ballSelectedCard >= m_ballCards.Count)
			{
				m_ballSelectedCard = 0;
			}
			if (m_ballSelectedCard == 0)
			{
				m_missionText.text = string.Empty;
				m_ballSelectedImage.sprite = ApplicationManager.assets.balls[0].ballSprite;
				if (m_usePortraitLayout)
				{
					MoveScrollBar(m_ballScrollRect, null, rebuildLayout: true);
				}
				return;
			}
			m_ballSelectedImage.sprite = ApplicationManager.assets.balls[m_ballSelectedCard].ballSprite;
			m_missionText.text = LocalizationManager.GetTermTranslation(ApplicationManager.assets.balls[m_ballSelectedCard].ballTooltip);
			m_missionText.color = ApplicationManager.assets.balls[m_ballSelectedCard].ballColor;
			MoveScrollBar(m_ballScrollRect, (RectTransform)m_ballCards[m_ballSelectedCard].transform, rebuildLayout: true);
		}

		private void OnFreeTryBallButtonPressed()
		{
			TikTokAnalytics.EntryClick("R2", "club_golden_ball_unlock");
			UIManager.sceneManager.ShowRewardedClaim(
				"Get Golden Ball",
				"Watch an ad to keep the Golden Ball.",
				delegate
				{
					ApplicationManager.datas.UnlockBall(1);
					ApplicationManager.datas.selectedBallId = 1;
					ApplicationManager.SaveGameDatas();
					m_tryButton.gameObject.SetActive(false);
					m_buyButton.gameObject.SetActive(false);
					if (m_ballSelectedCard >= 0 && m_ballSelectedCard < m_ballCards.Count)
					{
						m_ballCards[m_ballSelectedCard].SetState(AShopCard.State.Unlocked);
					}
					if (1 < m_ballCards.Count)
					{
						m_ballCards[1].SetState(AShopCard.State.Selected);
						m_ballSelectedCard = 1;
						m_ballSelectedImage.sprite = ApplicationManager.assets.balls[1].ballSprite;
						m_missionText.text = LocalizationManager.GetTermTranslation(ApplicationManager.assets.balls[1].ballTooltip);
						m_missionText.color = ApplicationManager.assets.balls[1].ballColor;
					}
					UIManager.sceneManager.UpdateBall();
				},
				"Golden Ball unlocked.", placement: "R2");
		}

		private void OnBuyBallClick()
		{
			int gemPrice = ApplicationManager.config.game.ballCosts[m_ballSelectedCard].gemPrice;
			if (gemPrice <= ApplicationManager.datas.diamonds)
			{
				ApplicationManager.datas.diamonds -= gemPrice;
				ApplicationManager.datas.UnlockBall(m_ballSelectedCard);
				ApplicationManager.datas.selectedBallId = m_ballSelectedCard;
				ApplicationManager.datas.SaveDatas();
				m_ballCards[m_ballSelectedCard].SetState(AShopCard.State.Selected);
				m_buyButton.gameObject.SetActive(false);
				UIManager.sceneManager.UpdateBall();
				UpdateDiamonds();
				string text = string.Empty;
				switch (m_ballSelectedCard)
				{
				case 2:
					text = "red";
					break;
				case 3:
					text = "purple";
					break;
				case 4:
					text = "blue";
					break;
				case 5:
					text = "orange";
					break;
				}
				AnalyticsManager.NewDesignEvent("ball_purchase", "type", "permanent_" + text);
			}
			else
			{
				UIManager.sceneManager.ClaimDiamondsByRewarded();
			}
		}

		private void UpdateDiamonds()
		{
			m_diamondCountText.text = ApplicationManager.datas.diamonds.ToString("n0", ApplicationManager.currentCulture);
		}

		private void UpdateCoins()
		{
			m_coinCountText.text = ApplicationManager.datas.coins.ToString("n0", ApplicationManager.currentCulture);
		}
	}
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace Game
{
	[CreateAssetMenu(fileName = "GameAssets", menuName = "Game/GameAssets", order = 1)]
	public class GameAssets : ScriptableObject
	{
		[Serializable]
		public class GolferData
		{
			public string name;

			public bool enabled = true;

			public Sprite shopPreview;

			public Golfer prefab;

			public Sprite shopHead;
		}

		[Serializable]
		public class WorldData
		{
			public string name;

			public Sprite shopPreview;

			public Sprite shopButtonPreview;

			public PlanetManager[] prefabs;

			public Sprite orbitButtonSprite;

			public Sprite orbitImage;

			public DaytimeMaterial dayTimeController;

			public Gradient[] landParticlesColor;

			public Gradient birdsColor;

			public AudioClip backgroundMusic;

			public string waterName;
		}

		[Serializable]
		public class IAPAsset
		{
			public enum Id
			{
				HandfullOfGems = 0,
				BagOfGems = 1,
				CupOfGems = 2,
				ChestOfGems = 3,
				WeeklyVIP = 4,
				MonthlyVIP = 5,
				yearlyVIP = 6
			}

			public string name;

			public string description;

			public string productId;

			public int hardCurrencyAmount;

			public bool removeAds;

			public bool isMostpopular;

			public bool isBestOffer;

			public string fakeEUPrice;

			public string fakeUSPrice;
		}

		[Serializable]
		public class ShopItemAsset
		{
			public enum Id
			{
				ChestOfGold = 0
			}

			public string name;

			public string description;

			public int hardCurrencyPrice;

			public int softCurrencyAmount;
		}

		[Serializable]
		public class BallData
		{
			public string name;

			public Color ballColor;

			public Sprite ballSprite;

			public string ballTooltip;

			public int cost;
		}

		public AudioMixer audioMixer;

		public GolferData[] golfers;

		public GolferData[] premiumGolfers;

		public WorldData[] planets;

		public BallData[] balls;

		public List<IAPAsset> inAppProducts;

		public List<ShopItemAsset> shopItems;
	}
}

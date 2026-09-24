using System;
using System.IO;
using UnityEngine;

public class GPCPlacement
{
	internal enum GPCPlacementType
	{
		FULLSCREEN = 0,
		APP_PAGE = 1,
		EMBED = 2,
		NATIVE = 3,
		SQUARE = 4
	}

	public class AppInfos
	{
		public string title;

		public string link;

		public string impression_link;

		public Sprite icon;

		public string storeId;

		public string developer;

		public string version;

		public float rating;

		public int ratingCount;

		public string description;

		internal AppInfos()
		{
		}

		internal AppInfos(AppInfos toCopy)
		{
			title = toCopy.title;
			link = toCopy.link;
			impression_link = toCopy.impression_link;
			icon = toCopy.icon;
			storeId = toCopy.storeId;
			developer = toCopy.developer;
			version = toCopy.version;
			rating = toCopy.rating;
			ratingCount = toCopy.ratingCount;
			description = toCopy.description;
		}
	}

	public class SquareInfos
	{
		public string video_url;

		public string button;

		public string title;

		public string app_name;

		public bool exclamation;

		internal SquareInfos()
		{
		}

		internal SquareInfos(SquareInfos toCopy)
		{
			video_url = toCopy.video_url;
			button = toCopy.button;
			title = toCopy.title;
			app_name = toCopy.app_name;
			exclamation = toCopy.exclamation;
		}
	}

	public delegate void HandleReadyPlacement(GPCPlacement placement);

	private int ID;

	private GPCPlacementType type;

	private string name;

	private bool seen;

	private AppInfos appInfos;

	private SquareInfos squareInfos;

	private string portraitURL;

	private string landscapeURL;

	private string videoURL;

	private string iconURL;

	private string iconPath;

	private string portraitPath;

	private string landscapePath;

	private string videoPath;

	private bool ready;

	private HandleReadyPlacement readyCallback;

	internal GPCPlacement(int ID, GPCPlacementType type, string name)
	{
		this.ID = ID;
		this.type = type;
		this.name = name;
		seen = false;
	}

	internal static GPCPlacementType GetTypeFromString(string placementName)
	{
		return (GPCPlacementType)Enum.Parse(typeof(GPCPlacementType), placementName.ToUpper());
	}

	internal void setAppData(GPCDownloader.Interstitial data)
	{
		appInfos = new AppInfos();
		iconURL = data.icon;
		appInfos.link = data.link;
		appInfos.impression_link = data.impression_link;
		appInfos.storeId = data.storeId;
		appInfos.title = data.title;
		appInfos.developer = data.developer;
		appInfos.version = data.version;
		appInfos.rating = data.rating;
		appInfos.ratingCount = data.ratingCount;
		appInfos.description = data.description;
	}

	internal void setAppData(GPCDownloader.Native data)
	{
		appInfos = new AppInfos();
		iconURL = data.icon;
		appInfos.title = data.title;
		appInfos.link = data.link;
		appInfos.impression_link = data.impression_link;
		appInfos.storeId = data.storeId;
		appInfos.developer = data.developer;
		appInfos.version = data.version;
		appInfos.rating = data.rating;
		appInfos.ratingCount = data.ratingCount;
		appInfos.description = data.description;
	}

	internal void setAppData(GPCDownloader.Square data)
	{
		appInfos = new AppInfos();
		iconURL = data.icon;
		appInfos.storeId = data.storeId;
		appInfos.link = data.link;
		appInfos.impression_link = data.impression_link;
		squareInfos = new SquareInfos();
		squareInfos.title = data.video_title;
		squareInfos.app_name = data.video_app_name;
		squareInfos.button = data.call_to_action;
		squareInfos.exclamation = data.urgent == 1;
		appInfos.title = data.title;
		appInfos.developer = data.developer;
		appInfos.version = data.version;
		appInfos.rating = data.rating;
		appInfos.ratingCount = data.ratingCount;
		appInfos.description = data.description;
	}

	internal void SetMedia(string portraitURL, string landscapeURL)
	{
		this.portraitURL = portraitURL;
		this.landscapeURL = landscapeURL;
	}

	internal void SetMedia(string videoURL)
	{
		this.videoURL = videoURL;
		if (squareInfos != null)
		{
			squareInfos.video_url = videoURL;
		}
	}

	internal bool HasPortraitImage()
	{
		return portraitURL != null;
	}

	internal bool HasLandscapeImage()
	{
		return landscapeURL != null;
	}

	internal bool HasVideo()
	{
		return videoURL != null;
	}

	internal string GetIconURL()
	{
		return iconURL;
	}

	internal string GetPortraitURL()
	{
		return portraitURL;
	}

	internal string GetLandscapeURL()
	{
		return landscapeURL;
	}

	internal string GetVideoURL()
	{
		return videoURL;
	}

	internal string GetPortrait()
	{
		return portraitPath;
	}

	internal string GetLandscape()
	{
		return landscapePath;
	}

	internal string GetVideoPath()
	{
		return videoPath;
	}

	internal void SetIcon(string icon)
	{
		iconPath = icon;
		bool newState = true;
		if (portraitURL != null && portraitPath == null)
		{
			newState = false;
		}
		if (landscapeURL != null && landscapePath == null)
		{
			newState = false;
		}
		if (videoURL != null && videoPath == null)
		{
			newState = false;
		}
		CheckReady(newState);
	}

	internal void SetPortrait(string portraitPath)
	{
		this.portraitPath = portraitPath;
		bool newState = true;
		if (iconPath == null)
		{
			newState = false;
		}
		if (landscapeURL != null && landscapePath == null)
		{
			newState = false;
		}
		if (videoURL != null && videoPath == null)
		{
			newState = false;
		}
		CheckReady(newState);
	}

	internal void SetLandscape(string landscapePath)
	{
		this.landscapePath = landscapePath;
		bool newState = true;
		if (iconPath == null)
		{
			newState = false;
		}
		if (portraitURL != null && portraitPath == null)
		{
			newState = false;
		}
		if (videoURL != null && videoPath == null)
		{
			newState = false;
		}
		CheckReady(newState);
	}

	internal void SetVideo(string videoPath)
	{
		this.videoPath = videoPath;
		bool newState = true;
		if (iconPath == null)
		{
			newState = false;
		}
		if (portraitURL != null && portraitPath == null)
		{
			newState = false;
		}
		if (landscapeURL != null && landscapePath == null)
		{
			newState = false;
		}
		CheckReady(newState);
	}

	internal void SetResourceReadyCallback(HandleReadyPlacement callback)
	{
		if (ready)
		{
			callback(this);
		}
		else
		{
			readyCallback = (HandleReadyPlacement)Delegate.Combine(readyCallback, callback);
		}
	}

	private void CheckReady(bool newState)
	{
		if (ready != newState)
		{
			ready = newState;
			if (ready && readyCallback != null)
			{
				readyCallback(this);
				readyCallback = null;
			}
		}
	}

	internal bool LoadFromCache()
	{
		if (iconURL == null)
		{
			return false;
		}
		string path = GPCTools.FilenameFromURL(iconURL);
		if (!File.Exists(path))
		{
			return false;
		}
		iconPath = path;
		if (portraitURL != null)
		{
			string path2 = GPCTools.FilenameFromURL(portraitURL);
			if (!File.Exists(path2))
			{
				return false;
			}
			portraitPath = path2;
		}
		if (landscapeURL != null)
		{
			string path3 = GPCTools.FilenameFromURL(landscapeURL);
			if (!File.Exists(path3))
			{
				return false;
			}
			landscapePath = path3;
		}
		if (videoURL != null)
		{
			string path4 = GPCTools.FilenameFromURL(videoURL);
			if (!File.Exists(path4))
			{
				return false;
			}
			videoPath = path4;
		}
		ready = true;
		return true;
	}

	internal GPCPlacementType GetPlacementType()
	{
		return type;
	}

	internal int GetID()
	{
		return ID;
	}

	internal bool AlreadySeen()
	{
		return seen;
	}

	internal void SetSeen(bool seen)
	{
		this.seen = seen;
	}

	internal bool Match(AppInfos infos)
	{
		return appInfos.storeId.Equals(infos.storeId);
	}

	internal bool Match(SquareInfos infos)
	{
		return videoPath.Equals(infos.video_url);
	}

	internal string GetTrackLink()
	{
		return appInfos.link;
	}

	internal string GetImpressionLink()
	{
		return appInfos.impression_link;
	}

	internal AppInfos GetAppInfos(bool loadSprite)
	{
		if (!loadSprite)
		{
			return this.appInfos;
		}
		AppInfos appInfos = new AppInfos(this.appInfos);
		Texture2D texture2D = new Texture2D(1, 1);
		GPCTools.LoadTextureFromFile(texture2D, iconPath);
		appInfos.icon = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), new Vector2(0f, 0f));
		return appInfos;
	}

	internal SquareInfos GetSquareInfos()
	{
		SquareInfos squareInfos = new SquareInfos(this.squareInfos);
		squareInfos.video_url = videoPath;
		return squareInfos;
	}

	public string GetName()
	{
		return name;
	}

	public bool IsReady()
	{
		return ready;
	}

	public bool IsNative()
	{
		return type == GPCPlacementType.NATIVE;
	}
}

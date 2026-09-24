using System;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;

public class TreasureWnd : MonoBehaviour {
	[SerializeField] private Image slider;
	[SerializeField] private Image hander;
	[SerializeField] private Button open;
	public static event Action TreasureShowReward;
	private static TreasureWnd instance;

	/// <summary>进度条物理满宽，对应归一化进度 1。</summary>
	private float _fullWidth;

	[Header("宝箱屏蔽类型")]
	[SerializeField] private AdSlotType treasureSlot = AdSlotType.StartTreasure;

	[Header("宝箱物体")][SerializeField] public GameObject treasureGO;

	[Header("滑动增加")]
	[SerializeField] private float slideDuration = 0.35f;
	[Tooltip("勾选：缓出三次方；取消：匀速线性")]
	[SerializeField] private bool useEaseOut = true;
	[Tooltip("达到该归一化进度（相对满条 1）时触发展示激励视频，例如 0.7 = 70% 条长")]
	[Range(0.01f, 1f)]
	[SerializeField] private float targetProgress = 0.7f;

	/// <summary>当前进度 0~1，对应显示宽度 = progress * _fullWidth。</summary>
	private float _progress;
	private bool _sliding;
	private float _slideElapsed;
	private float _slideFromP;
	private float _slideToP;

	private void OnEnable() {
		if (hander != null && slider != null && _fullWidth > 0.0001f)
			_progress = Mathf.Clamp01(hander.rectTransform.rect.width / _fullWidth);
		else
			_sliding = false;
		_slideElapsed = 0f;
	}

	private void OnDisable() {
		Time.timeScale = 1;
	}

	void Start() {
		if (treasureGO == null) {
			Transform treasureTrans = transform.Find("Treasure");
			if (treasureTrans != null) treasureGO = treasureTrans.gameObject;
		}
		if (treasureGO == null) {
			Debug.Log("没有宝箱");
			return;
		}
		if (!AdMgr.Instance.CanShowTreasure(treasureSlot)) {
			Debug.Log("宝箱显示失败");
			Time.timeScale = 1;
			treasureGO.SetActive(false);
		}
		else {
			Debug.Log("宝箱显示成功");
			treasureGO.SetActive(true);
			Time.timeScale = 0;
		}

		_fullWidth = Mathf.Max(0.0001f, slider.rectTransform.rect.width);
		_progress = 0f;
		_sliding = false;
		ApplyHandlerFromProgress();
		this.open.onClick.AddListener(OnOpenClicked);
	}

	private void OnOpenClicked() {
		if (_progress >= targetProgress - 0.0001f) {
			ShowRewardAndClose();
			return;
		}

		System.Random random = new System.Random();
		float addPixels = random.Next(40, 60);
		float addNorm = addPixels / _fullWidth;
		_slideFromP = _progress;
		_slideToP = Mathf.Clamp01(_progress + addNorm);
		_slideElapsed = 0f;
		_sliding = true;
	}

	void Update() {
		if (hander == null || slider == null) return;

		if (_sliding) {
			float dur = Mathf.Max(0.0001f, slideDuration);
			_slideElapsed += Time.unscaledDeltaTime;
			float t = Mathf.Clamp01(_slideElapsed / dur);
			if (useEaseOut)
				t = 1f - (1f - t) * (1f - t) * (1f - t);
			_progress = Mathf.Lerp(_slideFromP, _slideToP, t);
			ApplyHandlerFromProgress();
			if (_progress >= targetProgress - 0.0001f) {
				ShowRewardAndClose();
				return;
			}
			if (t >= 1f)
				_sliding = false;
			return;
		}

		if (_progress <= 0f) return;
		_progress = Mathf.Max(0f, _progress - 0.15f / _fullWidth);
		ApplyHandlerFromProgress();
	}

	private void ApplyHandlerFromProgress() {
		hander.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _progress * _fullWidth);
	}

	private void ShowRewardAndClose() {
		Debug.Log("激励视频");
		AdMgr.Instance.ShowReward(() => {
			TreasureShowReward?.Invoke();
		});
		Time.timeScale = 1;
		gameObject.SetActive(false);
		_progress = 0f;
		_sliding = false;
		_slideElapsed = 0f;
		ApplyHandlerFromProgress();
	}

	public static void Open(AdSlotType slot = AdSlotType.StartTreasure) {
		if (AdMgr.Instance.CanShowTreasure(slot) == false) {
			return;
		}
		if (instance != null) {
			instance.transform.gameObject.SetActive(true);
			instance.treasureGO.SetActive(true);
			return;
		}
		TreasureWnd treasureWnd = FindObjectOfType<TreasureWnd>();
		if (treasureWnd == null) {
			GameObject treasureWndObj = Resources.Load<GameObject>("UI/Wnd/TreasureWnd");
			if (treasureWndObj == null) {
				Debug.Log("没有宝箱");
				return;
			}
			treasureWnd = Instantiate(treasureWndObj).GetComponent<TreasureWnd>();
			DontDestroyOnLoad(treasureWnd.gameObject);
		}
		instance = treasureWnd;
		treasureWnd.transform.gameObject.SetActive(true);
		treasureWnd.treasureGO.SetActive(true);
	}
}

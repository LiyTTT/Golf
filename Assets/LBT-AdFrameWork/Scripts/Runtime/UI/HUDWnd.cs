using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public enum Scale {
	Small = 1,
	Middle = 2,
	Big = 3,
}

public class HUDMgr {
	public static bool IsOpen {
		get {
			foreach (var entry in PromptWndDict) if (entry.Value != null && entry.Value.gameObject.activeInHierarchy) return true;
			return false;
		}
	}
	private static HUDWnd hudWndPrefab;
	private static Transform hudParent;
	private static Queue<HUDWnd> promptQueue = new Queue<HUDWnd>();
	private static Dictionary<string, HUDWnd> PromptWndDict = new Dictionary<string, HUDWnd>();

	public static HUDWnd ShowHUD(HUDMessage _hudMessage) {
		if (hudWndPrefab == null)
			hudWndPrefab = Resources.Load<HUDWnd>("UI/Wnd/CustomerHUDWnd");
		if (hudWndPrefab == null) {
			Debug.Log("没有获取到 CustomerHUDWnd 预制体,准备加载默认HUDWnd");
		}
		if (hudWndPrefab == null)
			hudWndPrefab = Resources.Load<HUDWnd>("UI/Wnd/HUDWnd");
		if (hudWndPrefab == null) {
			Debug.LogError("没有获取到 HUD 预制体");
			return null;
		}
		if (hudParent == null) {
			Transform parentTrans = Resources.Load<Transform>("UI/Wnd/HUDParent");
			if (parentTrans == null) {
				Debug.LogError("没有获取到 HUD Parent");
				return null;
			}
			hudParent = Object.Instantiate(parentTrans).transform;
			GameObject.DontDestroyOnLoad(hudParent);
		}
		if (hudParent == null) {
			Debug.LogError("没有获取到 HUD Parent");
			return null;
		}
		HUDWnd hudScript;
		if (promptQueue.Count == 0 || promptQueue.Peek() == null || promptQueue.Peek().gameObject.activeSelf) {
			if (PromptWndDict.TryGetValue(_hudMessage.Title, out hudScript)) {
				hudScript.ShowWnd(_hudMessage);
			}
			else {
				hudScript = Object.Instantiate(hudWndPrefab, hudParent);
				hudScript.ShowWnd(_hudMessage);
				PromptWndDict[_hudMessage.Title] = hudScript;
				promptQueue.Enqueue(hudScript);
				return hudScript;
			}
		}
		else {
			hudScript = promptQueue.Dequeue();
			hudScript.ShowWnd(_hudMessage);
		}
		return hudScript;
	}
}

public class HUDMessage {
	public int ID = 101;
	public string Title = "Prompt";
	public string Content = "Prompt content";
	public bool BtnShow = false;
	public bool MiddleBtnShow = false;
	public bool CloseBtnEnable = false;
	public bool CloseEnable = true;
	public string ConfirmText = "Confirm";
	public string CancelText = "Cancel";
	public Action ShowAction = null;
	public Action ConfirmAction = null;
	public Action CancelAction = null;
	public Action HideAction = null;
	public Scale Scale = Scale.Middle;
	public bool ConfirmVideo = false;
	public bool CloseOnConfirm = true;
	public bool CloseOnCancel = true;

	public HUDMessage() {
		Title = "Prompt";
		Content = "Prompt content";
	}

	public HUDMessage(string _title, string _content) {
		Title = _title;
		Content = _content;
	}
}

public class HUDWnd : MonoBehaviour {
	public float fadeSpeed = 5f;
	private CanvasGroup thisGroup;
	public CanvasGroup ThisGroup {
		get {
			if (thisGroup == null)
				thisGroup = GetComponent<CanvasGroup>();
			return thisGroup;
		}
	}
	private Canvas thisCanvas;
	private bool isFading;
	[SerializeField] private Text titleText;
	[SerializeField] private Text contentText;
	[SerializeField] private Text confirmText;
	[SerializeField] private Text cancelText;
	[SerializeField] private Button closeBtn;
	[SerializeField] private Button middleBtn;
	[SerializeField] private Button confirmBtn;
	[SerializeField] private Button cancleBtn;
	[SerializeField] private Image videoImg;

	private Action showAction = null;
	private Action confirmAction = null;
	private Action middleAction = null;

	private Action cancelAction = null;
	private Action hideAction = null;

	private Scale scale;

	private bool closeEnable;
	private void Awake() {
		thisCanvas = GetComponent<Canvas>();
		thisGroup = GetComponent<CanvasGroup>();
		closeBtn.onClick.AddListener(CloseWnd);
		middleBtn.onClick.AddListener(CloseWnd);
		middleBtn.onClick.AddListener(() => {
			middleAction?.Invoke();
		});
		confirmBtn.onClick.AddListener(OnConfirmClicked);
		cancleBtn.onClick.AddListener(OnCancelClicked);
	}

	private bool _closeOnConfirm = true;
	private bool _closeOnCancel = true;

	public void ShowWnd(HUDMessage _hudMessage) {
		//Text内容 设置
		titleText.text = _hudMessage.Title;
		contentText.text = _hudMessage.Content;
		confirmText.text = _hudMessage.ConfirmText;
		cancelText.text = _hudMessage.CancelText;

		//Button 设置是否可见
		closeBtn.gameObject.SetActive(_hudMessage.BtnShow);
		middleBtn.gameObject.SetActive(_hudMessage.BtnShow && _hudMessage.MiddleBtnShow);
		confirmBtn.gameObject.SetActive(_hudMessage.BtnShow);
		cancleBtn.gameObject.SetActive(_hudMessage.BtnShow);
		closeBtn.interactable = _hudMessage.CloseBtnEnable;

		//特殊图片
		videoImg.gameObject.SetActive(_hudMessage.ConfirmVideo);

		//Action 设置
		showAction = _hudMessage.ShowAction;
		confirmAction = _hudMessage.ConfirmAction;
		cancelAction = _hudMessage.CancelAction;
		hideAction = _hudMessage.HideAction;

		//Other 设置
		scale = _hudMessage.Scale;
		closeEnable = _hudMessage.CloseEnable;
		_closeOnConfirm = _hudMessage.CloseOnConfirm;
		_closeOnCancel = _hudMessage.CloseOnCancel;


		transform.SetAsLastSibling();
		transform.localScale = Vector3.one * (int)scale * 0.5f;

		if (ThisGroup != null) ThisGroup.alpha = 1;

		gameObject.SetActive(true);
		showAction?.Invoke();

		if (_hudMessage.BtnShow == false) {
			Invoke(nameof(CloseWnd), 1.5f);
		}
	}

	public void CloseWndImmediate() {
		hideAction?.Invoke();
		gameObject.SetActive(false);
	}


	public void CloseWnd() {
		if (!closeEnable) return;
		gameObject.SetActive(false);
		hideAction?.Invoke();
		// StartCoroutine(OnHideAnimation());
	}

	private void OnConfirmClicked() {
		if (_closeOnConfirm) {
			CloseWnd();
		}
		confirmAction?.Invoke();
	}

	private void OnCancelClicked() {
		if (_closeOnCancel) {
			CloseWnd();
		}
		cancelAction?.Invoke();
	}
	public IEnumerator OnHideAnimation() {
		if (ThisGroup == null) {
			gameObject.SetActive(false);
			yield break;
		}
		isFading = true;
		while (isFading) {
			ThisGroup.alpha -= fadeSpeed * 0.01f;
			yield return null;
			if (ThisGroup.alpha <= 0.1f) {
				hideAction?.Invoke();
				isFading = false;
			}
		}
		yield return new WaitUntil(() => { return isFading == false; });
		gameObject.SetActive(false);
	}
}

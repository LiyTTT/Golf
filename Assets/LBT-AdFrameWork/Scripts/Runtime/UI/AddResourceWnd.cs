using System;
using System.Collections;
using System.Collections.Generic;
using LBT.AdFrame;
using UnityEngine;
using UnityEngine.UI;
namespace LBT.ResourceFrame {
	public enum ResourceType {
		Power,
		Coin,
	}

	public class AddResourceMessage {
		public int Id = 101;
		public string Title = "提示";
		public string Content = "提示内容";
		public bool BtnShow = true;
		public bool CloseBtnEnable = false;
		public bool CloseEnable = true;
		public string RewardText = "获取";
		public string ExchangeText = "确认兑换";
		public string CancelText = "关闭";
		public bool ExchangeShow = false;
		public ResourceType ResourceTypeExChangeFrom = ResourceType.Coin;
		public ResourceType ResourceTypeExChangeTo = ResourceType.Power;
		public float ExChangeFromNum = 500;
		public float ExChangeToNum = 1;
		public Action rewardAction = null;
		public Action ExChangeAction = null;
		public Action CancelAction = null;
		public Action ShowAction = null;
		public Action HideAction = null;
		public bool ConfirmVideo = false;

		public AddResourceMessage() {
			Title = "提示";
			Content = "提示内容";
		}

		public AddResourceMessage(string _title, string _content) {
			Title = _title;
			Content = _content;
		}
	}

	public class AddResourceWnd : MonoBehaviour {
		public static string GetResourceTypeString(ResourceType _resourceType) {
			switch (_resourceType) {
				case ResourceType.Power:
					return "体力";
				case ResourceType.Coin:
					return "金币";
				default:
					return "未知资源";
			}
		}

		public static Sprite GetResourceTypeSprite(ResourceType _resourceType) {
			Sprite sprite = null;
			switch (_resourceType) {
				case ResourceType.Power:
					sprite = Resources.Load<Sprite>("Icons/PowerSprite");
					break;
				case ResourceType.Coin:
					sprite = Resources.Load<Sprite>("Icons/CoinSprite");
					break;
				default:
					return null;
			}
			if (sprite == null) {
				Debug.Log("没有找到资源类型图标:" + _resourceType.ToString());
			}
			return sprite;
		}
		private CanvasGroup thisGroup;
		public CanvasGroup ThisGroup {
			get {
				if (thisGroup == null)
					thisGroup = GetComponent<CanvasGroup>();
				return thisGroup;
			}
		}

		[SerializeField] private GameObject exchangeInfo;
		[SerializeField] private Button rewardAddBtn;//激励获取
		[SerializeField] private Button exchangeBtn;//兑换获取
		[SerializeField] private Button cancelBtn;
		[SerializeField] private Text titleText;
		[SerializeField] private Text contentText;
		[SerializeField] private Text cancelText;
		[SerializeField] private Text exchangeText;
		[SerializeField] private Text rewardText;

		[SerializeField] private Image resourceTypeIconExChangeFrom;
		[SerializeField] private Image resourceTypeIconExChangeTo;
		[SerializeField] private Text resourceTypeNameExChangeFrom;
		[SerializeField] private Text resourceTypeNameExChangeTo;
		[SerializeField] private Text resourceTypeNumExChangeFrom;
		[SerializeField] private Text resourceTypeNumExChangeTo;

		private Action rewardAction = null;
		private Action exchangeAction = null;
		private Action cancelAction = null;
		private Action showAction = null;
		private Action hideAction = null;

		public float fadeSpeed = 5f;
		private bool isFading;
		private bool closeEnable;

		private static AddResourceWnd instance;
		public static AddResourceWnd Instance {
			get {
				if (instance == null) {
					lock (instanceLock) {
						AddResourceWnd[] singletons = (AddResourceWnd[])FindObjectsOfType(typeof(AddResourceWnd));
						if (singletons.Length > 0) {
							instance = singletons[0];
						}
						else {
							if (Resources.Load<AddResourceWnd>("UI/Wnd/" + nameof(AddResourceWnd)) != null) {
								instance = Instantiate(
									Resources.Load<AddResourceWnd>("UI/Wnd/" + nameof(AddResourceWnd)));
							}
							else {
								Debug.Log("UI/Wnd/" + nameof(AddResourceWnd) + " 没有找到");
							}
						}
						DontDestroyOnLoad(instance.gameObject);
						return instance;
					}
				}
				return instance;
			}
		}

		private static readonly object instanceLock = new object();

		private void Awake() {
			if (instance != null && instance != this) {
				Destroy(this.gameObject);
				return;
			}
			instance = this;
			// exchangeBtn.onClick.AddListener(CloseWnd);
			exchangeBtn.onClick.AddListener(() => {
				exchangeAction?.Invoke();
			});
			// rewardAddBtn.onClick.AddListener(CloseWnd);
			rewardAddBtn.onClick.AddListener(() => {
				AdMgr.Instance.ShowReward(() => {
					rewardAction?.Invoke();
				});
			});
			cancelBtn.onClick.AddListener(CloseWnd);
			cancelBtn.onClick.AddListener(() => { cancelAction?.Invoke(); });
		}

		public void CloseWndImmediate() {
			hideAction?.Invoke();
			gameObject.SetActive(false);
		}

		public void ShowWnd(AddResourceMessage _message = null) {
			if (_message == null) {
				_message = new AddResourceMessage();
			}

			//Text内容 设置
			if (titleText != null) titleText.text = _message.Title;
			if (contentText != null) contentText.text = _message.Content;
			if (exchangeText != null) exchangeText.text = _message.ExchangeText;
			if (rewardText != null) rewardText.text = _message.RewardText;
			if (cancelText != null) cancelText.text = _message.CancelText;

			//Button 设置是否可见
			if (rewardAddBtn != null) rewardAddBtn.gameObject.SetActive(_message.BtnShow);
			if (cancelBtn != null) cancelBtn.gameObject.SetActive(_message.BtnShow);
			if (exchangeBtn != null) exchangeBtn.gameObject.SetActive(_message.BtnShow && _message.ExchangeShow);

			//Action 设置
			rewardAction = _message.rewardAction;
			exchangeAction = _message.ExChangeAction;
			cancelAction = _message.CancelAction;
			showAction = _message.ShowAction;
			hideAction = _message.HideAction;

			//兑换资源类型 显示隐藏 设置
			Debug.Log("兑换信息显示状态:" + _message.ExchangeShow);
			if (exchangeInfo != null) exchangeInfo.gameObject.SetActive(_message.ExchangeShow);
			bool showIcon = GetResourceTypeSprite(_message.ResourceTypeExChangeFrom) != null && GetResourceTypeSprite(_message.ResourceTypeExChangeTo) != null;
			if (resourceTypeIconExChangeFrom != null) resourceTypeIconExChangeFrom.gameObject.SetActive(showIcon);
			if (resourceTypeIconExChangeTo != null) resourceTypeIconExChangeTo.gameObject.SetActive(showIcon);
			if (resourceTypeNameExChangeFrom != null) resourceTypeNameExChangeFrom.gameObject.SetActive(!showIcon);
			if (resourceTypeNameExChangeTo != null) resourceTypeNameExChangeTo.gameObject.SetActive(!showIcon);
			//兑换资源类型 设置
			if (resourceTypeIconExChangeFrom != null) resourceTypeIconExChangeFrom.sprite = GetResourceTypeSprite(_message.ResourceTypeExChangeFrom);
			if (resourceTypeIconExChangeTo != null) resourceTypeIconExChangeTo.sprite = GetResourceTypeSprite(_message.ResourceTypeExChangeTo);
			if (resourceTypeNameExChangeFrom != null) resourceTypeNameExChangeFrom.text = GetResourceTypeString(_message.ResourceTypeExChangeFrom);
			if (resourceTypeNameExChangeTo != null) resourceTypeNameExChangeTo.text = GetResourceTypeString(_message.ResourceTypeExChangeTo);
			if (resourceTypeNumExChangeFrom != null) resourceTypeNumExChangeFrom.text = " - " + _message.ExChangeFromNum.ToString();
			if (resourceTypeNumExChangeTo != null) resourceTypeNumExChangeTo.text = " + " + _message.ExChangeToNum.ToString();

			//Other 设置
			closeEnable = _message.CloseEnable;

			//设置透明度
			if (ThisGroup != null) ThisGroup.alpha = 1;

			gameObject.SetActive(true);
			showAction?.Invoke();
		}


		public void CloseWnd() {
			if (!closeEnable) return;
			StartCoroutine(OnHideAnimation());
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


		public static void Open(AddResourceMessage _message = null) {
			AddResourceWnd addResourceWnd = FindObjectOfType<AddResourceWnd>();
			if (instance != null) {
				addResourceWnd = instance;
			}
			if (addResourceWnd == null) {
				addResourceWnd = Resources.Load<AddResourceWnd>("UI/Wnd/AddResourceWnd");
				if (addResourceWnd == null) {
					Debug.Log("没有宝箱");
					return;
				}
				addResourceWnd = Instantiate(addResourceWnd);
				DontDestroyOnLoad(addResourceWnd.gameObject);
				addResourceWnd.ShowWnd(_message);
				return;
			}
			addResourceWnd.gameObject.SetActive(true);
			addResourceWnd.ShowWnd(_message);
		}
	}

	// AddResourceMessage msgPower = new AddResourceMessage();
	// msgPower.Title = "增加体力";
	// msgPower.Content = "是否观看广告增加 5 点体力值 \n 或者使用 500 金币兑换 1 体力";
	// msgPower.ExchangeShow = true;
	// msgPower.ExChangeAction = () => {
	// 	if (ResourceMgr.Instance.Coin >= 500) {
	// 		ResourceMgr.Instance.Coin -= 500;
	// 		ResourceMgr.Instance.Power += 1;
	// 		Toast.MakeToast(new ToastObj() {
	// 			text = "兑换成功，体力 +1",
	// 			pos = ToastPos.BOTTOM,
	// 			duration = 2f
	// 		});
	// 	}
	// 	else {
	// 		Toast.MakeToast(new ToastObj() {
	// 			text = "金币不足，无法兑换体力",
	// 			pos = ToastPos.BOTTOM,
	// 			duration = 2f
	// 		});
	// 	}
	// };
	// msgPower.rewardAction = () => {
	// 	ResourceMgr.Instance.Power += 5;
	// 	Toast.MakeToast(new ToastObj() {
	// 		text = "观看广告成功，体力 +5",
	// 		pos = ToastPos.BOTTOM,
	// 		duration = 2f
	// 	});
	// };
	// AddResourceWnd.Open(msgPower);
}

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace LBT.AdFrameWork.EditorTools {
	/// <summary>
	/// UIToolKit 输入弹窗：创建新皮肤时输入名称。
	/// </summary>
	public class SkinNameInputDialog : EditorWindow {
		const float WindowWidth = 360f;
		const float WindowHeight = 120f;

		TextField _nameField;
		EditorWindow _parent;
		Action<string> _onConfirm;

		public static void Show(EditorWindow parent, string title, string message, string defaultName, Action<string> onConfirm) {
			var window = CreateInstance<SkinNameInputDialog>();
			window.titleContent = new GUIContent(title);
			window.minSize = new Vector2(WindowWidth, WindowHeight);
			window.maxSize = new Vector2(WindowWidth, WindowHeight);
			window._parent = parent;
			window._onConfirm = onConfirm;

			window.ShowUtility();
			window.CenterOnParent();
			window.BuildUI(message, defaultName);

			// ShowUtility 后 Unity 可能再次调整位置，下一帧强制对齐父窗口中心
			EditorApplication.delayCall += window.DelayedCenterOnParent;
		}

		void DelayedCenterOnParent() {
			EditorApplication.delayCall -= DelayedCenterOnParent;
			if (this == null) return;
			CenterOnParent();
		}

		void CenterOnParent() {
			if (_parent == null) return;

			Rect parentRect = _parent.position;
			position = new Rect(
				parentRect.x + (parentRect.width - WindowWidth) * 0.5f,
				parentRect.y + (parentRect.height - WindowHeight) * 0.5f,
				WindowWidth,
				WindowHeight);
		}

		void BuildUI(string message, string defaultName) {
			rootVisualElement.Clear();
			rootVisualElement.style.paddingLeft = 12;
			rootVisualElement.style.paddingRight = 12;
			rootVisualElement.style.paddingTop = 10;
			rootVisualElement.style.paddingBottom = 10;

			var messageLabel = new Label(message);
			messageLabel.style.whiteSpace = WhiteSpace.Normal;
			messageLabel.style.marginBottom = 8;
			rootVisualElement.Add(messageLabel);

			_nameField = new TextField { value = defaultName ?? string.Empty };
			_nameField.style.marginBottom = 10;
			rootVisualElement.Add(_nameField);

			var buttonRow = new VisualElement { style = { flexDirection = FlexDirection.Row, justifyContent = Justify.FlexEnd } };
			var okBtn = new Button(Confirm) { text = "确定" };
			okBtn.style.minWidth = 64;
			okBtn.style.marginRight = 8;
			var cancelBtn = new Button(Close) { text = "取消" };
			cancelBtn.style.minWidth = 64;
			buttonRow.Add(okBtn);
			buttonRow.Add(cancelBtn);
			rootVisualElement.Add(buttonRow);

			_nameField.RegisterCallback<KeyDownEvent>(evt => {
				if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter) {
					Confirm();
					evt.StopPropagation();
				}
				else if (evt.keyCode == KeyCode.Escape) {
					Close();
					evt.StopPropagation();
				}
			});

			rootVisualElement.schedule.Execute(() => _nameField.Focus()).StartingIn(50);
		}

		void Confirm() {
			string result = _nameField?.value?.Trim() ?? string.Empty;
			_onConfirm?.Invoke(result);
			Close();
		}

		void OnDestroy() {
			EditorApplication.delayCall -= DelayedCenterOnParent;
		}
	}
}

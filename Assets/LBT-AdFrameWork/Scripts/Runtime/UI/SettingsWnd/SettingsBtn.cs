using UnityEngine;
using UnityEngine.UI;

namespace LBT.AdFrame {
    public class SettingsBtn : MonoBehaviour {
        private Button btn;

        private void Awake() {
            btn = GetComponent<Button>();
            if (btn != null) {
                btn.onClick.AddListener(OnClick);
            }
        }

        private void OnClick() {
            SettingsWnd.Open();
        }
    }
}
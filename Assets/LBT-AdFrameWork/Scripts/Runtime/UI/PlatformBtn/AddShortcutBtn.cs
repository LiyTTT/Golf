using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;

#if UNITY_WEBGL && WEB_BLIBLI
using WeChatWASM;
#endif

#if UNITY_WEBGL && (WEB_TT || WEB_TIKTOK)
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
#endif

#if UNITY_WEBGL && WEB_WEIXIN
using WeChatWASM;
#endif

public class AddShortcutBtn : MonoBehaviour {
	private void Start() {
		if (gameObject.TryGetComponent(out Button btn)) {
			btn.onClick.AddListener(AddShortcut);
		}
		gameObject.SetActive(false);
#if UNITY_WEBGL && (WEB_TT || WEB_TIKTOK)
        gameObject.SetActive(true);
        // TT.CheckShortcut((bool had) =>{
        //     gameObject.SetActive(!had);
        // });
#endif
#if UNITY_WEBGL && WEB_BLIBLI
        var option = new CheckShortcutOption()
        {
            success = (res) =>
            {
                gameObject.SetActive(true);
                Debug.Log("Bl_CheckShortcut success");
                Debug.Log(res.errMsg);
                Debug.Log(res.status.exist);
            },

            fail = (res) =>
            {
                gameObject.SetActive(false);
                Debug.Log("Bl_CheckShortcut fail");
                Debug.Log(res.errMsg);
            },

            complete = (res) =>
            {
                Debug.Log("Bl_CheckShortcut complete");
                Debug.Log(res.errMsg);
            }
        };

        WX.CheckShortcut(option);
#endif
	}

	/// <summary>
	/// 添加到桌面按钮点击事件
	/// </summary>
	void AddShortcut() {
#if UNITY_WEBGL && (WEB_TT || WEB_TIKTOK)
        // 字节跳动平台：添加快捷方式到桌面
        TT.AddShortcut((bool added) => {
            gameObject.SetActive(!added);
        });
#endif
#if UNITY_WEBGL && WEB_BLIBLI
        var option = new AddShortcutOption()        {
            success = (res) =>
            {
                gameObject.SetActive(false);
                Debug.Log("Bl_AddShortcut success");
                Debug.Log(res.errMsg);
            },

            fail = (res) =>
            {
                Debug.Log("Bl_AddShortcut fail");
                Debug.Log(res.errMsg);
            },

            complete = (res) =>
            {
                Debug.Log("Bl_AddShortcut complete");
                Debug.Log(res.errMsg);
            }
        };

        WX.AddShortcut(option);
#endif
#if UNITY_EDITOR
		Debug.Log("当前为编辑器模式，添加到桌面功能");
		Toast.ShowToast("编辑器模式：添加到桌面功能", ToastLength.LENGTH_SHORT);
#endif

	}
}
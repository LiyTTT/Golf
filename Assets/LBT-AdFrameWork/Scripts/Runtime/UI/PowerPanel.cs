using LBT.AdFrame;
using System;
using UnityEngine;
using UnityEngine.UI;

public class PowerPanel : MonoBehaviour {
	private long nextPowerUp = 0;
	private Transform powerTag;
	private Transform powerAdd;
	private Text power;

	private int DefaultPower = 20;
	private int addNum = 10;
	private int powerMax = 50;
	public static string Player_Power = "power";

	public static bool usePower() {
		int power = PlayerPrefs.GetInt(Player_Power);
		if (power <= 0) {
			Toast.ShowToast("体力不足", ToastLength.LENGTH_LONG);
			return false;
		}
		power--;
		PlayerPrefs.SetInt(Player_Power, power);
		return true;
	}

	// Start is called before the first frame update
	void Start() {
		powerTag = gameObject.transform.Find("PowerTag");
		powerAdd = gameObject.transform.Find("PowerAdd");
		power = powerTag.Find("power").GetComponent<Text>();

		Button btnYes = powerAdd.Find("BtnYes").GetComponentInChildren<Button>();
		Button btnNo = powerAdd.Find("BtnNo").GetComponentInChildren<Button>();
		Button add = powerTag.Find("add").GetComponentInChildren<Button>();

		Text addnum = powerAdd.Find("addNum").GetComponent<Text>();
		addnum.text = "+" + addNum;

		btnYes.onClick.AddListener(() => {
			AdMgr.Instance.ShowReward(() => {
				powerGet(addNum);
				Toast.MakeToast(new ToastObj {
					text = $"激励成功，添加{addNum}点体力",
					pos = ToastPos.BOTTOM,
					length = ToastLength.LENGTH_SHORT,
				});
			});

		});
		btnNo.onClick.AddListener(() => {
			AdMgr.Instance.ShowNative(NativeType.Other);
			powerAdd.gameObject.SetActive(false);
		});

		add.onClick.AddListener(() => {
			int power = PlayerPrefs.GetInt(Player_Power);
			// if (power >= powerMax)
			// {
			//     ToastObj t = new ToastObj();
			//     t.text = "体力值已经满了";
			//     t.pos = ToastPos.CENTER;
			//     t.length = ToastLength.LENGTH_LONG;
			//     Toast.MakeToast(t);
			//     return;
			// }

			AdMgr.Instance.ShowNative(NativeType.Other);
			powerAdd.gameObject.SetActive(true);
		});


		if (!PlayerPrefs.HasKey(Player_Power)) {

			PlayerPrefs.SetInt(Player_Power, DefaultPower);
		}

		if (!PlayerPrefs.HasKey("nextPowerUp")) {
			nextPowerUp = ToUnixEpochDate(DateTime.Now) + 5 * 60;
			PlayerPrefs.SetString("nextPowerUp", nextPowerUp + "");
		}
		else {
			nextPowerUp = Convert.ToInt64(PlayerPrefs.GetString("nextPowerUp"));
			if (nextPowerUp <= ToUnixEpochDate(DateTime.Now)) {
				int power = PlayerPrefs.GetInt(Player_Power) + 1;
				if (power >= powerMax) {
					power = powerMax;
				}
				PlayerPrefs.SetInt(Player_Power, power);
				nextPowerUp = ToUnixEpochDate(DateTime.Now) + 5 * 60;
				PlayerPrefs.SetString("nextPowerUp", nextPowerUp + "");
			}
		}

		power.text = PlayerPrefs.GetInt(Player_Power).ToString();
		Invoke("ComputePower", 1);

		powerAdd.gameObject.SetActive(false);
	}

	private void powerGet(int power) {
		ToastObj t = new ToastObj();
		t.text = "添加" + power + "点体力";
		t.pos = ToastPos.CENTER;
		t.length = ToastLength.LENGTH_LONG;
		Toast.MakeToast(t);
		PlayerPrefs.SetInt(Player_Power, PlayerPrefs.GetInt(Player_Power) + power);
	}

	void ComputePower() {
		power.text = PlayerPrefs.GetInt(Player_Power).ToString();
		Invoke("ComputePower", 1);

		nextPowerUp = Convert.ToInt64(PlayerPrefs.GetString("nextPowerUp"));
		if (nextPowerUp <= ToUnixEpochDate(DateTime.Now)) {
			int power = PlayerPrefs.GetInt(Player_Power) + 1;
			if (power >= powerMax) {
				power = powerMax;
			}
			PlayerPrefs.SetInt(Player_Power, power);
			nextPowerUp = ToUnixEpochDate(DateTime.Now) + 5 * 60;
			PlayerPrefs.SetString("nextPowerUp", nextPowerUp + "");
		}
	}

	private long ToUnixEpochDate(DateTime dateTime) {
		return new DateTimeOffset(dateTime).ToUniversalTime().ToUnixTimeSeconds();
	}
}

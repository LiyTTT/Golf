using UnityEngine;
namespace LBT.AdFrame {
	public class GameObjectSetLimit : MonoBehaviour {
		public bool isActive = false;
		public Platform[] platforms;
		void Awake() {
			gameObject.SetActive(!isActive);
			foreach (var platform in platforms) {
				if (AdMgr.Instance.Platform == platform) {
					gameObject.SetActive(isActive);
					return;
				}
			}
		}
	}
}
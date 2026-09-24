using UnityEngine;
using System.Collections.Generic;
namespace LBT.AdFrameWork.EditorTools {
	/// <summary>
	/// 皮肤库：使用 ScriptableObject 存储所有数据
	/// </summary>
	[CreateAssetMenu(fileName = "SkinLibrary", menuName = "Augf/皮肤库")]
	public class SkinLibrary : ScriptableObject {
		public List<SkinPicturesReplaceTool.PictureSlot> slots = new List<SkinPicturesReplaceTool.PictureSlot>(); // 原皮引用槽位列表
		public List<SkinPicturesReplaceTool.SkinSet> skins = new List<SkinPicturesReplaceTool.SkinSet>(); // 所有皮肤列表
		public int selectedSkinIndex = 0; // 当前选中的皮肤索引
	}
}
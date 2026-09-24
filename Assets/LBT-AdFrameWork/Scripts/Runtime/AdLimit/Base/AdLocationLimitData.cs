using System.Collections.Generic;

namespace LBT.AdFrame {
	public static class AdLocationLimitData {
		static readonly Dictionary<AdLocal, string[]> LimitLocationDict = new Dictionary<AdLocal, string[]>() {
			{
				AdLocal.少量地区屏蔽, new[] {
					"北京市", "东莞市", "深圳市",
					"上海市", "厦门市", "广州市",
				}
			}, {
				AdLocal.少量地区屏蔽加部分屏蔽, new[] {
					"北京市", "东莞市", "深圳市",
					"上海市", "厦门市", "广州市",
					"长沙市", "武汉市", "杭州市", "南京市"
				}
			}, {
				AdLocal.大量地区屏蔽, new[] {
					"襄阳市", "石家庄", "太原市", "沈阳市", "长春市", "哈尔滨市",
					"南京市", "杭州市", "合肥市", "福州市", "南昌市", "济南市",
					"郑州市", "长沙市", "武汉市", "海口市", "成都市", "贵阳市",
					"昆明市", "西安市", "兰州市", "西宁市", "北京市", "天津市",
					"上海市", "重庆市", "大连市", "厦门市", "青岛市", "广东省"
				}
			}
		};

		public static string[] GetCities(AdLocal localType) {
			if (LimitLocationDict.TryGetValue(localType, out var cities)) {
				return cities;
			}
			return new string[0];
		}
	}
}

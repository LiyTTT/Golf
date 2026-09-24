using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Globalization;

namespace LBT.AdFrame {
#if UNITY_EDITOR
	public class CalendarEditor : EditorWindow {
		public SelectedDatesScriptObject datesSO;

		private int selectedYear;
		private List<bool> selectedMonths;
		private List<List<ToggleType>> selectedDays;
		private List<int> daysInMonth;
		private Vector2 scrollPosition;

		private List<DateInfo> selectedDates;

		private class DateInfo {
			public SerializableDateTime date;
			public ToggleType type;
		}
		private enum ToggleType {
			Gray = 0, // 默认
			Black = 1,
			White = 2
		}

		[MenuItem("广告/屏蔽日历")]
		public static void ShowWindow() {
			GetWindow<CalendarEditor>("日历").minSize = new Vector2(300, 500);
		}

		void OnEnable() {
			datesSO = Resources.Load<SelectedDatesScriptObject>("特殊屏蔽SO");
			if (datesSO == null) {
				Debug.LogError("特殊屏蔽SO没找到，请在Resources文件夹下创建一个名为'特殊屏蔽SO'的文件");
				return;
			}
			DateTime now = DateTime.Now;
			selectedYear = now.Year;
			selectedMonths = new List<bool>(new bool[12]);
			selectedDays = new List<List<ToggleType>>();

			daysInMonth = new List<int> { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
			selectedDates = new List<DateInfo>();

			for (int i = 0; i < 12; i++) {
				int daysCount = daysInMonth[i];
				if (i == 1 && IsLeapYear(selectedYear)) {
					daysCount = 29; // 闰年2月为29天
				}
				selectedDays.Add(new List<ToggleType>(new ToggleType[daysCount]));
			}
			LoadSelectedDates();

			// 根据加载的日期设置选中的月份
			foreach (var dateInfo in selectedDates) {
				int monthIndex = dateInfo.date.ToDateTime().Month - 1;
				selectedMonths[monthIndex] = true;
			}
		}

		void OnGUI() {
			GUILayout.Label("日期选择", EditorStyles.boldLabel);

			if (GUILayout.Button("重置", GUILayout.Height(40))) {
				ResetSelections();
			}

			if (GUILayout.Button("保存数据（修改需点击）", GUILayout.Height(40))) {
				PrintSelectedDates();
			}

			// Year selection
			GUILayout.BeginHorizontal();
			GUILayout.Label("年份:", GUILayout.Width(50));
			selectedYear = EditorGUILayout.Popup(selectedYear - 2023, new string[] { "2023", "2024", "2025" }) + 2023;
			GUILayout.EndHorizontal();

			// Month selection with automatic wrapping
			GUILayout.Label("月份:");
			var rect = EditorGUILayout.GetControlRect(false, GUILayout.Height(20));
			rect.width = rect.width / 12; // Divide the width by 12 for each toggle
			for (int i = 0; i < 12; i++) {
				if (rect.xMax > EditorGUIUtility.currentViewWidth) {
					rect.y += rect.height;
					rect.x = 0;
				}
				selectedMonths[i] = GUI.Toggle(new Rect(rect.x, rect.y, rect.width, rect.height), selectedMonths[i], (i + 1).ToString(), "Button");
				rect.x += rect.width;
			}

			// Day selection with custom line spacing and wrapping
			scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Height(400));
			for (int month = 0; month < 12; month++) {
				if (selectedMonths[month]) {
					GUILayout.BeginHorizontal();
					GUILayout.Label($"{month + 1}月:");
					GUILayout.EndHorizontal();
					GUILayout.BeginHorizontal();
					for (int day = 1; day <= daysInMonth[month]; day++) {
						if ((day - 1) % 7 == 0 && day != 0) {
							GUILayout.EndHorizontal();
							GUILayout.Space(10); // Custom line spacing
							GUILayout.BeginHorizontal();
						}
						if (selectedDays[month].Count < day)
							selectedDays[month].Add(ToggleType.Gray);

						GUI.backgroundColor = GetColor((int)selectedDays[month][day - 1]);
						if (GUILayout.Button(day.ToString(), GUILayout.Width(30))) {
							ToggleType newType = (ToggleType)(((int)selectedDays[month][day - 1] + 1) % 3);
							selectedDays[month][day - 1] = newType;
							UpdateDateInfo(month, day, newType);
						}
					}
					GUILayout.EndHorizontal();
				}
			}
			GUILayout.EndScrollView();


			GUILayout.BeginVertical();
			GUILayout.BeginHorizontal();
			GUILayout.Label("白包（时间屏蔽）：", GUILayout.Width(120));
			GUI.backgroundColor = Color.green;
			GUILayout.Button("", GUILayout.Width(30), GUILayout.Height(15));
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			GUILayout.Label("黑包（所有广告）：", GUILayout.Width(120));
			GUI.backgroundColor = Color.red;
			GUILayout.Button("", GUILayout.Width(30), GUILayout.Height(15));
			GUILayout.EndHorizontal();

			GUILayout.BeginHorizontal();
			GUILayout.Label("常规（常规屏蔽）：", GUILayout.Width(120));
			GUI.backgroundColor = Color.gray;
			GUILayout.Button("", GUILayout.Width(30), GUILayout.Height(15));
			GUILayout.EndHorizontal();
			GUILayout.EndVertical();
		}

		private Color GetColor(int toggleState) {
			switch ((ToggleType)toggleState) {
				case ToggleType.Gray:
					return new Color(0.5f, 0.5f, 0.5f);
				case ToggleType.Black:
					// GUI.color = Color.white; // 文字颜色
					return new Color(1f, 0f, 0f);
				case ToggleType.White:
					// GUI.color = Color.black; // 文字颜色
					return new Color(0f, 1f, 0f);
				default:
					return new Color(0.5f, 0.5f, 0.5f);
			}
		}

		private void ResetSelections() {
			selectedDates.Clear();
			for (int i = 0; i < selectedMonths.Count; i++) {
				selectedMonths[i] = false;
			}
			for (int i = 0; i < selectedDays.Count; i++) {
				for (int j = 0; j < selectedDays[i].Count; j++) {
					selectedDays[i][j] = ToggleType.Gray;
				}
			}
		}

		private void UpdateDateInfo(int month, int day, ToggleType type) {
			SerializableDateTime serializableDate = new SerializableDateTime(selectedYear, month + 1, day);
			DateInfo dateInfo = new DateInfo { date = serializableDate, type = type };
			int index = selectedDates.FindIndex(
				d => d.date.ToDateTime().ToString("yyyy-MM-dd") == serializableDate.ToDateTime().ToString("yyyy-MM-dd"));

			if (index != -1)
				selectedDates[index] = dateInfo;
			else
				selectedDates.Add(dateInfo);
			SaveSelectedDates();
		}

		private bool IsLeapYear(int year) {
			return (year % 4 == 0 && year % 100 != 0) || year % 400 == 0;
		}

		private void SaveSelectedDates() {
			datesSO.selectedDates.Clear(); // 清除旧数据
			foreach (var dateInfo in selectedDates) {
				datesSO.AddDate(dateInfo.date, (int)dateInfo.type); // 添加新数据
				EditorUtility.SetDirty(datesSO);
			}
		}

		private List<DateInfo> PrintSelectedDates() {
			List<DateInfo> activeDates = new List<DateInfo>();
			foreach (DateInfo dateInfo in selectedDates) {
				if (dateInfo.type == ToggleType.Black || dateInfo.type == ToggleType.White) {
					Debug.Log($"选中的日期: {dateInfo.date.ToDateTime().ToString("yyyy-MM-dd")}, 状态: {dateInfo.type}");
					activeDates.Add(dateInfo);
				}
			}
			SaveSelectedDates(); // 更新ScriptableObject数据
			return activeDates;
		}

		void LoadSelectedDates() {
			if (datesSO != null && datesSO.selectedDates.Count > 0) {
				selectedDates = datesSO.selectedDates.Select(d => new DateInfo {
					date = d.date,
					type = (ToggleType)d.type
				}).ToList();

				// 更新 selectedDays 列表以反映加载的日期状态
				foreach (var dateInfo in selectedDates) {
					int monthIndex = dateInfo.date.ToDateTime().Month - 1; // 月份索引，从0开始
					int dayIndex = dateInfo.date.ToDateTime().Day - 1; // 日索引，从0开始
					if (monthIndex < selectedDays.Count && dayIndex < selectedDays[monthIndex].Count) {
						selectedDays[monthIndex][dayIndex] = dateInfo.type; // 更新对应的日期状态
					}
				}
			}
		}
	}
#endif
}
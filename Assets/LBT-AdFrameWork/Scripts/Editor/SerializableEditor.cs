using UnityEditor;
using UnityEngine;
using System;

namespace LBT.AdFrame
{
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(SerializableDateTime))]
    public class SerializableEditor : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            // 获取属性
            var yearProp = property.FindPropertyRelative("year");
            var monthProp = property.FindPropertyRelative("month");
            var dayProp = property.FindPropertyRelative("day");
            var hourProp = property.FindPropertyRelative("hour");
            var minuteProp = property.FindPropertyRelative("minute");

            // 获取当前年份
            int currentYear;
            try
            {
                currentYear = DateTime.Now.Year;
            }
            catch
            {
                currentYear = 2024;
            }

            // 创建下拉框选项
            string[] years = { (currentYear - 1).ToString(), currentYear.ToString(), (currentYear + 1).ToString() };
            string[] months = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12" };
            string[] days = new string[31];
            for (int i = 0; i < 31; i++) days[i] = (i + 1).ToString();
            string[] hours = new string[24];
            for (int i = 0; i < 24; i++) hours[i] = i.ToString();
            string[] minutes = new string[60];
            for (int i = 0; i < 60; i++) minutes[i] = i.ToString();

            // 绘制下拉框
            position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
            var rect = new Rect(position.x, position.y, position.width / 5, position.height);
            yearProp.intValue = currentYear - 1 + EditorGUI.Popup(rect, yearProp.intValue - (currentYear - 1), years);
            rect.x += rect.width;
            monthProp.intValue = EditorGUI.Popup(rect, monthProp.intValue - 1, months) + 1;
            rect.x += rect.width;
            dayProp.intValue = EditorGUI.Popup(rect, dayProp.intValue - 1, days) + 1;
            rect.x += rect.width;
            hourProp.intValue = EditorGUI.Popup(rect, hourProp.intValue, hours);
            rect.x += rect.width;
            minuteProp.intValue = EditorGUI.Popup(rect, minuteProp.intValue, minutes);

            EditorGUI.EndProperty();
        }
    }

    [CustomPropertyDrawer(typeof(AdParam))]
    public class AdParamDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var adNameProp = property.FindPropertyRelative("projectName");
            var platformProp = property.FindPropertyRelative("platform");

            if (platformProp.enumValueIndex >= platformProp.enumDisplayNames.Length ||
                platformProp.enumValueIndex < 0)
            {
                platformProp.enumValueIndex = 0;
            }
            string displayName = $"{platformProp.enumDisplayNames[platformProp.enumValueIndex]} - {adNameProp.stringValue}";
            label.text = displayName;

            position.height = EditorGUIUtility.singleLineHeight;
            EditorGUI.PropertyField(position, property, label, true);
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }
    }

    [CustomPropertyDrawer(typeof(LimitStrategy))]
    public class LimitStrategyDrawer : PropertyDrawer
    {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUIUtility.singleLineHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var startProp = property.FindPropertyRelative("start");
            var endProp = property.FindPropertyRelative("end");

            position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
            float half = (position.width - 4f) * 0.5f;
            var startRect = new Rect(position.x, position.y, half, position.height);
            var endRect = new Rect(position.x + half + 4f, position.y, half, position.height);

            DrawTimeInline(startRect, startProp, "起");
            DrawTimeInline(endRect, endProp, "止");

            EditorGUI.EndProperty();
        }

        private static void DrawTimeInline(Rect position, SerializedProperty timeProp, string prefix)
        {
            var hourProp = timeProp.FindPropertyRelative("hour");
            var minuteProp = timeProp.FindPropertyRelative("minute");

            string[] hours = new string[24];
            for (int i = 0; i < 24; i++) hours[i] = i.ToString("D2");
            string[] minutes = new string[60];
            for (int i = 0; i < 60; i++) minutes[i] = i.ToString("D2");

            const float prefixWidth = 18f;
            float fieldWidth = (position.width - prefixWidth) * 0.5f;
            EditorGUI.LabelField(new Rect(position.x, position.y, prefixWidth, position.height), prefix);
            hourProp.intValue = EditorGUI.Popup(
                new Rect(position.x + prefixWidth, position.y, fieldWidth, position.height),
                hourProp.intValue,
                hours);
            minuteProp.intValue = EditorGUI.Popup(
                new Rect(position.x + prefixWidth + fieldWidth, position.y, fieldWidth, position.height),
                minuteProp.intValue,
                minutes);
        }
    }
#endif
}
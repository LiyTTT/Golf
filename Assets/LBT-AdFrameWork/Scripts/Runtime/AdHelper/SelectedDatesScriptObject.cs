using UnityEngine;
using System;
using System.Collections.Generic;
using System.Globalization; // 添加这个命名空间来处理日期格式

namespace LBT.AdFrame
{
    [CreateAssetMenu(fileName = "特殊屏蔽SO", menuName = "广告/特殊屏蔽")]
    public class SelectedDatesScriptObject : ScriptableObject
    {
       public List<DateInfo> selectedDates = new List<DateInfo>();

        // 添加日期信息
        public void AddDate(SerializableDateTime date, int type)
        {
            DateInfo newDateInfo = new DateInfo();
            newDateInfo.date = date;
            newDateInfo.SetDateFromString(date);
            newDateInfo.type = type;
            selectedDates.Add(newDateInfo);
        }

        // 获取所有选中的日期
        public List<DateInfo> GetSelectedDates()
        {
            return selectedDates;
        }
    }

    [Serializable]
    public class DateInfo
    {
        [HideInInspector] // 隐藏原始的DateTime字段
        public SerializableDateTime date;
        [SerializeField] // 添加这个属性使日期字符串在Inspector中可见
        private string dateTime;
        public int type; // 使用整数来表示类型，以便简化存储和访问
        // 当从Inspector中设置日期字符串时调用
        public void SetDateFromString(SerializableDateTime date)
        {
            // 使用ToString方法将日期转换为字符串
            dateTime = date.ToDateTime().ToString("yyyy-MM-dd");
        }
        // 用于在Inspector中显示当前日期
        public string GetDateString()
        {
            return dateTime;
        }
    }
}
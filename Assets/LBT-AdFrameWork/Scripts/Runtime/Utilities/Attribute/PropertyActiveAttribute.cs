using System;
using UnityEngine;

public enum CompareType {
    Equal,
    NonEqual,
    Less,
    LessEqual,
    More,
    MoreEqual,
}

/// <summary>
/// 特性：条件判断Inspector窗口属性的显隐
/// </summary>
public class PropertyActiveAttribute : PropertyAttribute {
    public string field;
    public CompareType compareType;
    public object compareValue;
    public object compareValue1;

    public PropertyActiveAttribute(string fieldName, CompareType type, object value) {
        field = fieldName;
        compareType = type;
        compareValue = value;
    }
    public PropertyActiveAttribute(string fieldName, CompareType type, object value, object value1) {
        field = fieldName;
        compareType = type;
        compareValue = value;
        compareValue1 = value1;
    }
    
}
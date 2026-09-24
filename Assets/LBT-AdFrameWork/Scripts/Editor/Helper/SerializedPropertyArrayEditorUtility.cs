#if UNITY_EDITOR
using UnityEditor;

namespace LBT.AdFrame.Editor {
	public static class SerializedPropertyArrayEditorUtility {
		/// <summary>
		/// 先提交 PropertyField 修改再删除，避免删除后被 UI 脏数据覆盖。
		/// </summary>
		public static bool TryDeleteArrayElementAt(SerializedObject serializedObject, SerializedProperty arrayProp, int index) {
			if (serializedObject == null || arrayProp == null || !arrayProp.isArray) {
				return false;
			}

			serializedObject.ApplyModifiedProperties();
			serializedObject.Update();

			if (index < 0 || index >= arrayProp.arraySize) {
				return false;
			}

			arrayProp.DeleteArrayElementAtIndex(index);

			// [Serializable] class 引用元素第一次删除可能留下空位
			if (index < arrayProp.arraySize) {
				var element = arrayProp.GetArrayElementAtIndex(index);
				if (element != null && IsEmptyArrayElement(element)) {
					arrayProp.DeleteArrayElementAtIndex(index);
				}
			}

			serializedObject.ApplyModifiedProperties();
			return true;
		}

		static bool IsEmptyArrayElement(SerializedProperty element) {
			if (element == null) return true;
			if (element.propertyType == SerializedPropertyType.ObjectReference) {
				return element.objectReferenceValue == null;
			}
			if (element.propertyType != SerializedPropertyType.Generic) {
				return false;
			}
			var copy = element.Copy();
			var end = copy.GetEndProperty();
			bool hasValue = false;
			while (copy.NextVisible(true) && !SerializedProperty.EqualContents(copy, end)) {
				switch (copy.propertyType) {
					case SerializedPropertyType.Integer:
					case SerializedPropertyType.Enum:
						if (copy.intValue != 0) hasValue = true;
						break;
					case SerializedPropertyType.Boolean:
						if (copy.boolValue) hasValue = true;
						break;
					case SerializedPropertyType.Float:
						if (copy.floatValue != 0f) hasValue = true;
						break;
					case SerializedPropertyType.String:
						if (!string.IsNullOrEmpty(copy.stringValue)) hasValue = true;
						break;
				}
				if (hasValue) return false;
			}
			return true;
		}
	}
}
#endif

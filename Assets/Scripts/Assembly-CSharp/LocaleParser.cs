using System.Collections.Generic;
using UnityEngine;

public static class LocaleParser
{
	public static Dictionary<string, string> ParseLocaleFile(string filePath)
	{
		string text = (Resources.Load(filePath) as TextAsset).text;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		bool flag = false;
		int num = 911;
		int num2 = 0;
		int num3 = 0;
		bool flag2 = true;
		string key = string.Empty;
		while (!flag)
		{
			if (num-- == 0)
			{
				Debug.LogError("ParseLocale was in infinite loop, abort");
				break;
			}
			num2 = text.IndexOf('"', num3 + 1);
			num3 = text.IndexOf((!flag2) ? "\"," : "\":\"", num3 + 1);
			if (num3 < 0)
			{
				num3 = text.IndexOf('"', num2 + 1);
				flag = true;
			}
			int length = num3 - (num2 + 1);
			string text2 = text.Substring(num2 + 1, length);
			if (flag2)
			{
				key = text2;
			}
			else
			{
				dictionary.Add(key, text2);
			}
			flag2 = !flag2;
		}
		return dictionary;
	}
}

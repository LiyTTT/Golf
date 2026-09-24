using System;
using System.IO;
using UnityEngine;

[CreateAssetMenu(fileName = "LocalizationExporter", menuName = "Lcoalization/Exporter", order = 2)]
public class LocalizationExporter : ScriptableObject
{
	[SerializeField]
	private string m_jsonPath;

	public void CreateJSON()
	{
		string text = (Resources.Load("Localization/CSV/Localization") as TextAsset).text;
		string[] array = text.Split(new string[1] { "\n" }, StringSplitOptions.None);
		string text2 = "\":\"";
		string path = Application.dataPath + m_jsonPath;
		Debug.Log(array[0]);
		if (!File.Exists(path))
		{
			File.Create(path);
		}
		StreamWriter streamWriter = new StreamWriter(path);
		for (int i = 1; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(new string[1] { "," }, StringSplitOptions.None);
			Debug.Log(array[i]);
			Debug.Log(array2.Length);
			string text3 = "\"";
			text3 += array2[0];
			text3 += text2;
			text3 += array2[4];
			text3 = ((i >= array.Length - 1) ? (text3 + "\"") : (text3 + "\",\n"));
			streamWriter.WriteLine(text3);
		}
	}
}

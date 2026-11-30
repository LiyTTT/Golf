using System;
using Game;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Editor-only, session-only preview. No login, network, cloud save, or permanent asset changes.</summary>
public sealed class TikTokConfigPreview : EditorWindow
{
	private string m_json = "{\"config\":[{\"configuration_key\":\"rewarded.gem_plus.amount\",\"configuration_value\":\"50\",\"state\":1}]}";
	private string m_status = "";
	private Vector2 m_scroll;
	[MenuItem("Tools/Golf/TikTok Config Preview")]
	public static void Open() { GetWindow<TikTokConfigPreview>("TikTok Config"); }
	private void OnGUI()
	{
		EditorGUILayout.HelpBox("Direct Play uses TikTok package defaults by default (including the 3-round golfer trial). This does not request TikTok backend config. Paste a login response below to preview overrides at the next idle lobby.", MessageType.Info);
		bool previewOnPlay = EditorGUILayout.ToggleLeft("Use TikTok defaults automatically on next Play", TikTokRuntimeConfig.EditorPreviewOnPlay);
		if (previewOnPlay != TikTokRuntimeConfig.EditorPreviewOnPlay) TikTokRuntimeConfig.EditorPreviewOnPlay = previewOnPlay;
		EditorGUILayout.LabelField("Next Play", TikTokRuntimeConfig.EditorPreviewOnPlay ? "TikTok defaults" : "Domestic rules");
		m_scroll = EditorGUILayout.BeginScrollView(m_scroll);
		m_json = EditorGUILayout.TextArea(m_json, GUILayout.MinHeight(150));
		EditorGUILayout.EndScrollView();
		using (new EditorGUI.DisabledScope(!Application.isPlaying)) {
			if (GUILayout.Button("Queue preview configuration")) {
				try {
					JToken token = JToken.Parse(m_json);
					JArray rows = token as JArray ?? (token as JObject)?["config"] as JArray;
					if (rows == null) throw new FormatException("Expected a config array.");
					TikTokRuntimeConfig.QueueEditorPreview(rows);
					m_status = "Queued. Will apply when the lobby is idle.";
				} catch (Exception error) { m_status = error.Message; }
			}
			if (GUILayout.Button("Queue package defaults (TikTok preview)")) TikTokRuntimeConfig.QueueEditorPreview(null);
		}
		EditorGUILayout.LabelField("TikTok scope", TikTokRuntimeConfig.IsActive ? "Active" : "Inactive");
		EditorGUILayout.LabelField("Pending", TikTokRuntimeConfig.HasPending.ToString());
		EditorGUILayout.HelpBox(m_status, MessageType.None);
	}
}

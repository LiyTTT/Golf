using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace CustomLogger
{
	[AddComponentMenu("Monitoring/File Logger")]
	public class FileLogger : MonoBehaviour
	{
		[SerializeField]
		private string m_pathDirectory;

		[SerializeField]
		private string m_fileName = "default";

		[SerializeField]
		private bool m_usePidAsExtension;

		private string m_path;

		private static FileStream m_stream;

		private static StreamWriter m_writer;

		private void Awake()
		{
			m_path = ((!(m_pathDirectory != string.Empty)) ? string.Empty : (m_pathDirectory + '/')) + m_fileName + ((!m_usePidAsExtension) ? ".log" : ("." + Process.GetCurrentProcess().Id + ".log"));
			if (!string.IsNullOrEmpty(m_pathDirectory) && !Directory.Exists(m_pathDirectory))
			{
				Directory.CreateDirectory(m_pathDirectory);
			}
		}

		private void OnEnable()
		{
			Application.logMessageReceived += HandleLogs;
		}

		private void OnDisable()
		{
			Application.logMessageReceived -= HandleLogs;
		}

		private void HandleLogs(string message, string trace, LogType type)
		{
			WriteInFile(type, message);
		}

		private void WriteInFile(LogType type, string message)
		{
		}
	}
}

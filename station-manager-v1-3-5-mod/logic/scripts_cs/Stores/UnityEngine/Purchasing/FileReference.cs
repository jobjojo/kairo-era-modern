namespace UnityEngine.Purchasing;

internal class FileReference
{
	private string m_FilePath;

	private ILogger m_Logger;

	internal static FileReference CreateInstance(string filename, ILogger logger)
	{
		return null;
	}

	internal FileReference(string filePath, ILogger logger)
	{
	}

	internal void Save(string payload)
	{
	}

	internal string Load()
	{
		return null;
	}
}

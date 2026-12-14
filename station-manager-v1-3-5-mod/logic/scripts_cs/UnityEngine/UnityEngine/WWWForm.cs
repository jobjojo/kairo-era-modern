using System.Collections.Generic;
using System.Text;
using UnityEngine.Internal;

namespace UnityEngine;

public sealed class WWWForm
{
	private List<byte[]> formData;

	private List<string> fieldNames;

	private List<string> fileNames;

	private List<string> types;

	private byte[] boundary;

	private bool containsFiles;

	public Dictionary<string, string> headers => null;

	public byte[] data => null;

	[ExcludeFromDocs]
	public void AddField(string fieldName, string value)
	{
	}

	public void AddField(string fieldName, string value, Encoding e)
	{
	}
}

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public sealed class WWW : IDisposable
{
	public Dictionary<string, string> responseHeaders => null;

	private string responseHeadersString
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public string text => null;

	internal static Encoding DefaultEncoding => null;

	public byte[] bytes
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public string error
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public bool isDone
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public WWW(string url)
	{
	}

	public WWW(string url, WWWForm form)
	{
	}

	public WWW(string url, byte[] postData)
	{
	}

	public void Dispose()
	{
	}

	~WWW()
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private void DestroyWWW(bool cancel)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void InitWWW(string url, byte[] postData, string[] iHeaders)
	{
	}

	private Encoding GetTextEncoder()
	{
		return null;
	}

	private static string[] FlattenedHeadersFrom(Dictionary<string, string> headers)
	{
		return null;
	}

	internal static Dictionary<string, string> ParseHTTPHeaderString(string input)
	{
		return null;
	}
}

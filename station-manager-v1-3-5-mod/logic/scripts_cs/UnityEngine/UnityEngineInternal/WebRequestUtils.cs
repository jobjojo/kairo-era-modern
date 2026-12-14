using System.Text.RegularExpressions;
using UnityEngine.Scripting;

namespace UnityEngineInternal;

internal static class WebRequestUtils
{
	private static Regex domainRegex;

	[RequiredByNativeCode]
	internal static string RedirectTo(string baseUri, string redirectUri)
	{
		return null;
	}
}

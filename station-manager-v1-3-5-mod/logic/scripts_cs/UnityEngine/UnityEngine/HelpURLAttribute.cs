using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public sealed class HelpURLAttribute : Attribute
{
	internal readonly string m_Url;

	public HelpURLAttribute(string url)
	{
	}
}

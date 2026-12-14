using System;

namespace UnityEngine;

public sealed class NativeClassAttribute : Attribute
{
	private string QualifiedNativeName { set; }

	public NativeClassAttribute(string qualifiedCppName)
	{
	}
}

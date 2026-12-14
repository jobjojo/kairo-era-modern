using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public class GUITargetAttribute : Attribute
{
	internal int displayMask;

	[RequiredByNativeCode]
	private static int GetGUITargetAttrValue(Type klass, string methodName)
	{
		return 0;
	}
}

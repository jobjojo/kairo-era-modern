using System;

namespace UnityEngine.Bindings;

[AttributeUsage(AttributeTargets.Parameter)]
[VisibleToOtherModules]
internal class NotNullAttribute : Attribute
{
	public string Exception { set; }

	public NotNullAttribute(string exception = "ArgumentNullException")
	{
	}
}

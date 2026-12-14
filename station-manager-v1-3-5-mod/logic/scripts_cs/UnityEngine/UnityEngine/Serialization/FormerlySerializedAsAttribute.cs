using System;
using UnityEngine.Scripting;

namespace UnityEngine.Serialization;

[RequiredByNativeCode]
public class FormerlySerializedAsAttribute : Attribute
{
	private string m_oldName;

	public string oldName => null;

	public FormerlySerializedAsAttribute(string oldName)
	{
	}
}

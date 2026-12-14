using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UsedByNativeCode]
public class DefaultExecutionOrder : Attribute
{
	public int order { get; }
}

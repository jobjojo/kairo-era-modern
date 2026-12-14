using System;

namespace UnityEngine.Scripting.APIUpdating;

public class MovedFromAttribute : Attribute
{
	private string Namespace { set; }

	private bool IsInDifferentAssembly { set; }

	public MovedFromAttribute(string sourceNamespace)
	{
	}

	public MovedFromAttribute(string sourceNamespace, bool isInDifferentAssembly)
	{
	}
}

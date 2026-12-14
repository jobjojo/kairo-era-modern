using System.Collections;
using System.Reflection;

namespace System.ComponentModel.Design.Serialization;

public sealed class InstanceDescriptor
{
	private readonly bool IsComplete;

	public ICollection Arguments { get; }

	public MemberInfo MemberInfo { get; }

	public InstanceDescriptor(MemberInfo member, ICollection arguments)
	{
	}

	public InstanceDescriptor(MemberInfo member, ICollection arguments, bool isComplete)
	{
	}

	public object Invoke()
	{
		return null;
	}
}

using System.Reflection;

namespace System.Linq.Expressions;

public abstract class MemberBinding
{
	private MemberBindingType binding_type;

	private MemberInfo member;

	public MemberBindingType BindingType => MemberBindingType.Assignment;

	public MemberInfo Member => null;

	public override string ToString()
	{
		return null;
	}
}

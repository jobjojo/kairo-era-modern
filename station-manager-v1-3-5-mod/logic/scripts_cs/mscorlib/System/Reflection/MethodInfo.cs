using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class MethodInfo : MethodBase, _MethodInfo
{
	public override MemberTypes MemberType => (MemberTypes)0;

	public virtual Type ReturnType => null;

	public override bool IsGenericMethod => false;

	public override bool IsGenericMethodDefinition => false;

	public override bool ContainsGenericParameters => false;

	public abstract MethodInfo GetBaseDefinition();

	public virtual MethodInfo MakeGenericMethod(params Type[] typeArguments)
	{
		return null;
	}

	public override Type[] GetGenericArguments()
	{
		return null;
	}
}

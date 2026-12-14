using System.Reflection.Emit;
using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public class ParameterInfo : ICustomAttributeProvider, _ParameterInfo
{
	protected Type ClassImpl;

	protected object DefaultValueImpl;

	protected MemberInfo MemberImpl;

	protected string NameImpl;

	protected int PositionImpl;

	protected ParameterAttributes AttrsImpl;

	private UnmanagedMarshal marshalAs;

	public virtual Type ParameterType => null;

	public virtual ParameterAttributes Attributes => ParameterAttributes.None;

	public bool IsIn => false;

	public bool IsOptional => false;

	public bool IsOut => false;

	public bool IsRetval => false;

	public virtual MemberInfo Member => null;

	public virtual string Name => null;

	public virtual int Position => 0;

	protected ParameterInfo()
	{
	}

	internal ParameterInfo(ParameterBuilder pb, Type type, MemberInfo member, int position)
	{
	}

	internal ParameterInfo(ParameterInfo pinfo, MemberInfo member)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public virtual object[] GetCustomAttributes(Type attributeType, bool inherit)
	{
		return null;
	}

	public virtual bool IsDefined(Type attributeType, bool inherit)
	{
		return false;
	}

	internal object[] GetPseudoCustomAttributes()
	{
		return null;
	}
}

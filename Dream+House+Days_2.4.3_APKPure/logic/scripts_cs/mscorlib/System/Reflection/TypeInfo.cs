using System.Collections.Generic;

namespace System.Reflection;

public abstract class TypeInfo : Type, IReflectableType
{
	private const BindingFlags DeclaredOnlyLookup = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	public virtual IEnumerable<Type> ImplementedInterfaces => null;

	TypeInfo IReflectableType.GetTypeInfo()
	{
		return null;
	}
}

using System.Globalization;

namespace System.Reflection;

[Serializable]
public abstract class Binder
{
	internal sealed class Default : Binder
	{
		public override MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] names, out object state)
		{
			state = null;
			return null;
		}

		private void ReorderParameters(string[] names, ref object[] args, MethodBase selected)
		{
		}

		private static bool IsArrayAssignable(Type object_type, Type target_type)
		{
			return false;
		}

		public override object ChangeType(object value, Type type, CultureInfo culture)
		{
			return null;
		}

		[MonoTODO]
		public override void ReorderArgumentArray(ref object[] args, object state)
		{
		}

		private static bool check_type(Type from, Type to)
		{
			return false;
		}

		private static bool check_arguments(Type[] types, ParameterInfo[] args, bool allowByRefMatch)
		{
			return false;
		}

		public override MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers)
		{
			return null;
		}

		private MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers, bool allowByRefMatch)
		{
			return null;
		}

		private MethodBase GetBetterMethod(MethodBase m1, MethodBase m2, Type[] types)
		{
			return null;
		}

		private int CompareCloserType(Type t1, Type t2)
		{
			return 0;
		}

		public override PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers)
		{
			return null;
		}

		private static int check_arguments_with_score(Type[] types, ParameterInfo[] args)
		{
			return 0;
		}

		private static int check_type_with_score(Type from, Type to)
		{
			return 0;
		}
	}

	private static Binder default_binder;

	internal static Binder DefaultBinder => null;

	public abstract MethodBase BindToMethod(BindingFlags bindingAttr, MethodBase[] match, ref object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] names, out object state);

	public abstract object ChangeType(object value, Type type, CultureInfo culture);

	public abstract void ReorderArgumentArray(ref object[] args, object state);

	public abstract MethodBase SelectMethod(BindingFlags bindingAttr, MethodBase[] match, Type[] types, ParameterModifier[] modifiers);

	public abstract PropertyInfo SelectProperty(BindingFlags bindingAttr, PropertyInfo[] match, Type returnType, Type[] indexes, ParameterModifier[] modifiers);

	internal static bool ConvertArgs(Binder binder, object[] args, ParameterInfo[] pinfo, CultureInfo culture)
	{
		return false;
	}

	internal static int GetDerivedLevel(Type type)
	{
		return 0;
	}

	internal static MethodBase FindMostDerivedMatch(MethodBase[] match)
	{
		return null;
	}
}

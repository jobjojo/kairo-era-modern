namespace System.Reflection;

[Serializable]
internal class MonoGenericMethod : MonoMethod
{
	public override Type ReflectedType => null;

	internal MonoGenericMethod()
	{
	}
}

namespace System.Reflection;

[Serializable]
internal class MonoGenericCMethod : MonoCMethod
{
	public override Type ReflectedType => null;

	internal MonoGenericCMethod()
	{
	}
}

using System.Runtime.InteropServices;

namespace System.Reflection;

[Serializable]
public abstract class EventInfo : MemberInfo, _EventInfo
{
	private delegate void AddEventAdapter(object _this, Delegate dele);

	private AddEventAdapter cached_add_event;

	public abstract EventAttributes Attributes { get; }

	public Type EventHandlerType => null;

	public override MemberTypes MemberType => (MemberTypes)0;

	public abstract MethodInfo GetAddMethod(bool nonPublic);
}

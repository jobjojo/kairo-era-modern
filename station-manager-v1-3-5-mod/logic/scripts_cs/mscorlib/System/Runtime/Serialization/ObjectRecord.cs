using System.Reflection;

namespace System.Runtime.Serialization;

internal class ObjectRecord
{
	public ObjectRecordStatus Status;

	public object OriginalObject;

	public object ObjectInstance;

	public long ObjectID;

	public SerializationInfo Info;

	public long IdOfContainingObj;

	public ISerializationSurrogate Surrogate;

	public ISurrogateSelector SurrogateSelector;

	public MemberInfo Member;

	public int[] ArrayIndex;

	public BaseFixupRecord FixupChainAsContainer;

	public BaseFixupRecord FixupChainAsRequired;

	public ObjectRecord Next;

	public bool IsInstanceReady => false;

	public bool IsUnsolvedObjectReference => false;

	public bool IsRegistered => false;

	public bool HasPendingFixups => false;

	public void SetMemberValue(ObjectManager manager, MemberInfo member, object value)
	{
	}

	public void SetArrayValue(ObjectManager manager, object value, int[] indices)
	{
	}

	public void SetMemberValue(ObjectManager manager, string memberName, object value)
	{
	}

	public bool DoFixups(bool asContainer, ObjectManager manager, bool strict)
	{
		return false;
	}

	public void RemoveFixup(BaseFixupRecord fixupToRemove, bool asContainer)
	{
	}

	private void UnchainFixup(BaseFixupRecord fixup, BaseFixupRecord prevFixup, bool asContainer)
	{
	}

	public void ChainFixup(BaseFixupRecord fixup, bool asContainer)
	{
	}

	public bool LoadData(ObjectManager manager, ISurrogateSelector selector, StreamingContext context)
	{
		return false;
	}
}

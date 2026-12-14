using System.Runtime.Remoting.Activation;

namespace System.Runtime.Remoting.Contexts;

[Serializable]
public class ContextAttribute : Attribute, IContextAttribute, IContextProperty
{
	protected string AttributeName;

	public virtual string Name => null;

	public ContextAttribute(string name)
	{
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public virtual void Freeze(Context newContext)
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public virtual void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
	{
	}

	public virtual bool IsContextOK(Context ctx, IConstructionCallMessage ctorMsg)
	{
		return false;
	}

	public virtual bool IsNewContextOK(Context newCtx)
	{
		return false;
	}
}

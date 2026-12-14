using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Activation;

[Serializable]
public sealed class UrlAttribute : ContextAttribute
{
	private string url;

	public string UrlValue => null;

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override void GetPropertiesForNewContext(IConstructionCallMessage ctorMsg)
	{
	}

	public override bool IsContextOK(Context ctx, IConstructionCallMessage msg)
	{
		return false;
	}
}

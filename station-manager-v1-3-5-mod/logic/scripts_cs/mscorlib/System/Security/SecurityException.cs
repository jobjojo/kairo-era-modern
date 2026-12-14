using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Policy;

namespace System.Security;

[Serializable]
public class SecurityException : SystemException
{
	private string permissionState;

	private Type permissionType;

	private string _granted;

	private string _refused;

	private object _demanded;

	private IPermission _firstperm;

	private MethodInfo _method;

	private Evidence _evidence;

	public object Demanded => null;

	public IPermission FirstPermissionThatFailed => null;

	public string PermissionState => null;

	public Type PermissionType => null;

	public string GrantedSet => null;

	public string RefusedSet => null;

	public SecurityException()
	{
	}

	public SecurityException(string message)
	{
	}

	protected SecurityException(SerializationInfo info, StreamingContext context)
	{
	}

	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}
}

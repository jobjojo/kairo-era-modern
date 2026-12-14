using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;

namespace System;

[Serializable]
public class Exception : ISerializable, _Exception
{
	private IntPtr[] trace_ips;

	private Exception inner_exception;

	internal string message;

	private string help_link;

	private string class_name;

	private string stack_trace;

	private string _remoteStackTraceString;

	private int remote_stack_index;

	internal int hresult;

	private string source;

	private IDictionary _data;

	public Exception InnerException => null;

	protected int HResult
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private string ClassName => null;

	public virtual string Message => null;

	public virtual string Source => null;

	public virtual string StackTrace => null;

	public Exception()
	{
	}

	public Exception(string message)
	{
	}

	protected Exception(SerializationInfo info, StreamingContext context)
	{
	}

	public Exception(string message, Exception innerException)
	{
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public override string ToString()
	{
		return null;
	}

	internal void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi)
	{
	}

	public new Type GetType()
	{
		return null;
	}
}

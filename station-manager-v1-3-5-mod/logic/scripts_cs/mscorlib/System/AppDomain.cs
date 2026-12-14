using System.Collections;
using System.Reflection;
using System.Runtime.Remoting.Contexts;
using System.Security;
using System.Security.Policy;
using System.Security.Principal;

namespace System;

public sealed class AppDomain : MarshalByRefObject
{
	private IntPtr _mono_app_domain;

	private static string _process_guid;

	[ThreadStatic]
	private static Hashtable type_resolve_in_progress;

	[ThreadStatic]
	private static Hashtable assembly_resolve_in_progress;

	[ThreadStatic]
	private static Hashtable assembly_resolve_in_progress_refonly;

	private Evidence _evidence;

	private PermissionSet _granted;

	private PrincipalPolicy _principalPolicy;

	[ThreadStatic]
	private static IPrincipal _principal;

	private static AppDomain default_domain;

	private AppDomainManager _domain_manager;

	private ActivationContext _activation;

	private ApplicationIdentity _applicationIdentity;

	private AssemblyLoadEventHandler AssemblyLoad;

	private ResolveEventHandler AssemblyResolve;

	private EventHandler DomainUnload;

	private EventHandler ProcessExit;

	private ResolveEventHandler ResourceResolve;

	private ResolveEventHandler TypeResolve;

	private UnhandledExceptionEventHandler UnhandledException;

	private ResolveEventHandler ReflectionOnlyAssemblyResolve;

	public static AppDomain CurrentDomain => null;

	private string getFriendlyName()
	{
		return null;
	}

	private static AppDomain getCurDomain()
	{
		return null;
	}

	internal Assembly LoadAssembly(string assemblyRef, Evidence securityEvidence, bool refOnly)
	{
		return null;
	}

	public Assembly Load(string assemblyString)
	{
		return null;
	}

	internal Assembly Load(string assemblyString, Evidence assemblySecurity, bool refonly)
	{
		return null;
	}

	internal static Context InternalSetContext(Context context)
	{
		return null;
	}

	internal static Context InternalGetContext()
	{
		return null;
	}

	internal static Context InternalGetDefaultContext()
	{
		return null;
	}

	internal static string InternalGetProcessGuid(string newguid)
	{
		return null;
	}

	internal static string GetProcessGuid()
	{
		return null;
	}

	public override string ToString()
	{
		return null;
	}

	internal Assembly DoTypeResolve(object name_or_tb)
	{
		return null;
	}
}

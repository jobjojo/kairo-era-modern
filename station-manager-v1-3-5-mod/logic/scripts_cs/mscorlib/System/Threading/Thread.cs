using System.Collections;
using System.Globalization;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Contexts;
using System.Security.Principal;

namespace System.Threading;

public sealed class Thread : CriticalFinalizerObject, _Thread
{
	private int lock_thread_id;

	private IntPtr system_thread_handle;

	private object cached_culture_info;

	private IntPtr unused0;

	private bool threadpool_thread;

	private IntPtr name;

	private int name_len;

	private ThreadState state;

	private object abort_exc;

	private int abort_state_handle;

	private long thread_id;

	private IntPtr start_notify;

	private IntPtr stack_ptr;

	private UIntPtr static_data;

	private IntPtr jit_data;

	private IntPtr lock_data;

	private object current_appcontext;

	private int stack_size;

	private object start_obj;

	private IntPtr appdomain_refs;

	private int interruption_requested;

	private IntPtr suspend_event;

	private IntPtr suspended_event;

	private IntPtr resume_event;

	private IntPtr synch_cs;

	private IntPtr serialized_culture_info;

	private int serialized_culture_info_len;

	private IntPtr serialized_ui_culture_info;

	private int serialized_ui_culture_info_len;

	private bool thread_dump_requested;

	private IntPtr end_stack;

	private bool thread_interrupt_requested;

	private byte apartment_state;

	private int critical_region_level;

	private int small_id;

	private IntPtr manage_callback;

	private object pending_exception;

	private ExecutionContext ec_to_set;

	private IntPtr interrupt_on_stop;

	private IntPtr unused3;

	private IntPtr unused4;

	private IntPtr unused5;

	private IntPtr unused6;

	[ThreadStatic]
	private static object[] local_slots;

	[ThreadStatic]
	private static ExecutionContext _ec;

	private MulticastDelegate threadstart;

	private int managed_id;

	private IPrincipal _principal;

	private static Hashtable datastorehash;

	private static object datastore_lock;

	private bool in_currentculture;

	private static object culture_lock;

	public static Context CurrentContext => null;

	public static Thread CurrentThread => null;

	public CultureInfo CurrentCulture => null;

	public CultureInfo CurrentUICulture => null;

	public bool IsBackground
	{
		set
		{
		}
	}

	public string Name
	{
		set
		{
		}
	}

	public ThreadPriority Priority
	{
		set
		{
		}
	}

	public ThreadState ThreadState => ThreadState.Running;

	[MonoTODO]
	public ExecutionContext ExecutionContext => null;

	public int ManagedThreadId => 0;

	public Thread(ThreadStart start)
	{
	}

	public Thread(ParameterizedThreadStart start)
	{
	}

	private static Thread CurrentThread_internal()
	{
		return null;
	}

	internal static void FreeLocalSlotValues(int slot, bool thread_local)
	{
	}

	public static int GetDomainID()
	{
		return 0;
	}

	private static void Sleep_internal(int ms)
	{
	}

	public static void Sleep(int millisecondsTimeout)
	{
	}

	private IntPtr Thread_internal(MulticastDelegate start)
	{
		return (IntPtr)0;
	}

	private void Thread_init()
	{
	}

	private CultureInfo GetCachedCurrentCulture()
	{
		return null;
	}

	private byte[] GetSerializedCurrentCulture()
	{
		return null;
	}

	private void SetCachedCurrentCulture(CultureInfo culture)
	{
	}

	private CultureInfo GetCachedCurrentUICulture()
	{
		return null;
	}

	private byte[] GetSerializedCurrentUICulture()
	{
		return null;
	}

	private void SetCachedCurrentUICulture(CultureInfo culture)
	{
	}

	private void SetName_internal(string name)
	{
	}

	private void Interrupt_internal()
	{
	}

	public void Interrupt()
	{
	}

	public void Start()
	{
	}

	private void Thread_free_internal(IntPtr handle)
	{
	}

	~Thread()
	{
	}

	private void SetState(ThreadState set)
	{
	}

	private void ClrState(ThreadState clr)
	{
	}

	private ThreadState GetState()
	{
		return ThreadState.Running;
	}

	private static int GetNewManagedId()
	{
		return 0;
	}

	private static int GetNewManagedId_internal()
	{
		return 0;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public void Start(object parameter)
	{
	}

	[Obsolete]
	public CompressedStack GetCompressedStack()
	{
		return null;
	}
}

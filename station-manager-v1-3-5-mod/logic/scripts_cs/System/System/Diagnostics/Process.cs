using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.Diagnostics;

public class Process : Component
{
	private struct ProcInfo
	{
		public IntPtr process_handle;

		public IntPtr thread_handle;

		public int pid;

		public int tid;

		public string[] envKeys;

		public string[] envValues;

		public string UserName;

		public string Domain;

		public IntPtr Password;

		public bool LoadUserProfile;
	}

	[Flags]
	private enum AsyncModes
	{
		NoneYet = 0,
		SyncOutput = 1,
		SyncError = 2,
		AsyncOutput = 4,
		AsyncError = 8
	}

	[StructLayout((LayoutKind)0)]
	private sealed class ProcessAsyncReader
	{
		public object Sock;

		public IntPtr handle;

		public object state;

		public AsyncCallback callback;

		public ManualResetEvent wait_handle;

		public Exception delayedException;

		public object EndPoint;

		private byte[] buffer;

		public int Offset;

		public int Size;

		public int SockFlags;

		public object AcceptSocket;

		public object[] Addresses;

		public int port;

		public object Buffers;

		public bool ReuseSocket;

		public object acc_socket;

		public int total;

		public bool completed_sync;

		private bool completed;

		private bool err_out;

		internal int error;

		public int operation;

		public object ares;

		public int EndCalled;

		private Process process;

		private Stream stream;

		private StringBuilder sb;

		public AsyncReadHandler ReadHandler;

		public bool IsCompleted => false;

		public WaitHandle WaitHandle => null;

		public void Close()
		{
		}
	}

	private delegate void AsyncReadHandler();

	private IntPtr process_handle;

	private int pid;

	private bool enableRaisingEvents;

	private EventHandler exited_event;

	private IntPtr stdout_rd;

	private IntPtr stderr_rd;

	private string process_name;

	private StreamReader error_stream;

	private StreamWriter input_stream;

	private StreamReader output_stream;

	private ProcessStartInfo start_info;

	private AsyncModes async_mode;

	private ProcessAsyncReader async_output;

	private ProcessAsyncReader async_error;

	private bool disposed;

	public bool EnableRaisingEvents
	{
		set
		{
		}
	}

	public IntPtr Handle => (IntPtr)0;

	public bool HasExited => false;

	public string ProcessName => null;

	public StreamReader StandardOutput => null;

	public ProcessStartInfo StartInfo => null;

	private static bool IsWindows => false;

	public event EventHandler Exited
	{
		add
		{
		}
		remove
		{
		}
	}

	private Process(IntPtr handle, int id)
	{
	}

	public Process()
	{
	}

	private void StartExitCallbackIfNeeded()
	{
	}

	private static int ExitCode_internal(IntPtr handle)
	{
		return 0;
	}

	private static string ProcessName_internal(IntPtr handle)
	{
		return null;
	}

	public void Close()
	{
	}

	private static bool Kill_internal(IntPtr handle, int signo)
	{
		return false;
	}

	private bool Close(int signo)
	{
		return false;
	}

	private static IntPtr GetProcess_internal(int pid)
	{
		return (IntPtr)0;
	}

	private static int GetPid_internal()
	{
		return 0;
	}

	public static Process GetCurrentProcess()
	{
		return null;
	}

	public static Process GetProcessById(int processId)
	{
		return null;
	}

	private static int[] GetProcesses_internal()
	{
		return null;
	}

	public static Process[] GetProcesses()
	{
		return null;
	}

	public static Process[] GetProcessesByName(string processName)
	{
		return null;
	}

	public void Kill()
	{
	}

	private static bool ShellExecuteEx_internal(ProcessStartInfo startInfo, ref ProcInfo proc_info)
	{
		return false;
	}

	private static bool CreateProcess_internal(ProcessStartInfo startInfo, IntPtr stdin, IntPtr stdout, IntPtr stderr, ref ProcInfo proc_info)
	{
		return false;
	}

	private static bool Start_shell(ProcessStartInfo startInfo, Process process)
	{
		return false;
	}

	private static bool Start_noshell(ProcessStartInfo startInfo, Process process)
	{
		return false;
	}

	private static void FillUserInfo(ProcessStartInfo startInfo, ref ProcInfo proc_info)
	{
	}

	private static bool Start_common(ProcessStartInfo startInfo, Process process)
	{
		return false;
	}

	public bool Start()
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	private bool WaitForExit_internal(IntPtr handle, int ms)
	{
		return false;
	}

	public void WaitForExit()
	{
	}

	public bool WaitForExit(int milliseconds)
	{
		return false;
	}

	private void Process_free_internal(IntPtr handle)
	{
	}

	protected override void Dispose(bool disposing)
	{
	}

	~Process()
	{
	}
}

namespace System.IO;

internal sealed class MonoIO
{
	public static IntPtr ConsoleOutput => (IntPtr)0;

	public static IntPtr ConsoleInput => (IntPtr)0;

	public static IntPtr ConsoleError => (IntPtr)0;

	public static bool Close(IntPtr handle, out System.IO.MonoIOError error)
	{
		error = default;
		return false;
	}

	public static bool CreatePipe(out IntPtr read_handle, out IntPtr write_handle)
	{
		read_handle = default;
		write_handle = default;
		return false;
	}

	public static bool DuplicateHandle(IntPtr source_process_handle, IntPtr source_handle, IntPtr target_process_handle, out IntPtr target_handle, int access, int inherit, int options)
	{
		target_handle = default;
		return false;
	}
}

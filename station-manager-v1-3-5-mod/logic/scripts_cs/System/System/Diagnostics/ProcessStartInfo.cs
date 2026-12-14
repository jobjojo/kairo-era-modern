using System.Collections.Specialized;
using System.ComponentModel;
using System.Security;
using System.Text;

namespace System.Diagnostics;

[TypeConverter]
public sealed class ProcessStartInfo
{
	private string arguments;

	private IntPtr error_dialog_parent_handle;

	private string filename;

	private string verb;

	private string working_directory;

	private ProcessStringDictionary envVars;

	private bool redirect_standard_error;

	private bool redirect_standard_input;

	private bool redirect_standard_output;

	private bool use_shell_execute;

	private Encoding encoding_stderr;

	private Encoding encoding_stdout;

	private string username;

	private string domain;

	private SecureString password;

	private bool load_user_profile;

	private static readonly string[] empty;

	[TypeConverter]
	public string Arguments
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public StringDictionary EnvironmentVariables => null;

	internal bool HaveEnvVars => false;

	[TypeConverter]
	public string FileName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool RedirectStandardError => false;

	public bool RedirectStandardInput
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool RedirectStandardOutput
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public Encoding StandardErrorEncoding => null;

	public Encoding StandardOutputEncoding => null;

	public bool UseShellExecute
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[TypeConverter]
	public string WorkingDirectory => null;

	public bool LoadUserProfile => false;

	public string UserName => null;

	public string Domain => null;

	public SecureString Password => null;
}

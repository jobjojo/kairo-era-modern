using System.Collections;

namespace System;

public static class Environment
{
	public enum SpecialFolder
	{
		MyDocuments = 5,
		Desktop = 0,
		MyComputer = 17,
		Programs = 2,
		Personal = MyDocuments,
		Favorites = 6,
		Startup = 7,
		Recent = 8,
		SendTo = 9,
		StartMenu = 11,
		MyMusic = 13,
		DesktopDirectory = 16,
		Templates = 21,
		ApplicationData = 26,
		LocalApplicationData = 28,
		InternetCache = 32,
		Cookies = 33,
		History = 34,
		CommonApplicationData = 35,
		System = 37,
		ProgramFiles = 38,
		MyPictures = 39,
		CommonProgramFiles = 43
	}

	private const int mono_corlib_version = 82;

	private static OperatingSystem os;

	public static bool SocketSecurityEnabled => false;

	public static string NewLine => null;

	internal static PlatformID Platform => PlatformID.Win32S;

	public static OperatingSystem OSVersion => null;

	public static int TickCount => 0;

	internal static bool IsRunningOnWindows => false;

	internal static string GetOSVersionString()
	{
		return null;
	}

	public static void Exit(int exitCode)
	{
	}

	internal static string internalGetEnvironmentVariable(string variable)
	{
		return null;
	}

	public static string GetEnvironmentVariable(string variable)
	{
		return null;
	}

	public static IDictionary GetEnvironmentVariables()
	{
		return null;
	}

	private static string GetWindowsFolderPath(int folder)
	{
		return null;
	}

	public static string GetFolderPath(SpecialFolder folder)
	{
		return null;
	}

	private static string ReadXdgUserDir(string config_dir, string home_dir, string key, string fallback)
	{
		return null;
	}

	internal static string InternalGetFolderPath(SpecialFolder folder)
	{
		return null;
	}

	private static string[] GetEnvironmentVariableNames()
	{
		return null;
	}

	internal static string GetMachineConfigPath()
	{
		return null;
	}

	internal static string internalGetHome()
	{
		return null;
	}
}

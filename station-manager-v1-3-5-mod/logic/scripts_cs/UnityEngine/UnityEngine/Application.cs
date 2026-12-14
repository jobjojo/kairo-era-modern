using System;
using System.Security;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class Application
{
	public delegate void AdvertisingIdentifierCallback(string advertisingId, bool trackingEnabled, string errorMsg);

	public delegate void LowMemoryCallback();

	public delegate void LogCallback(string condition, string stackTrace, LogType type);

	private static LowMemoryCallback lowMemory__BackingField;

	internal static AdvertisingIdentifierCallback OnAdvertisingIdentifierCallback;

	private static LogCallback s_LogCallbackHandler;

	private static LogCallback s_LogCallbackHandlerThreaded;

	private static LogCallback s_RegisterLogCallbackDeprecated;

	[Obsolete]
	public static bool isLoadingLevel
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static int streamedBytes
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static bool isPlaying
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool isFocused
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool isEditor
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool isWebPlayer
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	[ThreadAndSerializationSafe]
	public static RuntimePlatform platform
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return RuntimePlatform.OSXEditor;
		}
	}

	public static string buildGUID
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static bool isMobilePlatform => false;

	public static bool isConsolePlatform => false;

	public static bool runInBackground
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[Obsolete]
	public static bool isPlayer => false;

	internal static bool isBatchmode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	internal static bool isTestRun
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	internal static bool isHumanControllingUs
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static string dataPath
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string streamingAssetsPath
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	[SecurityCritical]
	public static string persistentDataPath
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string temporaryCachePath
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string srcValue
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string absoluteURL
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string unityVersion
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string version
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string installerName
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string identifier
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static ApplicationInstallMode installMode
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return ApplicationInstallMode.Unknown;
		}
	}

	public static ApplicationSandboxType sandboxType
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return ApplicationSandboxType.Unknown;
		}
	}

	public static string productName
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string companyName
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static string cloudProjectId
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	[Obsolete]
	[ThreadAndSerializationSafe]
	public static bool webSecurityEnabled
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	[Obsolete]
	[ThreadAndSerializationSafe]
	public static string webSecurityHostUrl
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return null;
		}
	}

	public static int targetFrameRate
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static SystemLanguage systemLanguage
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return SystemLanguage.Afrikaans;
		}
	}

	[Obsolete]
	public static StackTraceLogType stackTraceLogType
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return StackTraceLogType.None;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static ThreadPriority backgroundLoadingPriority
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return ThreadPriority.Low;
		}
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public static NetworkReachability internetReachability
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return NetworkReachability.NotReachable;
		}
	}

	public static bool genuine
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public static bool genuineCheckAvailable
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	internal static bool submitAnalytics
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	[Obsolete]
	public static bool isShowingSplashScreen => false;

	[Obsolete]
	public static int levelCount => 0;

	[Obsolete]
	public static int loadedLevel => 0;

	[Obsolete]
	public static string loadedLevelName => null;

	public static event LowMemoryCallback lowMemory
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event LogCallback logMessageReceived
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event LogCallback logMessageReceivedThreaded
	{
		add
		{
		}
		remove
		{
		}
	}

	[RequiredByNativeCode]
	private static void CallLowMemory()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void Quit()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void CancelQuit()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static void Unload()
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static float GetStreamProgressForLevelByName(string levelName)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	public static float GetStreamProgressForLevel(int levelIndex)
	{
		return 0f;
	}

	public static float GetStreamProgressForLevel(string levelName)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool CanStreamedLevelBeLoadedByName(string levelName)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool CanStreamedLevelBeLoaded(int levelIndex)
	{
		return false;
	}

	public static bool CanStreamedLevelBeLoaded(string levelName)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static string[] GetBuildTags()
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static void CaptureScreenshot(string filename, int superSize)
	{
	}

	[ExcludeFromDocs]
	public static void CaptureScreenshot(string filename)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static bool HasProLicense()
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	internal static bool HasAdvancedLicense()
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	internal static bool HasARGV(string name)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	internal static string GetValueForARGV(string name)
	{
		return null;
	}

	[Obsolete]
	[GeneratedByOldBindingsGenerator]
	public static void DontDestroyOnLoad(Object mono)
	{
	}

	private static string ObjectToJSString(object o)
	{
		return null;
	}

	public static void ExternalCall(string functionName, params object[] args)
	{
	}

	private static string BuildInvocationForArguments(string functionName, params object[] args)
	{
		return null;
	}

	public static void ExternalEval(string script)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void Internal_ExternalCall(string script)
	{
	}

	internal static void InvokeOnAdvertisingIdentifierCallback(string advertisingId, bool trackingEnabled)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static bool RequestAdvertisingIdentifierAsync(AdvertisingIdentifierCallback delegateMethod)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	public static void OpenURL(string url)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[Obsolete]
	public static void ForceCrash(int mode)
	{
	}

	[RequiredByNativeCode]
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void SetLogCallbackDefined(bool defined)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static StackTraceLogType GetStackTraceLogType(LogType logType)
	{
		return StackTraceLogType.None;
	}

	[GeneratedByOldBindingsGenerator]
	public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType)
	{
	}

	[GeneratedByOldBindingsGenerator]
	public static AsyncOperation RequestUserAuthorization(UserAuthorization mode)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	public static bool HasUserAuthorization(UserAuthorization mode)
	{
		return false;
	}

	[Obsolete]
	public static void RegisterLogCallback(LogCallback handler)
	{
	}

	[Obsolete]
	public static void RegisterLogCallbackThreaded(LogCallback handler)
	{
	}

	private static void RegisterLogCallback(LogCallback handler, bool threaded)
	{
	}

	[Obsolete]
	public static void LoadLevel(int index)
	{
	}

	[Obsolete]
	public static void LoadLevel(string name)
	{
	}

	[Obsolete]
	public static void LoadLevelAdditive(int index)
	{
	}

	[Obsolete]
	public static void LoadLevelAdditive(string name)
	{
	}

	[Obsolete]
	public static AsyncOperation LoadLevelAsync(int index)
	{
		return null;
	}

	[Obsolete]
	public static AsyncOperation LoadLevelAsync(string levelName)
	{
		return null;
	}

	[Obsolete]
	public static AsyncOperation LoadLevelAdditiveAsync(int index)
	{
		return null;
	}

	[Obsolete]
	public static AsyncOperation LoadLevelAdditiveAsync(string levelName)
	{
		return null;
	}

	[Obsolete]
	public static bool UnloadLevel(int index)
	{
		return false;
	}

	[Obsolete]
	public static bool UnloadLevel(string scenePath)
	{
		return false;
	}
}

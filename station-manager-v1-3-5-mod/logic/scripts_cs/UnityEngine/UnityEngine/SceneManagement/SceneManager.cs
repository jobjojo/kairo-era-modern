using System;
using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace UnityEngine.SceneManagement;

[RequiredByNativeCode]
public class SceneManager
{
	[CompilerGenerated]
	private static UnityAction<Scene, LoadSceneMode> sceneLoaded;

	[CompilerGenerated]
	private static UnityAction<Scene> sceneUnloaded;

	[CompilerGenerated]
	private static UnityAction<Scene, Scene> activeSceneChanged;

	public static int sceneCountInBuildSettings
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return 0;
		}
	}

	public static Scene GetActiveScene()
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetActiveScene(out Scene value)
	{
		value = default;
	}

	public static void LoadScene(string sceneName, LoadSceneMode mode)
	{
	}

	public static void LoadScene(int sceneBuildIndex, LoadSceneMode mode)
	{
	}

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode)
	{
		return null;
	}

	public static AsyncOperation LoadSceneAsync(int sceneBuildIndex, LoadSceneMode mode)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, bool isAdditive, bool mustCompleteNextFrame)
	{
		return null;
	}

	[Obsolete]
	public static bool UnloadScene(int sceneBuildIndex)
	{
		return false;
	}

	[Obsolete]
	public static bool UnloadScene(string sceneName)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, out bool outSuccess)
	{
		outSuccess = default;
		return null;
	}

	[RequiredByNativeCode]
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[RequiredByNativeCode]
	private static void Internal_SceneUnloaded(Scene scene)
	{
	}

	[RequiredByNativeCode]
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene)
	{
	}
}

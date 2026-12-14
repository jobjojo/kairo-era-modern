using TapjoyUnity.Internal.UnityCompat;

namespace TapjoyUnity.Internal;

public static class UnityDependency
{
	public static TapjoyFunc<int> sceneCount;

	public static TapjoyFunc<SceneCompat> GetActiveScene;

	public static TapjoyFunc<int, SceneCompat> GetSceneAt;

	public static TapjoyFunc<object, string> ToJson;

	public static void OnActiveSceneChanged(SceneCompat oldScene, SceneCompat newScene)
	{
	}

	public static void OnSceneLoaded(SceneCompat scene, int loadMode)
	{
	}

	public static void OnSceneUnloaded(SceneCompat scene)
	{
	}
}

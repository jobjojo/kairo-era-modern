namespace TapjoyUnity.Internal.UnityCompat;

internal class SceneManagerCompat
{
	internal static TapjoyAction<SceneCompat, SceneCompat> activeSceneChanged;

	internal static TapjoyAction<SceneCompat, int> sceneLoaded;

	internal static TapjoyAction<SceneCompat> sceneUnloaded;

	internal static int sceneCount => 0;

	internal static SceneCompat GetActiveScene()
	{
		return default;
	}

	internal static SceneCompat GetSceneAt(int index)
	{
		return default;
	}
}

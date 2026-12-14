namespace TapjoyUnity.Internal;

internal static class ForegroundRealtimeClock
{
	private static float realtimeSpentWhilePaused;

	private static float realtimePaused;

	internal static float Realtime => 0f;

	internal static void OnApplicationPause(bool paused)
	{
	}
}

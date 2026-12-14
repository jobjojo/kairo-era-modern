using System.Collections.Generic;
using TapjoyUnity.Internal.UnityCompat;

namespace TapjoyUnity.Internal;

internal class SceneUsageTracking
{
	private abstract class Model
	{
		internal readonly float startRealtime;

		internal readonly List<string> placements;

		internal void AddPlacement(string placement)
		{
		}
	}

	private class Act : Model
	{
		internal readonly string actId;

		internal readonly string previousActId;

		internal Act(string actId, string previousActId)
		{
		}
	}

	private class SceneLoad : Model
	{
		internal readonly Act act;

		internal readonly string sceneId;

		internal readonly int loadMode;

		internal SceneLoad(Act act, SceneCompat scene, int loadMode)
		{
		}
	}

	private class SceneActive : Model
	{
		internal readonly string actId;

		internal readonly string previousActId;

		internal readonly string sceneId;

		internal readonly string previousSceneId;

		internal SceneActive(string actId, string previousActId, string sceneId, string previousSceneId)
		{
		}
	}

	private class ActDimensions
	{
		public string act;

		public string act_previous;

		public string[] placements;

		internal ActDimensions(Act act)
		{
		}
	}

	private class SceneLoadDimensions
	{
		public string act;

		public string act_previous;

		public string scene;

		public int scene_load_mode;

		public string[] placements;

		internal SceneLoadDimensions(SceneLoad sceneLoad)
		{
		}
	}

	private class SceneActiveDimensions
	{
		public string act;

		public string act_previous;

		public string scene;

		public string scene_previous;

		public string scene_next;

		public string[] placements;

		internal SceneActiveDimensions(SceneActive sceneActive, SceneCompat newActiveScene)
		{
		}
	}

	private class UsageValues
	{
		public long spent_time;

		internal UsageValues(Model model)
		{
		}
	}

	private static SceneUsageTracking instance;

	private string lastActId;

	private Act previousAct;

	private Act currentAct;

	private Dictionary<int, SceneLoad> scenes;

	private SceneActive currentSceneActive;

	public static bool Enabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private static string GetSceneId(SceneCompat scene)
	{
		return null;
	}

	private void OnActiveSceneChanged(SceneCompat oldScene, SceneCompat newScene)
	{
	}

	private void OnSceneLoaded(SceneCompat scene, int loadMode)
	{
	}

	private void OnSceneUnloaded(SceneCompat scene)
	{
	}

	private void OnPlacementShowContent(string placement)
	{
	}

	private void TrackActStarted(Act act)
	{
	}

	private void TrackActEnded(Act act)
	{
	}

	private void TrackSceneLoaded(SceneLoad sceneLoad)
	{
	}

	private void TrackSceneUnloaded(SceneLoad sceneLoad)
	{
	}

	private void TrackActiveSceneChanged(SceneActive previousSceneActive, SceneCompat newActiveScene)
	{
	}

	private void TrackUsage(string name, string dimensions, string values)
	{
	}
}

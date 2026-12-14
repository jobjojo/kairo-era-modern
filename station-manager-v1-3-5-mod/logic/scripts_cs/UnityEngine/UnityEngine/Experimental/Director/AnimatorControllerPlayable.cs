using System.Collections.Generic;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Director;

[RequiredByNativeCode]
public class AnimatorControllerPlayable : AnimationPlayable
{
	public int layerCount => 0;

	public int parameterCount => 0;

	public static implicit operator PlayableHandle(AnimatorControllerPlayable b)
	{
		return default;
	}

	private static RuntimeAnimatorController GetAnimatorControllerInternal(ref PlayableHandle handle)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static RuntimeAnimatorController INTERNAL_CALL_GetAnimatorControllerInternal(ref PlayableHandle handle)
	{
		return null;
	}

	public float GetFloat(string name)
	{
		return 0f;
	}

	public float GetFloat(int id)
	{
		return 0f;
	}

	public void SetFloat(string name, float value)
	{
	}

	public void SetFloat(int id, float value)
	{
	}

	public bool GetBool(string name)
	{
		return false;
	}

	public bool GetBool(int id)
	{
		return false;
	}

	public void SetBool(string name, bool value)
	{
	}

	public void SetBool(int id, bool value)
	{
	}

	public int GetInteger(string name)
	{
		return 0;
	}

	public int GetInteger(int id)
	{
		return 0;
	}

	public void SetInteger(string name, int value)
	{
	}

	public void SetInteger(int id, int value)
	{
	}

	public void SetTrigger(string name)
	{
	}

	public void SetTrigger(int id)
	{
	}

	public void ResetTrigger(string name)
	{
	}

	public void ResetTrigger(int id)
	{
	}

	public bool IsParameterControlledByCurve(string name)
	{
		return false;
	}

	public bool IsParameterControlledByCurve(int id)
	{
		return false;
	}

	private static int GetLayerCountInternal(ref PlayableHandle handle)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetLayerCountInternal(ref PlayableHandle handle)
	{
		return 0;
	}

	private static string GetLayerNameInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static string INTERNAL_CALL_GetLayerNameInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	public string GetLayerName(int layerIndex)
	{
		return null;
	}

	private static int GetLayerIndexInternal(ref PlayableHandle handle, string layerName)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetLayerIndexInternal(ref PlayableHandle handle, string layerName)
	{
		return 0;
	}

	public int GetLayerIndex(string layerName)
	{
		return 0;
	}

	private static float GetLayerWeightInternal(ref PlayableHandle handle, int layerIndex)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static float INTERNAL_CALL_GetLayerWeightInternal(ref PlayableHandle handle, int layerIndex)
	{
		return 0f;
	}

	public float GetLayerWeight(int layerIndex)
	{
		return 0f;
	}

	private static void SetLayerWeightInternal(ref PlayableHandle handle, int layerIndex, float weight)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetLayerWeightInternal(ref PlayableHandle handle, int layerIndex, float weight)
	{
	}

	public void SetLayerWeight(int layerIndex, float weight)
	{
	}

	private static AnimatorStateInfo GetCurrentAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorStateInfo INTERNAL_CALL_GetCurrentAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex)
	{
		return default;
	}

	private static AnimatorStateInfo GetNextAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorStateInfo INTERNAL_CALL_GetNextAnimatorStateInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	public AnimatorStateInfo GetNextAnimatorStateInfo(int layerIndex)
	{
		return default;
	}

	private static AnimatorTransitionInfo GetAnimatorTransitionInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorTransitionInfo INTERNAL_CALL_GetAnimatorTransitionInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return default;
	}

	public AnimatorTransitionInfo GetAnimatorTransitionInfo(int layerIndex)
	{
		return default;
	}

	private static AnimatorClipInfo[] GetCurrentAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorClipInfo[] INTERNAL_CALL_GetCurrentAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	public AnimatorClipInfo[] GetCurrentAnimatorClipInfo(int layerIndex)
	{
		return null;
	}

	public void GetCurrentAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
	{
	}

	public void GetNextAnimatorClipInfo(int layerIndex, List<AnimatorClipInfo> clips)
	{
	}

	private void GetAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex, bool isCurrent, object clips)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetAnimatorClipInfoInternal(AnimatorControllerPlayable self, ref PlayableHandle handle, int layerIndex, bool isCurrent, object clips)
	{
	}

	private static int GetAnimatorClipInfoCountInternal(ref PlayableHandle handle, int layerIndex, bool current)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetAnimatorClipInfoCountInternal(ref PlayableHandle handle, int layerIndex, bool current)
	{
		return 0;
	}

	public int GetCurrentAnimatorClipInfoCount(int layerIndex)
	{
		return 0;
	}

	public int GetNextAnimatorClipInfoCount(int layerIndex)
	{
		return 0;
	}

	private static AnimatorClipInfo[] GetNextAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorClipInfo[] INTERNAL_CALL_GetNextAnimatorClipInfoInternal(ref PlayableHandle handle, int layerIndex)
	{
		return null;
	}

	public AnimatorClipInfo[] GetNextAnimatorClipInfo(int layerIndex)
	{
		return null;
	}

	internal string ResolveHash(int hash)
	{
		return null;
	}

	private static string ResolveHashInternal(ref PlayableHandle handle, int hash)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static string INTERNAL_CALL_ResolveHashInternal(ref PlayableHandle handle, int hash)
	{
		return null;
	}

	private static bool IsInTransitionInternal(ref PlayableHandle handle, int layerIndex)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_IsInTransitionInternal(ref PlayableHandle handle, int layerIndex)
	{
		return false;
	}

	public bool IsInTransition(int layerIndex)
	{
		return false;
	}

	private static int GetParameterCountInternal(ref PlayableHandle handle)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetParameterCountInternal(ref PlayableHandle handle)
	{
		return 0;
	}

	private static AnimatorControllerParameter[] GetParametersArrayInternal(ref PlayableHandle handle)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	private static AnimatorControllerParameter[] INTERNAL_CALL_GetParametersArrayInternal(ref PlayableHandle handle)
	{
		return null;
	}

	public AnimatorControllerParameter GetParameter(int index)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	private static int StringToHash(string name)
	{
		return 0;
	}

	[ExcludeFromDocs]
	public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	public void CrossFadeInFixedTime(string stateName, float transitionDuration)
	{
	}

	public void CrossFadeInFixedTime(string stateName, float transitionDuration, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration)
	{
	}

	public void CrossFadeInFixedTime(int stateNameHash, float transitionDuration, int layer, float fixedTime)
	{
	}

	private static void CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	private static void CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	private static void CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_CrossFadeInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(string stateName, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(string stateName, float transitionDuration)
	{
	}

	public void CrossFade(string stateName, float transitionDuration, int layer, float normalizedTime)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(int stateNameHash, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(int stateNameHash, float transitionDuration)
	{
	}

	public void CrossFade(int stateNameHash, float transitionDuration, int layer, float normalizedTime)
	{
	}

	private static void CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime)
	{
	}

	[ExcludeFromDocs]
	private static void CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer)
	{
	}

	[ExcludeFromDocs]
	private static void CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_CrossFadeInternal(ref PlayableHandle handle, int stateNameHash, float transitionDuration, int layer, float normalizedTime)
	{
	}

	[ExcludeFromDocs]
	public void PlayInFixedTime(string stateName, int layer)
	{
	}

	[ExcludeFromDocs]
	public void PlayInFixedTime(string stateName)
	{
	}

	public void PlayInFixedTime(string stateName, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	public void PlayInFixedTime(int stateNameHash, int layer)
	{
	}

	[ExcludeFromDocs]
	public void PlayInFixedTime(int stateNameHash)
	{
	}

	public void PlayInFixedTime(int stateNameHash, int layer, float fixedTime)
	{
	}

	private static void PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	private static void PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, int layer)
	{
	}

	[ExcludeFromDocs]
	private static void PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_PlayInFixedTimeInternal(ref PlayableHandle handle, int stateNameHash, int layer, float fixedTime)
	{
	}

	[ExcludeFromDocs]
	public void Play(string stateName, int layer)
	{
	}

	[ExcludeFromDocs]
	public void Play(string stateName)
	{
	}

	public void Play(string stateName, int layer, float normalizedTime)
	{
	}

	[ExcludeFromDocs]
	public void Play(int stateNameHash, int layer)
	{
	}

	[ExcludeFromDocs]
	public void Play(int stateNameHash)
	{
	}

	public void Play(int stateNameHash, int layer, float normalizedTime)
	{
	}

	private static void PlayInternal(ref PlayableHandle handle, int stateNameHash, int layer, float normalizedTime)
	{
	}

	[ExcludeFromDocs]
	private static void PlayInternal(ref PlayableHandle handle, int stateNameHash, int layer)
	{
	}

	[ExcludeFromDocs]
	private static void PlayInternal(ref PlayableHandle handle, int stateNameHash)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_PlayInternal(ref PlayableHandle handle, int stateNameHash, int layer, float normalizedTime)
	{
	}

	public bool HasState(int layerIndex, int stateID)
	{
		return false;
	}

	private static bool HasStateInternal(ref PlayableHandle handle, int layerIndex, int stateID)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_HasStateInternal(ref PlayableHandle handle, int layerIndex, int stateID)
	{
		return false;
	}

	private static void SetFloatString(ref PlayableHandle handle, string name, float value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetFloatString(ref PlayableHandle handle, string name, float value)
	{
	}

	private static void SetFloatID(ref PlayableHandle handle, int id, float value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetFloatID(ref PlayableHandle handle, int id, float value)
	{
	}

	private static float GetFloatString(ref PlayableHandle handle, string name)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static float INTERNAL_CALL_GetFloatString(ref PlayableHandle handle, string name)
	{
		return 0f;
	}

	private static float GetFloatID(ref PlayableHandle handle, int id)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	private static float INTERNAL_CALL_GetFloatID(ref PlayableHandle handle, int id)
	{
		return 0f;
	}

	private static void SetBoolString(ref PlayableHandle handle, string name, bool value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetBoolString(ref PlayableHandle handle, string name, bool value)
	{
	}

	private static void SetBoolID(ref PlayableHandle handle, int id, bool value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetBoolID(ref PlayableHandle handle, int id, bool value)
	{
	}

	private static bool GetBoolString(ref PlayableHandle handle, string name)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_GetBoolString(ref PlayableHandle handle, string name)
	{
		return false;
	}

	private static bool GetBoolID(ref PlayableHandle handle, int id)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_GetBoolID(ref PlayableHandle handle, int id)
	{
		return false;
	}

	private static void SetIntegerString(ref PlayableHandle handle, string name, int value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetIntegerString(ref PlayableHandle handle, string name, int value)
	{
	}

	private static void SetIntegerID(ref PlayableHandle handle, int id, int value)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetIntegerID(ref PlayableHandle handle, int id, int value)
	{
	}

	private static int GetIntegerString(ref PlayableHandle handle, string name)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetIntegerString(ref PlayableHandle handle, string name)
	{
		return 0;
	}

	private static int GetIntegerID(ref PlayableHandle handle, int id)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	private static int INTERNAL_CALL_GetIntegerID(ref PlayableHandle handle, int id)
	{
		return 0;
	}

	private static void SetTriggerString(ref PlayableHandle handle, string name)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetTriggerString(ref PlayableHandle handle, string name)
	{
	}

	private static void SetTriggerID(ref PlayableHandle handle, int id)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_SetTriggerID(ref PlayableHandle handle, int id)
	{
	}

	private static void ResetTriggerString(ref PlayableHandle handle, string name)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ResetTriggerString(ref PlayableHandle handle, string name)
	{
	}

	private static void ResetTriggerID(ref PlayableHandle handle, int id)
	{
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ResetTriggerID(ref PlayableHandle handle, int id)
	{
	}

	private static bool IsParameterControlledByCurveString(ref PlayableHandle handle, string name)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_IsParameterControlledByCurveString(ref PlayableHandle handle, string name)
	{
		return false;
	}

	private static bool IsParameterControlledByCurveID(ref PlayableHandle handle, int id)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	private static bool INTERNAL_CALL_IsParameterControlledByCurveID(ref PlayableHandle handle, int id)
	{
		return false;
	}
}

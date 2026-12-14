using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[UsedByNativeCode]
[NativeHeader("Modules/Animation/ScriptBindings/AnimatorControllerParameter.bindings.h")]
[NativeHeader("Modules/Animation/Animator.h")]
public class Animator : Behaviour
{
	public bool hasBoundPlayables
	{
		[NativeMethod("HasBoundPlayables")]
		get
		{
			return false;
		}
	}

	public void SetTrigger(string name)
	{
	}

	public void ResetTrigger(string name)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::SetTriggerString", HasExplicitThis = true)]
	private void SetTriggerString(string name)
	{
	}

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerString", HasExplicitThis = true)]
	private void ResetTriggerString(string name)
	{
	}
}

using System.Collections;
using System.Diagnostics;

namespace UnityEngine.UI.CoroutineTween;

internal class TweenRunner<T> where T : struct, ITweenValue
{
	protected MonoBehaviour m_CoroutineContainer;

	protected IEnumerator m_Tween;

	[DebuggerHidden]
	private static IEnumerator Start(T tweenInfo)
	{
		return null;
	}

	public void Init(MonoBehaviour coroutineContainer)
	{
	}

	public void StartTween(T info)
	{
	}

	public void StopTween()
	{
	}
}

namespace UnityEngine;

public class WaitForSecondsRealtime : CustomYieldInstruction
{
	private float waitTime;

	public override bool keepWaiting => false;

	public WaitForSecondsRealtime(float time)
	{
	}
}

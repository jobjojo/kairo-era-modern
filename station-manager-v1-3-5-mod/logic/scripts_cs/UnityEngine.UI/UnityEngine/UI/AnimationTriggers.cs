using System;

namespace UnityEngine.UI;

[Serializable]
public class AnimationTriggers
{
	private const string kDefaultNormalAnimName = "Normal";

	private const string kDefaultSelectedAnimName = "Highlighted";

	private const string kDefaultPressedAnimName = "Pressed";

	private const string kDefaultDisabledAnimName = "Disabled";

	[SerializeField]
	private string m_NormalTrigger;

	[SerializeField]
	private string m_HighlightedTrigger;

	[SerializeField]
	private string m_PressedTrigger;

	[SerializeField]
	private string m_DisabledTrigger;

	public string normalTrigger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string highlightedTrigger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string pressedTrigger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string disabledTrigger
	{
		get
		{
			return null;
		}
		set
		{
		}
	}
}

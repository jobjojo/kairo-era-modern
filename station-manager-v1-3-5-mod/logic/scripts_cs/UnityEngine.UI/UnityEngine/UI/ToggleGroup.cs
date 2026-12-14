using System.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI;

[DisallowMultipleComponent]
public class ToggleGroup : UIBehaviour
{
	[SerializeField]
	private bool m_AllowSwitchOff;

	private List<Toggle> m_Toggles;

	public bool allowSwitchOff
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected ToggleGroup()
	{
	}

	private void ValidateToggleIsInGroup(Toggle toggle)
	{
	}

	public void NotifyToggleOn(Toggle toggle)
	{
	}

	public void UnregisterToggle(Toggle toggle)
	{
	}

	public void RegisterToggle(Toggle toggle)
	{
	}

	public bool AnyTogglesOn()
	{
		return false;
	}

	public IEnumerable<Toggle> ActiveToggles()
	{
		return null;
	}

	public void SetAllTogglesOff()
	{
	}
}

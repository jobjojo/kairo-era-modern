using UnityEngine;

namespace TapjoyUnity.Internal;

public class TapjoySettings : ScriptableObject
{
	[SerializeField]
	[HideInInspector]
	private PlatformSettings androidSettings;

	[SerializeField]
	[HideInInspector]
	private PlatformSettings iosSettings;

	[SerializeField]
	[HideInInspector]
	private bool autoConnectEnabled;

	[SerializeField]
	[HideInInspector]
	private bool debugEnabled;

	[HideInInspector]
	[SerializeField]
	private string hostURL;

	[SerializeField]
	[HideInInspector]
	private string eventURL;

	private bool dirty;

	public PlatformSettings AndroidSettings => null;

	public PlatformSettings IosSettings => null;

	public bool AutoConnectEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool DebugEnabled
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string HostURL
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string EventURL
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool Dirty
	{
		get
		{
			return false;
		}
		set
		{
		}
	}
}

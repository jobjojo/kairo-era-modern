using System;
using System.Collections.Generic;

namespace UnityEngine.Analytics;

public class AnalyticsTracker : MonoBehaviour
{
	[Serializable]
	internal enum Trigger
	{
		External = 0,
		Awake = 1,
		Start = 2,
		OnEnable = 3,
		OnDisable = 4,
		OnApplicationPause = 5,
		OnDestroy = 6
	}

	[SerializeField]
	private string m_EventName;

	private Dictionary<string, object> m_Dict;

	private int m_PrevDictHash;

	[SerializeField]
	private TrackableProperty m_TrackableProperty;

	[SerializeField]
	internal Trigger m_Trigger;

	public string eventName
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal TrackableProperty TP
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnApplicationPause()
	{
	}

	private void OnDestroy()
	{
	}

	public void TriggerEvent()
	{
	}

	private void SendEvent()
	{
	}

	private void BuildParameters()
	{
	}
}

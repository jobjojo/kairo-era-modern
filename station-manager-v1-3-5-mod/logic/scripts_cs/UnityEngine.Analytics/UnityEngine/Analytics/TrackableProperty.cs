using System;
using System.Collections.Generic;

namespace UnityEngine.Analytics;

[Serializable]
internal class TrackableProperty
{
	[Serializable]
	internal class FieldWithTarget
	{
		[SerializeField]
		private string m_ParamName;

		[SerializeField]
		private Object m_Target;

		[SerializeField]
		private string m_FieldPath;

		[SerializeField]
		private string m_TypeString;

		[SerializeField]
		private bool m_DoStatic;

		[SerializeField]
		private string m_StaticString;

		public string paramName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Object target
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string fieldPath
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string typeString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool doStatic
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string staticString
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public object GetValue()
		{
			return null;
		}
	}

	public const int kMaxParams = 10;

	[SerializeField]
	private List<FieldWithTarget> m_Fields;

	public List<FieldWithTarget> fields
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override int GetHashCode()
	{
		return 0;
	}
}

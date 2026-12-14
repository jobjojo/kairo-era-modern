using Uniject;

namespace UnityEngine.Purchasing;

internal class GooglePlayAndroidJavaStore : AndroidJavaStore
{
	private IUtil m_Util;

	public GooglePlayAndroidJavaStore(AndroidJavaObject store, IUtil util)
		: base(null)
	{
	}

	public override void Purchase(string productJSON, string developerPayload)
	{
	}
}

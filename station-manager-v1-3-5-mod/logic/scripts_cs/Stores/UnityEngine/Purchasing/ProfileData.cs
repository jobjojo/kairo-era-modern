using System.Collections.Generic;

namespace UnityEngine.Purchasing;

internal class ProfileData
{
	private static ProfileData ProfileInstance;

	public string AppId { get; internal set; }

	public string UserId { get; internal set; }

	public ulong SessionId { get; internal set; }

	public string Platform { get; internal set; }

	public int PlatformId { get; internal set; }

	public string SdkVer { get; internal set; }

	public string DeviceId { get; internal set; }

	public string BuildGUID { get; }

	public string IapVer { get; internal set; }

	public string AdsGamerId { get; internal set; }

	public int? AdsABGroup { get; internal set; }

	public string AdsGameId { get; internal set; }

	public int? StoreABGroup { get; internal set; }

	public string CatalogId { get; internal set; }

	public string MonetizationId { get; }

	public bool? StoreTestEnabled { get; }

	private ProfileData()
	{
	}

	internal Dictionary<string, object> GetProfileDict()
	{
		return null;
	}

	internal Dictionary<string, string> GetProfileIds()
	{
		return null;
	}

	internal static ProfileData Instance()
	{
		return null;
	}

	internal void SetGamerId(string gamerid)
	{
	}

	internal void SetGameId(string gameid)
	{
	}

	internal void SetABGroup(int? abgroup)
	{
	}

	internal void SetStoreABGroup(int? abgroup)
	{
	}

	internal void SetCatalogId(string storeid)
	{
	}
}

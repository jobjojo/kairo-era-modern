using System.Collections;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels;

public sealed class ChannelServices
{
	private static ArrayList registeredChannels;

	private static ArrayList delayedClientChannels;

	private static CrossContextChannel _crossContextSink;

	internal static string CrossContextUrl;

	private static IList oldStartModeTypes;

	internal static IMessageSink CreateClientChannelSinkChain(string url, object remoteChannelData, out string objectUri)
	{
		objectUri = null;
		return null;
	}

	internal static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, object[] channelDataArray, out string objectUri)
	{
		objectUri = null;
		return null;
	}

	[Obsolete]
	public static void RegisterChannel(IChannel chnl)
	{
	}

	public static void RegisterChannel(IChannel chnl, bool ensureSecurity)
	{
	}

	internal static void RegisterChannelConfig(ChannelData channel)
	{
	}

	private static object CreateProvider(ProviderData prov)
	{
		return null;
	}

	internal static object[] GetCurrentChannelInfo()
	{
		return null;
	}
}

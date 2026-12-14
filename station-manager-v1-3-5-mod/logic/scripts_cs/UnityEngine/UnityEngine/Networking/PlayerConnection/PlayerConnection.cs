using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine.Networking.PlayerConnection;

[Serializable]
public class PlayerConnection : ScriptableObject, IEditorPlayerConnection
{
	[SerializeField]
	private PlayerEditorConnectionEvents m_PlayerEditorConnectionEvents;

	[SerializeField]
	private List<int> m_connectedPlayers;

	private static PlayerConnection s_Instance;

	public static PlayerConnection instance => null;

	private static PlayerConnection CreateInstance()
	{
		return null;
	}

	[RequiredByNativeCode]
	private static void MessageCallbackInternal(IntPtr data, ulong size, ulong guid, string messageId)
	{
	}

	[RequiredByNativeCode]
	private static void ConnectedCallbackInternal(int playerId)
	{
	}

	[RequiredByNativeCode]
	private static void DisconnectedCallback(int playerId)
	{
	}
}

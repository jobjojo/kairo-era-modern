using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Firebase.Messaging;

internal sealed class FirebaseMessagingInternal
{
	internal class Listener : IDisposable
	{
		internal delegate bool MessageReceivedDelegate(IntPtr message);

		internal delegate void TokenReceivedDelegate(string token);

		private MessageReceivedDelegate messageReceivedDelegate;

		private TokenReceivedDelegate tokenReceivedDelegate;

		private FirebaseApp app;

		private static Listener listener;

		internal static Listener Create()
		{
			return null;
		}

		internal static void Destroy()
		{
		}

		private Listener()
		{
		}

		~Listener()
		{
		}

		public void Dispose()
		{
		}

		[MonoPInvokeCallback(typeof(MessageReceivedDelegate))]
		private static bool MessageReceivedDelegateMethod(IntPtr message)
		{
			return false;
		}

		[MonoPInvokeCallback(typeof(TokenReceivedDelegate))]
		private static void TokenReceivedDelegateMethod(string token)
		{
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static EventHandler<MessageReceivedEventArgs> MessageReceivedInternal;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private static EventHandler<TokenReceivedEventArgs> m_TokenReceivedInternal;

	private static Listener listener;

	internal static event EventHandler<TokenReceivedEventArgs> TokenReceivedInternal
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event EventHandler<TokenReceivedEventArgs> TokenReceived
	{
		add
		{
		}
		remove
		{
		}
	}

	internal static void CreateOrDestroyListener()
	{
	}

	static FirebaseMessagingInternal()
	{
	}

	public static void SetTokenRegistrationOnInitEnabled(bool enable)
	{
	}

	private static void SetListenerCallbacks(Listener.MessageReceivedDelegate messageCallback, Listener.TokenReceivedDelegate tokenCallback)
	{
	}

	private static void SetListenerCallbacksEnabled(bool message_callback_enabled, bool token_callback_enabled)
	{
	}

	private static void SendPendingEvents()
	{
	}
}

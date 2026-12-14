using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Scripting;

namespace Firebase.Unity;

[Preserve]
internal class UnitySynchronizationContext : SynchronizationContext
{
	private class SynchronizationContextBehavoir : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public SynchronizationContextBehavoir _003C_003E4__this;

			private Tuple<SendOrPostCallback, object> _003Centry_003E5__1;

			private Queue<Tuple<SendOrPostCallback, object>> _003C_003Es__2;

			private bool _003C_003Es__3;

			private Exception _003Ce_003E5__4;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CStart_003Ed__3(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private Queue<Tuple<SendOrPostCallback, object>> callbackQueue;

		public Queue<Tuple<SendOrPostCallback, object>> CallbackQueue => null;

		[IteratorStateMachine(typeof(_003CStart_003Ed__3))]
		[Preserve]
		private IEnumerator Start()
		{
			return null;
		}
	}

	private static UnitySynchronizationContext _instance;

	private Queue<Tuple<SendOrPostCallback, object>> queue;

	private SynchronizationContextBehavoir behavior;

	private int mainThreadId;

	private static Dictionary<int, ManualResetEvent> signalDictionary;

	private UnitySynchronizationContext(GameObject gameObject)
	{
	}

	public static void Create(GameObject gameObject)
	{
	}

	public static void Destroy()
	{
	}

	private ManualResetEvent GetThreadEvent()
	{
		return null;
	}

	public override void Post(SendOrPostCallback d, object state)
	{
	}

	public override void Send(SendOrPostCallback d, object state)
	{
	}
}

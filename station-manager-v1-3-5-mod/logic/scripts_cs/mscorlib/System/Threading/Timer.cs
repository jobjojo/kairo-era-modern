using System.Collections;

namespace System.Threading;

public sealed class Timer : MarshalByRefObject, IDisposable
{
	private sealed class TimerComparer : IComparer
	{
		public int Compare(object x, object y)
		{
			return 0;
		}
	}

	private sealed class Scheduler
	{
		private static Scheduler instance;

		private SortedList list;

		public static Scheduler Instance => null;

		private Scheduler()
		{
		}

		static Scheduler()
		{
		}

		public void Remove(Timer timer)
		{
		}

		public void Change(Timer timer, long new_next_run)
		{
		}

		private void Add(Timer timer)
		{
		}

		private int InternalRemove(Timer timer)
		{
			return 0;
		}

		private void SchedulerThread()
		{
		}

		private void ShrinkIfNeeded(ArrayList list, int initial)
		{
		}
	}

	private static Scheduler scheduler;

	private TimerCallback callback;

	private object state;

	private long due_time_ms;

	private long period_ms;

	private long next_run;

	private bool disposed;

	public bool Change(TimeSpan dueTime, TimeSpan period)
	{
		return false;
	}

	public void Dispose()
	{
	}

	private bool Change(long dueTime, long period, bool first)
	{
		return false;
	}
}

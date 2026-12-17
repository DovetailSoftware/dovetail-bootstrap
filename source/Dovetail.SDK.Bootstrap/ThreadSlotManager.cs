using System.Threading;

namespace Dovetail.SDK.Bootstrap
{
	public static class ThreadSlotManager
	{
		private static SemaphoreSlim _semaphore;
		private static int _semaphoreCount = 0;

		private static readonly ILogger Logger = new Log4NetLogger(typeof(ThreadSlotManager));

		public static int GetSemaphoreCurrentCount() => _semaphore.CurrentCount;

		public static void SetSemaphoreCount(int count)
		{
			_semaphoreCount = count;
			_semaphore = new SemaphoreSlim(_semaphoreCount);

			Logger.LogDebug($"Initialized ThreadSlotManager with {_semaphoreCount} slots.");
		}

		public static void GetSlot()
		{
			Logger.LogDebug($"Number of available slots: {_semaphore.CurrentCount}. About to acquire one.");
			_semaphore.Wait();
			Logger.LogDebug($"Thread slot acquired. Number of remaining available slots: {_semaphore.CurrentCount}.");
		}

		public static void Release()
		{
			_semaphore.Release();
			Logger.LogDebug($"Thread slot released. Number of available slots: {_semaphore.CurrentCount}.");
		}
	}
}

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace TaleWorlds.Library
{
	// Token: 0x0200009B RID: 155
	public static class TWParallel
	{
		// Token: 0x06000581 RID: 1409 RVA: 0x00013776 File Offset: 0x00011976
		public static void InitializeAndSetImplementation(IParallelDriver parallelDriver)
		{
			TWParallel._parallelDriver = parallelDriver;
			TWParallel._mainThreadId = TWParallel.GetMainThreadId();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00013788 File Offset: 0x00011988
		public static ParallelLoopResult ForEach<TSource>(IEnumerable<TSource> source, Action<TSource> body)
		{
			return Parallel.ForEach<TSource>(Partitioner.Create<TSource>(source), Common.ParallelOptions, body);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001379B File Offset: 0x0001199B
		[Obsolete("Please use For() not ForEach() for better Parallel Performance.", true)]
		public static void ForEach<TSource>(IList<TSource> source, Action<TSource> body)
		{
			Parallel.ForEach<TSource>(Partitioner.Create<TSource>(source), Common.ParallelOptions, body);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000137AF File Offset: 0x000119AF
		public static void For(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
		{
			if (toExclusive - fromInclusive < grainSize)
			{
				body(fromInclusive, toExclusive);
				return;
			}
			TWParallel._parallelDriver.For(fromInclusive, toExclusive, body, grainSize);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000137CE File Offset: 0x000119CE
		public static void ForWithoutRenderThread(int fromInclusive, int toExclusive, TWParallel.ParallelForAuxPredicate body, int grainSize = 16)
		{
			if (toExclusive - fromInclusive < grainSize)
			{
				body(fromInclusive, toExclusive);
				return;
			}
			TWParallel._parallelDriver.ForWithoutRenderThread(fromInclusive, toExclusive, body, grainSize);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x000137ED File Offset: 0x000119ED
		public static void ForWithoutRenderThreadDt(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize = 16)
		{
			if (toExclusive - fromInclusive < grainSize)
			{
				body(fromInclusive, toExclusive, deltaTime);
				return;
			}
			TWParallel._parallelDriver.ForWithoutRenderThreadDt(fromInclusive, toExclusive, deltaTime, body, grainSize);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00013810 File Offset: 0x00011A10
		public static void For(int fromInclusive, int toExclusive, float deltaTime, TWParallel.ParallelForWithDtAuxPredicate body, int grainSize = 16)
		{
			if (toExclusive - fromInclusive < grainSize)
			{
				body(fromInclusive, toExclusive, deltaTime);
				return;
			}
			TWParallel._parallelDriver.For(fromInclusive, toExclusive, deltaTime, body, grainSize);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00013833 File Offset: 0x00011A33
		[Conditional("_RGL_KEEP_ASSERTS")]
		public static void AssertIsMainThread()
		{
			TWParallel.GetCurrentThreadId();
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001383B File Offset: 0x00011A3B
		public static bool IsMainThread()
		{
			return TWParallel._mainThreadId == TWParallel.GetCurrentThreadId();
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00013849 File Offset: 0x00011A49
		private static ulong GetMainThreadId()
		{
			return TWParallel._parallelDriver.GetMainThreadId();
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00013855 File Offset: 0x00011A55
		internal static ulong GetCurrentThreadId()
		{
			return TWParallel._parallelDriver.GetCurrentThreadId();
		}

		// Token: 0x040001B1 RID: 433
		private static IParallelDriver _parallelDriver = new DefaultParallelDriver();

		// Token: 0x040001B2 RID: 434
		private static ulong _mainThreadId;

		// Token: 0x020000EC RID: 236
		// (Invoke) Token: 0x060007C0 RID: 1984
		public delegate void ParallelForAuxPredicate(int localStartIndex, int localEndIndex);

		// Token: 0x020000ED RID: 237
		// (Invoke) Token: 0x060007C4 RID: 1988
		public delegate void ParallelForWithDtAuxPredicate(int localStartIndex, int localEndIndex, float dt);
	}
}

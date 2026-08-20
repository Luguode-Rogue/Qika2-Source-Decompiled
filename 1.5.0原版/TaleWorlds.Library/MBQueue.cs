using System;
using System.Collections.Generic;

namespace TaleWorlds.Library
{
	// Token: 0x0200006C RID: 108
	public class MBQueue<T> : MBReadOnlyQueue<T>, IMBCollection
	{
		// Token: 0x060003D0 RID: 976 RVA: 0x0000DBCA File Offset: 0x0000BDCA
		public MBQueue()
		{
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0000DBD2 File Offset: 0x0000BDD2
		public MBQueue(int capacity) : base(capacity)
		{
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000DBDB File Offset: 0x0000BDDB
		public MBQueue(Queue<T> queue) : base(queue)
		{
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
		public MBQueue(IEnumerable<T> collection) : base(collection)
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000DBF0 File Offset: 0x0000BDF0
		public bool Remove(T item)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			int count = base.Count;
			bool flag = false;
			for (int i = 0; i < count; i++)
			{
				T t = base.Dequeue();
				if (!flag && @default.Equals(t, item))
				{
					flag = true;
				}
				else
				{
					base.Enqueue(t);
				}
			}
			return flag;
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0000DC3B File Offset: 0x0000BE3B
		void IMBCollection.Clear()
		{
			base.Clear();
		}
	}
}

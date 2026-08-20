using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000066 RID: 102
	public class MBList2D<T> : IMBCollection
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000BB3A File Offset: 0x00009D3A
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000BB42 File Offset: 0x00009D42
		public int Count1 { get; private set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000BB4B File Offset: 0x00009D4B
		// (set) Token: 0x06000327 RID: 807 RVA: 0x0000BB53 File Offset: 0x00009D53
		public int Count2 { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000BB5C File Offset: 0x00009D5C
		private int Capacity
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000BB66 File Offset: 0x00009D66
		public MBList2D(int count1, int count2)
		{
			this._data = new T[count1 * count2];
			this.Count1 = count1;
			this.Count2 = count2;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000BB8A File Offset: 0x00009D8A
		public T[] RawArray
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x1700004E RID: 78
		public T this[int index1, int index2]
		{
			get
			{
				return this._data[index1 * this.Count2 + index2];
			}
			set
			{
				this._data[index1 * this.Count2 + index2] = value;
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000BBC4 File Offset: 0x00009DC4
		public bool Contains(T item)
		{
			for (int i = 0; i < this.Count1; i++)
			{
				for (int j = 0; j < this.Count2; j++)
				{
					if (this._data[i * this.Count2 + j].Equals(item))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000BC20 File Offset: 0x00009E20
		public void Clear()
		{
			for (int i = 0; i < this.Count1 * this.Count2; i++)
			{
				this._data[i] = default(T);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000BC5C File Offset: 0x00009E5C
		public void ResetWithNewCount(int newCount1, int newCount2)
		{
			if (this.Count1 == newCount1 && this.Count2 == newCount2)
			{
				this.Clear();
				return;
			}
			this.Count1 = newCount1;
			this.Count2 = newCount2;
			if (this.Capacity < newCount1 * newCount2)
			{
				this._data = new T[MathF.Max(this.Capacity * 2, newCount1 * newCount2)];
				return;
			}
			this.Clear();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000BCC0 File Offset: 0x00009EC0
		public void CopyRowTo(int sourceIndex1, int sourceIndex2, MBList2D<T> destination, int destinationIndex1, int destinationIndex2, int copyCount)
		{
			for (int i = 0; i < copyCount; i++)
			{
				destination[destinationIndex1, destinationIndex2 + i] = this[sourceIndex1, sourceIndex2 + i];
			}
		}

		// Token: 0x0400012C RID: 300
		private T[] _data;
	}
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace TaleWorlds.Library
{
	// Token: 0x02000067 RID: 103
	public class MBArrayList<T> : IMBCollection, ICollection, IEnumerable, IEnumerable<T>
	{
		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000331 RID: 817 RVA: 0x0000BCF0 File Offset: 0x00009EF0
		// (set) Token: 0x06000332 RID: 818 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		public int Count { get; private set; }

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000333 RID: 819 RVA: 0x0000BD01 File Offset: 0x00009F01
		public int Capacity
		{
			get
			{
				return this._data.Length;
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000BD0B File Offset: 0x00009F0B
		public MBArrayList()
		{
			this._data = new T[1];
			this.Count = 0;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000BD26 File Offset: 0x00009F26
		public MBArrayList(List<T> list)
		{
			this._data = list.ToArray();
			this.Count = this._data.Length;
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000BD48 File Offset: 0x00009F48
		public MBArrayList(IEnumerable<T> list)
		{
			this._data = list.ToArray<T>();
			this.Count = this._data.Length;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000BD6A File Offset: 0x00009F6A
		public T[] RawArray
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000338 RID: 824 RVA: 0x0000BD72 File Offset: 0x00009F72
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000339 RID: 825 RVA: 0x0000BD75 File Offset: 0x00009F75
		public object SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000054 RID: 84
		public T this[int index]
		{
			get
			{
				return this._data[index];
			}
			set
			{
				this._data[index] = value;
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000BD98 File Offset: 0x00009F98
		public int IndexOf(T item)
		{
			int result = -1;
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.Count; i++)
			{
				if (@default.Equals(this._data[i], item))
				{
					result = i;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		public bool Contains(T item)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.Count; i++)
			{
				if (@default.Equals(this._data[i], item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000BE14 File Offset: 0x0000A014
		public IEnumerator<T> GetEnumerator()
		{
			int num;
			for (int i = 0; i < this.Count; i = num + 1)
			{
				yield return this._data[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000BE23 File Offset: 0x0000A023
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000BE2C File Offset: 0x0000A02C
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this._data[i] = default(T);
			}
			this.Count = 0;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000BE68 File Offset: 0x0000A068
		private void EnsureCapacity(int newMinimumCapacity)
		{
			if (newMinimumCapacity > this.Capacity)
			{
				T[] array = new T[MathF.Max(this.Capacity * 2, newMinimumCapacity)];
				this.CopyTo(array, 0);
				this._data = array;
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		public void Add(T item)
		{
			this.EnsureCapacity(this.Count + 1);
			this._data[this.Count] = item;
			int count = this.Count;
			this.Count = count + 1;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000BEE4 File Offset: 0x0000A0E4
		public void AddRange(IEnumerable<T> list)
		{
			foreach (T t in list)
			{
				this.EnsureCapacity(this.Count + 1);
				this._data[this.Count] = t;
				int count = this.Count;
				this.Count = count + 1;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000BF58 File Offset: 0x0000A158
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num >= 0)
			{
				for (int i = num; i < this.Count - 1; i++)
				{
					this._data[num] = this._data[num + 1];
				}
				int count = this.Count;
				this.Count = count - 1;
				this._data[this.Count] = default(T);
				return true;
			}
			return false;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000BFCC File Offset: 0x0000A1CC
		public void CopyTo(Array array, int index)
		{
			T[] array2;
			if ((array2 = (array as T[])) != null)
			{
				for (int i = 0; i < this.Count; i++)
				{
					array2[i + index] = this._data[i];
				}
				return;
			}
			array.GetType().GetElementType();
			object[] array3 = array as object[];
			try
			{
				for (int j = 0; j < this.Count; j++)
				{
					array3[index++] = this._data[j];
				}
			}
			catch (ArrayTypeMismatchException)
			{
				Debug.FailedAssert("Invalid array type", "C:\\BuildAgent\\work\\mb3\\TaleWorlds.Shared\\Source\\Base\\TaleWorlds.Library\\MBArrayList.cs", "CopyTo", 210);
			}
		}

		// Token: 0x0400012F RID: 303
		private T[] _data;
	}
}

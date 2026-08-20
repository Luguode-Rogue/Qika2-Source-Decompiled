using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000061 RID: 97
	[Serializable]
	public struct ManagedArray
	{
		// Token: 0x060002BE RID: 702 RVA: 0x00008708 File Offset: 0x00006908
		public ManagedArray(IntPtr array, int length)
		{
			this.Array = array;
			this.Length = length;
		}

		// Token: 0x04000121 RID: 289
		internal IntPtr Array;

		// Token: 0x04000122 RID: 290
		internal int Length;
	}
}

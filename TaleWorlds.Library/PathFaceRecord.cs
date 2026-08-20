using System;

namespace TaleWorlds.Library
{
	// Token: 0x02000079 RID: 121
	public struct PathFaceRecord
	{
		// Token: 0x06000456 RID: 1110 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
		public PathFaceRecord(int index, int groupIndex, int islandIndex)
		{
			this.FaceIndex = index;
			this.FaceGroupIndex = groupIndex;
			this.FaceIslandIndex = islandIndex;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0000F6DB File Offset: 0x0000D8DB
		public bool IsValid()
		{
			return this.FaceIndex != -1;
		}

		// Token: 0x04000155 RID: 341
		public int FaceIndex;

		// Token: 0x04000156 RID: 342
		public int FaceGroupIndex;

		// Token: 0x04000157 RID: 343
		public int FaceIslandIndex;

		// Token: 0x04000158 RID: 344
		public static readonly PathFaceRecord NullFaceRecord = new PathFaceRecord(-1, -1, -1);
	}
}

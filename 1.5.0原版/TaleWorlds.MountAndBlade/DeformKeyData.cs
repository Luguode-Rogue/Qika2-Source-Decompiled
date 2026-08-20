using System;
using System.Runtime.InteropServices;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C1 RID: 449
	[EngineStruct("Deform_Key_Data", false, null)]
	public struct DeformKeyData
	{
		// Token: 0x0400088B RID: 2187
		public int GroupId;

		// Token: 0x0400088C RID: 2188
		public int KeyTimePoint;

		// Token: 0x0400088D RID: 2189
		public float KeyMin;

		// Token: 0x0400088E RID: 2190
		public float KeyMax;

		// Token: 0x0400088F RID: 2191
		public float Value;

		// Token: 0x04000890 RID: 2192
		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 512)]
		public string Id;
	}
}

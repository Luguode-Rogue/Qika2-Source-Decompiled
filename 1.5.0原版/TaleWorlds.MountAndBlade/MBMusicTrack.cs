using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D8 RID: 472
	public struct MBMusicTrack
	{
		// Token: 0x06001C4D RID: 7245 RVA: 0x00061AA4 File Offset: 0x0005FCA4
		public MBMusicTrack(MBMusicTrack obj)
		{
			this.index = obj.index;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00061AB2 File Offset: 0x0005FCB2
		internal MBMusicTrack(int i)
		{
			this.index = i;
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001C4F RID: 7247 RVA: 0x00061ABB File Offset: 0x0005FCBB
		private bool IsValid
		{
			get
			{
				return this.index >= 0;
			}
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00061AC9 File Offset: 0x0005FCC9
		public bool Equals(MBMusicTrack obj)
		{
			return this.index == obj.index;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00061AD9 File Offset: 0x0005FCD9
		public override int GetHashCode()
		{
			return this.index;
		}

		// Token: 0x04000988 RID: 2440
		private int index;
	}
}

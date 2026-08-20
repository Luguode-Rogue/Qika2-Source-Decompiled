using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001DF RID: 479
	public struct MBSoundTrack
	{
		// Token: 0x06001C69 RID: 7273 RVA: 0x00061D21 File Offset: 0x0005FF21
		internal MBSoundTrack(int i)
		{
			this.index = i;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00061D2A File Offset: 0x0005FF2A
		public bool Equals(MBSoundTrack a)
		{
			return this.index == a.index;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x00061D3A File Offset: 0x0005FF3A
		public override int GetHashCode()
		{
			return this.index;
		}

		// Token: 0x040009A0 RID: 2464
		private int index;
	}
}

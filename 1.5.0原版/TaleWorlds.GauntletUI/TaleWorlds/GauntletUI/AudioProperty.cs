using System;

namespace TaleWorlds.GauntletUI
{
	// Token: 0x02000030 RID: 48
	public class AudioProperty
	{
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000355 RID: 853 RVA: 0x0000EFBC File Offset: 0x0000D1BC
		// (set) Token: 0x06000356 RID: 854 RVA: 0x0000EFC4 File Offset: 0x0000D1C4
		[Editor(false)]
		public string AudioName { get; set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000EFCD File Offset: 0x0000D1CD
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000EFD5 File Offset: 0x0000D1D5
		[Editor(false)]
		public bool Delay { get; set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000EFDE File Offset: 0x0000D1DE
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000EFE6 File Offset: 0x0000D1E6
		[Editor(false)]
		public float DelaySeconds { get; set; }

		// Token: 0x0600035B RID: 859 RVA: 0x0000EFEF File Offset: 0x0000D1EF
		public void FillFrom(AudioProperty audioProperty)
		{
			this.AudioName = audioProperty.AudioName;
			this.Delay = audioProperty.Delay;
			this.DelaySeconds = audioProperty.DelaySeconds;
		}
	}
}

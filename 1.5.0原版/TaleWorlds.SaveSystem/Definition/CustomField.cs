using System;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200006D RID: 109
	public class CustomField
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00011454 File Offset: 0x0000F654
		// (set) Token: 0x060003BB RID: 955 RVA: 0x0001145C File Offset: 0x0000F65C
		public string Name { get; private set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00011465 File Offset: 0x0000F665
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0001146D File Offset: 0x0000F66D
		public short SaveId { get; private set; }

		// Token: 0x060003BE RID: 958 RVA: 0x00011476 File Offset: 0x0000F676
		public CustomField(string name, short saveId)
		{
			this.Name = name;
			this.SaveId = saveId;
		}
	}
}

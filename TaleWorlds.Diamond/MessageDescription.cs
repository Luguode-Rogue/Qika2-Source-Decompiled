using System;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000020 RID: 32
	public class MessageDescription : Attribute
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00002D3B File Offset: 0x00000F3B
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00002D43 File Offset: 0x00000F43
		public string To { get; private set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00002D4C File Offset: 0x00000F4C
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00002D54 File Offset: 0x00000F54
		public string From { get; private set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00002D5D File Offset: 0x00000F5D
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00002D65 File Offset: 0x00000F65
		public bool EndSessionOnFail { get; private set; }

		// Token: 0x060000AD RID: 173 RVA: 0x00002D6E File Offset: 0x00000F6E
		public MessageDescription(string from, string to, bool endSessionOnFail = true)
		{
			this.From = from;
			this.To = to;
			this.EndSessionOnFail = endSessionOnFail;
		}
	}
}

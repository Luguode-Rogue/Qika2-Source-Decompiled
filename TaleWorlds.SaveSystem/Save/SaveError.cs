using System;

namespace TaleWorlds.SaveSystem.Save
{
	// Token: 0x0200002F RID: 47
	public class SaveError
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000A7C5 File Offset: 0x000089C5
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000A7CD File Offset: 0x000089CD
		public string Message { get; private set; }

		// Token: 0x060001F2 RID: 498 RVA: 0x0000A7D6 File Offset: 0x000089D6
		internal SaveError(string message)
		{
			this.Message = message;
		}
	}
}

using System;

namespace TaleWorlds.SaveSystem.Load
{
	// Token: 0x0200003B RID: 59
	public class LoadError
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000C32D File Offset: 0x0000A52D
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000C335 File Offset: 0x0000A535
		public string Message { get; private set; }

		// Token: 0x06000257 RID: 599 RVA: 0x0000C33E File Offset: 0x0000A53E
		internal LoadError(string message)
		{
			this.Message = message;
		}
	}
}

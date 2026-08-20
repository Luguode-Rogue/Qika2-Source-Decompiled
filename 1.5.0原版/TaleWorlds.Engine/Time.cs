using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000095 RID: 149
	public static class Time
	{
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x0000EF7C File Offset: 0x0000D17C
		public static float ApplicationTime
		{
			get
			{
				return EngineApplicationInterface.ITime.GetApplicationTime();
			}
		}
	}
}

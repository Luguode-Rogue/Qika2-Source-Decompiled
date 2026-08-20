using System;

namespace TaleWorlds.Engine.Options
{
	// Token: 0x020000A7 RID: 167
	public struct SelectionData
	{
		// Token: 0x06000F5C RID: 3932 RVA: 0x0001222E File Offset: 0x0001042E
		public SelectionData(bool isLocalizationId, string data)
		{
			this.IsLocalizationId = isLocalizationId;
			this.Data = data;
		}

		// Token: 0x0400021B RID: 539
		public bool IsLocalizationId;

		// Token: 0x0400021C RID: 540
		public string Data;
	}
}

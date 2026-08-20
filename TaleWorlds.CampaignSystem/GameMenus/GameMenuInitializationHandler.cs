using System;

namespace TaleWorlds.CampaignSystem.GameMenus
{
	// Token: 0x020000ED RID: 237
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class GameMenuInitializationHandler : Attribute
	{
		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x0006504D File Offset: 0x0006324D
		// (set) Token: 0x0600160E RID: 5646 RVA: 0x00065055 File Offset: 0x00063255
		public string MenuId { get; private set; }

		// Token: 0x0600160F RID: 5647 RVA: 0x0006505E File Offset: 0x0006325E
		public GameMenuInitializationHandler(string menuId)
		{
			this.MenuId = menuId;
		}
	}
}

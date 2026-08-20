using System;

namespace TaleWorlds.CampaignSystem.GameMenus
{
	// Token: 0x020000EC RID: 236
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class GameMenuEventHandler : Attribute
	{
		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001606 RID: 5638 RVA: 0x00064FFD File Offset: 0x000631FD
		// (set) Token: 0x06001607 RID: 5639 RVA: 0x00065005 File Offset: 0x00063205
		public string MenuId { get; private set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001608 RID: 5640 RVA: 0x0006500E File Offset: 0x0006320E
		// (set) Token: 0x06001609 RID: 5641 RVA: 0x00065016 File Offset: 0x00063216
		public string MenuOptionId { get; private set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x0600160A RID: 5642 RVA: 0x0006501F File Offset: 0x0006321F
		// (set) Token: 0x0600160B RID: 5643 RVA: 0x00065027 File Offset: 0x00063227
		public GameMenuEventHandler.EventType Type { get; private set; }

		// Token: 0x0600160C RID: 5644 RVA: 0x00065030 File Offset: 0x00063230
		public GameMenuEventHandler(string menuId, string menuOptionId, GameMenuEventHandler.EventType type)
		{
			this.MenuId = menuId;
			this.MenuOptionId = menuOptionId;
			this.Type = type;
		}

		// Token: 0x02000590 RID: 1424
		public enum EventType
		{
			// Token: 0x04001826 RID: 6182
			OnCondition,
			// Token: 0x04001827 RID: 6183
			OnConsequence
		}
	}
}

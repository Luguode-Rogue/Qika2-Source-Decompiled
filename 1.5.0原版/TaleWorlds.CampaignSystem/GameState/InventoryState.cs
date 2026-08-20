using System;
using Helpers;
using TaleWorlds.CampaignSystem.Inventory;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003AC RID: 940
	public class InventoryState : PlayerGameState
	{
		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x060036D7 RID: 14039 RVA: 0x000DF111 File Offset: 0x000DD311
		public override bool IsMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x000DF114 File Offset: 0x000DD314
		// (set) Token: 0x060036D9 RID: 14041 RVA: 0x000DF11C File Offset: 0x000DD31C
		public InventoryLogic InventoryLogic { get; set; }

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060036DA RID: 14042 RVA: 0x000DF125 File Offset: 0x000DD325
		// (set) Token: 0x060036DB RID: 14043 RVA: 0x000DF12D File Offset: 0x000DD32D
		public InventoryScreenHelper.InventoryMode InventoryMode { get; set; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x000DF136 File Offset: 0x000DD336
		// (set) Token: 0x060036DD RID: 14045 RVA: 0x000DF13E File Offset: 0x000DD33E
		public Action DoneLogicExtrasDelegate { get; set; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060036DE RID: 14046 RVA: 0x000DF147 File Offset: 0x000DD347
		// (set) Token: 0x060036DF RID: 14047 RVA: 0x000DF14F File Offset: 0x000DD34F
		public IInventoryStateHandler Handler { get; set; }
	}
}

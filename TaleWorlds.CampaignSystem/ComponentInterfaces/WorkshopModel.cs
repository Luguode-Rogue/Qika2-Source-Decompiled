using System;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001F8 RID: 504
	public abstract class WorkshopModel : MBGameModel<WorkshopModel>
	{
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001FCA RID: 8138
		public abstract int DaysForPlayerSaveWorkshopFromBankruptcy { get; }

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001FCB RID: 8139
		public abstract int CapitalLowLimit { get; }

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001FCC RID: 8140
		public abstract int InitialCapital { get; }

		// Token: 0x06001FCD RID: 8141
		public abstract int GetMaxWorkshopCountForClanTier(int tier);

		// Token: 0x06001FCE RID: 8142
		public abstract int GetCostForPlayer(Workshop workshop);

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001FCF RID: 8143
		public abstract int DailyExpense { get; }

		// Token: 0x06001FD0 RID: 8144
		public abstract int GetCostForNotable(Workshop workshop);

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001FD1 RID: 8145
		public abstract int WarehouseCapacity { get; }

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001FD2 RID: 8146
		public abstract int DefaultWorkshopCountInSettlement { get; }

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001FD3 RID: 8147
		public abstract int MaximumWorkshopsPlayerCanHave { get; }

		// Token: 0x06001FD4 RID: 8148
		public abstract Hero GetNotableOwnerForWorkshop(Workshop workshop);

		// Token: 0x06001FD5 RID: 8149
		public abstract ExplainedNumber GetEffectiveConversionSpeedOfProduction(Workshop workshop, float speed, bool includeDescriptions);

		// Token: 0x06001FD6 RID: 8150
		public abstract int GetConvertProductionCost(WorkshopType workshopType);

		// Token: 0x06001FD7 RID: 8151
		public abstract bool CanPlayerSellWorkshop(Workshop workshop, out TextObject explanation);

		// Token: 0x06001FD8 RID: 8152
		public abstract float GetTradeXpPerWarehouseProduction(EquipmentElement production);
	}
}

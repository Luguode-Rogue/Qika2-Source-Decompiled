using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.ClanManagement.ClanFinance
{
	// Token: 0x02000139 RID: 313
	public class ClanFinanceMercenaryItemVM : ClanFinanceIncomeItemBaseVM
	{
		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x0006BBFF File Offset: 0x00069DFF
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x0006BC07 File Offset: 0x00069E07
		public Clan Clan { get; private set; }

		// Token: 0x06001DD5 RID: 7637 RVA: 0x0006BC10 File Offset: 0x00069E10
		public ClanFinanceMercenaryItemVM(Action<ClanFinanceIncomeItemBaseVM> onSelection, Action onRefresh) : base(onSelection, onRefresh)
		{
			base.IncomeTypeAsEnum = IncomeTypes.MercenaryService;
			this.Clan = Clan.PlayerClan;
			if (this.Clan.IsUnderMercenaryService)
			{
				base.Name = GameTexts.FindText("str_mercenary_service", null).ToString();
				base.Income = (int)(this.Clan.Influence * (float)this.Clan.MercenaryAwardMultiplier);
				base.Visual = new BannerImageIdentifierVM(this.Clan.Banner, false);
				base.IncomeValueText = base.DetermineIncomeText(base.Income);
			}
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x0006BCA2 File Offset: 0x00069EA2
		protected override void PopulateStatsList()
		{
			base.ItemProperties.Add(new SelectableItemPropertyVM("TEST", "TEST", false, null));
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x0006BCC0 File Offset: 0x00069EC0
		protected override void PopulateActionList()
		{
		}
	}
}

using System;
using TaleWorlds.CampaignSystem.BarterSystem;
using TaleWorlds.CampaignSystem.BarterSystem.Barterables;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.BarterBehaviors
{
	// Token: 0x02000489 RID: 1161
	public class GoldBarterBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004B00 RID: 19200 RVA: 0x0017A3C8 File Offset: 0x001785C8
		public override void RegisterEvents()
		{
			CampaignEvents.BarterablesRequested.AddNonSerializedListener(this, new Action<BarterData>(this.CheckForBarters));
		}

		// Token: 0x06004B01 RID: 19201 RVA: 0x0017A3E1 File Offset: 0x001785E1
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004B02 RID: 19202 RVA: 0x0017A3E4 File Offset: 0x001785E4
		public void CheckForBarters(BarterData args)
		{
			if ((args.OffererHero != null && args.OtherHero != null && args.OffererHero.Clan != args.OtherHero.Clan) || (args.OffererHero == null && args.OffererParty != null) || (args.OtherHero == null && args.OtherParty != null))
			{
				int val = (args.OffererHero != null) ? args.OffererHero.Gold : args.OffererParty.MobileParty.PartyTradeGold;
				int val2 = (args.OtherHero != null) ? args.OtherHero.Gold : args.OtherParty.MobileParty.PartyTradeGold;
				Barterable barterable = new GoldBarterable(args.OffererHero, args.OtherHero, args.OffererParty, args.OtherParty, val);
				args.AddBarterable<GoldBarterGroup>(barterable, false);
				Barterable barterable2 = new GoldBarterable(args.OtherHero, args.OffererHero, args.OtherParty, args.OffererParty, val2);
				args.AddBarterable<GoldBarterGroup>(barterable2, false);
			}
		}
	}
}

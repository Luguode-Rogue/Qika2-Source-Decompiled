using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.BarterSystem.Barterables
{
	// Token: 0x020004AA RID: 1194
	public class NoAttackBarterable : Barterable
	{
		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06004C57 RID: 19543 RVA: 0x00182CDF File Offset: 0x00180EDF
		public override string StringID
		{
			get
			{
				return "no_attack_barterable";
			}
		}

		// Token: 0x06004C58 RID: 19544 RVA: 0x00182CE6 File Offset: 0x00180EE6
		public NoAttackBarterable(Hero originalOwner, Hero otherHero, PartyBase ownerParty, PartyBase otherParty, CampaignTime duration) : base(originalOwner, ownerParty)
		{
			this._otherFaction = otherParty.MapFaction;
			this._duration = duration;
			this._otherHero = otherHero;
			this._otherParty = otherParty;
		}

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x00182D14 File Offset: 0x00180F14
		public override TextObject Name
		{
			get
			{
				TextObject textObject = new TextObject("{=Y3lGJT8H}{PARTY} won't attack {FACTION} for {DURATION} {?DURATION>1}days{?}day{\\?}.", null);
				textObject.SetTextVariable("PARTY", base.OriginalParty.Name);
				textObject.SetTextVariable("FACTION", this._otherFaction.Name);
				textObject.SetTextVariable("DURATION", this._duration.ToDays.ToString());
				return textObject;
			}
		}

		// Token: 0x06004C5A RID: 19546 RVA: 0x00182D7C File Offset: 0x00180F7C
		public override void Apply()
		{
			if (base.OriginalParty == MobileParty.MainParty.Party)
			{
				if (this._otherFaction.NotAttackableByPlayerUntilTime.IsPast)
				{
					this._otherFaction.NotAttackableByPlayerUntilTime = CampaignTime.Now;
				}
				this._otherFaction.NotAttackableByPlayerUntilTime += this._duration;
			}
		}

		// Token: 0x06004C5B RID: 19547 RVA: 0x00182DDC File Offset: 0x00180FDC
		public override int GetUnitValueForFaction(IFaction faction)
		{
			int result = 0;
			float militaryValueOfParty = Campaign.Current.Models.ValuationModel.GetMilitaryValueOfParty(base.OriginalParty.MobileParty);
			if (faction.MapFaction == this._otherFaction.MapFaction && faction.MapFaction.IsAtWarWith(base.OriginalParty.MapFaction))
			{
				result = (int)(militaryValueOfParty * 0.1f);
			}
			else if (faction.MapFaction == base.OriginalParty.MapFaction)
			{
				result = -(int)(militaryValueOfParty * 0.1f);
			}
			return result;
		}

		// Token: 0x06004C5C RID: 19548 RVA: 0x00182E5F File Offset: 0x0018105F
		public override ImageIdentifier GetVisualIdentifier()
		{
			return null;
		}

		// Token: 0x04001530 RID: 5424
		private readonly IFaction _otherFaction;

		// Token: 0x04001531 RID: 5425
		private readonly CampaignTime _duration;

		// Token: 0x04001532 RID: 5426
		private readonly Hero _otherHero;

		// Token: 0x04001533 RID: 5427
		private readonly PartyBase _otherParty;
	}
}

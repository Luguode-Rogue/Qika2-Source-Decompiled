using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000143 RID: 323
	public class NavalFerryModel : FerryModel
	{
		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060015C0 RID: 5568 RVA: 0x00098962 File Offset: 0x00096B62
		public override int MaximumFerryCapacityForPassengers
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00098968 File Offset: 0x00096B68
		public override ExplainedNumber GetFerryCost(Settlement departureVillage, bool includeReason = false)
		{
			ExplainedNumber result = new ExplainedNumber(1000f, includeReason, null);
			if (departureVillage.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction))
			{
				result.AddFactor(1f, new TextObject("{=qZvPOkb4}Departing from enemy village.", null));
			}
			if (departureVillage.FerryTarget.MapFaction.IsAtWarWith(Clan.PlayerClan.MapFaction))
			{
				result.AddFactor(1f, new TextObject("{=gROUTRVu}Arriving at enemy village.", null));
			}
			float num = (float)(MobileParty.MainParty.MemberRoster.TotalManCount + MobileParty.MainParty.PrisonRoster.TotalManCount);
			int maximumFerryCapacityForPassengers = Campaign.Current.Models.FerryModel.MaximumFerryCapacityForPassengers;
			float value = num / (float)maximumFerryCapacityForPassengers;
			result.AddFactor(value, new TextObject("{=wwS4BHsv}Number of passenger affect.", null));
			return result;
		}
	}
}

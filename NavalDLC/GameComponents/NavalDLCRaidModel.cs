using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000130 RID: 304
	public class NavalDLCRaidModel : RaidModel
	{
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x0009584D File Offset: 0x00093A4D
		public override int GoldRewardForEachLostHearth
		{
			get
			{
				return base.BaseModel.GoldRewardForEachLostHearth;
			}
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0009585C File Offset: 0x00093A5C
		public override ExplainedNumber CalculateHitDamage(MapEventSide attackerSide, float settlementHitPoints)
		{
			ExplainedNumber result = base.BaseModel.CalculateHitDamage(attackerSide, settlementHitPoints);
			int num = 0;
			foreach (MapEventParty mapEventParty in attackerSide.Parties)
			{
				num += mapEventParty.Party.MemberRoster.TotalManCount;
			}
			if (num > 0)
			{
				foreach (MapEventParty mapEventParty2 in attackerSide.Parties)
				{
					PartyBase party = mapEventParty2.Party;
					int totalManCount = party.MemberRoster.TotalManCount;
					if (totalManCount > 0)
					{
						float num2 = (float)totalManCount / (float)num;
						if (PartyBaseHelper.HasFeat(party, NavalCulturalFeats.NordHostileActionSpeedFeat))
						{
							result.AddFactor(NavalCulturalFeats.NordHostileActionSpeedFeat.EffectBonus * num2, null);
						}
						if (party.MobileParty != null && party.MobileParty.IsCurrentlyAtSea)
						{
							ExplainedNumber explainedNumber = new ExplainedNumber(0f, false, null);
							PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.Forceful, party.MobileParty, false, ref explainedNumber);
							if (explainedNumber.ResultNumber != 0f)
							{
								result.AddFactor(explainedNumber.ResultNumber * num2, null);
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x000959B8 File Offset: 0x00093BB8
		public override float GetRaidLootMultiplier(PartyBase receivingParty)
		{
			float num = base.BaseModel.GetRaidLootMultiplier(receivingParty);
			if (receivingParty != null && receivingParty.IsMobile && receivingParty.MobileParty.IsCurrentlyAtSea)
			{
				num += NavalPerks.Mariner.BruteForce.PrimaryBonus;
			}
			return num;
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x000959F8 File Offset: 0x00093BF8
		public override MBReadOnlyList<ValueTuple<ItemObject, float>> GetCommonLootItemScores()
		{
			return base.BaseModel.GetCommonLootItemScores();
		}
	}
}

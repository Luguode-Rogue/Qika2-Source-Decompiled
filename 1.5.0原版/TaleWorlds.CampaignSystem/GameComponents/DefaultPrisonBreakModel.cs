using System;
using Helpers;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000149 RID: 329
	public class DefaultPrisonBreakModel : PrisonBreakModel
	{
		// Token: 0x06001A34 RID: 6708 RVA: 0x00084048 File Offset: 0x00082248
		public override int GetNumberOfGuardsToSpawn(Settlement settlement)
		{
			int num = (int)Math.Ceiling((double)(2f + settlement.Town.Security / 30f));
			int num2 = settlement.Town.GetWallLevel() - 1;
			return num + num2;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00084084 File Offset: 0x00082284
		public override bool CanPlayerStagePrisonBreak(Settlement settlement)
		{
			bool result = false;
			if (settlement.IsFortification)
			{
				MobileParty garrisonParty = settlement.Town.GarrisonParty;
				bool flag = (garrisonParty != null && garrisonParty.PrisonRoster.TotalHeroes > 0) || settlement.Party.PrisonRoster.TotalHeroes > 0;
				result = (settlement.MapFaction != Clan.PlayerClan.MapFaction && !DiplomacyHelper.IsSameFactionAndNotEliminated(settlement.MapFaction, Clan.PlayerClan.MapFaction) && flag);
			}
			return result;
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x00084104 File Offset: 0x00082304
		public override int GetPrisonBreakStartCost(Hero prisonerHero)
		{
			int num = MathF.Ceiling((float)Campaign.Current.Models.RansomValueCalculationModel.PrisonerRansomValue(prisonerHero.CharacterObject, null) / 2000f * prisonerHero.CurrentSettlement.Town.Security * 40f - (float)(Hero.MainHero.GetSkillValue(DefaultSkills.Roguery) * 10));
			num = ((num < 100) ? 0 : (num / 100 * 100));
			return num + 1000;
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x0008417B File Offset: 0x0008237B
		public override int GetRelationRewardOnPrisonBreak(Hero prisonerHero)
		{
			return 15;
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x0008417F File Offset: 0x0008237F
		public override float GetRogueryRewardOnPrisonBreak(Hero prisonerHero, bool isSuccess)
		{
			return (float)(isSuccess ? MBRandom.RandomInt(2000, 4500) : MBRandom.RandomInt(500, 1000));
		}

		// Token: 0x040008AE RID: 2222
		private const int BasePrisonBreakCost = 1000;
	}
}

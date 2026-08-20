using System;
using Helpers;
using NavalDLC.CharacterDevelopment;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000119 RID: 281
	public class NavalDLCCombatXpModel : CombatXpModel
	{
		// Token: 0x06001438 RID: 5176 RVA: 0x000918C8 File Offset: 0x0008FAC8
		public override SkillObject GetSkillForWeapon(WeaponComponentData weapon, bool isSiegeEngineHit)
		{
			return base.BaseModel.GetSkillForWeapon(weapon, isSiegeEngineHit);
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x000918D8 File Offset: 0x0008FAD8
		public override ExplainedNumber GetXpFromHit(CharacterObject attackerTroop, CharacterObject captain, CharacterObject attackedTroop, PartyBase attackerParty, int damage, bool isFatal, CombatXpModel.MissionTypeEnum missionType)
		{
			ExplainedNumber xpFromHit = base.BaseModel.GetXpFromHit(attackerTroop, captain, attackedTroop, attackerParty, damage, isFatal, missionType);
			if (((attackerParty != null) ? attackerParty.MapEvent : null) != null)
			{
				if (attackerParty.MapEvent.IsNavalMapEvent)
				{
					if (!attackerTroop.IsHero)
					{
						xpFromHit.AddFactor(0.5f, null);
					}
					else if (attackerTroop.HeroObject.CompanionOf != null && attackerParty.IsMobile)
					{
						PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.NavalFightingTraining, attackerParty.MobileParty, true, ref xpFromHit);
					}
				}
				Hero leaderHero = attackerParty.LeaderHero;
				bool flag;
				if (leaderHero == null)
				{
					flag = (null != null);
				}
				else
				{
					Clan clan = leaderHero.Clan;
					flag = (((clan != null) ? clan.Kingdom : null) != null);
				}
				if (flag && attackerParty.LeaderHero.Clan.Kingdom.HasPolicy(NavalPolicies.FraternalFleetDoctrine))
				{
					xpFromHit.AddFactor(-0.15f, NavalPolicies.FraternalFleetDoctrine.Name);
				}
			}
			return xpFromHit;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x000919B4 File Offset: 0x0008FBB4
		public override float GetXpMultiplierFromShotDifficulty(float shotDifficulty)
		{
			return base.BaseModel.GetXpMultiplierFromShotDifficulty(shotDifficulty);
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x000919C2 File Offset: 0x0008FBC2
		public override float CaptainRadius
		{
			get
			{
				return base.BaseModel.CaptainRadius;
			}
		}

		// Token: 0x04000B1F RID: 2847
		private const float NavalXPBonusForNonHeroTroops = 0.5f;
	}
}

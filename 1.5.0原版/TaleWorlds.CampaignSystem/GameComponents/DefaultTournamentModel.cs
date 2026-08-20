using System;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.TournamentGames;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000165 RID: 357
	public class DefaultTournamentModel : TournamentModel
	{
		// Token: 0x06001B5B RID: 7003 RVA: 0x0008CA4F File Offset: 0x0008AC4F
		public override TournamentGame CreateTournament(Town town)
		{
			return new FightTournamentGame(town);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x0008CA58 File Offset: 0x0008AC58
		public override float GetTournamentStartChance(Town town)
		{
			if (town.Settlement.SiegeEvent != null)
			{
				return 0f;
			}
			if (Math.Abs(town.StringId.GetHashCode() % 3) != CampaignTime.Now.GetWeekOfSeason)
			{
				return 0f;
			}
			return 0.1f * (float)(town.Settlement.Parties.Count((MobileParty x) => x.IsLordParty) + town.Settlement.HeroesWithoutParty.Count((Hero x) => this.SuitableForTournament(x))) - 0.2f;
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x0008CAF8 File Offset: 0x0008ACF8
		public override int GetNumLeaderboardVictoriesAtGameStart()
		{
			return 500;
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x0008CB00 File Offset: 0x0008AD00
		public override float GetTournamentEndChance(TournamentGame tournament)
		{
			float elapsedDaysUntilNow = tournament.CreationTime.ElapsedDaysUntilNow;
			return MathF.Max(0f, (elapsedDaysUntilNow - 10f) * 0.05f);
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0008CB33 File Offset: 0x0008AD33
		private bool SuitableForTournament(Hero hero)
		{
			return hero.Age >= (float)Campaign.Current.Models.AgeModel.HeroComesOfAge && MathF.Max(hero.GetSkillValue(DefaultSkills.OneHanded), hero.GetSkillValue(DefaultSkills.TwoHanded)) > 100;
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0008CB74 File Offset: 0x0008AD74
		public override float GetTournamentSimulationScore(CharacterObject character)
		{
			return (character.IsHero ? 1f : 0.4f) * (MathF.Max((float)character.GetSkillValue(DefaultSkills.OneHanded), (float)character.GetSkillValue(DefaultSkills.TwoHanded), (float)character.GetSkillValue(DefaultSkills.Polearm)) + (float)character.GetSkillValue(DefaultSkills.Athletics) + (float)character.GetSkillValue(DefaultSkills.Riding)) * 0.01f;
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0008CBE0 File Offset: 0x0008ADE0
		public override int GetRenownReward(Hero winner, Town town)
		{
			float num = 3f;
			if (winner.GetPerkValue(DefaultPerks.OneHanded.Duelist))
			{
				num *= DefaultPerks.OneHanded.Duelist.SecondaryBonus;
			}
			if (winner.GetPerkValue(DefaultPerks.Charm.SelfPromoter))
			{
				num += DefaultPerks.Charm.SelfPromoter.PrimaryBonus;
			}
			return MathF.Round(num);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0008CC2D File Offset: 0x0008AE2D
		public override int GetInfluenceReward(Hero winner, Town town)
		{
			return 0;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0008CC30 File Offset: 0x0008AE30
		[return: TupleElementNames(new string[]
		{
			"skill",
			"xp"
		})]
		public override ValueTuple<SkillObject, int> GetSkillXpGainFromTournament(Town town)
		{
			float randomFloat = MBRandom.RandomFloat;
			SkillObject item = (randomFloat < 0.2f) ? DefaultSkills.OneHanded : ((randomFloat < 0.4f) ? DefaultSkills.TwoHanded : ((randomFloat < 0.6f) ? DefaultSkills.Polearm : ((randomFloat < 0.8f) ? DefaultSkills.Riding : DefaultSkills.Athletics)));
			int item2 = 500;
			return new ValueTuple<SkillObject, int>(item, item2);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0008CC90 File Offset: 0x0008AE90
		public override Equipment GetParticipantArmor(CharacterObject participant)
		{
			if (CampaignMission.Current != null && CampaignMission.Current.Mode != MissionMode.Tournament && Settlement.CurrentSettlement != null)
			{
				return (Game.Current.ObjectManager.GetObject<CharacterObject>("gear_practice_dummy_" + Settlement.CurrentSettlement.MapFaction.Culture.StringId) ?? Game.Current.ObjectManager.GetObject<CharacterObject>("gear_practice_dummy_empire")).RandomBattleEquipment;
			}
			return participant.RandomBattleEquipment;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0008CD0C File Offset: 0x0008AF0C
		public override MBList<ItemObject> GetRegularRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			MBList<ItemObject> mblist2 = new MBList<ItemObject>();
			foreach (ItemObject itemObject in Items.All)
			{
				if (itemObject.Value > regularRewardMinValue && itemObject.Value < regularRewardMaxValue && !itemObject.NotMerchandise && (itemObject.IsCraftedWeapon || itemObject.IsMountable || itemObject.ArmorComponent != null) && !itemObject.IsCraftedByPlayer)
				{
					if (itemObject.Culture == town.Culture)
					{
						mblist.Add(itemObject);
					}
					else
					{
						mblist2.Add(itemObject);
					}
				}
			}
			foreach (ItemObject itemObject2 in Campaign.Current.Models.BannerItemModel.GetPossibleRewardBannerItems())
			{
				if (itemObject2.BannerComponent.BannerLevel == 1 || itemObject2.BannerComponent.BannerLevel == 2)
				{
					mblist.Add(itemObject2);
				}
			}
			if (mblist.IsEmpty<ItemObject>())
			{
				mblist.AddRange(mblist2);
			}
			return mblist;
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0008CE3C File Offset: 0x0008B03C
		public override MBList<ItemObject> GetEliteRewardItems(Town town, int regularRewardMinValue, int regularRewardMaxValue)
		{
			MBList<ItemObject> mblist = new MBList<ItemObject>();
			foreach (string objectName in new string[]
			{
				"winds_fury_sword_t3",
				"bone_crusher_mace_t3",
				"tyrhung_sword_t3",
				"pernach_mace_t3",
				"early_retirement_2hsword_t3",
				"black_heart_2haxe_t3",
				"knights_fall_mace_t3",
				"the_scalpel_sword_t3",
				"judgement_mace_t3",
				"dawnbreaker_sword_t3",
				"ambassador_sword_t3",
				"heavy_nasalhelm_over_imperial_mail",
				"sturgian_helmet_closed",
				"full_helm_over_laced_coif",
				"desert_mail_coif",
				"heavy_nasalhelm_over_imperial_mail",
				"plumed_nomad_helmet",
				"ridged_northernhelm",
				"noble_horse_southern",
				"noble_horse_imperial",
				"noble_horse_western",
				"noble_horse_eastern",
				"noble_horse_battania",
				"noble_horse_northern",
				"special_camel",
				"western_crowned_helmet",
				"northern_warlord_helmet",
				"battania_warlord_pauldrons",
				"aserai_armor_02_b",
				"white_coat_over_mail",
				"spiked_helmet_with_facemask"
			})
			{
				ItemObject @object = Game.Current.ObjectManager.GetObject<ItemObject>(objectName);
				if (@object != null)
				{
					mblist.Add(@object);
				}
			}
			return mblist;
		}
	}
}

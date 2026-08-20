using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200044E RID: 1102
	public class PerkActivationHandlerCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060046BD RID: 18109 RVA: 0x0015948A File Offset: 0x0015768A
		public override void RegisterEvents()
		{
			CampaignEvents.PerkOpenedEvent.AddNonSerializedListener(this, new Action<Hero, PerkObject>(this.OnPerkOpened));
		}

		// Token: 0x060046BE RID: 18110 RVA: 0x001594A4 File Offset: 0x001576A4
		private void OnPerkOpened(Hero hero, PerkObject perk)
		{
			if (hero != null)
			{
				if (perk == DefaultPerks.OneHanded.Trainer || perk == DefaultPerks.OneHanded.UnwaveringDefense || perk == DefaultPerks.TwoHanded.ThickHides || perk == DefaultPerks.Athletics.WellBuilt || perk == DefaultPerks.Medicine.PreventiveMedicine)
				{
					hero.HitPoints += (int)perk.PrimaryBonus;
				}
				else if (perk == DefaultPerks.Crafting.VigorousSmith)
				{
					int changeAmount = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Vigor, changeAmount, false);
				}
				else if (perk == DefaultPerks.Crafting.StrongSmith)
				{
					int changeAmount2 = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Control, changeAmount2, false);
				}
				else if (perk == DefaultPerks.Crafting.EnduringSmith)
				{
					int changeAmount3 = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Endurance, changeAmount3, false);
				}
				else if (perk == DefaultPerks.Crafting.WeaponMasterSmith)
				{
					int changeAmount4 = 1;
					int focus = hero.HeroDeveloper.GetFocus(DefaultSkills.OneHanded);
					int focus2 = hero.HeroDeveloper.GetFocus(DefaultSkills.TwoHanded);
					if (focus < Campaign.Current.Models.CharacterDevelopmentModel.MaxFocusPerSkill)
					{
						hero.HeroDeveloper.AddFocus(DefaultSkills.OneHanded, changeAmount4, false);
					}
					if (focus2 < Campaign.Current.Models.CharacterDevelopmentModel.MaxFocusPerSkill)
					{
						hero.HeroDeveloper.AddFocus(DefaultSkills.TwoHanded, changeAmount4, false);
					}
				}
				else if (perk == DefaultPerks.Athletics.Durable)
				{
					int changeAmount5 = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Endurance, changeAmount5, false);
				}
				else if (perk == DefaultPerks.Athletics.Steady)
				{
					int changeAmount6 = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Control, changeAmount6, false);
				}
				else if (perk == DefaultPerks.Athletics.Strong)
				{
					int changeAmount7 = 1;
					hero.HeroDeveloper.AddAttribute(DefaultCharacterAttributes.Vigor, changeAmount7, false);
				}
				if (hero == Hero.MainHero && (perk == DefaultPerks.OneHanded.Prestige || perk == DefaultPerks.TwoHanded.Hope || perk == DefaultPerks.Athletics.ImposingStature || perk == DefaultPerks.Bow.MerryMen || perk == DefaultPerks.Tactics.HordeLeader || perk == DefaultPerks.Scouting.MountedScouts || perk == DefaultPerks.Leadership.Authority || perk == DefaultPerks.Leadership.LeaderOfMasses || perk == DefaultPerks.Leadership.UltimateLeader))
				{
					PartyBase.MainParty.MemberRoster.UpdateVersion();
				}
				if (perk.PrimaryRole == PartyRole.Captain)
				{
					hero.UpdatePowerModifier();
				}
			}
		}

		// Token: 0x060046BF RID: 18111 RVA: 0x001596A8 File Offset: 0x001578A8
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

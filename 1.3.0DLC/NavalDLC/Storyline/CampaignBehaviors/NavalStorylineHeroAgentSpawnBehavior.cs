using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;

namespace NavalDLC.Storyline.CampaignBehaviors
{
	// Token: 0x02000074 RID: 116
	public class NavalStorylineHeroAgentSpawnBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600082E RID: 2094 RVA: 0x0003A640 File Offset: 0x00038840
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.SettlementEntered.AddNonSerializedListener(this, new Action<MobileParty, Settlement, Hero>(this.OnSettlementEntered));
				CampaignEvents.OnGameLoadFinishedEvent.AddNonSerializedListener(this, new Action(this.OnGameLoadFinished));
				CampaignEvents.OnMissionEndedEvent.AddNonSerializedListener(this, new Action<IMission>(this.OnMissionEnded));
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x0003A699 File Offset: 0x00038899
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x0003A69C File Offset: 0x0003889C
		private void OnMissionEnded(IMission mission)
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x0003A700 File Offset: 0x00038900
		private void OnGameLoadFinished()
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x06000832 RID: 2098 RVA: 0x0003A764 File Offset: 0x00038964
		private void AddNavalStorylineHeroesInsideMainPartyToPort(Settlement settlement)
		{
			foreach (TroopRosterElement troopRosterElement in MobileParty.MainParty.MemberRoster.GetTroopRoster())
			{
				CharacterObject character = troopRosterElement.Character;
				if (character.IsHero && NavalStorylineData.IsNavalStorylineHero(character.HeroObject))
				{
					Hero heroObject = character.HeroObject;
					this.AddNavalStorylineHeroToPortAsLocationCharacter(heroObject);
				}
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0003A7E4 File Offset: 0x000389E4
		private void OnSettlementEntered(MobileParty party, Settlement settlement, Hero hero)
		{
			if (Settlement.CurrentSettlement != null && !Hero.MainHero.IsPrisoner && LocationComplex.Current != null && PlayerEncounter.LocationEncounter != null && !Settlement.CurrentSettlement.IsUnderSiege && Settlement.CurrentSettlement.IsTown && Settlement.CurrentSettlement.HasPort && NavalStorylineData.IsNavalStoryLineActive())
			{
				this.AddNavalStorylineHeroesInsideMainPartyToPort(Settlement.CurrentSettlement);
			}
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x0003A848 File Offset: 0x00038A48
		private void AddNavalStorylineHeroToPortAsLocationCharacter(Hero storylineHero)
		{
			Monster monsterWithSuffix = FaceGen.GetMonsterWithSuffix(storylineHero.CharacterObject.Race, "_settlement");
			IFaction mapFaction = storylineHero.MapFaction;
			uint color = (mapFaction != null) ? mapFaction.Color : 4291609515U;
			IFaction mapFaction2 = storylineHero.MapFaction;
			uint color2 = (mapFaction2 != null) ? mapFaction2.Color : 4291609515U;
			AgentData agentData = new AgentData(new SimpleAgentOrigin(storylineHero.CharacterObject, -1, null, default(UniqueTroopDescriptor))).ClothingColor1(color).ClothingColor2(color2).Monster(monsterWithSuffix).NoHorses(true);
			string actionSetCode = ActionSetCode.GenerateActionSetNameWithSuffix(agentData.AgentMonster, storylineHero.IsFemale, "_lord");
			LocationCharacter locationCharacter = new LocationCharacter(agentData, new LocationCharacter.AddBehaviorsDelegate(SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors), "sp_notable", true, LocationCharacter.CharacterRelations.Neutral, actionSetCode, true, false, null, false, false, true, null, false);
			LocationComplex.Current.GetLocationWithId("port").AddCharacter(locationCharacter);
		}
	}
}

using System;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CharacterDevelopment
{
	// Token: 0x020003C7 RID: 967
	public static class TraitLevelingHelper
	{
		// Token: 0x060038E3 RID: 14563 RVA: 0x000EA948 File Offset: 0x000E8B48
		public static void UpdateTraitXPAccordingToTraitLevels()
		{
			foreach (TraitObject traitObject in TraitObject.All)
			{
				int traitLevel = Hero.MainHero.GetTraitLevel(traitObject);
				if (traitLevel != 0)
				{
					int traitXpRequiredForTraitLevel = Campaign.Current.Models.CharacterDevelopmentModel.GetTraitXpRequiredForTraitLevel(traitObject, traitLevel);
					Campaign.Current.PlayerTraitDeveloper.SetPropertyValue(traitObject, traitXpRequiredForTraitLevel);
				}
			}
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000EA9CC File Offset: 0x000E8BCC
		public static void OnBattleWon(MapEvent mapEvent, float contribution)
		{
			float strengthRatio = mapEvent.GetMapEventSide(PlayerEncounter.Current.PlayerSide).StrengthRatio;
			if (strengthRatio > 9f)
			{
				int num = (int)(MBMath.Map(strengthRatio, 9f, 10f, 5f, 20f) * contribution);
				if (num > 0)
				{
					TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Valor, num, ActionNotes.BattleValor, null);
				}
			}
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x000EAA27 File Offset: 0x000E8C27
		public static void OnTroopsSacrificed()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Valor, -30, ActionNotes.SacrificedTroops, null);
		}

		// Token: 0x060038E6 RID: 14566 RVA: 0x000EAA38 File Offset: 0x000E8C38
		public static void OnBloodFeudStarted(Hero executedHero)
		{
			if (executedHero.GetTraitLevel(DefaultTraits.Honor) >= 0)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Honor, -1000, ActionNotes.SacrificedTroops, null);
			}
			else
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Mercy, -500, ActionNotes.SacrificedTroops, null);
			}
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Mercy, -500, ActionNotes.SacrificedTroops, null);
		}

		// Token: 0x060038E7 RID: 14567 RVA: 0x000EAA8B File Offset: 0x000E8C8B
		public static void OnTradeAgreementBroken()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Honor, -1000, ActionNotes.DishonestBusinessQuarrel, null);
		}

		// Token: 0x060038E8 RID: 14568 RVA: 0x000EAA9E File Offset: 0x000E8C9E
		public static void OnVillageRaided()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Mercy, -30, ActionNotes.VillageRaid, null);
		}

		// Token: 0x060038E9 RID: 14569 RVA: 0x000EAAAF File Offset: 0x000E8CAF
		public static void OnHostileAction(int amount)
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Honor, amount, ActionNotes.HostileAction, null);
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Mercy, amount, ActionNotes.HostileAction, null);
		}

		// Token: 0x060038EA RID: 14570 RVA: 0x000EAACD File Offset: 0x000E8CCD
		public static void OnPartyTreatedWell()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Generosity, 20, ActionNotes.PartyTakenCareOf, null);
		}

		// Token: 0x060038EB RID: 14571 RVA: 0x000EAADE File Offset: 0x000E8CDE
		public static void OnPartyStarved()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Generosity, -20, ActionNotes.PartyHungry, null);
		}

		// Token: 0x060038EC RID: 14572 RVA: 0x000EAAF0 File Offset: 0x000E8CF0
		public static void OnIssueFailed(Hero targetHero, Tuple<TraitObject, int>[] effectedTraits)
		{
			foreach (Tuple<TraitObject, int> tuple in effectedTraits)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(tuple.Item1, tuple.Item2, ActionNotes.QuestFailed, targetHero);
			}
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000EAB28 File Offset: 0x000E8D28
		public static void OnIssueSolvedThroughQuest(Hero targetHero, Tuple<TraitObject, int>[] effectedTraits)
		{
			foreach (Tuple<TraitObject, int> tuple in effectedTraits)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(tuple.Item1, tuple.Item2, ActionNotes.QuestSuccess, targetHero);
			}
		}

		// Token: 0x060038EE RID: 14574 RVA: 0x000EAB5D File Offset: 0x000E8D5D
		public static void OnIssueSolvedThroughQuest(Hero targetHero, TraitObject trait, int xp)
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(trait, xp, ActionNotes.QuestSuccess, targetHero);
		}

		// Token: 0x060038EF RID: 14575 RVA: 0x000EAB6C File Offset: 0x000E8D6C
		public static void OnIssueSolvedThroughAlternativeSolution(Hero targetHero, Tuple<TraitObject, int>[] effectedTraits)
		{
			foreach (Tuple<TraitObject, int> tuple in effectedTraits)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(tuple.Item1, tuple.Item2, ActionNotes.QuestSuccess, targetHero);
			}
		}

		// Token: 0x060038F0 RID: 14576 RVA: 0x000EABA4 File Offset: 0x000E8DA4
		public static void OnIssueSolvedThroughBetrayal(Hero targetHero, Tuple<TraitObject, int>[] effectedTraits)
		{
			foreach (Tuple<TraitObject, int> tuple in effectedTraits)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(tuple.Item1, tuple.Item2, ActionNotes.QuestBetrayal, targetHero);
			}
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000EABD9 File Offset: 0x000E8DD9
		public static void OnLordFreed(Hero targetHero)
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Calculating, 20, ActionNotes.NPCFreed, targetHero);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000EABEA File Offset: 0x000E8DEA
		public static void OnPersuasionDefection(Hero targetHero)
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Calculating, 20, ActionNotes.PersuadedToDefect, targetHero);
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000EABFC File Offset: 0x000E8DFC
		public static void OnSiegeAftermathApplied(Settlement settlement, SiegeAftermathAction.SiegeAftermath aftermathType, TraitObject[] effectedTraits)
		{
			foreach (TraitObject trait in effectedTraits)
			{
				TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(trait, Campaign.Current.Models.SiegeAftermathModel.GetSiegeAftermathTraitXpChangeForPlayer(trait, settlement, aftermathType), ActionNotes.SiegeAftermath, null);
			}
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000EAC3D File Offset: 0x000E8E3D
		public static void OnIncidentResolved(TraitObject trait, int xpValue)
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(trait, xpValue, ActionNotes.DefaultNote, Hero.MainHero);
		}

		// Token: 0x060038F5 RID: 14581 RVA: 0x000EAC4C File Offset: 0x000E8E4C
		public static void OnAllianceBrokenThroughHostility()
		{
			TraitLevelingHelper.AddPlayerTraitXPAndLogEntry(DefaultTraits.Honor, -1000, ActionNotes.DishonestBusinessQuarrel, null);
		}

		// Token: 0x060038F6 RID: 14582 RVA: 0x000EAC60 File Offset: 0x000E8E60
		private static void AddPlayerTraitXPAndLogEntry(TraitObject trait, int xpValue, ActionNotes context, Hero referenceHero)
		{
			int traitLevel = Hero.MainHero.GetTraitLevel(trait);
			TraitLevelingHelper.AddTraitXp(trait, xpValue);
			if (traitLevel != Hero.MainHero.GetTraitLevel(trait))
			{
				CampaignEventDispatcher.Instance.OnPlayerTraitChanged(trait, traitLevel);
			}
			if (MathF.Abs(xpValue) >= 10)
			{
				LogEntry.AddLogEntry(new PlayerReputationChangesLogEntry(trait, referenceHero, context));
			}
		}

		// Token: 0x060038F7 RID: 14583 RVA: 0x000EACB4 File Offset: 0x000E8EB4
		private static void AddTraitXp(TraitObject trait, int xpAmount)
		{
			xpAmount += Campaign.Current.PlayerTraitDeveloper.GetPropertyValue(trait);
			int num;
			int value;
			Campaign.Current.Models.CharacterDevelopmentModel.GetTraitLevelForTraitXp(Hero.MainHero, trait, xpAmount, out num, out value);
			Campaign.Current.PlayerTraitDeveloper.SetPropertyValue(trait, value);
			if (num != Hero.MainHero.GetTraitLevel(trait))
			{
				Hero.MainHero.SetTraitLevel(trait, num);
			}
		}

		// Token: 0x0400116D RID: 4461
		private const int HonorableLordExecutedHonorPenalty = -1000;

		// Token: 0x0400116E RID: 4462
		private const int DishonorableLordExecutedHonorPenalty = -500;

		// Token: 0x0400116F RID: 4463
		private const int LordExecutedMercyPenalty = -500;

		// Token: 0x04001170 RID: 4464
		private const int TradeAgreementBrokenPenalty = -1000;

		// Token: 0x04001171 RID: 4465
		private const int AllianceBrokenHonorPenalty = -1000;

		// Token: 0x04001172 RID: 4466
		private const int TroopsSacrificedValorPenalty = -30;

		// Token: 0x04001173 RID: 4467
		private const int VillageRaidedMercyPenalty = -30;

		// Token: 0x04001174 RID: 4468
		private const int PartyStarvingGenerosityPenalty = -20;

		// Token: 0x04001175 RID: 4469
		private const int PartyTreatedWellGenerosityBonus = 20;

		// Token: 0x04001176 RID: 4470
		private const int LordFreedCalculatingBonus = 20;

		// Token: 0x04001177 RID: 4471
		private const int PersuasionDefectionCalculatingBonus = 20;
	}
}

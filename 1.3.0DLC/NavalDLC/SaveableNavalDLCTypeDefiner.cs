using System;
using System.Collections.Generic;
using NavalDLC.CampaignBehaviors;
using NavalDLC.Map;
using NavalDLC.Storyline;
using NavalDLC.Storyline.CampaignBehaviors;
using NavalDLC.Storyline.MissionControllers;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.SaveSystem;

namespace NavalDLC
{
	// Token: 0x02000027 RID: 39
	public class SaveableNavalDLCTypeDefiner : SaveableTypeDefiner
	{
		// Token: 0x06000199 RID: 409 RVA: 0x0000A549 File Offset: 0x00008749
		public SaveableNavalDLCTypeDefiner() : base(520000)
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000A558 File Offset: 0x00008758
		protected override void DefineClassTypes()
		{
			base.AddClassDefinition(typeof(DefeatTheCaptorsQuest), 2, null);
			base.AddClassDefinition(typeof(SpeakToTheSailorsQuest), 9, null);
			base.AddClassDefinition(typeof(SailToTheGulfOfCharasQuest), 10, null);
			base.AddClassDefinition(typeof(HuntDownTheEmiraAlFahdaAndTheCorsairsQuest), 11, null);
			base.AddClassDefinition(typeof(ReturnToBaseQuest), 12, null);
			base.AddClassDefinition(typeof(SetSailAndEscortTheFortuneSeekersQuest), 13, null);
			base.AddClassDefinition(typeof(SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest), 14, null);
			base.AddClassDefinition(typeof(GoToSkatriaIslandsQuest), 15, null);
			base.AddClassDefinition(typeof(CaptureTheImperialMerchantPrusas), 16, null);
			base.AddClassDefinition(typeof(InquireAtOstican), 17, null);
			base.AddClassDefinition(typeof(DefeatThePiratesQuest), 18, null);
			base.AddClassDefinition(typeof(FreeTheSeaHoundsCaptivesQuest), 19, null);
			base.AddClassDefinition(typeof(NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData), 20, null);
			base.AddClassDefinition(typeof(FishingPartyComponent), 21, null);
			base.AddClassDefinition(typeof(StormManager), 22, null);
			base.AddClassDefinition(typeof(Storm), 23, null);
			base.AddClassDefinition(typeof(SpeakToGunnarAndSisterQuest), 24, null);
			base.AddClassDefinition(typeof(ScourgeoftheSeasQuest), 25, null);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000A6BC File Offset: 0x000088BC
		protected override void DefineContainerDefinitions()
		{
			base.ConstructContainerDefinition(typeof(List<NavalOrderOfBattleCampaignBehavior.NavalOrderOfBattleFormationData>));
			base.ConstructContainerDefinition(typeof(List<Storm>));
			base.ConstructContainerDefinition(typeof(Storm.PreviousData[]));
			base.ConstructContainerDefinition(typeof(Dictionary<Ship, List<ShipUpgradePiece>>));
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000A709 File Offset: 0x00008909
		protected override void DefineStructTypes()
		{
			base.AddStructDefinition(typeof(Storm.PreviousData), 1, null);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000A720 File Offset: 0x00008920
		protected override void DefineEnumTypes()
		{
			base.AddEnumDefinition(typeof(NavalStorylineData.NavalStorylineStage), 1000, null);
			base.AddEnumDefinition(typeof(Storm.StormTypes), 1001, null);
			base.AddEnumDefinition(typeof(FreeTheSeaHoundsCaptivesQuest.FreeTheSeaHoundsCaptivesQuestState), 1002, null);
			base.AddEnumDefinition(typeof(Quest5SetPieceBattleMissionController.BossFightOutComeEnum), 1003, null);
			base.AddEnumDefinition(typeof(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState), 1004, null);
			base.AddEnumDefinition(typeof(NavalStorylineThirdActFifthQuestBehaviour.NavalStorylineFinalQuestState), 1005, null);
			base.AddEnumDefinition(typeof(NavalStorylineData.NavalStorylineCheckpoint), 1006, null);
		}
	}
}

using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000041 RID: 65
	public class SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0001FB2E File Offset: 0x0001DD2E
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0001FB36 File Offset: 0x0001DD36
		public override TextObject Title
		{
			get
			{
				TextObject textObject = new TextObject("{=ugNRbWrI}Meet the Vlandian Merchants", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", this._targetSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0001FB5A File Offset: 0x0001DD5A
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest1;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x0001FB5D File Offset: 0x0001DD5D
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_1_main_party_template";
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x0001FB64 File Offset: 0x0001DD64
		private TextObject _descriptionLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=eIGO7zhf}Locate the Vlandian merchant ship in the waters off {SETTLEMENT_LINK}.", null);
				textObject.SetTextVariable("SETTLEMENT_LINK", this._targetSettlement.EncyclopediaLinkWithName);
				return textObject;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0001FB88 File Offset: 0x0001DD88
		public SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest(string questId, Hero questGiver, Settlement targetSettlement) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._willProgressStoryline = true;
			this._targetSettlement = targetSettlement;
			base.AddTrackedObject(this._targetSettlement);
			base.AddLog(this._descriptionLogText, false);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001FBC0 File Offset: 0x0001DDC0
		protected override void OnStartQuestInternal()
		{
			NavalDLCHelpers.AddUpgradePiecesToPartyShips(MobileParty.MainParty, SetSailAndMeetTheFortuneSeekersInTargetSettlementQuest.PlayerShipUpgradePieces, DefaultFigureheads.Dragon);
			NavalDLCHelpers.SetCustomSailPatternOfPartyShips(MobileParty.MainParty, "generated_square__h4_09");
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0001FBE5 File Offset: 0x0001DDE5
		protected override void InitializeQuestOnGameLoadInternal()
		{
			if (MobileParty.MainParty.IsActive)
			{
				NavalDLCHelpers.SetCustomSailPatternOfPartyShips(MobileParty.MainParty, "generated_square__h4_09");
			}
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x0001FC02 File Offset: 0x0001DE02
		protected override void SetDialogs()
		{
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x0001FC04 File Offset: 0x0001DE04
		protected override void HourlyTick()
		{
			if (MobileParty.MainParty.Position.Distance(this._targetSettlement.PortPosition) <= MathF.Min(10f, MobileParty.MainParty.SeeingRange))
			{
				this._willProgressStoryline = false;
				new SetSailAndEscortTheFortuneSeekersQuest("naval_storyline_act3_quest1_2", NavalStorylineData.Gunnar, this._targetSettlement).StartQuest();
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x0001FC6B File Offset: 0x0001DE6B
		protected override void RegisterEventsInternal()
		{
		}

		// Token: 0x04000277 RID: 631
		public const float DistanceToSettlementToSpawnMerchantParty = 10f;

		// Token: 0x04000278 RID: 632
		private static readonly Dictionary<string, string> PlayerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"sail",
				"sails_lvl2"
			},
			{
				"side",
				"side_northern_shields_lvl2"
			}
		};

		// Token: 0x04000279 RID: 633
		public const string PlayerPartySailPatternId = "generated_square__h4_09";

		// Token: 0x0400027A RID: 634
		[SaveableField(1)]
		private Settlement _targetSettlement;

		// Token: 0x0400027B RID: 635
		[SaveableField(2)]
		private bool _willProgressStoryline;
	}
}

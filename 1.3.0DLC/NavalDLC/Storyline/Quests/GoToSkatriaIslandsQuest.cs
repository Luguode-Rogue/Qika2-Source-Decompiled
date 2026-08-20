using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x02000038 RID: 56
	public class GoToSkatriaIslandsQuest : NavalStorylineQuestBase
	{
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x0001AC7E File Offset: 0x00018E7E
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=HEpykTDR}Go to the Skatria Islands", null);
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001AC8B File Offset: 0x00018E8B
		private TextObject QuestSuccessLogText
		{
			get
			{
				return new TextObject("{=U6O5y26b}You found the Skatria Islands.", null);
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060003AA RID: 938 RVA: 0x0001AC98 File Offset: 0x00018E98
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest4;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003AB RID: 939 RVA: 0x0001AC9B File Offset: 0x00018E9B
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060003AC RID: 940 RVA: 0x0001ACA3 File Offset: 0x00018EA3
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_4_main_party_template";
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060003AD RID: 941 RVA: 0x0001ACAA File Offset: 0x00018EAA
		private TextObject QuestStartLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=5ygak6Ob}Sail to the Skatria Islands off {SETTLEMENT_NAME}", null);
				textObject.SetTextVariable("SETTLEMENT_NAME", NavalStorylineData.Act3Quest4TargetSettlement.Name);
				return textObject;
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001ACD0 File Offset: 0x00018ED0
		public GoToSkatriaIslandsQuest(string questId, Hero questGiver, CampaignVec2 corsairSpawnPosition) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._corsairSpawnPosition = corsairSpawnPosition;
			this._willProgressStoryline = true;
			this._skatriaIslandMarker = Campaign.Current.MapTrackerManager.CreateMapMarker(NavalStorylineData.CorsairBanner, new TextObject("{=9EIh8xRM}Skatria Islands", null), this._corsairSpawnPosition.AsVec3(), true, base.StringId);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001AD30 File Offset: 0x00018F30
		protected override void RegisterEventsInternal()
		{
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.OnTick));
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001AD49 File Offset: 0x00018F49
		protected override void SetDialogs()
		{
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001AD4B File Offset: 0x00018F4B
		protected override void InitializeQuestOnGameLoadInternal()
		{
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001AD4D File Offset: 0x00018F4D
		protected override void OnStartQuestInternal()
		{
			this.InitializeQuestParty();
			base.AddLog(this.QuestStartLogText, false);
			this._skatriaIslandMarker.IsVisibleOnMap = true;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001AD6F File Offset: 0x00018F6F
		protected override void OnFinalizeInternal()
		{
			base.OnFinalizeInternal();
			this._skatriaIslandMarker.IsVisibleOnMap = false;
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001AD84 File Offset: 0x00018F84
		private void InitializeQuestParty()
		{
			NavalStorylineData.Bjolgur.ChangeState(Hero.CharacterStates.Active);
			AddHeroToPartyAction.Apply(NavalStorylineData.Bjolgur, MobileParty.MainParty, true);
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				foreach (KeyValuePair<string, string> keyValuePair in GoToSkatriaIslandsQuest.PlayerShipUpgradePieces)
				{
					if (ship.HasSlot(keyValuePair.Key))
					{
						ship.EquipUpgradePiece(keyValuePair.Key, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(keyValuePair.Value));
					}
				}
				ship.ChangeFigurehead(DefaultFigureheads.Raven);
			}
			Ship ship2 = MobileParty.MainParty.Ships.FirstOrDefault<Ship>();
			if (ship2 != null)
			{
				ship2.ChangeFigurehead(DefaultFigureheads.Dragon);
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001AE80 File Offset: 0x00019080
		private void OnTick(float deltaTime)
		{
			if (MobileParty.MainParty.SeeingRange + 5f > this._corsairSpawnPosition.Distance(MobileParty.MainParty.Position) && !Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(CaptureTheImperialMerchantPrusas)))
			{
				base.AddLog(this.QuestSuccessLogText, false);
				this._willProgressStoryline = false;
				this._skatriaIslandMarker.IsVisibleOnMap = false;
				base.CompleteQuestWithSuccess();
				new CaptureTheImperialMerchantPrusas("naval_storyline_act3_quest4_2", NavalStorylineData.Gunnar, this._corsairSpawnPosition).StartQuest();
			}
		}

		// Token: 0x0400022D RID: 557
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

		// Token: 0x0400022E RID: 558
		[SaveableField(1)]
		private CampaignVec2 _corsairSpawnPosition;

		// Token: 0x0400022F RID: 559
		[SaveableField(2)]
		private readonly MapMarker _skatriaIslandMarker;

		// Token: 0x04000230 RID: 560
		[SaveableField(3)]
		private bool _willProgressStoryline;
	}
}

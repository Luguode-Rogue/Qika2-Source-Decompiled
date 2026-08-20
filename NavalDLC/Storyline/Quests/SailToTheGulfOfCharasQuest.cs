using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;

namespace NavalDLC.Storyline.Quests
{
	// Token: 0x0200003D RID: 61
	public class SailToTheGulfOfCharasQuest : NavalStorylineQuestBase
	{
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001D8BD File Offset: 0x0001BABD
		public override bool WillProgressStoryline
		{
			get
			{
				return this._willProgressStoryline;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0001D8C5 File Offset: 0x0001BAC5
		public override TextObject Title
		{
			get
			{
				return new TextObject("{=LMRgfeFC}Sail to the Gulf of Charas", null);
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x0001D8D2 File Offset: 0x0001BAD2
		private TextObject QuestStartLogText
		{
			get
			{
				TextObject textObject = new TextObject("{=7i9UFPLB}Find {HERO.NAME} in her hunting grounds in the Gulf of Charas", null);
				textObject.SetCharacterProperties("HERO", NavalStorylineData.EmiraAlFahda.CharacterObject, false);
				return textObject;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001D8F5 File Offset: 0x0001BAF5
		private TextObject QuestSuccessLogText
		{
			get
			{
				return new TextObject("{=lY5770ox}You found the corsairs.", null);
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x0001D902 File Offset: 0x0001BB02
		public override NavalStorylineData.NavalStorylineStage Stage
		{
			get
			{
				return NavalStorylineData.NavalStorylineStage.Act3Quest2;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x0001D905 File Offset: 0x0001BB05
		protected override string MainPartyTemplateStringId
		{
			get
			{
				return "storyline_act3_quest_2_main_party_template";
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0001D90C File Offset: 0x0001BB0C
		public SailToTheGulfOfCharasQuest(string questId, Hero questGiver, CampaignVec2 corsairSpawnPosition) : base(questId, questGiver, CampaignTime.Never, 0)
		{
			this._corsairSpawnPosition = corsairSpawnPosition;
			this._willProgressStoryline = true;
			this._corsairHuntingGroundMarker = Campaign.Current.MapTrackerManager.CreateMapMarker(NavalStorylineData.CorsairBanner, new TextObject("{=QLrwlirp}Corsair Hunting Grounds", null), this._corsairSpawnPosition.AsVec3(), true, base.StringId);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0001D96C File Offset: 0x0001BB6C
		protected override void SetDialogs()
		{
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x0001D96E File Offset: 0x0001BB6E
		protected override void OnStartQuestInternal()
		{
			this.InitializeQuestParty();
			base.AddLog(this.QuestStartLogText, false);
			base.AddTrackedObject(this._corsairHuntingGroundMarker);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0001D990 File Offset: 0x0001BB90
		protected override void HourlyTick()
		{
			if (MobileParty.MainParty.SeeingRange > this._corsairSpawnPosition.Distance(MobileParty.MainParty.Position))
			{
				base.AddLog(this.QuestSuccessLogText, false);
				this._corsairHuntingGroundMarker.IsVisibleOnMap = false;
				Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
				new HuntDownTheEmiraAlFahdaAndTheCorsairsQuest("naval_storyline_act3_quest2_2", NavalStorylineData.Gunnar, this._corsairSpawnPosition).StartQuest();
				TextObject textObject = new TextObject("{=tBigbw3U}You have reached the Gulf of Charas. Winds whip across the waves, carrying dust from the deserts, and visibility comes and goes. Lahar's ship keeps station several bowshots off of your port side, and together you comb the seas for the corsairs.", null);
				InformationManager.ShowInquiry(new InquiryData("", textObject.ToString(), true, false, GameTexts.FindText("str_continue", null).ToString(), GameTexts.FindText("str_no", null).ToString(), null, null, "", 0f, null, null, null), false, false);
				this._willProgressStoryline = false;
				base.CompleteQuestWithSuccess();
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x0001DA64 File Offset: 0x0001BC64
		protected override void IsNavalQuestPartyInternal(PartyBase party, NavalStorylinePartyData data)
		{
			if (party == PartyBase.MainParty)
			{
				data.PartySize++;
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0001DA7C File Offset: 0x0001BC7C
		protected override void RegisterEventsInternal()
		{
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0001DA7E File Offset: 0x0001BC7E
		protected override void OnFinalizeInternal()
		{
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x0001DA80 File Offset: 0x0001BC80
		protected override void OnCanceledInternal()
		{
			EnterSettlementAction.ApplyForCharacterOnly(NavalStorylineData.Lahar, NavalStorylineData.HomeSettlement);
			NavalStorylineData.Lahar.Heal(NavalStorylineData.Lahar.MaxHitPoints, false);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001DAA8 File Offset: 0x0001BCA8
		private void InitializeQuestParty()
		{
			NavalStorylineData.Lahar.ChangeState(Hero.CharacterStates.Active);
			NavalStorylineData.Lahar.Heal(NavalStorylineData.Lahar.MaxHitPoints, false);
			AddHeroToPartyAction.Apply(NavalStorylineData.Lahar, MobileParty.MainParty, true);
			foreach (Ship ship in MobileParty.MainParty.Ships)
			{
				if (ship.ShipHull.StringId == "ship_liburna_q2_storyline")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Hawk);
					this.AddShipUpgradePieces(ship, SailToTheGulfOfCharasQuest.LaharShipUpgradePieces);
				}
				else if (ship.ShipHull.StringId == "northern_medium_ship")
				{
					ship.ChangeFigurehead(DefaultFigureheads.Dragon);
					this.AddShipUpgradePieces(ship, SailToTheGulfOfCharasQuest.GunnarShipUpgradePieces);
				}
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0001DB88 File Offset: 0x0001BD88
		private void AddShipUpgradePieces(Ship ship, Dictionary<string, string> upgradePieces)
		{
			using (Dictionary<string, string>.Enumerator enumerator = upgradePieces.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, string> kv = enumerator.Current;
					ShipUpgradePiece @object = MBObjectManager.Instance.GetObject<ShipUpgradePiece>(kv.Value);
					if (ship.ShipHull.AvailableSlots.Any((KeyValuePair<string, ShipSlot> slot) => slot.Key == kv.Key))
					{
						ship.EquipUpgradePiece(kv.Key, @object);
					}
				}
			}
		}

		// Token: 0x04000254 RID: 596
		private const string LaharShipHullId = "ship_liburna_q2_storyline";

		// Token: 0x04000255 RID: 597
		private static readonly Dictionary<string, string> LaharShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl3"
			},
			{
				"sail",
				"sails_lvl2"
			},
			{
				"bow",
				"bow_northern_reinforced_ram_lvl3"
			}
		};

		// Token: 0x04000256 RID: 598
		private const string GunnarShipHullId = "northern_medium_ship";

		// Token: 0x04000257 RID: 599
		private static readonly Dictionary<string, string> GunnarShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"side",
				"side_southern_shields_lvl2"
			},
			{
				"sail",
				"sails_lvl2"
			}
		};

		// Token: 0x04000258 RID: 600
		[SaveableField(1)]
		private readonly CampaignVec2 _corsairSpawnPosition;

		// Token: 0x04000259 RID: 601
		[SaveableField(2)]
		private readonly MapMarker _corsairHuntingGroundMarker;

		// Token: 0x0400025A RID: 602
		[SaveableField(3)]
		private bool _willProgressStoryline;
	}
}

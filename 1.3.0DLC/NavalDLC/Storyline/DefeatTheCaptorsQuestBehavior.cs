using System;
using System.Collections.Generic;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameMenus;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002A RID: 42
	public class DefeatTheCaptorsQuestBehavior : CampaignBehaviorBase
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x0000A93C File Offset: 0x00008B3C
		private static DefeatTheCaptorsQuest Instance
		{
			get
			{
				DefeatTheCaptorsQuestBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<DefeatTheCaptorsQuestBehavior>();
				if (campaignBehavior._cachedQuest != null && campaignBehavior._cachedQuest.IsOngoing)
				{
					return campaignBehavior._cachedQuest;
				}
				using (List<QuestBase>.Enumerator enumerator = Campaign.Current.QuestManager.Quests.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						DefeatTheCaptorsQuest cachedQuest;
						if ((cachedQuest = (enumerator.Current as DefeatTheCaptorsQuest)) != null)
						{
							campaignBehavior._cachedQuest = cachedQuest;
							return campaignBehavior._cachedQuest;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000A9D4 File Offset: 0x00008BD4
		public override void RegisterEvents()
		{
			if (!NavalStorylineData.IsNavalStorylineCanceled())
			{
				CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000A9F4 File Offset: 0x00008BF4
		private void OnSessionLaunched(CampaignGameStarter gameStarter)
		{
			gameStarter.AddGameMenu("defeat_the_captors_after_fight", "{=GDwBJZQr}For a brief moment, your captors seem to have forgotten about you, offering you a chance to break free from your shackles.", new OnInitDelegate(this.defeat_the_captors_after_fight_on_init), GameMenu.MenuOverlayType.None, GameMenu.MenuFlags.None, null);
			gameStarter.AddGameMenuOption("defeat_the_captors_after_fight", "defeat_the_captors_after_fight_attack", "{=zxMOqlhs}Attack", new GameMenuOption.OnConditionDelegate(this.defeat_the_captors_fight_on_condition), new GameMenuOption.OnConsequenceDelegate(this.defeat_the_captors_fight_on_consequence), false, -1, false, null);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000AA51 File Offset: 0x00008C51
		private void defeat_the_captors_after_fight_on_init(MenuCallbackArgs args)
		{
			args.MenuContext.SetBackgroundMeshName("encounter_naval");
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000AA63 File Offset: 0x00008C63
		private bool defeat_the_captors_fight_on_condition(MenuCallbackArgs args)
		{
			args.optionLeaveType = GameMenuOption.LeaveType.Continue;
			return DefeatTheCaptorsQuestBehavior.Instance != null;
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000AA75 File Offset: 0x00008C75
		private void defeat_the_captors_fight_on_consequence(MenuCallbackArgs args)
		{
			if (DefeatTheCaptorsQuestBehavior.Instance != null)
			{
				Hero.MainHero.Heal(Hero.MainHero.MaxHitPoints, false);
				DefeatTheCaptorsQuestBehavior.Instance.StartMission();
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000AA9D File Offset: 0x00008C9D
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x040000B6 RID: 182
		private DefeatTheCaptorsQuest _cachedQuest;
	}
}

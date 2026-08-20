using System;
using SandBox.GauntletUI;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.CampaignSystem.ViewModelCollection.Quests;
using TaleWorlds.MountAndBlade.View.Screens;

namespace NavalDLC.GauntletUI.Quest
{
	// Token: 0x02000012 RID: 18
	[GameStateScreen(typeof(QuestsState))]
	public class GauntletNavalQuestsScreen : GauntletQuestsScreen
	{
		// Token: 0x0600006D RID: 109 RVA: 0x000057CB File Offset: 0x000039CB
		public GauntletNavalQuestsScreen(QuestsState questsState) : base(questsState)
		{
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000057D4 File Offset: 0x000039D4
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (this._dataSource != null)
			{
				for (int i = 0; i < this._dataSource.ActiveQuestsList.Count; i++)
				{
					QuestItemVM questItemVM = this._dataSource.ActiveQuestsList[i];
					if (questItemVM.Quest != null)
					{
						questItemVM.IsNavalQuest = (questItemVM.Quest.SpecialQuestType == "NavalStoryline");
					}
				}
			}
		}
	}
}

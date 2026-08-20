using System;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.Tracker;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map.Tracker
{
	// Token: 0x02000048 RID: 72
	public class MapMarkerTrackerItemVM : MapTrackerItemVM<MapMarker>
	{
		// Token: 0x06000492 RID: 1170 RVA: 0x000123AA File Offset: 0x000105AA
		public MapMarkerTrackerItemVM(MapMarker marker) : base(marker)
		{
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000123B3 File Offset: 0x000105B3
		protected override void OnShowTooltip()
		{
			InformationManager.ShowTooltip(typeof(MapMarker), new object[]
			{
				base.TrackedObject,
				true,
				false
			});
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000123E5 File Offset: 0x000105E5
		protected override bool IsVisibleOnMap()
		{
			return base.TrackedObject.IsVisibleOnMap;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000123F2 File Offset: 0x000105F2
		protected override bool GetCanToggleTrack()
		{
			return true;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000123F5 File Offset: 0x000105F5
		protected override string GetTrackerType()
		{
			return "Default";
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000123FC File Offset: 0x000105FC
		protected override CampaignUIHelper.IssueQuestFlags GetRelatedQuests()
		{
			CampaignUIHelper.IssueQuestFlags result = CampaignUIHelper.IssueQuestFlags.None;
			QuestBase questBase = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase q) => q.StringId == base.TrackedObject.QuestId);
			if (questBase != null)
			{
				result = (questBase.IsSpecialQuest ? CampaignUIHelper.IssueQuestFlags.ActiveStoryQuest : CampaignUIHelper.IssueQuestFlags.ActiveIssue);
			}
			return result;
		}
	}
}

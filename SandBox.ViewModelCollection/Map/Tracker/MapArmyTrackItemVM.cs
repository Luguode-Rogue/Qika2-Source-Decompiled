using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.Tracker;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map.Tracker
{
	// Token: 0x02000047 RID: 71
	public class MapArmyTrackItemVM : MapTrackerItemVM<Army>
	{
		// Token: 0x0600048C RID: 1164 RVA: 0x00012347 File Offset: 0x00010547
		public MapArmyTrackItemVM(Army trackableObject) : base(trackableObject)
		{
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00012350 File Offset: 0x00010550
		protected override void OnShowTooltip()
		{
			InformationManager.ShowTooltip(typeof(Army), new object[]
			{
				base.TrackedObject,
				true,
				false
			});
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00012382 File Offset: 0x00010582
		protected override bool IsVisibleOnMap()
		{
			MobileParty leaderParty = base.TrackedObject.LeaderParty;
			return leaderParty != null && !leaderParty.IsVisible;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0001239D File Offset: 0x0001059D
		protected override bool GetCanToggleTrack()
		{
			return true;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000123A0 File Offset: 0x000105A0
		protected override string GetTrackerType()
		{
			return "Army";
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000123A7 File Offset: 0x000105A7
		protected override CampaignUIHelper.IssueQuestFlags GetRelatedQuests()
		{
			return CampaignUIHelper.IssueQuestFlags.None;
		}
	}
}

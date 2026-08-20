using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.Map.Tracker;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Map.Tracker
{
	// Token: 0x02000049 RID: 73
	public class MapMobilePartyTrackItemVM : MapTrackerItemVM<MobileParty>
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x00012455 File Offset: 0x00010655
		public MapMobilePartyTrackItemVM(MobileParty party) : base(party)
		{
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001245E File Offset: 0x0001065E
		protected override void OnShowTooltip()
		{
			InformationManager.ShowTooltip(typeof(MobileParty), new object[]
			{
				base.TrackedObject,
				true,
				false
			});
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00012490 File Offset: 0x00010690
		protected override bool IsVisibleOnMap()
		{
			return base.TrackedObject.AttachedTo == null && !base.TrackedObject.IsVisible;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x000124AF File Offset: 0x000106AF
		protected override bool GetCanToggleTrack()
		{
			return true;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x000124B2 File Offset: 0x000106B2
		protected override string GetTrackerType()
		{
			return "MobileParty";
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000124B9 File Offset: 0x000106B9
		protected override CampaignUIHelper.IssueQuestFlags GetRelatedQuests()
		{
			return CampaignUIHelper.IssueQuestFlags.None;
		}
	}
}

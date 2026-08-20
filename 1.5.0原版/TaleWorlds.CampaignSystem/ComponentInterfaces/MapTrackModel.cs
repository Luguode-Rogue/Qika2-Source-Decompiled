using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001C3 RID: 451
	public abstract class MapTrackModel : MBGameModel<MapTrackModel>
	{
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06001E55 RID: 7765
		public abstract float MaxTrackLife { get; }

		// Token: 0x06001E56 RID: 7766
		public abstract float GetSkipTrackChance(MobileParty mobileParty);

		// Token: 0x06001E57 RID: 7767
		public abstract float GetMaxTrackSpottingDistanceForMainParty();

		// Token: 0x06001E58 RID: 7768
		public abstract bool CanPartyLeaveTrack(MobileParty mobileParty);

		// Token: 0x06001E59 RID: 7769
		public abstract float GetTrackDetectionDifficultyForMainParty(Track track, float trackSpottingDistance);

		// Token: 0x06001E5A RID: 7770
		public abstract float GetSkillFromTrackDetected(Track track);

		// Token: 0x06001E5B RID: 7771
		public abstract int GetTrackLife(MobileParty mobileParty);

		// Token: 0x06001E5C RID: 7772
		public abstract TextObject TrackTitle(Track track);

		// Token: 0x06001E5D RID: 7773
		public abstract IEnumerable<ValueTuple<TextObject, string>> GetTrackDescription(Track track);

		// Token: 0x06001E5E RID: 7774
		public abstract uint GetTrackColor(Track track);

		// Token: 0x06001E5F RID: 7775
		public abstract float GetTrackScale(Track track);
	}
}

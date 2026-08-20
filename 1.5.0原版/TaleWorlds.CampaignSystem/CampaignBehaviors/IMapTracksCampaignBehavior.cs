using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000421 RID: 1057
	public interface IMapTracksCampaignBehavior : ICampaignBehavior
	{
		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x0600433E RID: 17214
		MBReadOnlyList<Track> DetectedTracks { get; }

		// Token: 0x0600433F RID: 17215
		void AddTrack(MobileParty target, CampaignVec2 trackPosition, Vec2 trackDirection);

		// Token: 0x06004340 RID: 17216
		void AddMapArrow(TextObject pointerName, CampaignVec2 trackPosition, Vec2 trackDirection, float life);
	}
}

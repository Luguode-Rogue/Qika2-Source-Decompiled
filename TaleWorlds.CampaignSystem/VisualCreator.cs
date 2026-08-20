using System;
using TaleWorlds.CampaignSystem.MapEvents;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x020000B4 RID: 180
	public class VisualCreator
	{
		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x0005E0EC File Offset: 0x0005C2EC
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x0005E0F4 File Offset: 0x0005C2F4
		public IMapEventVisualCreator MapEventVisualCreator { get; set; }

		// Token: 0x06001407 RID: 5127 RVA: 0x0005E0FD File Offset: 0x0005C2FD
		public IMapEventVisual CreateMapEventVisual(MapEvent mapEvent)
		{
			IMapEventVisualCreator mapEventVisualCreator = this.MapEventVisualCreator;
			if (mapEventVisualCreator == null)
			{
				return null;
			}
			return mapEventVisualCreator.CreateMapEventVisual(mapEvent);
		}
	}
}

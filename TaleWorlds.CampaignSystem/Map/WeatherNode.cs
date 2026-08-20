using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;

namespace TaleWorlds.CampaignSystem.Map
{
	// Token: 0x0200022E RID: 558
	public class WeatherNode
	{
		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x00094AA4 File Offset: 0x00092CA4
		// (set) Token: 0x06002181 RID: 8577 RVA: 0x00094AAC File Offset: 0x00092CAC
		public bool IsVisuallyDirty { get; private set; }

		// Token: 0x06002182 RID: 8578 RVA: 0x00094AB5 File Offset: 0x00092CB5
		public WeatherNode(CampaignVec2 position)
		{
			this.Position = position;
			this.CurrentWeatherEvent = MapWeatherModel.WeatherEvent.Clear;
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x00094ACB File Offset: 0x00092CCB
		public void SetVisualDirty()
		{
			this.IsVisuallyDirty = true;
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x00094AD4 File Offset: 0x00092CD4
		public void OnVisualUpdated()
		{
			this.IsVisuallyDirty = false;
		}

		// Token: 0x040009CC RID: 2508
		public CampaignVec2 Position;

		// Token: 0x040009CE RID: 2510
		public MapWeatherModel.WeatherEvent CurrentWeatherEvent;
	}
}

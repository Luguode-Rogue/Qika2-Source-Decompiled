using System;

namespace TaleWorlds.CampaignSystem.Siege
{
	// Token: 0x020002F0 RID: 752
	public interface ISiegeEventVisual
	{
		// Token: 0x06002932 RID: 10546
		void Initialize();

		// Token: 0x06002933 RID: 10547
		void OnSiegeEventEnd();

		// Token: 0x06002934 RID: 10548
		void Tick();
	}
}

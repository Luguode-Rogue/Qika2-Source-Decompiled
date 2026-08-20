using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Naval;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200015D RID: 349
	public class DefaultShipStatModel : ShipStatModel
	{
		// Token: 0x06001B05 RID: 6917 RVA: 0x000892A4 File Offset: 0x000874A4
		public override float GetShipFlagshipScore(Ship ship)
		{
			return 0f;
		}
	}
}

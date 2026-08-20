using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Settlements;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x02000137 RID: 311
	public class DefaultNotableSpawnModel : NotableSpawnModel
	{
		// Token: 0x0600199B RID: 6555 RVA: 0x0007F21C File Offset: 0x0007D41C
		public override int GetTargetNotableCountForSettlement(Settlement settlement, Occupation occupation)
		{
			int result = 0;
			if (settlement.IsTown)
			{
				if (occupation == Occupation.Merchant)
				{
					result = 2;
				}
				else if (occupation == Occupation.GangLeader)
				{
					result = 2;
				}
				else if (occupation == Occupation.Artisan)
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
			}
			else if (settlement.IsVillage)
			{
				if (occupation == Occupation.Headman)
				{
					result = 1;
				}
				else if (occupation == Occupation.RuralNotable)
				{
					result = 2;
				}
			}
			return result;
		}
	}
}

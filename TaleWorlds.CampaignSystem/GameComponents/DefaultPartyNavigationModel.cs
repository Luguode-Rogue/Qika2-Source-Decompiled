using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200013D RID: 317
	public class DefaultPartyNavigationModel : PartyNavigationModel
	{
		// Token: 0x060019CB RID: 6603 RVA: 0x0008099C File Offset: 0x0007EB9C
		public override float GetEmbarkDisembarkThresholdDistance()
		{
			return 0f;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x000809A3 File Offset: 0x0007EBA3
		private static bool IsTerrainTypeValidForDefault(TerrainType t)
		{
			return t == TerrainType.Plain || t == TerrainType.Desert || t == TerrainType.Snow || t == TerrainType.Forest || t == TerrainType.Steppe || t == TerrainType.Swamp || t == TerrainType.Dune || t == TerrainType.Bridge || t == TerrainType.Fording || t == TerrainType.Beach;
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x000809D4 File Offset: 0x0007EBD4
		public DefaultPartyNavigationModel()
		{
			List<int> list = new List<int>();
			foreach (object obj in Enum.GetValues(typeof(TerrainType)))
			{
				TerrainType terrainType = (TerrainType)obj;
				if (!DefaultPartyNavigationModel.IsTerrainTypeValidForDefault(terrainType))
				{
					list.Add((int)terrainType);
				}
			}
			this._invalidTerrainTypes = list.ToArray();
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x00080A58 File Offset: 0x0007EC58
		public override int[] GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType navigationType)
		{
			if (navigationType == MobileParty.NavigationType.Default || navigationType == MobileParty.NavigationType.All)
			{
				return this._invalidTerrainTypes;
			}
			return new int[0];
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x00080A6F File Offset: 0x0007EC6F
		public override bool IsTerrainTypeValidForNavigationType(TerrainType terrainType, MobileParty.NavigationType navigationType)
		{
			return (navigationType == MobileParty.NavigationType.Default || navigationType == MobileParty.NavigationType.All) && DefaultPartyNavigationModel.IsTerrainTypeValidForDefault(terrainType);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x00080A81 File Offset: 0x0007EC81
		public override bool HasNavalNavigationCapability(MobileParty mobileParty)
		{
			return false;
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x00080A84 File Offset: 0x0007EC84
		public override bool CanPlayerNavigateToPosition(CampaignVec2 vec2, out MobileParty.NavigationType navigationType)
		{
			navigationType = MobileParty.NavigationType.Default;
			return vec2.Face.IsValid() && MobileParty.MainParty.Position.IsOnLand && vec2.IsOnLand && !Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationType).Contains(vec2.Face.FaceGroupIndex);
		}

		// Token: 0x04000867 RID: 2151
		private int[] _invalidTerrainTypes;
	}
}

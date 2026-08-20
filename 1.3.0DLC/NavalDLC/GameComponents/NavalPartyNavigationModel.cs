using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000146 RID: 326
	public class NavalPartyNavigationModel : PartyNavigationModel
	{
		// Token: 0x060015CB RID: 5579 RVA: 0x00098D31 File Offset: 0x00096F31
		public override float GetEmbarkDisembarkThresholdDistance()
		{
			return 0.5f;
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x00098D38 File Offset: 0x00096F38
		private static bool IsTerrainTypeValidForNaval(TerrainType t)
		{
			return t == TerrainType.Lake || t == TerrainType.Water || t == TerrainType.River || t == TerrainType.CoastalSea || t == TerrainType.OpenSea || t == TerrainType.LandRestriction || t == TerrainType.SeaRestriction || t == TerrainType.UnderBridge;
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x00098D63 File Offset: 0x00096F63
		public NavalPartyNavigationModel(PartyNavigationModel partyNavigationModel)
		{
			this._baseModel = partyNavigationModel;
			this.InitializeInvalidTypesCache();
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x00098D84 File Offset: 0x00096F84
		private void InitializeInvalidTypesCache()
		{
			this._invalidTypesIntegerCache.Clear();
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			foreach (object obj in Enum.GetValues(typeof(TerrainType)))
			{
				TerrainType terrainType = (TerrainType)obj;
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, MobileParty.NavigationType.All))
				{
					list.Add((int)terrainType);
				}
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, MobileParty.NavigationType.Naval))
				{
					list3.Add((int)terrainType);
				}
				if (!this.IsTerrainTypeValidForNavigationType(terrainType, MobileParty.NavigationType.Default))
				{
					list2.Add((int)terrainType);
				}
			}
			this._invalidTypesIntegerCache.Add(MobileParty.NavigationType.All, list.ToArray());
			this._invalidTypesIntegerCache.Add(MobileParty.NavigationType.Default, list2.ToArray());
			this._invalidTypesIntegerCache.Add(MobileParty.NavigationType.Naval, list3.ToArray());
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x00098E70 File Offset: 0x00097070
		public override bool IsTerrainTypeValidForNavigationType(TerrainType terrainType, MobileParty.NavigationType navigationType)
		{
			if (navigationType == MobileParty.NavigationType.Naval)
			{
				return NavalPartyNavigationModel.IsTerrainTypeValidForNaval(terrainType);
			}
			if (navigationType == MobileParty.NavigationType.All)
			{
				return NavalPartyNavigationModel.IsTerrainTypeValidForNaval(terrainType) || this._baseModel.IsTerrainTypeValidForNavigationType(terrainType, navigationType);
			}
			return this._baseModel.IsTerrainTypeValidForNavigationType(terrainType, navigationType);
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x00098EA6 File Offset: 0x000970A6
		public override int[] GetInvalidTerrainTypesForNavigationType(MobileParty.NavigationType navigationType)
		{
			if (this._invalidTypesIntegerCache.ContainsKey(navigationType))
			{
				return this._invalidTypesIntegerCache[navigationType];
			}
			return new int[0];
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x00098ECC File Offset: 0x000970CC
		public override bool HasNavalNavigationCapability(MobileParty mobileParty)
		{
			if (mobileParty.Ships.Count > 0)
			{
				return true;
			}
			if (mobileParty.IsMainParty)
			{
				return false;
			}
			if (mobileParty.AttachedTo != null && mobileParty.AttachedTo.HasNavalNavigationCapability)
			{
				return true;
			}
			if (mobileParty.AttachedParties.Count > 0)
			{
				return mobileParty.AttachedParties.Any((MobileParty x) => x.Ships.Count > 0);
			}
			return false;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x00098F44 File Offset: 0x00097144
		public override bool CanPlayerNavigateToPosition(CampaignVec2 vec2, out MobileParty.NavigationType navigationType)
		{
			navigationType = MobileParty.NavigationType.None;
			if (!vec2.Face.IsValid())
			{
				return false;
			}
			if (!MobileParty.MainParty.IsCurrentlyAtSea && NavigationHelper.IsPositionValidForNavigationType(vec2, MobileParty.NavigationType.Naval))
			{
				return false;
			}
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				if (MobileParty.MainParty.HasNavalNavigationCapability && NavigationHelper.IsPositionValidForNavigationType(vec2, MobileParty.NavigationType.Naval))
				{
					navigationType = MobileParty.NavigationType.Naval;
				}
				else
				{
					navigationType = MobileParty.MainParty.NavigationCapability;
				}
			}
			else
			{
				navigationType = MobileParty.NavigationType.Default;
			}
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationType);
			float num;
			return !invalidTerrainTypesForNavigationType.Contains(vec2.Face.FaceGroupIndex) && ((!vec2.IsOnLand && MobileParty.MainParty.IsCurrentlyAtSea) || Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(MobileParty.MainParty.CurrentNavigationFace, vec2.Face, MobileParty.MainParty.Position.ToVec2(), vec2.ToVec2(), 0.3f, (float)Campaign.PathFindingMaxCostLimit, out num, invalidTerrainTypesForNavigationType, MobileParty.MainParty.GetRegionSwitchCostFromLandToSea(), MobileParty.MainParty.GetRegionSwitchCostFromSeaToLand()));
		}

		// Token: 0x04000B6C RID: 2924
		private readonly Dictionary<MobileParty.NavigationType, int[]> _invalidTypesIntegerCache = new Dictionary<MobileParty.NavigationType, int[]>();

		// Token: 0x04000B6D RID: 2925
		private readonly PartyNavigationModel _baseModel;
	}
}

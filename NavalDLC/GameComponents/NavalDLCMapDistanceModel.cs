using System;
using System.Collections.Generic;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000120 RID: 288
	public class NavalDLCMapDistanceModel : MapDistanceModel
	{
		// Token: 0x17000366 RID: 870
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x00092CD5 File Offset: 0x00090ED5
		public override int RegionSwitchCostFromLandToSea
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06001490 RID: 5264 RVA: 0x00092CD9 File Offset: 0x00090ED9
		public override int RegionSwitchCostFromSeaToLand
		{
			get
			{
				return 50;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x00092CDD File Offset: 0x00090EDD
		public override float MaximumSpawnDistanceForCompanionsAfterDisband
		{
			get
			{
				return 150f;
			}
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x00092CF7 File Offset: 0x00090EF7
		public override void RegisterDistanceCache(MobileParty.NavigationType navigationCapability, MapDistanceModel.INavigationCache cacheToRegister)
		{
			this._navigationCaches[navigationCapability] = cacheToRegister;
			cacheToRegister.FinalizeInitialization();
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x00092D0C File Offset: 0x00090F0C
		public override float GetMaximumDistanceBetweenTwoConnectedSettlements(MobileParty.NavigationType navigationCapabilities)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (this._navigationCaches.TryGetValue(navigationCapabilities, out navigationCache))
			{
				return navigationCache.MaximumDistanceBetweenTwoConnectedSettlements;
			}
			return 0f;
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00092D38 File Offset: 0x00090F38
		public override float GetLandRatioOfPathBetweenSettlements(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (this._navigationCaches.TryGetValue(MobileParty.NavigationType.All, out navigationCache))
			{
				float result;
				navigationCache.GetSettlementToSettlementDistanceWithLandRatio(fromSettlement, isFromPort, toSettlement, isTargetingPort, out result);
				return result;
			}
			return 1f;
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00092D6C File Offset: 0x00090F6C
		public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort = false, bool isTargetingPort = false, MobileParty.NavigationType navigationCapability = MobileParty.NavigationType.All)
		{
			float num;
			return this.GetDistance(fromSettlement, toSettlement, isFromPort, isTargetingPort, navigationCapability, out num);
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x00092D88 File Offset: 0x00090F88
		public override float GetDistance(Settlement fromSettlement, Settlement toSettlement, bool isFromPort, bool isTargetingPort, MobileParty.NavigationType navigationCapability, out float landRatio)
		{
			float result = float.MaxValue;
			landRatio = -1f;
			if (fromSettlement != null && toSettlement != null)
			{
				if (fromSettlement != toSettlement)
				{
					return this._navigationCaches[navigationCapability].GetSettlementToSettlementDistanceWithLandRatio(fromSettlement, isFromPort, toSettlement, isTargetingPort, out landRatio);
				}
				result = ((isFromPort == isTargetingPort) ? 0f : ((float)(isFromPort ? this.RegionSwitchCostFromSeaToLand : this.RegionSwitchCostFromLandToSea)));
				landRatio = ((navigationCapability == MobileParty.NavigationType.All) ? 0.5f : ((navigationCapability == MobileParty.NavigationType.Default) ? 1f : ((navigationCapability == MobileParty.NavigationType.Naval) ? 0f : -1f)));
			}
			return result;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x00092E18 File Offset: 0x00091018
		public override float GetPortToGateDistanceForSettlement(Settlement settlement)
		{
			float num;
			return this._navigationCaches[MobileParty.NavigationType.All].GetSettlementToSettlementDistanceWithLandRatio(settlement, true, settlement, false, out num);
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x00092E3C File Offset: 0x0009103C
		public override float GetDistance(MobileParty fromMobileParty, Settlement toSettlement, bool isTargetingPort, MobileParty.NavigationType customCapability, out float estimatedLandRatio)
		{
			float num = 100000000f;
			estimatedLandRatio = -1f;
			int faceIndex = fromMobileParty.CurrentNavigationFace.FaceIndex;
			int faceIndex2;
			if (!isTargetingPort)
			{
				CampaignVec2 campaignVec = toSettlement.GatePosition;
				faceIndex2 = campaignVec.Face.FaceIndex;
			}
			else
			{
				CampaignVec2 campaignVec = toSettlement.PortPosition;
				faceIndex2 = campaignVec.Face.FaceIndex;
			}
			if (faceIndex == faceIndex2)
			{
				PartyNavigationModel partyNavigationModel = Campaign.Current.Models.PartyNavigationModel;
				IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
				CampaignVec2 campaignVec = fromMobileParty.Position;
				if (partyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(campaignVec.Face), customCapability))
				{
					campaignVec = fromMobileParty.Position;
					num = campaignVec.Distance(isTargetingPort ? toSettlement.PortPosition : toSettlement.GatePosition);
					estimatedLandRatio = ((customCapability == MobileParty.NavigationType.Default) ? 1f : ((customCapability == MobileParty.NavigationType.Naval) ? 0f : 0.5f));
				}
			}
			else if (customCapability == MobileParty.NavigationType.Default && (fromMobileParty.IsCurrentlyAtSea || isTargetingPort))
			{
				num = 100000000f;
			}
			else if (customCapability == MobileParty.NavigationType.Naval && (!fromMobileParty.IsCurrentlyAtSea || !isTargetingPort))
			{
				num = 100000000f;
			}
			else
			{
				ValueTuple<Settlement, bool> closestEntranceToFace = Campaign.Current.Models.MapDistanceModel.GetClosestEntranceToFace(fromMobileParty.CurrentNavigationFace, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				if (item != null)
				{
					bool item2 = closestEntranceToFace.Item2;
					CampaignVec2 campaignVec2 = item2 ? item.PortPosition : item.GatePosition;
					CampaignVec2 v = isTargetingPort ? toSettlement.PortPosition : toSettlement.GatePosition;
					CampaignVec2 campaignVec = fromMobileParty.Position;
					num = campaignVec.Distance(v) - campaignVec2.Distance(v) + Campaign.Current.Models.MapDistanceModel.GetDistance(item, toSettlement, item2, isTargetingPort, customCapability);
					if (item != toSettlement && customCapability == MobileParty.NavigationType.All)
					{
						bool isFromPort = item.HasPort && fromMobileParty.HasNavalNavigationCapability;
						bool isTargetingPort2 = toSettlement.HasPort && fromMobileParty.HasNavalNavigationCapability;
						estimatedLandRatio = this.GetLandRatioOfPathBetweenSettlements(item, toSettlement, isFromPort, isTargetingPort2);
					}
					else
					{
						estimatedLandRatio = ((customCapability == MobileParty.NavigationType.All) ? 0.5f : ((customCapability == MobileParty.NavigationType.Default) ? 1f : ((customCapability == MobileParty.NavigationType.Naval) ? 0f : -1f)));
					}
					if (customCapability == MobileParty.NavigationType.All)
					{
						num += Campaign.Current.Models.MapDistanceModel.GetTransitionCostAdjustment(item, item2, toSettlement, isTargetingPort, fromMobileParty.IsCurrentlyAtSea, isTargetingPort);
						if (fromMobileParty.IsCurrentlyAtSea == isTargetingPort)
						{
							float distance = Campaign.Current.Models.MapDistanceModel.GetDistance(fromMobileParty, toSettlement, isTargetingPort, fromMobileParty.IsCurrentlyAtSea ? MobileParty.NavigationType.Naval : MobileParty.NavigationType.Default, out estimatedLandRatio);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, float.MaxValue);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x000930B0 File Offset: 0x000912B0
		public override float GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty, MobileParty.NavigationType customCapability, out float landRatio)
		{
			float result;
			Campaign.Current.Models.MapDistanceModel.GetDistance(fromMobileParty, toMobileParty, customCapability, 100000000f, out result, out landRatio);
			return result;
		}

		// Token: 0x0600149B RID: 5275 RVA: 0x000930E0 File Offset: 0x000912E0
		public override bool GetDistance(MobileParty fromMobileParty, MobileParty toMobileParty, MobileParty.NavigationType customCapability, float maxDistance, out float distance, out float landRatio)
		{
			landRatio = ((customCapability == MobileParty.NavigationType.Default) ? 1f : ((customCapability == MobileParty.NavigationType.Naval) ? 0f : -0.5f));
			distance = float.MaxValue;
			if (fromMobileParty.CurrentNavigationFace.FaceIndex == toMobileParty.CurrentNavigationFace.FaceIndex)
			{
				if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(fromMobileParty.Position.Face), customCapability))
				{
					distance = fromMobileParty.Position.Distance(toMobileParty.Position);
				}
			}
			else if (customCapability == MobileParty.NavigationType.Default && (fromMobileParty.IsCurrentlyAtSea || toMobileParty.IsCurrentlyAtSea))
			{
				distance = float.MaxValue;
			}
			else if (customCapability == MobileParty.NavigationType.Naval && (!fromMobileParty.IsCurrentlyAtSea || !toMobileParty.IsCurrentlyAtSea))
			{
				distance = float.MaxValue;
			}
			else
			{
				distance = fromMobileParty.Position.Distance(toMobileParty.Position);
			}
			distance = MBMath.ClampFloat(distance, 0f, float.MaxValue);
			return distance <= maxDistance;
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x000931EC File Offset: 0x000913EC
		public override float GetDistance(in CampaignVec2 fromPoint, in CampaignVec2 toPoint, MobileParty.NavigationType customCapability, out float landRatio)
		{
			float num = float.MaxValue;
			landRatio = -1f;
			CampaignVec2 campaignVec = toPoint;
			PathFaceRecord face = campaignVec.Face;
			campaignVec = fromPoint;
			if (campaignVec.Face.FaceIndex == face.FaceIndex)
			{
				PartyNavigationModel partyNavigationModel = Campaign.Current.Models.PartyNavigationModel;
				IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
				campaignVec = fromPoint;
				if (partyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(campaignVec.Face), customCapability))
				{
					campaignVec = fromPoint;
					num = campaignVec.Distance(toPoint);
					landRatio = ((customCapability == MobileParty.NavigationType.Default) ? 1f : ((customCapability == MobileParty.NavigationType.Naval) ? 0f : -0.5f));
				}
			}
			else
			{
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				MapDistanceModel mapDistanceModel2 = mapDistanceModel;
				campaignVec = fromPoint;
				ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel2.GetClosestEntranceToFace(campaignVec.Face, customCapability);
				ValueTuple<Settlement, bool> closestEntranceToFace2 = mapDistanceModel.GetClosestEntranceToFace(face, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				Settlement item2 = closestEntranceToFace2.Item1;
				if (item != null && item2 != null)
				{
					bool flag = NavigationHelper.IsPositionValidForNavigationType(toPoint, MobileParty.NavigationType.Naval);
					bool item3 = closestEntranceToFace.Item2;
					bool item4 = closestEntranceToFace2.Item2;
					CampaignVec2 campaignVec2 = item3 ? item.PortPosition : item.GatePosition;
					CampaignVec2 v = item4 ? item2.PortPosition : item2.GatePosition;
					campaignVec = fromPoint;
					num = campaignVec.Distance(toPoint) - campaignVec2.Distance(v) + this.GetDistance(item, item2, item3, item4, customCapability);
					if (customCapability == MobileParty.NavigationType.All)
					{
						num += mapDistanceModel.GetTransitionCostAdjustment(item, item3, item2, item4, !fromPoint.IsOnLand, flag);
						if (fromPoint.IsOnLand != flag)
						{
							float distance = mapDistanceModel.GetDistance(fromPoint, toPoint, fromPoint.IsOnLand ? MobileParty.NavigationType.Default : MobileParty.NavigationType.Naval, out landRatio);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, float.MaxValue);
		}

		// Token: 0x0600149D RID: 5277 RVA: 0x000933C7 File Offset: 0x000915C7
		public override float GetDistance(MobileParty fromMobileParty, in CampaignVec2 toPoint, MobileParty.NavigationType navigationType, out float landRatio)
		{
			return base.BaseModel.GetDistance(fromMobileParty, toPoint, navigationType, out landRatio);
		}

		// Token: 0x0600149E RID: 5278 RVA: 0x000933DC File Offset: 0x000915DC
		public override float GetDistance(Settlement fromSettlement, in CampaignVec2 toPoint, bool isFromPort, MobileParty.NavigationType customCapability)
		{
			float num = float.MaxValue;
			CampaignVec2 campaignVec = isFromPort ? fromSettlement.PortPosition : fromSettlement.GatePosition;
			CampaignVec2 campaignVec2 = toPoint;
			PathFaceRecord face = campaignVec2.Face;
			PathFaceRecord face2 = campaignVec.Face;
			if (face2.FaceIndex == face.FaceIndex)
			{
				if (Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(Campaign.Current.MapSceneWrapper.GetFaceTerrainType(face2), customCapability))
				{
					num = campaignVec.Distance(toPoint);
				}
			}
			else
			{
				MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
				ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel.GetClosestEntranceToFace(face, customCapability);
				Settlement item = closestEntranceToFace.Item1;
				if (item != null)
				{
					bool flag = NavigationHelper.IsPositionValidForNavigationType(toPoint, MobileParty.NavigationType.Naval);
					bool item2 = closestEntranceToFace.Item2;
					CampaignVec2 campaignVec3 = isFromPort ? fromSettlement.PortPosition : fromSettlement.GatePosition;
					CampaignVec2 v = item2 ? item.PortPosition : item.GatePosition;
					num = campaignVec3.Distance(toPoint) - campaignVec3.Distance(v) + mapDistanceModel.GetDistance(fromSettlement, item, isFromPort, item2, customCapability);
					if (customCapability == MobileParty.NavigationType.All)
					{
						num += mapDistanceModel.GetTransitionCostAdjustment(fromSettlement, isFromPort, item, item2, isFromPort, flag);
						if (isFromPort == flag)
						{
							float distance = mapDistanceModel.GetDistance(fromSettlement, toPoint, isFromPort, isFromPort ? MobileParty.NavigationType.Naval : MobileParty.NavigationType.Default);
							num = MathF.Min(num, distance);
						}
					}
				}
			}
			return MBMath.ClampFloat(num, 0f, 100000000f);
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x00093544 File Offset: 0x00091744
		public override bool PathExistBetweenPoints(in CampaignVec2 fromPoint, in CampaignVec2 toPoint, MobileParty.NavigationType navigationType)
		{
			MapDistanceModel mapDistanceModel = Campaign.Current.Models.MapDistanceModel;
			CampaignVec2 campaignVec = fromPoint;
			ValueTuple<Settlement, bool> closestEntranceToFace = mapDistanceModel.GetClosestEntranceToFace(campaignVec.Face, navigationType);
			MapDistanceModel mapDistanceModel2 = Campaign.Current.Models.MapDistanceModel;
			campaignVec = toPoint;
			ValueTuple<Settlement, bool> closestEntranceToFace2 = mapDistanceModel2.GetClosestEntranceToFace(campaignVec.Face, navigationType);
			return closestEntranceToFace.Item1 != null && closestEntranceToFace2.Item1 != null && Campaign.Current.Models.MapDistanceModel.GetDistance(closestEntranceToFace.Item1, closestEntranceToFace2.Item1, closestEntranceToFace.Item2, closestEntranceToFace2.Item2, navigationType) < Campaign.MapDiagonal * 10f;
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x000935E8 File Offset: 0x000917E8
		public override ValueTuple<Settlement, bool> GetClosestEntranceToFace(PathFaceRecord face, MobileParty.NavigationType navigationCapabilities)
		{
			bool item;
			return new ValueTuple<Settlement, bool>(this._navigationCaches[navigationCapabilities].GetClosestSettlementToFaceIndex(face.FaceIndex, out item), item);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x00093614 File Offset: 0x00091814
		public override MBReadOnlyList<Settlement> GetNeighborsOfFortification(Town town, MobileParty.NavigationType navigationCapabilities)
		{
			MapDistanceModel.INavigationCache navigationCache;
			if (!this._navigationCaches.TryGetValue(navigationCapabilities, out navigationCache))
			{
				Debug.FailedAssert("cache not found", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCMapDistanceModel.cs", "GetNeighborsOfFortification", 382);
				return new MBReadOnlyList<Settlement>();
			}
			return navigationCache.GetNeighbors(town.Settlement);
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x0009365C File Offset: 0x0009185C
		public override float GetTransitionCostAdjustment(Settlement settlement1, bool isFromPort, Settlement settlement2, bool isTargetingPort, bool fromIsCurrentlyAtSea, bool toIsCurrentlyAtSea)
		{
			float num = 0f;
			if (isFromPort != fromIsCurrentlyAtSea)
			{
				num -= (float)(isFromPort ? this.RegionSwitchCostFromSeaToLand : this.RegionSwitchCostFromLandToSea);
			}
			if (isTargetingPort != toIsCurrentlyAtSea)
			{
				num -= (float)(isTargetingPort ? this.RegionSwitchCostFromLandToSea : this.RegionSwitchCostFromSeaToLand);
			}
			if (isFromPort == isTargetingPort && Campaign.Current.Models.MapDistanceModel.GetDistance(settlement1, settlement2, isFromPort, isTargetingPort, isFromPort ? MobileParty.NavigationType.Naval : MobileParty.NavigationType.Default) < Campaign.MapDiagonalSquared)
			{
				num *= -1f;
			}
			return num;
		}

		// Token: 0x04000B29 RID: 2857
		private Dictionary<MobileParty.NavigationType, MapDistanceModel.INavigationCache> _navigationCaches = new Dictionary<MobileParty.NavigationType, MapDistanceModel.INavigationCache>();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.Map.DistanceCache
{
	// Token: 0x02000232 RID: 562
	public class SandBoxNavigationCache : NavigationCache<Settlement>, MapDistanceModel.INavigationCache
	{
		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x00095FAF File Offset: 0x000941AF
		private IMapScene MapSceneWrapper
		{
			get
			{
				return Campaign.Current.MapSceneWrapper;
			}
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x00095FBC File Offset: 0x000941BC
		public SandBoxNavigationCache(MobileParty.NavigationType navigationType) : base(navigationType)
		{
			this._excludedFaceIds = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(base._navigationType);
			this._regionSwitchCostTo0 = Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea;
			this._regionSwitchCostTo1 = Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand;
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x00096024 File Offset: 0x00094224
		protected override Settlement GetCacheElement(string settlementId)
		{
			return Settlement.Find(settlementId);
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x0009602C File Offset: 0x0009422C
		protected override NavigationCacheElement<Settlement> GetCacheElement(Settlement settlement, bool isPortUsed)
		{
			return new NavigationCacheElement<Settlement>(settlement, isPortUsed);
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x00096038 File Offset: 0x00094238
		float MapDistanceModel.INavigationCache.GetSettlementToSettlementDistanceWithLandRatio(Settlement settlement1, bool isAtSea1, Settlement settlement2, bool isAtSea2, out float landRatio)
		{
			NavigationCacheElement<Settlement> cacheElement = this.GetCacheElement(settlement1, isAtSea1);
			NavigationCacheElement<Settlement> cacheElement2 = this.GetCacheElement(settlement2, isAtSea2);
			return base.GetSettlementToSettlementDistanceWithLandRatio(cacheElement, cacheElement2, out landRatio);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x00096062 File Offset: 0x00094262
		public override void GetSceneXmlCrcValues(out uint sceneXmlCrc, out uint sceneNavigationMeshCrc)
		{
			sceneXmlCrc = this.MapSceneWrapper.GetSceneXmlCrc();
			sceneNavigationMeshCrc = this.MapSceneWrapper.GetSceneNavigationMeshCrc();
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x0009607E File Offset: 0x0009427E
		protected override int GetNavMeshFaceCount()
		{
			return this.MapSceneWrapper.GetNumberOfNavigationMeshFaces();
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x0009608B File Offset: 0x0009428B
		protected override Vec2 GetNavMeshFaceCenterPosition(int faceIndex)
		{
			return this.MapSceneWrapper.GetNavigationMeshCenterPosition(faceIndex);
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x00096099 File Offset: 0x00094299
		protected override PathFaceRecord GetFaceRecordAtIndex(int faceIndex)
		{
			return this.MapSceneWrapper.GetFaceAtIndex(faceIndex);
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000960A7 File Offset: 0x000942A7
		protected override int GetRegionSwitchCostTo0()
		{
			return this._regionSwitchCostTo0;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000960AF File Offset: 0x000942AF
		protected override int GetRegionSwitchCostTo1()
		{
			return this._regionSwitchCostTo1;
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000960B7 File Offset: 0x000942B7
		protected override int[] GetExcludedFaceIds()
		{
			return this._excludedFaceIds;
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000960C0 File Offset: 0x000942C0
		protected override float GetRealDistanceAndLandRatioBetweenSettlements(NavigationCacheElement<Settlement> settlement1, NavigationCacheElement<Settlement> settlement2, out float landRatio)
		{
			landRatio = 1f;
			float distanceLimit = (float)Campaign.PathFindingMaxCostLimit;
			CampaignVec2 campaignVec = settlement1.IsPortUsed ? settlement1.PortPosition : settlement1.GatePosition;
			CampaignVec2 campaignVec2 = settlement2.IsPortUsed ? settlement2.PortPosition : settlement2.GatePosition;
			NavigationPath path = new NavigationPath();
			Campaign.Current.MapSceneWrapper.GetPathBetweenAIFaces(campaignVec.Face, campaignVec2.Face, campaignVec.ToVec2(), campaignVec2.ToVec2(), 0.3f, path, this.GetExcludedFaceIds(), 1f, this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1());
			float num;
			Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(campaignVec.Face, campaignVec2.Face, campaignVec.ToVec2(), campaignVec2.ToVec2(), 0.3f, distanceLimit, out num, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1());
			float num2;
			Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(campaignVec2.Face, campaignVec.Face, campaignVec2.ToVec2(), campaignVec.ToVec2(), 0.3f, distanceLimit, out num2, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1());
			float num3 = (num + num2) * 0.5f;
			if (num3 > 0f)
			{
				if (base._navigationType == MobileParty.NavigationType.Naval)
				{
					landRatio = 0f;
				}
				else if (base._navigationType == MobileParty.NavigationType.All)
				{
					landRatio = base.GetLandRatioOfPath(path, campaignVec.ToVec2());
				}
				bool flag;
				NavigationCacheElement<Settlement>.Sort(ref settlement1, ref settlement2, out flag);
				return num3;
			}
			return 0f;
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x00096240 File Offset: 0x00094440
		protected override void GetFaceRecordForPoint(Vec2 position, out bool isOnRegion1)
		{
			isOnRegion1 = true;
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			CampaignVec2 campaignVec = new CampaignVec2(position, true);
			PathFaceRecord faceIndex = mapSceneWrapper.GetFaceIndex(campaignVec);
			if (!faceIndex.IsValid())
			{
				isOnRegion1 = false;
				IMapScene mapSceneWrapper2 = Campaign.Current.MapSceneWrapper;
				campaignVec = new CampaignVec2(position, false);
				faceIndex = mapSceneWrapper2.GetFaceIndex(campaignVec);
			}
			if (!faceIndex.IsValid())
			{
				Debug.Print(string.Format("{0} has no region data.", position), 0, Debug.DebugColor.Red, 17592186044416UL);
			}
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000962BC File Offset: 0x000944BC
		protected override bool CheckBeingNeighbor(List<Settlement> settlementsToConsider, Settlement settlement1, Settlement settlement2, bool useGate1, bool useGate2, out float distance)
		{
			CampaignVec2 campaignVec = useGate1 ? settlement1.GatePosition : settlement1.PortPosition;
			CampaignVec2 campaignVec2 = useGate2 ? settlement2.GatePosition : settlement2.PortPosition;
			PathFaceRecord faceIndex = this.MapSceneWrapper.GetFaceIndex(campaignVec);
			PathFaceRecord faceIndex2 = this.MapSceneWrapper.GetFaceIndex(campaignVec2);
			if (!faceIndex.IsValid() || !faceIndex2.IsValid())
			{
				Debug.FailedAssert("Settlement navFace index should not be -1, check here", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Map\\DistanceCache\\SandboxNavigationCache.cs", "CheckBeingNeighbor", 193);
			}
			NavigationPath navigationPath = new NavigationPath();
			this.MapSceneWrapper.GetPathBetweenAIFaces(faceIndex, faceIndex2, campaignVec.ToVec2(), campaignVec2.ToVec2(), 0.3f, navigationPath, this.GetExcludedFaceIds(), 2f, this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1());
			bool flag = navigationPath.Size > 0 || faceIndex.FaceIndex == faceIndex2.FaceIndex;
			bool flag2 = useGate1;
			if (!this.MapSceneWrapper.GetPathDistanceBetweenAIFaces(faceIndex, faceIndex2, campaignVec.ToVec2(), campaignVec2.ToVec2(), 0.3f, Campaign.MapDiagonalSquared, out distance, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1()))
			{
				distance = Campaign.MapDiagonalSquared;
			}
			int num = 0;
			while (num < navigationPath.Size && flag)
			{
				Vec2 v = navigationPath[num] - ((num == 0) ? campaignVec.ToVec2() : navigationPath[num - 1]);
				float num2 = v.Length / 1f;
				v.Normalize();
				int num3 = 0;
				while ((float)num3 < num2)
				{
					Vec2 vec = ((num == 0) ? campaignVec.ToVec2() : navigationPath[num - 1]) + v * 1f * (float)num3;
					if (vec != campaignVec.ToVec2() && vec != campaignVec2.ToVec2())
					{
						CampaignVec2 campaignVec3 = new CampaignVec2(vec, flag2);
						PathFaceRecord faceIndex3 = this.MapSceneWrapper.GetFaceIndex(campaignVec3);
						if (faceIndex3.FaceIndex == -1)
						{
							flag2 = !flag2;
							campaignVec3 = new CampaignVec2(vec, flag2);
							faceIndex3 = this.MapSceneWrapper.GetFaceIndex(campaignVec3);
						}
						bool flag3;
						float realPathDistanceFromPositionToSettlement = this.GetRealPathDistanceFromPositionToSettlement(vec, faceIndex3, distance, settlement1, out flag3);
						float realPathDistanceFromPositionToSettlement2 = this.GetRealPathDistanceFromPositionToSettlement(vec, faceIndex3, distance, settlement2, out flag3);
						float num4 = (realPathDistanceFromPositionToSettlement < realPathDistanceFromPositionToSettlement2) ? realPathDistanceFromPositionToSettlement : realPathDistanceFromPositionToSettlement2;
						if (faceIndex3.FaceIndex != -1)
						{
							Settlement closestSettlementToPosition = base.GetClosestSettlementToPosition(vec, faceIndex3, this.GetExcludedFaceIds(), settlementsToConsider, this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1(), num4 * 0.8f, out flag3, false);
							if (closestSettlementToPosition != null && closestSettlementToPosition != settlement1 && closestSettlementToPosition != settlement2)
							{
								flag = false;
								break;
							}
						}
					}
					num3++;
				}
				num++;
			}
			return flag;
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x0009656C File Offset: 0x0009476C
		protected override float GetRealPathDistanceFromPositionToSettlement(Vec2 checkPosition, PathFaceRecord currentFaceRecord, float maxDistanceToLookForPathDetection, Settlement currentSettlementToLook, out bool isPort)
		{
			float result = float.MaxValue;
			isPort = false;
			switch (base._navigationType)
			{
			case MobileParty.NavigationType.Default:
			{
				CampaignVec2 campaignVec = currentSettlementToLook.GatePosition;
				PathFaceRecord faceIndex = this.MapSceneWrapper.GetFaceIndex(campaignVec);
				float num;
				if (this.MapSceneWrapper.GetPathDistanceBetweenAIFaces(currentFaceRecord, faceIndex, checkPosition, currentSettlementToLook.GatePosition.ToVec2(), 0.3f, maxDistanceToLookForPathDetection, out num, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1()))
				{
					result = num;
				}
				break;
			}
			case MobileParty.NavigationType.Naval:
			{
				CampaignVec2 campaignVec = currentSettlementToLook.PortPosition;
				PathFaceRecord faceIndex = this.MapSceneWrapper.GetFaceIndex(campaignVec);
				float num2;
				if (this.MapSceneWrapper.GetPathDistanceBetweenAIFaces(currentFaceRecord, faceIndex, checkPosition, currentSettlementToLook.PortPosition.ToVec2(), 0.3f, maxDistanceToLookForPathDetection, out num2, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1()))
				{
					result = num2;
					isPort = true;
				}
				break;
			}
			case MobileParty.NavigationType.All:
			{
				CampaignVec2 campaignVec = currentSettlementToLook.GatePosition;
				PathFaceRecord faceIndex = this.MapSceneWrapper.GetFaceIndex(campaignVec);
				float num3;
				if (this.MapSceneWrapper.GetPathDistanceBetweenAIFaces(currentFaceRecord, faceIndex, checkPosition, currentSettlementToLook.GatePosition.ToVec2(), 0.3f, maxDistanceToLookForPathDetection, out num3, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1()))
				{
					result = num3;
				}
				if (currentSettlementToLook.HasPort)
				{
					campaignVec = currentSettlementToLook.PortPosition;
					faceIndex = this.MapSceneWrapper.GetFaceIndex(campaignVec);
					float num4;
					if (this.MapSceneWrapper.GetPathDistanceBetweenAIFaces(currentFaceRecord, faceIndex, checkPosition, currentSettlementToLook.PortPosition.ToVec2(), 0.3f, maxDistanceToLookForPathDetection, out num4, this.GetExcludedFaceIds(), this.GetRegionSwitchCostTo0(), this.GetRegionSwitchCostTo1()) && num4 < num3)
					{
						result = num4;
						isPort = true;
					}
				}
				break;
			}
			}
			return result;
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x00096718 File Offset: 0x00094918
		protected override IEnumerable<Settlement> GetClosestSettlementsToPositionInCache(Vec2 checkPosition, List<Settlement> settlements)
		{
			if (base._navigationType == MobileParty.NavigationType.Naval)
			{
				return from x in settlements
				where x.HasPort
				orderby checkPosition.DistanceSquared(x.PortPosition.ToVec2())
				select x;
			}
			return from x in settlements
			orderby checkPosition.DistanceSquared(x.GatePosition.ToVec2())
			select x;
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x00096784 File Offset: 0x00094984
		protected override List<Settlement> GetAllRegisteredSettlements()
		{
			return Settlement.All.ToList<Settlement>();
		}

		// Token: 0x060021CF RID: 8655 RVA: 0x00096790 File Offset: 0x00094990
		public void FinalizeInitialization()
		{
			base.FinalizeCacheInitialization();
		}

		// Token: 0x040009D8 RID: 2520
		private readonly int[] _excludedFaceIds;

		// Token: 0x040009D9 RID: 2521
		private readonly int _regionSwitchCostTo0;

		// Token: 0x040009DA RID: 2522
		private readonly int _regionSwitchCostTo1;
	}
}

using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace Helpers
{
	// Token: 0x02000028 RID: 40
	public static class NavigationHelper
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00010F3F File Offset: 0x0000F13F
		public static bool IsPositionValidForNavigationType(CampaignVec2 vec2, MobileParty.NavigationType navigationType)
		{
			return vec2.IsValid() && NavigationHelper.IsPositionValidForNavigationType(vec2.Face, navigationType);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00010F5C File Offset: 0x0000F15C
		public static bool IsPositionValidForNavigationType(PathFaceRecord face, MobileParty.NavigationType navigationType)
		{
			bool result = false;
			if (face.IsValid())
			{
				TerrainType faceTerrainType = Campaign.Current.MapSceneWrapper.GetFaceTerrainType(face);
				result = Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(faceTerrainType, navigationType);
			}
			return result;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00010F9D File Offset: 0x0000F19D
		public static bool CanPlayerNavigateToPosition(CampaignVec2 vec2, out MobileParty.NavigationType navigationType)
		{
			return Campaign.Current.Models.PartyNavigationModel.CanPlayerNavigateToPosition(vec2, out navigationType);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00010FB5 File Offset: 0x0000F1B5
		public static CampaignVec2 GetClosestNavMeshFaceCenterPositionForPosition(CampaignVec2 vec2, int[] excludedFaceIds)
		{
			return Campaign.Current.MapSceneWrapper.GetNearestFaceCenterForPosition(vec2, excludedFaceIds);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00010FCC File Offset: 0x0000F1CC
		public static NavigationHelper.EmbarkDisembarkData GetEmbarkDisembarkDataForTick(CampaignVec2 position, Vec2 direction)
		{
			CampaignVec2 campaignVec;
			CampaignVec2 transitionEndPosition;
			Vec2 pos;
			NavigationHelper.CalculateTransitionStartAndEndPosition(position, direction, out campaignVec, out transitionEndPosition, out pos);
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			if (transitionEndPosition.IsValid())
			{
				CampaignVec2 transitionStartPosition = campaignVec.IsValid() ? campaignVec : position;
				return new NavigationHelper.EmbarkDisembarkData(true, new CampaignVec2(pos, position.IsOnLand), transitionStartPosition, transitionEndPosition, false, false);
			}
			return NavigationHelper.EmbarkDisembarkData.Invalid;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00011024 File Offset: 0x0000F224
		public static NavigationHelper.EmbarkDisembarkData GetEmbarkAndDisembarkDataForPlayer(CampaignVec2 position, Vec2 direction, CampaignVec2 moveTargetPointOfTheParty, bool isMoveTargetOnLand)
		{
			IMapScene mapSceneWrapper = Campaign.Current.MapSceneWrapper;
			NavigationHelper.EmbarkDisembarkData embarkDisembarkDataForTick = NavigationHelper.GetEmbarkDisembarkDataForTick(position, direction);
			if (embarkDisembarkDataForTick.IsValidTransition)
			{
				PathFaceRecord face = position.Face;
				PathFaceRecord face2 = embarkDisembarkDataForTick.TransitionStartPosition.Face;
				bool flag = face2.IsValid() && Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(face2), MobileParty.NavigationType.Default);
				PathFaceRecord face3 = embarkDisembarkDataForTick.TransitionEndPosition.Face;
				bool flag2 = face3.IsValid() && Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(face3), MobileParty.NavigationType.Default);
				if (flag == flag2)
				{
					PathFaceRecord face4 = moveTargetPointOfTheParty.Face;
					Vec2 navigationMeshCenterPosition = mapSceneWrapper.GetNavigationMeshCenterPosition(face4);
					direction = moveTargetPointOfTheParty.ToVec2() + navigationMeshCenterPosition;
					direction.Normalize();
					CampaignVec2 position2 = new CampaignVec2(navigationMeshCenterPosition, moveTargetPointOfTheParty.IsOnLand);
					embarkDisembarkDataForTick = NavigationHelper.GetEmbarkDisembarkDataForTick(position2, direction);
					if (embarkDisembarkDataForTick.IsValidTransition)
					{
						face = position2.Face;
						face2 = embarkDisembarkDataForTick.TransitionStartPosition.Face;
						flag = (face2.IsValid() && Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(face2), MobileParty.NavigationType.Default));
						face3 = embarkDisembarkDataForTick.TransitionEndPosition.Face;
						flag2 = (face3.IsValid() && Campaign.Current.Models.PartyNavigationModel.IsTerrainTypeValidForNavigationType(mapSceneWrapper.GetFaceTerrainType(face3), MobileParty.NavigationType.Default));
					}
				}
				if (embarkDisembarkDataForTick.IsValidTransition)
				{
					PathFaceRecord face5 = embarkDisembarkDataForTick.TransitionStartPosition.Face;
					Vec2 navigationMeshCenterPosition2 = mapSceneWrapper.GetNavigationMeshCenterPosition(face5);
					Vec2 lastPositionOnNavMeshFaceForPointAndDirection = mapSceneWrapper.GetLastPositionOnNavMeshFaceForPointAndDirection(face, navigationMeshCenterPosition2, moveTargetPointOfTheParty.ToVec2() + navigationMeshCenterPosition2 * 10f);
					float num = moveTargetPointOfTheParty.Distance(lastPositionOnNavMeshFaceForPointAndDirection);
					float num2 = embarkDisembarkDataForTick.TransitionStartPosition.Distance(embarkDisembarkDataForTick.NavMeshEdgePosition);
					if (num < num2)
					{
						embarkDisembarkDataForTick.IsTargetingTheDeadZone = (flag != flag2);
						PathFaceRecord face6 = moveTargetPointOfTheParty.Face;
						embarkDisembarkDataForTick.IsTargetingOwnSideOfTheDeadZone = (embarkDisembarkDataForTick.IsTargetingTheDeadZone && face6.FaceIndex == face5.FaceIndex);
					}
				}
			}
			return embarkDisembarkDataForTick;
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00011230 File Offset: 0x0000F430
		private static void CalculateTransitionStartAndEndPosition(CampaignVec2 position, Vec2 direction, out CampaignVec2 transitionStartPosition, out CampaignVec2 transitionEndPosition, out Vec2 originalEdge)
		{
			Vec2 v = direction;
			Vec2 v2 = direction;
			v.RotateCCW(0.05f);
			v2.RotateCCW(-0.05f);
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(position.IsOnLand ? MobileParty.NavigationType.Default : MobileParty.NavigationType.Naval);
			PathFaceRecord face = position.Face;
			originalEdge = Campaign.Current.MapSceneWrapper.GetLastPointOnNavigationMeshFromPositionToDestination(face, position.ToVec2(), position.ToVec2() + direction, invalidTerrainTypesForNavigationType);
			Vec2 lastPointOnNavigationMeshFromPositionToDestination = Campaign.Current.MapSceneWrapper.GetLastPointOnNavigationMeshFromPositionToDestination(face, position.ToVec2(), position.ToVec2() + v, invalidTerrainTypesForNavigationType);
			Vec2 vec = Campaign.Current.MapSceneWrapper.GetLastPointOnNavigationMeshFromPositionToDestination(face, position.ToVec2(), position.ToVec2() + v2, invalidTerrainTypesForNavigationType) - lastPointOnNavigationMeshFromPositionToDestination;
			Vec2 vec2 = vec.LeftVec();
			Vec2 vec3 = vec.RightVec();
			vec2.Normalize();
			vec2 *= Campaign.Current.Models.PartyNavigationModel.GetEmbarkDisembarkThresholdDistance();
			vec3.Normalize();
			vec3 *= Campaign.Current.Models.PartyNavigationModel.GetEmbarkDisembarkThresholdDistance();
			transitionStartPosition = new CampaignVec2(vec3 + originalEdge, position.IsOnLand);
			transitionEndPosition = new CampaignVec2(vec2 + originalEdge, position.IsOnLand);
			if (transitionStartPosition.Face.IsValid() && transitionEndPosition.Face.IsValid())
			{
				transitionStartPosition = CampaignVec2.Invalid;
				transitionEndPosition = CampaignVec2.Invalid;
				return;
			}
			transitionStartPosition = new CampaignVec2(vec3 + originalEdge, position.IsOnLand);
			transitionEndPosition = new CampaignVec2(vec2 + originalEdge, !position.IsOnLand);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x00011420 File Offset: 0x0000F620
		public static CampaignVec2 FindPointAroundPosition(CampaignVec2 centerPosition, MobileParty.NavigationType navigationCapability, float maxDistance, float minDistance = 0f, bool requirePath = true, bool useUniformDistribution = false)
		{
			PathFaceRecord face = centerPosition.Face;
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationCapability);
			CampaignVec2 result = centerPosition;
			if (maxDistance > 0f)
			{
				Vec2 vec;
				Vec2 vec2;
				float num;
				Campaign.Current.MapSceneWrapper.GetMapBorders(out vec, out vec2, out num);
				Vec2 vec3 = new Vec2(MathF.Max(centerPosition.X - maxDistance, vec.x), MathF.Max(centerPosition.Y - maxDistance, vec.y));
				Vec2 vec4 = new Vec2(MathF.Min(centerPosition.X + maxDistance, vec2.x), MathF.Min(centerPosition.Y + maxDistance, vec2.y));
				maxDistance = MathF.Min(vec4.x - vec3.x, vec4.y - vec3.y) * 0.5f;
				for (int i = 0; i < 250; i++)
				{
					CampaignVec2 campaignVec = NavigationHelper.FindPointInCircle(centerPosition, minDistance, maxDistance, useUniformDistribution);
					if (campaignVec != centerPosition)
					{
						PathFaceRecord face2 = campaignVec.Face;
						if (face2.IsValid())
						{
							int regionSwitchCostFromLandToSea = Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea;
							int regionSwitchCostFromSeaToLand = Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand;
							if ((!requirePath || Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(face, face2, centerPosition.ToVec2(), campaignVec.ToVec2(), 0.3f, maxDistance, out num, invalidTerrainTypesForNavigationType, regionSwitchCostFromLandToSea, regionSwitchCostFromSeaToLand)) && NavigationHelper.IsPositionValidForNavigationType(campaignVec, navigationCapability))
							{
								result = campaignVec;
								break;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x000115B0 File Offset: 0x0000F7B0
		public static CampaignVec2 FindReachablePointAroundPosition(CampaignVec2 center, int[] excludedFaceIds, float maxDistance, float minDistance = 0f, bool useUniformDistribution = false)
		{
			CampaignVec2 result = center;
			if (maxDistance > 0f)
			{
				Vec2 vec;
				Vec2 vec2;
				float num;
				Campaign.Current.MapSceneWrapper.GetMapBorders(out vec, out vec2, out num);
				Vec2 vec3 = new Vec2(MathF.Max(center.X - maxDistance, vec.x), MathF.Max(center.Y - maxDistance, vec.y));
				Vec2 vec4 = new Vec2(MathF.Min(center.X + maxDistance, vec2.x), MathF.Min(center.Y + maxDistance, vec2.y));
				maxDistance = MathF.Min(vec4.x - vec3.x, vec4.y - vec3.y) * 0.5f;
				for (int i = 0; i < 250; i++)
				{
					CampaignVec2 campaignVec = NavigationHelper.FindPointInCircle(center, minDistance, maxDistance, useUniformDistribution);
					if (campaignVec != center && campaignVec.Face.IsValid() && Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(center.Face, campaignVec.Face, center.ToVec2(), campaignVec.ToVec2(), 0.3f, maxDistance, out num, excludedFaceIds, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand))
					{
						result = campaignVec;
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0001170C File Offset: 0x0000F90C
		public static CampaignVec2 FindReachablePointAroundPosition(CampaignVec2 center, MobileParty.NavigationType navigationCapability, float maxDistance, float minDistance = 0f, bool useUniformDistribution = false)
		{
			int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationCapability);
			return NavigationHelper.FindReachablePointAroundPosition(center, invalidTerrainTypesForNavigationType, maxDistance, minDistance, useUniformDistribution);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0001173C File Offset: 0x0000F93C
		public static CampaignVec2 FindPointInsideArea(Vec2 minBorder, Vec2 maxBorder, MobileParty.NavigationType navigationCapability)
		{
			Vec2 vec;
			Vec2 vec2;
			float num;
			Campaign.Current.MapSceneWrapper.GetMapBorders(out vec, out vec2, out num);
			CampaignVec2 result = CampaignVec2.Invalid;
			bool flag = false;
			for (int i = 0; i < 250; i++)
			{
				CampaignVec2 campaignVec = new CampaignVec2(new Vec2(MBRandom.RandomFloatRanged(minBorder.x, maxBorder.x), MBRandom.RandomFloatRanged(minBorder.y, maxBorder.y)), true);
				if (NavigationHelper.IsPositionValidForNavigationType(campaignVec, navigationCapability))
				{
					flag = true;
				}
				if (flag)
				{
					result = campaignVec;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000117BE File Offset: 0x0000F9BE
		public static bool IsPointInsideBorders(Vec2 point, Vec2 minBorders, Vec2 maxBorders)
		{
			return point.x < maxBorders.x && point.y < maxBorders.y && point.x > minBorders.x && point.y > minBorders.y;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000117FC File Offset: 0x0000F9FC
		public static CampaignVec2 FindPointInsideArea(Vec2 minBorders, Vec2 maxBorders, CampaignVec2 center, MobileParty.NavigationType navigationCapability, float maxDistance, float minDistance = 0f, bool requirePathFromCenter = false)
		{
			Vec2 vec;
			Vec2 vec2;
			float num;
			Campaign.Current.MapSceneWrapper.GetMapBorders(out vec, out vec2, out num);
			CampaignVec2 result = CampaignVec2.Invalid;
			float a = MathF.Max(minBorders.x, maxBorders.x);
			float a2 = MathF.Min(minBorders.x, maxBorders.x);
			float b = MathF.Max(minBorders.y, maxBorders.y);
			float b2 = MathF.Min(minBorders.y, maxBorders.y);
			Vec2 v = new Vec2(a2, b2);
			Vec2 v2 = new Vec2(a, b2);
			Vec2 v3 = new Vec2(a, b);
			Vec2 v4 = new Vec2(a2, b);
			float b3 = MathF.Max(MathF.Max(center.Distance(v), center.Distance(v2), center.Distance(v4)), center.Distance(v3));
			maxDistance = MathF.Min(maxDistance, b3);
			bool flag = false;
			CampaignVec2 campaignVec = CampaignVec2.Invalid;
			for (int i = 0; i < 250; i++)
			{
				campaignVec = NavigationHelper.FindPointInCircle(center, minDistance, maxDistance, false);
				if (NavigationHelper.IsPositionValidForNavigationType(campaignVec, navigationCapability) && NavigationHelper.IsPointInsideBorders(campaignVec.ToVec2(), minBorders, maxBorders))
				{
					flag = true;
				}
				if (flag && requirePathFromCenter)
				{
					int[] invalidTerrainTypesForNavigationType = Campaign.Current.Models.PartyNavigationModel.GetInvalidTerrainTypesForNavigationType(navigationCapability);
					if (!Campaign.Current.MapSceneWrapper.GetPathDistanceBetweenAIFaces(center.Face, campaignVec.Face, center.ToVec2(), campaignVec.ToVec2(), 0.3f, maxDistance, out num, invalidTerrainTypesForNavigationType, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromLandToSea, Campaign.Current.Models.MapDistanceModel.RegionSwitchCostFromSeaToLand))
					{
						flag = false;
					}
				}
				if (flag)
				{
					result = campaignVec;
					break;
				}
			}
			if (result.ToVec2() == Vec2.Invalid)
			{
				Debug.FailedAssert("Point should not be invalid!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.CampaignSystem\\Helpers.cs", "FindPointInsideArea", 10463);
				return NavigationHelper.FindPointInsideArea(minBorders, maxBorders, navigationCapability);
			}
			return result;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000119E4 File Offset: 0x0000FBE4
		private static CampaignVec2 FindPointInCircle(CampaignVec2 center, float min, float max, bool useUniformDistribution)
		{
			float angleInRadians = MBRandom.RandomFloatRanged(0f, 6.2831855f);
			Vec2 vec = Vec2.One.Normalized();
			vec.RotateCCW(angleInRadians);
			if (useUniformDistribution)
			{
				vec *= MathF.Sqrt(MBRandom.RandomFloat) * (max - min);
			}
			else
			{
				vec *= MBRandom.RandomFloatRanged(min, max);
			}
			return center + vec;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00011A48 File Offset: 0x0000FC48
		public static void GetInteractionDataForMainParty(Settlement settlement, out bool canNavigate, out MobileParty.NavigationType bestNavigationType, out bool isTargetingPort)
		{
			CampaignVec2 vec;
			if (MobileParty.MainParty.IsCurrentlyAtSea && settlement.HasPort)
			{
				isTargetingPort = true;
				vec = settlement.PortPosition;
			}
			else
			{
				isTargetingPort = false;
				vec = settlement.GatePosition;
			}
			canNavigate = NavigationHelper.CanPlayerNavigateToPosition(vec, out bestNavigationType);
		}

		// Token: 0x02000519 RID: 1305
		public class EmbarkDisembarkData
		{
			// Token: 0x06004E97 RID: 20119 RVA: 0x0018B9AB File Offset: 0x00189BAB
			public EmbarkDisembarkData(bool isValid, CampaignVec2 navMeshEdgePosition, CampaignVec2 transitionStartPosition, CampaignVec2 transitionEndPosition, bool isTargetingTheDeadZone, bool isTargetingOwnSideOfTheDeadZone)
			{
				this.IsValidTransition = isValid;
				this.NavMeshEdgePosition = navMeshEdgePosition;
				this.TransitionStartPosition = transitionStartPosition;
				this.TransitionEndPosition = transitionEndPosition;
				this.IsTargetingTheDeadZone = isTargetingTheDeadZone;
				this.IsTargetingOwnSideOfTheDeadZone = isTargetingOwnSideOfTheDeadZone;
			}

			// Token: 0x04001659 RID: 5721
			public static readonly NavigationHelper.EmbarkDisembarkData Invalid = new NavigationHelper.EmbarkDisembarkData(false, CampaignVec2.Invalid, CampaignVec2.Invalid, CampaignVec2.Invalid, false, false);

			// Token: 0x0400165A RID: 5722
			public bool IsValidTransition;

			// Token: 0x0400165B RID: 5723
			public CampaignVec2 NavMeshEdgePosition;

			// Token: 0x0400165C RID: 5724
			public CampaignVec2 TransitionStartPosition;

			// Token: 0x0400165D RID: 5725
			public CampaignVec2 TransitionEndPosition;

			// Token: 0x0400165E RID: 5726
			public bool IsTargetingTheDeadZone;

			// Token: 0x0400165F RID: 5727
			public bool IsTargetingOwnSideOfTheDeadZone;
		}
	}
}

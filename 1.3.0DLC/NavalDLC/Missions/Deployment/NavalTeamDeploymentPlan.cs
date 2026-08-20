using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Deployment
{
	// Token: 0x020000E4 RID: 228
	public class NavalTeamDeploymentPlan : ITeamDeploymentPlan
	{
		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x00084C00 File Offset: 0x00082E00
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x00084C08 File Offset: 0x00082E08
		public Team Team { get; private set; }

		// Token: 0x06001225 RID: 4645 RVA: 0x00084C14 File Offset: 0x00082E14
		internal NavalTeamDeploymentPlan(Mission mission, Team team)
		{
			this._mission = mission;
			this.Team = team;
			this._deploymentZoneFrame = MatrixFrame.Identity;
			this._deploymentBoundaries = new MBList<ValueTuple<string, MBList<Vec2>>>();
			this._meanBoundaryPositions = new MBList<Vec2>();
			bool isRiverPlan = mission.MissionTeamAIType == Mission.MissionTeamAITypeEnum.NavalBattle && this._mission.Scene.GetNavmeshFaceCountBetweenTwoIds(1, 1) > 0;
			bool isRaidPlan = mission.MissionTeamAIType == Mission.MissionTeamAITypeEnum.NavalRaid;
			this._initialPlan = NavalDeploymentPlan.CreatePlan(this._mission, team, isRiverPlan, isRaidPlan);
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00084C98 File Offset: 0x00082E98
		public void MakeDeploymentPlan(float spawnPathOffset, float targetOffset = 0f, FormationSceneSpawnEntry[,] formationSpawnEntries = null, bool isReinforcement = false)
		{
			this._initialPlan.MakeDeploymentPlan(spawnPathOffset, targetOffset, formationSpawnEntries);
			if (this._initialPlan.IsRiverPlan || this._initialPlan.IsRaidPlan)
			{
				float fixedWidth = this._initialPlan.IsRiverPlan ? 200f : 0f;
				this.ComputeDeploymentZoneFromFormations(false, false, fixedWidth);
				return;
			}
			this.ComputeDeploymentZoneFromFormations(true, true, 0f);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x00084D01 File Offset: 0x00082F01
		public void ClearPlan(bool isReinforcement = false)
		{
			this._initialPlan.ClearPlan();
			this._meanBoundaryPositions.Clear();
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x00084D19 File Offset: 0x00082F19
		public void ClearAddedShips()
		{
			this._initialPlan.ClearAddedShips();
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00084D26 File Offset: 0x00082F26
		internal void AddShip(FormationClass formationClass, IShipOrigin shipOrigin)
		{
			this._initialPlan.AddShip(formationClass, shipOrigin);
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x00084D35 File Offset: 0x00082F35
		internal bool RemoveShip(FormationClass formationIndex)
		{
			return this._initialPlan.RemoveShip(formationIndex);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x00084D43 File Offset: 0x00082F43
		public bool IsFirstPlan(bool isReinforcement = false)
		{
			return this._initialPlan.PlanCount == 1;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x00084D53 File Offset: 0x00082F53
		public bool IsPlanMade(bool isReinforcement = false)
		{
			return this._initialPlan.IsPlanMade;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00084D60 File Offset: 0x00082F60
		public int GetShipCount()
		{
			return this._initialPlan.ShipCount;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x00084D6D File Offset: 0x00082F6D
		public float GetSpawnPathOffset(bool isReinforcement = false)
		{
			return this._initialPlan.SpawnPathOffset;
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x00084D7A File Offset: 0x00082F7A
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		public MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries()
		{
			return this._deploymentBoundaries;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x00084D82 File Offset: 0x00082F82
		public MatrixFrame GetFormationsCenterFrameAndExtents(out Vec2 halfExtents, bool ignoreDimensionlessFormations = true)
		{
			return this._initialPlan.ComputeFormationsCenterFrameAndExtents(ignoreDimensionlessFormations, out halfExtents);
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00084D91 File Offset: 0x00082F91
		public float GetTargetOffset(bool isReinforcement = false)
		{
			return this._initialPlan.TargetOffset;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x00084D9E File Offset: 0x00082F9E
		public MatrixFrame GetDeploymentZoneFrame()
		{
			this.UpdateDeploymentFrameZ();
			return this._deploymentZoneFrame;
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x00084DAC File Offset: 0x00082FAC
		public bool HasDeploymentBoundaries()
		{
			return !this._deploymentBoundaries.IsEmpty<ValueTuple<string, MBList<Vec2>>>();
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x00084DBC File Offset: 0x00082FBC
		public IFormationDeploymentPlan GetFormationPlan(FormationClass fClass, bool isReinforcement = false)
		{
			return this._initialPlan.GetFormationPlan(fClass);
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00084DCA File Offset: 0x00082FCA
		public Vec3 GetMeanPosition(bool isReinforcement = false)
		{
			return this._initialPlan.MeanPosition;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00084DD8 File Offset: 0x00082FD8
		public bool IsPositionInsideDeploymentBoundaries(in Vec2 position, [TupleElementNames(new string[]
		{
			"id",
			"points"
		})] out ValueTuple<string, MBList<Vec2>> containingBoundaryTuple)
		{
			bool result = false;
			containingBoundaryTuple = new ValueTuple<string, MBList<Vec2>>("", null);
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (MBSceneUtilities.IsPointInsideBoundaries(position, item, 0.05f))
				{
					containingBoundaryTuple = valueTuple;
					result = true;
					break;
				}
			}
			return result;
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x00084E58 File Offset: 0x00083058
		public Vec2 GetClosestDeploymentBoundaryPosition(in Vec2 position)
		{
			Vec2 result = position;
			float num = float.MaxValue;
			foreach (ValueTuple<string, MBList<Vec2>> valueTuple in this._deploymentBoundaries)
			{
				MBList<Vec2> item = valueTuple.Item2;
				if (item.Count > 2)
				{
					Vec2 vec;
					float num2 = MBSceneUtilities.FindClosestPointToBoundaries(position, item, out vec);
					if (num2 < num)
					{
						num = num2;
						result = vec;
					}
				}
			}
			return result;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x00084ED8 File Offset: 0x000830D8
		public Vec2 GetMeanBoundaryPosition(int boundaryIndex = 0)
		{
			return this._meanBoundaryPositions[boundaryIndex];
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x00084EE8 File Offset: 0x000830E8
		private void ComputeDeploymentZoneFromFormations(bool addExtraWidthFromShipCount, bool useMaxDepth, float fixedWidth = 0f)
		{
			this._initialPlan.GetFirstValidFormationFrame(out this._deploymentZoneFrame, false);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			float num4 = 0f;
			for (int i = 0; i < 10; i++)
			{
				FormationClass fClass = (FormationClass)i;
				IFormationDeploymentPlan formationPlan = this.GetFormationPlan(fClass, false);
				if (formationPlan.HasFrame() && formationPlan.PlannedTroopCount > 0)
				{
					MatrixFrame frame = formationPlan.GetFrame();
					MatrixFrame matrixFrame = this._deploymentZoneFrame.TransformToLocal(frame);
					float num5 = formationPlan.PlannedDepth * 0.5f;
					float num6 = formationPlan.PlannedWidth * 0.5f;
					Vec3 s = matrixFrame.rotation.s;
					Vec3 f = matrixFrame.rotation.f;
					float num7 = MathF.Abs(s.x) * num6 + MathF.Abs(f.x) * num5;
					float num8 = MathF.Abs(s.y) * num6 + MathF.Abs(f.y) * num5;
					num = Math.Max(matrixFrame.origin.y + num8, num);
					num2 = Math.Min(matrixFrame.origin.y - num8, num2);
					num3 = Math.Max(matrixFrame.origin.x + num7, num3);
					num4 = Math.Min(matrixFrame.origin.x - num7, num4);
				}
			}
			num += 50f;
			num2 = MathF.Abs(num2) + 50f;
			this._deploymentZoneFrame.Advance(num);
			float a = (num3 + num4) * 0.5f;
			this._deploymentZoneFrame.Strafe(a);
			float num9 = num3 + MathF.Abs(num4);
			this._deploymentBoundaries.Clear();
			this._meanBoundaryPositions.Clear();
			float num10;
			if (fixedWidth > 1E-05f)
			{
				num10 = fixedWidth;
			}
			else
			{
				num10 = num9;
				if (addExtraWidthFromShipCount)
				{
					float num11 = 20f * (float)this._initialPlan.ShipCount;
					num10 += num11;
				}
				num10 = Math.Max(num10, 100f);
				num10 = Math.Min(num10, 400f);
			}
			float num12 = num + num2;
			float desiredDepth = useMaxDepth ? float.MaxValue : num12;
			foreach (KeyValuePair<string, ICollection<Vec2>> keyValuePair in this._mission.Boundaries)
			{
				string key = keyValuePair.Key;
				MBList<Vec2> mblist = DefaultTeamDeploymentPlan.ComputeDeploymentBoundariesFromMissionBoundaries(keyValuePair.Value, this._deploymentZoneFrame, num10, desiredDepth);
				this._deploymentBoundaries.Add(new ValueTuple<string, MBList<Vec2>>(key, mblist));
				Vec2 item = new Vec2(mblist.Average((Vec2 v) => v.x), mblist.Average((Vec2 v) => v.y));
				this._meanBoundaryPositions.Add(item);
			}
			this.UpdateDeploymentFrameZ();
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x000851E0 File Offset: 0x000833E0
		private void UpdateDeploymentFrameZ()
		{
			this._deploymentZoneFrame.origin.z = this._mission.Scene.GetWaterLevelAtPosition(this._deploymentZoneFrame.origin.AsVec2, true, false);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x00085214 File Offset: 0x00083414
		bool ITeamDeploymentPlan.IsPositionInsideDeploymentBoundaries(in Vec2 position, [TupleElementNames(new string[]
		{
			"id",
			"points"
		})] out ValueTuple<string, MBList<Vec2>> containingBoundaryTuple)
		{
			return this.IsPositionInsideDeploymentBoundaries(position, out containingBoundaryTuple);
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0008521E File Offset: 0x0008341E
		Vec2 ITeamDeploymentPlan.GetClosestDeploymentBoundaryPosition(in Vec2 position)
		{
			return this.GetClosestDeploymentBoundaryPosition(position);
		}

		// Token: 0x04000A68 RID: 2664
		public const float DeployZoneMinimumWidth = 100f;

		// Token: 0x04000A69 RID: 2665
		public const float DeployZoneMaximumWidth = 400f;

		// Token: 0x04000A6A RID: 2666
		public const float RiverDeployZoneMaximumWidth = 200f;

		// Token: 0x04000A6B RID: 2667
		public const float RiverDeployZoneMarginWidth = 10f;

		// Token: 0x04000A6C RID: 2668
		public const float DeployZoneForwardMargin = 50f;

		// Token: 0x04000A6D RID: 2669
		public const float DeployZoneBackwardsMargin = 50f;

		// Token: 0x04000A6E RID: 2670
		public const float DeployZoneExtraWidthPerShip = 20f;

		// Token: 0x04000A70 RID: 2672
		private Mission _mission;

		// Token: 0x04000A71 RID: 2673
		private readonly NavalDeploymentPlan _initialPlan;

		// Token: 0x04000A72 RID: 2674
		private MatrixFrame _deploymentZoneFrame;

		// Token: 0x04000A73 RID: 2675
		[TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		private readonly MBList<ValueTuple<string, MBList<Vec2>>> _deploymentBoundaries;

		// Token: 0x04000A74 RID: 2676
		private readonly MBList<Vec2> _meanBoundaryPositions;
	}
}

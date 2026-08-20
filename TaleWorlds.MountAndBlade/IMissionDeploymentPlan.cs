using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000219 RID: 537
	public interface IMissionDeploymentPlan
	{
		// Token: 0x06001F61 RID: 8033
		void Initialize();

		// Token: 0x06001F62 RID: 8034
		void ClearAll();

		// Token: 0x06001F63 RID: 8035
		void MakeDefaultDeploymentPlans();

		// Token: 0x06001F64 RID: 8036
		void MakeDeploymentPlan(Team team, float spawnPathOffset = 0f, float targetOffset = 0f);

		// Token: 0x06001F65 RID: 8037
		bool RemakeDeploymentPlan(Team team);

		// Token: 0x06001F66 RID: 8038
		void ClearDeploymentPlan(Team team);

		// Token: 0x06001F67 RID: 8039
		bool IsPlanMade(Team team);

		// Token: 0x06001F68 RID: 8040
		bool IsPlanMade(Team team, out bool isFirstPlan);

		// Token: 0x06001F69 RID: 8041
		bool IsPositionInsideDeploymentBoundaries(Team team, in Vec2 position);

		// Token: 0x06001F6A RID: 8042
		bool HasDeploymentBoundaries(Team team);

		// Token: 0x06001F6B RID: 8043
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries(Team team);

		// Token: 0x06001F6C RID: 8044
		bool SupportsReinforcements();

		// Token: 0x06001F6D RID: 8045
		void UpdateReinforcementPlan(Team team);

		// Token: 0x06001F6E RID: 8046
		bool SupportsNavmesh(Team team);

		// Token: 0x06001F6F RID: 8047
		bool HasPlayerSpawnFrame(BattleSideEnum battleSide);

		// Token: 0x06001F70 RID: 8048
		bool GetPlayerSpawnFrame(BattleSideEnum battleSide, out WorldPosition position, out Vec2 direction);

		// Token: 0x06001F71 RID: 8049
		Vec2 GetClosestDeploymentBoundaryPosition(Team team, in Vec2 position);

		// Token: 0x06001F72 RID: 8050
		void ProjectPositionToDeploymentBoundaries(Team team, ref WorldPosition position);

		// Token: 0x06001F73 RID: 8051
		bool GetPathDeploymentBoundaryIntersection(Team team, in WorldPosition startPosition, in WorldPosition endPosition, out WorldPosition intersection);

		// Token: 0x06001F74 RID: 8052
		MatrixFrame GetDeploymentZoneFrame(Team team);

		// Token: 0x06001F75 RID: 8053
		IFormationDeploymentPlan GetFormationPlan(Team team, FormationClass fClass, bool isReinforcement = false);

		// Token: 0x06001F76 RID: 8054
		MatrixFrame GetFormationsCenterFrameAndExtents(Team team, out Vec2 halfExtents, bool ignoreDimensionlessFormations = true);

		// Token: 0x06001F77 RID: 8055
		float GetSpawnPathOffset(Team team);

		// Token: 0x06001F78 RID: 8056
		MatrixFrame GetZoomFocusFrame(Team team);

		// Token: 0x06001F79 RID: 8057
		float GetZoomOffset(Team team, float fovAngle);
	}
}

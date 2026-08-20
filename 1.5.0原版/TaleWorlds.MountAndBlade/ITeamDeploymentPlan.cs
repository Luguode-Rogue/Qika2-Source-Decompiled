using System;
using System.Runtime.CompilerServices;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200021A RID: 538
	public interface ITeamDeploymentPlan
	{
		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001F7A RID: 8058
		Team Team { get; }

		// Token: 0x06001F7B RID: 8059
		void MakeDeploymentPlan(float spawnPathOffset = 0f, float targetOffset = 0f, FormationSceneSpawnEntry[,] formationSceneSpawnEntries = null, bool isReinforcement = false);

		// Token: 0x06001F7C RID: 8060
		void ClearPlan(bool isReinforcement = false);

		// Token: 0x06001F7D RID: 8061
		bool IsFirstPlan(bool isReinforcement = false);

		// Token: 0x06001F7E RID: 8062
		bool IsPlanMade(bool isReinforcement = false);

		// Token: 0x06001F7F RID: 8063
		[return: TupleElementNames(new string[]
		{
			"id",
			"points"
		})]
		MBReadOnlyList<ValueTuple<string, MBList<Vec2>>> GetDeploymentBoundaries();

		// Token: 0x06001F80 RID: 8064
		float GetSpawnPathOffset(bool isReinforcement = false);

		// Token: 0x06001F81 RID: 8065
		float GetTargetOffset(bool isReinforcement = false);

		// Token: 0x06001F82 RID: 8066
		MatrixFrame GetDeploymentZoneFrame();

		// Token: 0x06001F83 RID: 8067
		bool HasDeploymentBoundaries();

		// Token: 0x06001F84 RID: 8068
		IFormationDeploymentPlan GetFormationPlan(FormationClass formationIndex, bool isReinforcement = false);

		// Token: 0x06001F85 RID: 8069
		Vec3 GetMeanPosition(bool isReinforcement = false);

		// Token: 0x06001F86 RID: 8070
		bool IsPositionInsideDeploymentBoundaries(in Vec2 position, [TupleElementNames(new string[]
		{
			"id",
			"points"
		})] out ValueTuple<string, MBList<Vec2>> containingBoundaryTuple);

		// Token: 0x06001F87 RID: 8071
		Vec2 GetClosestDeploymentBoundaryPosition(in Vec2 position);
	}
}

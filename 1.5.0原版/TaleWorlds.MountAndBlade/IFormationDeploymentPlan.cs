using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000218 RID: 536
	public interface IFormationDeploymentPlan
	{
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001F56 RID: 8022
		FormationClass Class { get; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001F57 RID: 8023
		FormationClass SpawnClass { get; }

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001F58 RID: 8024
		float PlannedWidth { get; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001F59 RID: 8025
		float PlannedDepth { get; }

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001F5A RID: 8026
		int PlannedTroopCount { get; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001F5B RID: 8027
		bool HasDimensions { get; }

		// Token: 0x06001F5C RID: 8028
		bool HasFrame();

		// Token: 0x06001F5D RID: 8029
		MatrixFrame GetFrame();

		// Token: 0x06001F5E RID: 8030
		Vec3 GetPosition();

		// Token: 0x06001F5F RID: 8031
		Vec2 GetDirection();

		// Token: 0x06001F60 RID: 8032
		WorldPosition CreateNewDeploymentWorldPosition(WorldPosition.WorldPositionEnforcedCache worldPositionEnforcedCache);
	}
}

using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000142 RID: 322
	public interface IFormation
	{
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000FF8 RID: 4088
		float Interval { get; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000FF9 RID: 4089
		float Distance { get; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000FFA RID: 4090
		float UnitDiameter { get; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000FFB RID: 4091
		float MinimumInterval { get; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000FFC RID: 4092
		float MaximumInterval { get; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000FFD RID: 4093
		float MinimumDistance { get; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000FFE RID: 4094
		float MaximumDistance { get; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000FFF RID: 4095
		int? OverridenUnitCount { get; }

		// Token: 0x06001000 RID: 4096
		bool GetIsLocalPositionAvailable(Vec2 localPosition, Vec2? nearestAvailableUnitPositionLocal);

		// Token: 0x06001001 RID: 4097
		bool BatchUnitPositions(MBArrayList<Vec2i> orderedPositionIndices, MBArrayList<Vec2> orderedLocalPositions, MBList2D<int> availabilityTable, MBList2D<WorldPosition> globalPositionTable, int fileCount, int rankCount);

		// Token: 0x06001002 RID: 4098
		IFormationUnit GetClosestUnitTo(Vec2 localPosition, MBList<IFormationUnit> unitsWithSpaces = null, float? maxDistance = null);

		// Token: 0x06001003 RID: 4099
		IFormationUnit GetClosestUnitTo(IFormationUnit targetUnit, MBList<IFormationUnit> unitsWithSpaces = null, float? maxDistance = null);

		// Token: 0x06001004 RID: 4100
		void OnUnitAddedOrRemoved();

		// Token: 0x06001005 RID: 4101
		void SetUnitToFollow(IFormationUnit unit, IFormationUnit toFollow, Vec2 vector);
	}
}

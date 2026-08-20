using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000143 RID: 323
	public interface IFormationArrangement
	{
		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06001006 RID: 4102
		// (set) Token: 0x06001007 RID: 4103
		float Width { get; set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06001008 RID: 4104
		float Depth { get; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06001009 RID: 4105
		// (set) Token: 0x0600100A RID: 4106
		float FlankWidth { get; set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600100B RID: 4107
		float RankDepth { get; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600100C RID: 4108
		float MinimumWidth { get; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600100D RID: 4109
		float MaximumWidth { get; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x0600100E RID: 4110
		float MinimumFlankWidth { get; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x0600100F RID: 4111
		bool? IsLoose { get; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06001010 RID: 4112
		float IntervalMultiplier { get; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06001011 RID: 4113
		float DistanceMultiplier { get; }

		// Token: 0x06001012 RID: 4114
		IFormationUnit GetPlayerUnit();

		// Token: 0x06001013 RID: 4115
		MBReadOnlyList<IFormationUnit> GetAllUnits();

		// Token: 0x06001014 RID: 4116
		void GetAllUnits(in MBList<IFormationUnit> allUnitsListToBeFilledIn);

		// Token: 0x06001015 RID: 4117
		MBList<IFormationUnit> GetUnpositionedUnits();

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06001016 RID: 4118
		int UnitCount { get; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06001017 RID: 4119
		int RankCount { get; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06001018 RID: 4120
		int PositionedUnitCount { get; }

		// Token: 0x06001019 RID: 4121
		bool AddUnit(IFormationUnit unit);

		// Token: 0x0600101A RID: 4122
		void RemoveUnit(IFormationUnit unit);

		// Token: 0x0600101B RID: 4123
		IFormationUnit GetUnit(int fileIndex, int rankIndex);

		// Token: 0x0600101C RID: 4124
		void OnBatchRemoveStart();

		// Token: 0x0600101D RID: 4125
		void OnBatchRemoveEnd();

		// Token: 0x0600101E RID: 4126
		Vec2? GetLocalPositionOfUnitOrDefault(int unitIndex);

		// Token: 0x0600101F RID: 4127
		Vec2? GetLocalPositionOfUnitOrDefault(IFormationUnit unit);

		// Token: 0x06001020 RID: 4128
		Vec2? GetLocalPositionOfUnitOrDefaultWithAdjustment(IFormationUnit unit, float distanceBetweenAgentsAdjustment);

		// Token: 0x06001021 RID: 4129
		Vec2? GetLocalDirectionOfUnitOrDefault(int unitIndex);

		// Token: 0x06001022 RID: 4130
		Vec2? GetLocalDirectionOfUnitOrDefault(IFormationUnit unit);

		// Token: 0x06001023 RID: 4131
		WorldPosition? GetWorldPositionOfUnitOrDefault(int unitIndex);

		// Token: 0x06001024 RID: 4132
		WorldPosition? GetWorldPositionOfUnitOrDefault(IFormationUnit unit);

		// Token: 0x06001025 RID: 4133
		List<IFormationUnit> GetUnitsToPop(int count);

		// Token: 0x06001026 RID: 4134
		List<IFormationUnit> GetUnitsToPop(int count, Vec3 targetPosition);

		// Token: 0x06001027 RID: 4135
		IEnumerable<IFormationUnit> GetUnitsToPopWithCondition(int count, Func<IFormationUnit, bool> conditionFunction);

		// Token: 0x06001028 RID: 4136
		void SwitchUnitLocations(IFormationUnit firstUnit, IFormationUnit secondUnit);

		// Token: 0x06001029 RID: 4137
		void SwitchUnitLocationsWithUnpositionedUnit(IFormationUnit firstUnit, IFormationUnit secondUnit);

		// Token: 0x0600102A RID: 4138
		void SwitchUnitLocationsWithBackMostUnit(IFormationUnit unit);

		// Token: 0x0600102B RID: 4139
		IFormationUnit GetNeighborUnitOfLeftSide(IFormationUnit unit);

		// Token: 0x0600102C RID: 4140
		IFormationUnit GetNeighborUnitOfRightSide(IFormationUnit unit);

		// Token: 0x0600102D RID: 4141
		Vec2? GetLocalWallDirectionOfRelativeFormationLocation(IFormationUnit unit);

		// Token: 0x0600102E RID: 4142
		IEnumerable<Vec2> GetUnavailableUnitPositions();

		// Token: 0x0600102F RID: 4143
		float GetOccupationWidth(int unitCount);

		// Token: 0x06001030 RID: 4144
		Vec2? CreateNewPosition(int unitIndex);

		// Token: 0x06001031 RID: 4145
		void BeforeFormationFrameChange();

		// Token: 0x06001032 RID: 4146
		void OnFormationFrameChanged(bool updateCachedOrderedLocalPositions = false);

		// Token: 0x06001033 RID: 4147
		bool IsTurnBackwardsNecessary(Vec2 previousPosition, WorldPosition? newPosition, Vec2 previousDirection, bool hasNewDirection, Vec2? newDirection);

		// Token: 0x06001034 RID: 4148
		void TurnBackwards();

		// Token: 0x06001035 RID: 4149
		void OnFormationDispersed();

		// Token: 0x06001036 RID: 4150
		void Reset();

		// Token: 0x06001037 RID: 4151
		IFormationArrangement Clone(IFormation formation);

		// Token: 0x06001038 RID: 4152
		void DeepCopyFrom(IFormationArrangement arrangement);

		// Token: 0x06001039 RID: 4153
		void RearrangeTo(IFormationArrangement arrangement);

		// Token: 0x0600103A RID: 4154
		void RearrangeFrom(IFormationArrangement arrangement);

		// Token: 0x0600103B RID: 4155
		void RearrangeTransferUnits(IFormationArrangement arrangement);

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600103C RID: 4156
		// (remove) Token: 0x0600103D RID: 4157
		event Action OnWidthChanged;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600103E RID: 4158
		// (remove) Token: 0x0600103F RID: 4159
		event Action OnShapeChanged;

		// Token: 0x06001040 RID: 4160
		void ReserveMiddleFrontUnitPosition(IFormationUnit vanguard);

		// Token: 0x06001041 RID: 4161
		void ReleaseMiddleFrontUnitPosition();

		// Token: 0x06001042 RID: 4162
		Vec2 GetLocalPositionOfReservedUnitPosition();

		// Token: 0x06001043 RID: 4163
		void OnUnitLostMount(IFormationUnit unit);

		// Token: 0x06001044 RID: 4164
		float GetDirectionChangeTendencyOfUnit(IFormationUnit unit);

		// Token: 0x06001045 RID: 4165
		void UpdateLocalPositionErrors(bool recalculateErrors = true);

		// Token: 0x06001046 RID: 4166
		void OnTickOccasionally();

		// Token: 0x170003A9 RID: 937
		// (set) Token: 0x06001047 RID: 4167
		bool AreLocalPositionsDirty { set; }
	}
}

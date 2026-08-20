using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000149 RID: 329
	public class SquareFormation : LineFormation
	{
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x00030CDA File Offset: 0x0002EEDA
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x00030CF4 File Offset: 0x0002EEF4
		public override float Width
		{
			get
			{
				return SquareFormation.GetSideWidthFromUnitCount(this.UnitCountOfOuterSide, base.Interval, base.UnitDiameter);
			}
			set
			{
				this.FormFromBorderSideWidth(value);
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x00030D0A File Offset: 0x0002EF0A
		public override float Depth
		{
			get
			{
				return SquareFormation.GetSideWidthFromUnitCount(this.UnitCountOfOuterSide, base.Interval, base.UnitDiameter);
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x00030D24 File Offset: 0x0002EF24
		public override float MinimumWidth
		{
			get
			{
				int num;
				int maximumRankCount = SquareFormation.GetMaximumRankCount(base.GetUnitCountWithOverride(), out num);
				return SquareFormation.GetSideWidthFromUnitCount(this.GetUnitsPerSideFromRankCount(maximumRankCount), this.owner.MinimumInterval, base.UnitDiameter);
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x00030D5C File Offset: 0x0002EF5C
		public override float MaximumWidth
		{
			get
			{
				return SquareFormation.GetSideWidthFromUnitCount(this.GetUnitsPerSideFromRankCount(1), this.owner.MaximumInterval, base.UnitDiameter);
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x00030D7B File Offset: 0x0002EF7B
		private int UnitCountOfOuterSide
		{
			get
			{
				return MathF.Ceiling((float)base.FileCount / 4f) + 1;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x00030D91 File Offset: 0x0002EF91
		private int MaxRank
		{
			get
			{
				return (this.UnitCountOfOuterSide + 1) / 2;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x00030D9D File Offset: 0x0002EF9D
		private new float Distance
		{
			get
			{
				return base.Interval;
			}
		}

		// Token: 0x06001107 RID: 4359 RVA: 0x00030DA5 File Offset: 0x0002EFA5
		public SquareFormation(IFormation owner) : base(owner, true, true)
		{
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x00030DB0 File Offset: 0x0002EFB0
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new SquareFormation(formation);
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x00030DB8 File Offset: 0x0002EFB8
		public override void DeepCopyFrom(IFormationArrangement arrangement)
		{
			base.DeepCopyFrom(arrangement);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x00030DC4 File Offset: 0x0002EFC4
		public void FormFromBorderSideWidth(float borderSideWidth)
		{
			int unitCountPerSide = MathF.Max(1, (int)((borderSideWidth - base.UnitDiameter) / (base.Interval + base.UnitDiameter) + 1E-05f)) + 1;
			this.FormFromBorderUnitCountPerSide(unitCountPerSide);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x00030DFE File Offset: 0x0002EFFE
		public void FormFromBorderUnitCountPerSide(int unitCountPerSide)
		{
			if (unitCountPerSide == 1)
			{
				base.FlankWidth = base.UnitDiameter;
				return;
			}
			base.FlankWidth = (float)(4 * (unitCountPerSide - 1) - 1) * (base.Interval + base.UnitDiameter) + base.UnitDiameter;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x00030E34 File Offset: 0x0002F034
		public int GetUnitsPerSideFromRankCount(int rankCount)
		{
			int unitCountWithOverride = base.GetUnitCountWithOverride();
			int num;
			rankCount = MathF.Min(SquareFormation.GetMaximumRankCount(unitCountWithOverride, out num), rankCount);
			float f = (float)unitCountWithOverride / (4f * (float)rankCount) + (float)rankCount;
			int num2 = MathF.Ceiling(f);
			int num3 = MathF.Round(f);
			if (num3 < num2 && num3 * num3 == unitCountWithOverride)
			{
				num2 = num3;
			}
			if (num2 == 0)
			{
				num2 = 1;
			}
			return num2;
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x00030E88 File Offset: 0x0002F088
		protected static int GetMaximumRankCount(int unitCount, out int minimumFlankCount)
		{
			int num = (int)MathF.Sqrt((float)unitCount);
			if (num * num != unitCount)
			{
				num++;
			}
			minimumFlankCount = num;
			return MathF.Max(1, (num + 1) / 2);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x00030EB8 File Offset: 0x0002F0B8
		public void FormFromRankCount(int rankCount)
		{
			int unitsPerSideFromRankCount = this.GetUnitsPerSideFromRankCount(rankCount);
			this.FormFromBorderUnitCountPerSide(unitsPerSideFromRankCount);
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x00030ED4 File Offset: 0x0002F0D4
		private SquareFormation.Side GetSideOfUnitPosition(int fileIndex)
		{
			return (SquareFormation.Side)(fileIndex / (this.UnitCountOfOuterSide - 1));
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x00030EE0 File Offset: 0x0002F0E0
		private SquareFormation.Side? GetSideOfUnitPosition(int fileIndex, int rankIndex)
		{
			SquareFormation.Side sideOfUnitPosition = this.GetSideOfUnitPosition(fileIndex);
			if (rankIndex == 0)
			{
				return new SquareFormation.Side?(sideOfUnitPosition);
			}
			int num = this.UnitCountOfOuterSide - 2 * rankIndex;
			if (num == 1 && sideOfUnitPosition != SquareFormation.Side.Front)
			{
				return null;
			}
			int num2 = fileIndex % (this.UnitCountOfOuterSide - 1);
			int num3 = this.UnitCountOfOuterSide - num;
			num3 /= 2;
			if (num2 >= num3 && this.UnitCountOfOuterSide - num2 - 1 > num3)
			{
				return new SquareFormation.Side?(sideOfUnitPosition);
			}
			return null;
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x00030F5C File Offset: 0x0002F15C
		private Vec2 GetLocalPositionOfUnitAux(int fileIndex, int rankIndex, float usedInterval)
		{
			if (this.UnitCountOfOuterSide == 1)
			{
				return Vec2.Zero;
			}
			SquareFormation.Side sideOfUnitPosition = this.GetSideOfUnitPosition(fileIndex);
			float num = (float)(this.UnitCountOfOuterSide - 1) * (usedInterval + base.UnitDiameter);
			float num2 = (float)(fileIndex % (this.UnitCountOfOuterSide - 1)) * (usedInterval + base.UnitDiameter);
			float num3 = (float)rankIndex * (this.Distance + base.UnitDiameter);
			Vec2 vec;
			switch (sideOfUnitPosition)
			{
			case SquareFormation.Side.Front:
				vec = new Vec2(-num / 2f, 0f);
				vec += new Vec2(num2, -num3);
				break;
			case SquareFormation.Side.Right:
				vec = new Vec2(num / 2f, 0f);
				vec += new Vec2(-num3, -num2);
				break;
			case SquareFormation.Side.Rear:
				vec = new Vec2(num / 2f, -num);
				vec += new Vec2(-num2, num3);
				break;
			case SquareFormation.Side.Left:
				vec = new Vec2(-num / 2f, -num);
				vec += new Vec2(num3, num2);
				break;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\SquareFormation.cs", "GetLocalPositionOfUnitAux", 369);
				vec = Vec2.Zero;
				break;
			}
			return vec;
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x00031090 File Offset: 0x0002F290
		protected override Vec2 GetLocalPositionOfUnit(int fileIndex, int rankIndex)
		{
			int fileIndex2 = this.ShiftFileIndex(fileIndex);
			return this.GetLocalPositionOfUnitAux(fileIndex2, rankIndex, base.Interval);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x000310B4 File Offset: 0x0002F2B4
		protected override Vec2 GetLocalPositionOfUnitWithAdjustment(int fileIndex, int rankIndex, float distanceBetweenAgentsAdjustment)
		{
			int fileIndex2 = this.ShiftFileIndex(fileIndex);
			return this.GetLocalPositionOfUnitAux(fileIndex2, rankIndex, base.Interval + distanceBetweenAgentsAdjustment);
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x000310DC File Offset: 0x0002F2DC
		protected override Vec2 GetLocalDirectionOfUnit(int fileIndex, int rankIndex)
		{
			int fileIndex2 = this.ShiftFileIndex(fileIndex);
			switch (this.GetSideOfUnitPosition(fileIndex2))
			{
			case SquareFormation.Side.Front:
				return Vec2.Forward;
			case SquareFormation.Side.Right:
				return Vec2.Side;
			case SquareFormation.Side.Rear:
				return -Vec2.Forward;
			case SquareFormation.Side.Left:
				return -Vec2.Side;
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\SquareFormation.cs", "GetLocalDirectionOfUnit", 448);
				return Vec2.Forward;
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x00031154 File Offset: 0x0002F354
		public override Vec2? GetLocalDirectionOfUnitOrDefault(IFormationUnit unit)
		{
			if (unit.FormationFileIndex < 0 || unit.FormationRankIndex < 0)
			{
				return null;
			}
			return new Vec2?(this.GetLocalDirectionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex));
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x00031194 File Offset: 0x0002F394
		protected override bool IsUnitPositionRestrained(int fileIndex, int rankIndex)
		{
			if (base.IsUnitPositionRestrained(fileIndex, rankIndex))
			{
				return true;
			}
			if (rankIndex >= this.MaxRank)
			{
				return true;
			}
			int fileIndex2 = this.ShiftFileIndex(fileIndex);
			return this.GetSideOfUnitPosition(fileIndex2, rankIndex) == null;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x000311D4 File Offset: 0x0002F3D4
		protected override void MakeRestrainedPositionsUnavailable()
		{
			for (int i = 0; i < base.FileCount; i++)
			{
				for (int j = 0; j < base.RankCount; j++)
				{
					if (this.IsUnitPositionRestrained(i, j))
					{
						this.UnitPositionAvailabilities[i, j] = 1;
					}
				}
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0003121C File Offset: 0x0002F41C
		private SquareFormation.Side GetSideOfLocalPosition(Vec2 localPosition)
		{
			float num = (float)(this.UnitCountOfOuterSide - 1) * (base.Interval + base.UnitDiameter);
			Vec2 v = new Vec2(0f, -num / 2f);
			Vec2 vec = localPosition - v;
			vec.y *= (base.Interval + base.UnitDiameter) / (this.Distance + base.UnitDiameter);
			float num2 = vec.RotationInRadians;
			if (num2 < 0f)
			{
				num2 += 6.2831855f;
			}
			if (num2 <= 0.7863982f || num2 > 5.4987874f)
			{
				return SquareFormation.Side.Front;
			}
			if (num2 <= 2.3571944f)
			{
				return SquareFormation.Side.Left;
			}
			if (num2 <= 3.927991f)
			{
				return SquareFormation.Side.Rear;
			}
			return SquareFormation.Side.Right;
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x000312C4 File Offset: 0x0002F4C4
		protected override bool TryGetUnitPositionIndexFromLocalPosition(Vec2 localPosition, out int fileIndex, out int rankIndex)
		{
			SquareFormation.Side sideOfLocalPosition = this.GetSideOfLocalPosition(localPosition);
			float num = (float)(this.UnitCountOfOuterSide - 1) * (base.Interval + base.UnitDiameter);
			float num2;
			float num3;
			switch (sideOfLocalPosition)
			{
			case SquareFormation.Side.Front:
			{
				Vec2 vec = localPosition - new Vec2(-num / 2f, 0f);
				num2 = vec.x;
				num3 = -vec.y;
				break;
			}
			case SquareFormation.Side.Right:
			{
				Vec2 vec2 = localPosition - new Vec2(num / 2f, 0f);
				num2 = -vec2.y;
				num3 = -vec2.x;
				break;
			}
			case SquareFormation.Side.Rear:
			{
				Vec2 vec3 = localPosition - new Vec2(num / 2f, -num);
				num2 = -vec3.x;
				num3 = vec3.y;
				break;
			}
			case SquareFormation.Side.Left:
			{
				Vec2 vec4 = localPosition - new Vec2(-num / 2f, -num);
				num2 = vec4.y;
				num3 = vec4.x;
				break;
			}
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\SquareFormation.cs", "TryGetUnitPositionIndexFromLocalPosition", 575);
				num2 = 0f;
				num3 = 0f;
				break;
			}
			rankIndex = MathF.Round(num3 / (this.Distance + base.UnitDiameter));
			if (rankIndex < 0 || rankIndex >= base.RankCount || rankIndex >= this.MaxRank)
			{
				fileIndex = -1;
				return false;
			}
			int num4 = MathF.Round(num2 / (base.Interval + base.UnitDiameter));
			if (num4 >= this.UnitCountOfOuterSide - 1)
			{
				fileIndex = 1;
				return false;
			}
			int shiftedFileIndex = num4 + (this.UnitCountOfOuterSide - 1) * (int)sideOfLocalPosition;
			fileIndex = this.UnshiftFileIndex(shiftedFileIndex);
			return fileIndex >= 0 && fileIndex < base.FileCount;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x00031454 File Offset: 0x0002F654
		private int ShiftFileIndex(int fileIndex)
		{
			int num = this.UnitCountOfOuterSide + this.UnitCountOfOuterSide / 2 - 2;
			int num2 = fileIndex - num;
			if (num2 < 0)
			{
				num2 += (this.UnitCountOfOuterSide - 1) * 4;
			}
			return num2;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0003148C File Offset: 0x0002F68C
		private int UnshiftFileIndex(int shiftedFileIndex)
		{
			int num = this.UnitCountOfOuterSide + this.UnitCountOfOuterSide / 2 - 2;
			int num2 = shiftedFileIndex + num;
			if (num2 >= (this.UnitCountOfOuterSide - 1) * 4)
			{
				num2 -= (this.UnitCountOfOuterSide - 1) * 4;
			}
			return num2;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000314CA File Offset: 0x0002F6CA
		protected static float GetSideWidthFromUnitCount(int sideUnitCount, float interval, float unitDiameter)
		{
			if (sideUnitCount > 0)
			{
				return (float)(sideUnitCount - 1) * (interval + unitDiameter) + unitDiameter;
			}
			return 0f;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x000314E0 File Offset: 0x0002F6E0
		public override void TurnBackwards()
		{
			int num = base.FileCount / 2;
			for (int i = 0; i <= base.FileCount / 2; i++)
			{
				for (int j = 0; j < base.RankCount; j++)
				{
					int num2 = i + num;
					if (num2 < base.FileCount)
					{
						IFormationUnit unitAt = base.GetUnitAt(i, j);
						IFormationUnit unitAt2 = base.GetUnitAt(num2, j);
						if (unitAt != unitAt2)
						{
							if (unitAt != null && unitAt2 != null)
							{
								base.SwitchUnitLocations(unitAt, unitAt2);
							}
							else if (unitAt != null)
							{
								if (base.IsUnitPositionAvailable(num2, j))
								{
									base.RelocateUnit(unitAt, num2, j);
								}
							}
							else if (unitAt2 != null && base.IsUnitPositionAvailable(i, j))
							{
								base.RelocateUnit(unitAt2, i, j);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0003158D File Offset: 0x0002F78D
		protected override void UpdateFrontUnitTypeDelegate()
		{
		}

		// Token: 0x02000467 RID: 1127
		private enum Side
		{
			// Token: 0x04001A4F RID: 6735
			Front,
			// Token: 0x04001A50 RID: 6736
			Right,
			// Token: 0x04001A51 RID: 6737
			Rear,
			// Token: 0x04001A52 RID: 6738
			Left
		}
	}
}

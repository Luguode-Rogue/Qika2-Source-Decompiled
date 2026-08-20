using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200013D RID: 317
	public class CircularFormation : LineFormation
	{
		// Token: 0x06000F4C RID: 3916 RVA: 0x00029B88 File Offset: 0x00027D88
		public CircularFormation(IFormation owner) : base(owner, true, true)
		{
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00029B93 File Offset: 0x00027D93
		public override IFormationArrangement Clone(IFormation formation)
		{
			return new CircularFormation(formation);
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00029B9C File Offset: 0x00027D9C
		private float GetDistanceFromCenterOfRank(int rankIndex)
		{
			float num = this.Radius - (float)rankIndex * (base.Distance + base.UnitDiameter);
			if (num >= 0f)
			{
				return num;
			}
			return 0f;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x00029BD0 File Offset: 0x00027DD0
		protected override bool IsDeepenApplicable()
		{
			return this.Radius - (float)base.RankCount * (base.Distance + base.UnitDiameter) >= 0f;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x00029BF8 File Offset: 0x00027DF8
		protected override bool IsNarrowApplicable(int amount)
		{
			return ((float)(base.FileCount - 1 - amount) * (base.Interval + base.UnitDiameter) + base.UnitDiameter) / 6.2831855f - (float)base.RankCount * (base.Distance + base.UnitDiameter) >= 0f;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x00029C4C File Offset: 0x00027E4C
		private int GetUnitCountOfRank(int rankIndex)
		{
			if (rankIndex == 0)
			{
				return base.FileCount;
			}
			float distanceFromCenterOfRank = this.GetDistanceFromCenterOfRank(rankIndex);
			int b = MathF.Floor(6.2831855f * distanceFromCenterOfRank / (base.Interval + base.UnitDiameter));
			return MathF.Max(1, b);
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00029C8D File Offset: 0x00027E8D
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x00029C98 File Offset: 0x00027E98
		public override float Width
		{
			get
			{
				return this.Diameter;
			}
			set
			{
				float circumference = 3.1415927f * value;
				this.FormFromCircumference(circumference);
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00029CB6 File Offset: 0x00027EB6
		public override float Depth
		{
			get
			{
				return this.Diameter;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x00029CBE File Offset: 0x00027EBE
		private float Diameter
		{
			get
			{
				return 2f * this.Radius;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00029CCC File Offset: 0x00027ECC
		private float Radius
		{
			get
			{
				return (base.FlankWidth + base.Interval) / 6.2831855f;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00029CE4 File Offset: 0x00027EE4
		public override float MinimumWidth
		{
			get
			{
				int unitCountWithOverride = base.GetUnitCountWithOverride();
				int currentMaximumRankCount = this.GetCurrentMaximumRankCount(unitCountWithOverride);
				float radialInterval = this.owner.MinimumInterval + base.UnitDiameter;
				float distanceInterval = this.owner.MinimumDistance + base.UnitDiameter;
				return this.GetCircumferenceAux(unitCountWithOverride, currentMaximumRankCount, radialInterval, distanceInterval) / 3.1415927f;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x00029D38 File Offset: 0x00027F38
		public override float MaximumWidth
		{
			get
			{
				int unitCountWithOverride = base.GetUnitCountWithOverride();
				float num = this.owner.MaximumInterval + base.UnitDiameter;
				return MathF.Max(0f, (float)unitCountWithOverride * num) / 3.1415927f;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00029D73 File Offset: 0x00027F73
		private int MaxRank
		{
			get
			{
				return MathF.Floor(this.Radius / (base.Distance + base.UnitDiameter));
			}
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00029D90 File Offset: 0x00027F90
		protected override bool IsUnitPositionRestrained(int fileIndex, int rankIndex)
		{
			if (base.IsUnitPositionRestrained(fileIndex, rankIndex))
			{
				return true;
			}
			if (rankIndex > this.MaxRank)
			{
				return true;
			}
			int unitCountOfRank = this.GetUnitCountOfRank(rankIndex);
			int num = (base.FileCount - unitCountOfRank) / 2;
			return fileIndex < num || fileIndex >= num + unitCountOfRank;
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00029DD4 File Offset: 0x00027FD4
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

		// Token: 0x06000F5C RID: 3932 RVA: 0x00029E1C File Offset: 0x0002801C
		protected override Vec2 GetLocalDirectionOfUnit(int fileIndex, int rankIndex)
		{
			int unitCountOfRank = this.GetUnitCountOfRank(rankIndex);
			int num = (base.FileCount - unitCountOfRank) / 2;
			Vec2 result = Vec2.FromRotation((float)((fileIndex - num) * 2) * 3.1415927f / (float)unitCountOfRank + 3.1415927f);
			result.x *= -1f;
			return result;
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00029E68 File Offset: 0x00028068
		public override Vec2? GetLocalDirectionOfUnitOrDefault(IFormationUnit unit)
		{
			if (unit.FormationFileIndex < 0 || unit.FormationRankIndex < 0)
			{
				return null;
			}
			return new Vec2?(this.GetLocalDirectionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex));
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x00029EA8 File Offset: 0x000280A8
		protected override Vec2 GetLocalPositionOfUnit(int fileIndex, int rankIndex)
		{
			Vec2 v = new Vec2(0f, -this.Radius);
			Vec2 localDirectionOfUnit = this.GetLocalDirectionOfUnit(fileIndex, rankIndex);
			float distanceFromCenterOfRank = this.GetDistanceFromCenterOfRank(rankIndex);
			return v + localDirectionOfUnit * distanceFromCenterOfRank;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x00029EE3 File Offset: 0x000280E3
		protected override Vec2 GetLocalPositionOfUnitWithAdjustment(int fileIndex, int rankIndex, float distanceBetweenAgentsAdjustment)
		{
			return this.GetLocalPositionOfUnit(fileIndex, rankIndex);
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x00029EF0 File Offset: 0x000280F0
		protected override bool TryGetUnitPositionIndexFromLocalPosition(Vec2 localPosition, out int fileIndex, out int rankIndex)
		{
			Vec2 v = new Vec2(0f, -this.Radius);
			Vec2 vec = localPosition - v;
			float length = vec.Length;
			rankIndex = MathF.Round((length - this.Radius) / (base.Distance + base.UnitDiameter) * -1f);
			if (rankIndex < 0 || rankIndex >= base.RankCount)
			{
				fileIndex = -1;
				return false;
			}
			if (this.Radius - (float)rankIndex * (base.Distance + base.UnitDiameter) < 0f)
			{
				fileIndex = -1;
				return false;
			}
			int unitCountOfRank = this.GetUnitCountOfRank(rankIndex);
			int num = (base.FileCount - unitCountOfRank) / 2;
			vec.x *= -1f;
			float num2 = vec.RotationInRadians;
			num2 -= 3.1415927f;
			if (num2 < 0f)
			{
				num2 += 6.2831855f;
			}
			int num3 = MathF.Round(num2 / 2f / 3.1415927f * (float)unitCountOfRank);
			fileIndex = num3 + num;
			return fileIndex >= 0 && fileIndex < base.FileCount;
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x00029FF8 File Offset: 0x000281F8
		protected int GetCurrentMaximumRankCount(int unitCount)
		{
			int num = 0;
			int i = 0;
			float num2 = base.Interval + base.UnitDiameter;
			float num3 = base.Distance + base.UnitDiameter;
			while (i < unitCount)
			{
				float num4 = (float)num * num3;
				int b = (int)(6.2831855f * num4 / num2);
				i += MathF.Max(1, b);
				num++;
			}
			return MathF.Max(num, 1);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0002A054 File Offset: 0x00028254
		public float GetCircumferenceFromRankCount(int rankCount)
		{
			int unitCountWithOverride = base.GetUnitCountWithOverride();
			rankCount = MathF.Min(this.GetCurrentMaximumRankCount(unitCountWithOverride), rankCount);
			float radialInterval = base.Interval + base.UnitDiameter;
			float distanceInterval = base.Distance + base.UnitDiameter;
			return this.GetCircumferenceAux(unitCountWithOverride, rankCount, radialInterval, distanceInterval);
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x0002A0A0 File Offset: 0x000282A0
		public void FormFromCircumference(float circumference)
		{
			int unitCountWithOverride = base.GetUnitCountWithOverride();
			int currentMaximumRankCount = this.GetCurrentMaximumRankCount(unitCountWithOverride);
			float num = base.Interval + base.UnitDiameter;
			float distanceInterval = base.Distance + base.UnitDiameter;
			float circumferenceAux = this.GetCircumferenceAux(unitCountWithOverride, currentMaximumRankCount, num, distanceInterval);
			float maxValue = MathF.Max(0f, (float)unitCountWithOverride * num);
			circumference = MBMath.ClampFloat(circumference, circumferenceAux, maxValue);
			base.FlankWidth = Math.Max(circumference - base.Interval, base.UnitDiameter);
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x0002A11C File Offset: 0x0002831C
		protected float GetCircumferenceAux(int unitCount, int rankCount, float radialInterval, float distanceInterval)
		{
			float num = (float)(6.283185307179586 * (double)distanceInterval);
			float num2 = MathF.Max(0f, (float)unitCount * radialInterval);
			float num3;
			int unitCountAux;
			do
			{
				num3 = num2;
				num2 = MathF.Max(0f, num3 - num);
				unitCountAux = CircularFormation.GetUnitCountAux(num2, rankCount, radialInterval, distanceInterval);
			}
			while (unitCountAux > unitCount && num3 > 0f);
			return num3;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x0002A170 File Offset: 0x00028370
		private static int GetUnitCountAux(float circumference, int rankCount, float radialInterval, float distanceInterval)
		{
			int num = 0;
			double num2 = 6.283185307179586 * (double)distanceInterval;
			for (int i = 1; i <= rankCount; i++)
			{
				num += (int)(Math.Max(0.0, (double)circumference - (double)(rankCount - i) * num2) / (double)radialInterval);
			}
			return num;
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x0002A1B7 File Offset: 0x000283B7
		protected override void UpdateFrontUnitTypeDelegate()
		{
		}
	}
}

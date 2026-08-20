using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200013F RID: 319
	public class ColumnFormation : IFormationArrangement
	{
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x0002A24B File Offset: 0x0002844B
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x0002A253 File Offset: 0x00028453
		public IFormationUnit Vanguard
		{
			get
			{
				return this._vanguard;
			}
			private set
			{
				this.SetVanguard(value);
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x0002A25C File Offset: 0x0002845C
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x0002A264 File Offset: 0x00028464
		public int ColumnCount
		{
			get
			{
				return this.FileCount;
			}
			set
			{
				this.SetColumnCount(value);
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x0002A26D File Offset: 0x0002846D
		protected int FileCount
		{
			get
			{
				return this._units2D.Count1;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0002A27A File Offset: 0x0002847A
		public int RankCount
		{
			get
			{
				return this._units2D.Count2;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x0002A287 File Offset: 0x00028487
		public int VanguardFileIndex
		{
			get
			{
				if (this.FileCount % 2 != 0)
				{
					return this.FileCount / 2;
				}
				if (this.isExpandingFromRightSide)
				{
					return this.FileCount / 2 - 1;
				}
				return this.FileCount / 2;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0002A2B7 File Offset: 0x000284B7
		protected float Distance
		{
			get
			{
				return this.owner.Distance;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x0002A2C4 File Offset: 0x000284C4
		public float DistanceMultiplier
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0002A2CB File Offset: 0x000284CB
		protected float Interval
		{
			get
			{
				return this.owner.Interval;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0002A2D8 File Offset: 0x000284D8
		public float IntervalMultiplier
		{
			get
			{
				return 1.5f;
			}
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0002A2E0 File Offset: 0x000284E0
		public ColumnFormation(IFormation ownerFormation, IFormationUnit vanguard = null, int columnCount = 1)
		{
			this.owner = ownerFormation;
			this._units2D = new MBList2D<IFormationUnit>(columnCount, 1);
			this._units2DWorkspace = new MBList2D<IFormationUnit>(columnCount, 1);
			this.ReconstructUnitsFromUnits2D();
			this._vanguard = vanguard;
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0002A338 File Offset: 0x00028538
		public IFormationArrangement Clone(IFormation formation)
		{
			return new ColumnFormation(formation, this.Vanguard, this.ColumnCount);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0002A34C File Offset: 0x0002854C
		public void DeepCopyFrom(IFormationArrangement arrangement)
		{
			this.UnitPositionsOnVanguardFileIndex = (arrangement as ColumnFormation).GetUnitPositionsOnVanguardFileIndex();
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0002A35F File Offset: 0x0002855F
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x0002A367 File Offset: 0x00028567
		public float Width
		{
			get
			{
				return this.FlankWidth;
			}
			set
			{
				this.FlankWidth = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0002A370 File Offset: 0x00028570
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0002A3A0 File Offset: 0x000285A0
		public float FlankWidth
		{
			get
			{
				return (float)(this.FileCount - 1) * (this.owner.Interval + this.owner.UnitDiameter) + this.owner.UnitDiameter;
			}
			set
			{
				int num = MathF.Max(0, (int)((value - this.owner.UnitDiameter) / (this.owner.Interval + this.owner.UnitDiameter) + 1E-05f)) + 1;
				num = MathF.Max(num, 1);
				this.SetColumnCount(num);
				Action onWidthChanged = this.OnWidthChanged;
				if (onWidthChanged == null)
				{
					return;
				}
				onWidthChanged();
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0002A401 File Offset: 0x00028601
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0002A409 File Offset: 0x00028609
		public List<Vec2> UnitPositionsOnVanguardFileIndex { get; private set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x0002A412 File Offset: 0x00028612
		public float Depth
		{
			get
			{
				return this.RankDepth;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0002A41A File Offset: 0x0002861A
		public float RankDepth
		{
			get
			{
				return (float)(this.RankCount - 1) * (this.Distance + this.owner.UnitDiameter) + this.owner.UnitDiameter;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0002A444 File Offset: 0x00028644
		public float MinimumWidth
		{
			get
			{
				return this.MinimumFlankWidth;
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0002A44C File Offset: 0x0002864C
		public IFormationUnit GetPlayerUnit()
		{
			return this._allUnits.FirstOrDefault((IFormationUnit unit) => unit.IsPlayerUnit);
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0002A478 File Offset: 0x00028678
		public float MaximumWidth
		{
			get
			{
				return (float)(this.UnitCount - 1) * (this.owner.UnitDiameter + this.owner.Interval) + this.owner.UnitDiameter;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0002A4A8 File Offset: 0x000286A8
		public float MinimumFlankWidth
		{
			get
			{
				return (float)(MathF.Max(1, MathF.Ceiling(MathF.Sqrt((float)(this.UnitCount / ColumnFormation.ArrangementAspectRatio)))) - 1) * (this.owner.UnitDiameter + this.owner.Interval) + this.owner.UnitDiameter;
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0002A4F9 File Offset: 0x000286F9
		public MBReadOnlyList<IFormationUnit> GetAllUnits()
		{
			return this._allUnits;
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0002A501 File Offset: 0x00028701
		public void GetAllUnits(in MBList<IFormationUnit> allUnitsListToBeFilledIn)
		{
			allUnitsListToBeFilledIn.Clear();
			allUnitsListToBeFilledIn.AddRange(this._allUnits);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0002A517 File Offset: 0x00028717
		public MBList<IFormationUnit> GetUnpositionedUnits()
		{
			return null;
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000F88 RID: 3976 RVA: 0x0002A51A File Offset: 0x0002871A
		public bool? IsLoose
		{
			get
			{
				return new bool?(false);
			}
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0002A524 File Offset: 0x00028724
		private bool IsUnitPositionAvailable(int fileIndex, int rankIndex)
		{
			if (this.IsMiddleFrontUnitPositionReserved)
			{
				ValueTuple<int, int> middleFrontUnitPosition = this.GetMiddleFrontUnitPosition();
				if (fileIndex == middleFrontUnitPosition.Item1 && rankIndex == middleFrontUnitPosition.Item2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0002A558 File Offset: 0x00028758
		private bool GetNextVacancy(out int fileIndex, out int rankIndex)
		{
			if (this.RankCount == 0)
			{
				fileIndex = -1;
				rankIndex = -1;
				return false;
			}
			rankIndex = this.RankCount - 1;
			for (int i = 0; i < this.ColumnCount; i++)
			{
				int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide ^ this.ColumnCount % 2 == 1);
				fileIndex = this.VanguardFileIndex + columnOffsetFromColumnIndex;
				if (this._units2D[fileIndex, rankIndex] == null && this.IsUnitPositionAvailable(fileIndex, rankIndex))
				{
					return true;
				}
			}
			fileIndex = -1;
			rankIndex = -1;
			return false;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0002A5DC File Offset: 0x000287DC
		private IFormationUnit GetLastUnit()
		{
			if (this.RankCount == 0)
			{
				return null;
			}
			int index = this.RankCount - 1;
			for (int i = this.ColumnCount - 1; i >= 0; i--)
			{
				int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
				int index2 = this.VanguardFileIndex + columnOffsetFromColumnIndex;
				IFormationUnit formationUnit = this._units2D[index2, index];
				if (formationUnit != null)
				{
					return formationUnit;
				}
			}
			return null;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0002A63C File Offset: 0x0002883C
		private void Deepen()
		{
			ColumnFormation.Deepen(this);
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x0002A644 File Offset: 0x00028844
		private void ReconstructUnitsFromUnits2D()
		{
			if (this._allUnits == null)
			{
				this._allUnits = new MBList<IFormationUnit>();
			}
			this._allUnits.Clear();
			for (int i = 0; i < this._units2D.Count1; i++)
			{
				for (int j = 0; j < this._units2D.Count2; j++)
				{
					if (this._units2D[i, j] != null)
					{
						this._allUnits.Add(this._units2D[i, j]);
					}
				}
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x0002A6C4 File Offset: 0x000288C4
		private static void Deepen(ColumnFormation formation)
		{
			formation._units2DWorkspace.ResetWithNewCount(formation.FileCount, formation.RankCount + 1);
			for (int i = 0; i < formation.FileCount; i++)
			{
				formation._units2D.CopyRowTo(i, 0, formation._units2DWorkspace, i, 0, formation.RankCount);
			}
			MBList2D<IFormationUnit> units2D = formation._units2D;
			formation._units2D = formation._units2DWorkspace;
			formation._units2DWorkspace = units2D;
			formation.ReconstructUnitsFromUnits2D();
			Action onShapeChanged = formation.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x0002A746 File Offset: 0x00028946
		private void Shorten()
		{
			ColumnFormation.Shorten(this);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x0002A750 File Offset: 0x00028950
		private static void Shorten(ColumnFormation formation)
		{
			formation._units2DWorkspace.ResetWithNewCount(formation.FileCount, formation.RankCount - 1);
			for (int i = 0; i < formation.FileCount; i++)
			{
				formation._units2D.CopyRowTo(i, 0, formation._units2DWorkspace, i, 0, formation.RankCount - 1);
			}
			MBList2D<IFormationUnit> units2D = formation._units2D;
			formation._units2D = formation._units2DWorkspace;
			formation._units2DWorkspace = units2D;
			formation.ReconstructUnitsFromUnits2D();
			Action onShapeChanged = formation.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x0002A7D4 File Offset: 0x000289D4
		public bool AddUnit(IFormationUnit unit)
		{
			int num = 0;
			bool flag = false;
			while (!flag && num < 100)
			{
				num++;
				if (num > 10)
				{
					Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\ColumnFormation.cs", "AddUnit", 382);
				}
				int num2;
				int num3;
				if (this.GetNextVacancy(out num2, out num3))
				{
					unit.FormationFileIndex = num2;
					unit.FormationRankIndex = num3;
					this._units2D[num2, num3] = unit;
					this.ReconstructUnitsFromUnits2D();
					flag = true;
				}
				else
				{
					this.Deepen();
				}
			}
			if (flag)
			{
				int columnOffset;
				IFormationUnit unitToFollow = this.GetUnitToFollow(unit, out columnOffset);
				this.SetUnitToFollow(unit, unitToFollow, columnOffset);
				Action onShapeChanged = this.OnShapeChanged;
				if (onShapeChanged != null)
				{
					onShapeChanged();
				}
			}
			return flag;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0002A876 File Offset: 0x00028A76
		private IFormationUnit TryGetUnit(int fileIndex, int rankIndex)
		{
			if (fileIndex >= 0 && fileIndex < this.FileCount && rankIndex >= 0 && rankIndex < this.RankCount)
			{
				return this._units2D[fileIndex, rankIndex];
			}
			return null;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0002A8A4 File Offset: 0x00028AA4
		private void AdjustFollowDataOfUnitPosition(int fileIndex, int rankIndex)
		{
			IFormationUnit formationUnit = this._units2D[fileIndex, rankIndex];
			if (fileIndex == this.VanguardFileIndex)
			{
				if (formationUnit != null)
				{
					IFormationUnit formationUnit2 = this.TryGetUnit(fileIndex, rankIndex - 1);
					this.SetUnitToFollow(formationUnit, formationUnit2 ?? this.Vanguard, 0);
				}
				for (int i = 1; i < this.ColumnCount; i++)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
					IFormationUnit formationUnit3 = this._units2D[fileIndex + columnOffsetFromColumnIndex, rankIndex];
					if (formationUnit3 != null)
					{
						this.SetUnitToFollow(formationUnit3, formationUnit ?? this.Vanguard, columnOffsetFromColumnIndex);
					}
				}
				IFormationUnit formationUnit4 = this.TryGetUnit(fileIndex, rankIndex + 1);
				if (formationUnit4 != null)
				{
					this.SetUnitToFollow(formationUnit4, formationUnit ?? this.Vanguard, 0);
					return;
				}
			}
			else if (formationUnit != null)
			{
				IFormationUnit formationUnit5 = this._units2D[this.VanguardFileIndex, rankIndex];
				int columnOffsetFromColumnIndex2 = ColumnFormation.GetColumnOffsetFromColumnIndex(fileIndex, this.isExpandingFromRightSide);
				this.SetUnitToFollow(formationUnit, formationUnit5 ?? this.Vanguard, columnOffsetFromColumnIndex2);
			}
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0002A994 File Offset: 0x00028B94
		private void ShiftUnitsForward(int fileIndex, int rankIndex)
		{
			for (;;)
			{
				IFormationUnit formationUnit = this.TryGetUnit(fileIndex, rankIndex + 1);
				if (formationUnit == null)
				{
					break;
				}
				IFormationUnit formationUnit2 = formationUnit;
				int formationRankIndex = formationUnit2.FormationRankIndex;
				formationUnit2.FormationRankIndex = formationRankIndex - 1;
				this._units2D[fileIndex, rankIndex] = formationUnit;
				this._units2D[fileIndex, rankIndex + 1] = null;
				this.ReconstructUnitsFromUnits2D();
				this.AdjustFollowDataOfUnitPosition(fileIndex, rankIndex);
				rankIndex++;
			}
			int num = 0;
			if (rankIndex == this.RankCount - 1)
			{
				for (int i = 0; i < this.ColumnCount; i++)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
					if (this.VanguardFileIndex + columnOffsetFromColumnIndex == fileIndex)
					{
						num = i + 1;
					}
				}
			}
			IFormationUnit formationUnit3 = null;
			for (int j = this.ColumnCount - 1; j >= num; j--)
			{
				int columnOffsetFromColumnIndex2 = ColumnFormation.GetColumnOffsetFromColumnIndex(j, this.isExpandingFromRightSide);
				int index = this.VanguardFileIndex + columnOffsetFromColumnIndex2;
				formationUnit3 = this._units2D[index, this.RankCount - 1];
				if (formationUnit3 != null)
				{
					break;
				}
			}
			if (formationUnit3 != null)
			{
				this._units2D[formationUnit3.FormationFileIndex, formationUnit3.FormationRankIndex] = null;
				formationUnit3.FormationFileIndex = fileIndex;
				formationUnit3.FormationRankIndex = rankIndex;
				this._units2D[fileIndex, rankIndex] = formationUnit3;
				this.ReconstructUnitsFromUnits2D();
				this.AdjustFollowDataOfUnitPosition(fileIndex, rankIndex);
			}
			if (this.IsLastRankEmpty())
			{
				this.Shorten();
			}
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0002AAE4 File Offset: 0x00028CE4
		private void ShiftUnitsBackwardForMakingRoomForVanguard(int fileIndex, int rankIndex)
		{
			if (this.RankCount == 1)
			{
				bool flag = false;
				int num = -1;
				for (int i = 0; i < this.ColumnCount; i++)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
					if (this._units2D[this.VanguardFileIndex + columnOffsetFromColumnIndex, 0] == null)
					{
						flag = true;
						num = this.VanguardFileIndex + columnOffsetFromColumnIndex;
						break;
					}
				}
				if (flag)
				{
					IFormationUnit formationUnit = this._units2D[fileIndex, rankIndex];
					this._units2D[fileIndex, rankIndex] = null;
					this._units2D[num, 0] = formationUnit;
					this.ReconstructUnitsFromUnits2D();
					formationUnit.FormationFileIndex = num;
					formationUnit.FormationRankIndex = 0;
					return;
				}
				ColumnFormation.Deepen(this);
				IFormationUnit formationUnit2 = this._units2D[fileIndex, rankIndex];
				this._units2D[fileIndex, rankIndex] = null;
				this._units2D[fileIndex, rankIndex + 1] = formationUnit2;
				this.ReconstructUnitsFromUnits2D();
				IFormationUnit formationUnit3 = formationUnit2;
				int formationRankIndex = formationUnit3.FormationRankIndex;
				formationUnit3.FormationRankIndex = formationRankIndex + 1;
				return;
			}
			else
			{
				int num2 = rankIndex;
				IFormationUnit formationUnit4 = null;
				for (rankIndex = this.RankCount - 1; rankIndex >= num2; rankIndex--)
				{
					IFormationUnit formationUnit5 = this._units2D[fileIndex, rankIndex];
					this.TryGetUnit(fileIndex, rankIndex + 1);
					this._units2D[fileIndex, rankIndex] = null;
					if (rankIndex + 1 < this.RankCount)
					{
						IFormationUnit formationUnit6 = formationUnit5;
						int formationRankIndex = formationUnit6.FormationRankIndex;
						formationUnit6.FormationRankIndex = formationRankIndex + 1;
						this._units2D[fileIndex, rankIndex + 1] = formationUnit5;
					}
					else
					{
						formationUnit4 = formationUnit5;
						if (formationUnit4 != null)
						{
							formationUnit4.FormationFileIndex = -1;
							formationUnit4.FormationRankIndex = -1;
						}
					}
					this.ReconstructUnitsFromUnits2D();
				}
				for (rankIndex = this.RankCount - 1; rankIndex >= num2; rankIndex--)
				{
					this.AdjustFollowDataOfUnitPosition(fileIndex, rankIndex);
				}
				if (formationUnit4 != null)
				{
					this.AddUnit(formationUnit4);
				}
				Action onShapeChanged = this.OnShapeChanged;
				if (onShapeChanged == null)
				{
					return;
				}
				onShapeChanged();
				return;
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0002ACA8 File Offset: 0x00028EA8
		private bool IsLastRankEmpty()
		{
			if (this.RankCount == 0)
			{
				return false;
			}
			for (int i = 0; i < this.FileCount; i++)
			{
				if (this._units2D[i, this.RankCount - 1] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0002ACEC File Offset: 0x00028EEC
		public void RemoveUnit(IFormationUnit unit)
		{
			int formationFileIndex = unit.FormationFileIndex;
			int formationRankIndex = unit.FormationRankIndex;
			if (GameNetwork.IsServer)
			{
				MBDebug.Print(string.Concat(new object[]
				{
					"Removing unit at ",
					formationFileIndex,
					" ",
					formationRankIndex,
					" from column arrangement\nFileCount&RankCount: ",
					this.FileCount,
					" ",
					this.RankCount
				}), 0, Debug.DebugColor.White, 17592186044416UL);
			}
			this._units2D[unit.FormationFileIndex, unit.FormationRankIndex] = null;
			this.ReconstructUnitsFromUnits2D();
			this.ShiftUnitsForward(unit.FormationFileIndex, unit.FormationRankIndex);
			if (this.IsLastRankEmpty())
			{
				this.Shorten();
			}
			unit.FormationFileIndex = -1;
			unit.FormationRankIndex = -1;
			this.SetUnitToFollow(unit, null, 0);
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged != null)
			{
				onShapeChanged();
			}
			if (this.Vanguard == unit && !((Agent)unit).IsActive())
			{
				this._vanguard = null;
				if (this.FileCount > 0 && this.RankCount > 0)
				{
					this.AdjustFollowDataOfUnitPosition(formationFileIndex, formationRankIndex);
				}
			}
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0002AE15 File Offset: 0x00029015
		public IFormationUnit GetUnit(int fileIndex, int rankIndex)
		{
			return this._units2D[fileIndex, rankIndex];
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0002AE24 File Offset: 0x00029024
		public void OnBatchRemoveStart()
		{
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0002AE26 File Offset: 0x00029026
		public void OnBatchRemoveEnd()
		{
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0002AE28 File Offset: 0x00029028
		[Conditional("DEBUG")]
		private void AssertUnitPositions()
		{
			for (int i = 0; i < this.FileCount; i++)
			{
				for (int j = 0; j < this.RankCount; j++)
				{
					IFormationUnit formationUnit = this._units2D[i, j];
				}
			}
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0002AE68 File Offset: 0x00029068
		[Conditional("DEBUG")]
		private void AssertUnit(IFormationUnit unit, bool isAssertingFollowed = true)
		{
			if (unit == null)
			{
				return;
			}
			if (isAssertingFollowed)
			{
				int num;
				this.GetUnitToFollow(unit, out num);
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0002AE88 File Offset: 0x00029088
		private static int GetColumnOffsetFromColumnIndex(int columnIndex, bool isExpandingFromRightSide)
		{
			int result;
			if (isExpandingFromRightSide)
			{
				result = (columnIndex + 1) / 2 * ((columnIndex % 2 == 0) ? -1 : 1);
			}
			else
			{
				result = (columnIndex + 1) / 2 * ((columnIndex % 2 == 0) ? 1 : -1);
			}
			return result;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0002AEBC File Offset: 0x000290BC
		private IFormationUnit GetUnitToFollow(IFormationUnit unit, out int columnOffset)
		{
			IFormationUnit formationUnit;
			if (unit.FormationFileIndex == this.VanguardFileIndex)
			{
				columnOffset = 0;
				if (unit.FormationRankIndex > 0)
				{
					formationUnit = this._units2D[unit.FormationFileIndex, unit.FormationRankIndex - 1];
				}
				else
				{
					formationUnit = null;
				}
			}
			else
			{
				columnOffset = unit.FormationFileIndex - this.VanguardFileIndex;
				formationUnit = this._units2D[this.VanguardFileIndex, unit.FormationRankIndex];
			}
			if (formationUnit == null)
			{
				formationUnit = this.Vanguard;
			}
			return formationUnit;
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0002AF35 File Offset: 0x00029135
		private IEnumerable<ValueTuple<int, int>> GetOrderedUnitPositionIndices()
		{
			int num;
			for (int rankIndex = 0; rankIndex < this.RankCount; rankIndex = num + 1)
			{
				for (int columnIndex = 0; columnIndex < this.ColumnCount; columnIndex = num + 1)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(columnIndex, this.isExpandingFromRightSide);
					int item = this.VanguardFileIndex + columnOffsetFromColumnIndex;
					yield return new ValueTuple<int, int>(item, rankIndex);
					num = columnIndex;
				}
				num = rankIndex;
			}
			yield break;
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0002AF48 File Offset: 0x00029148
		private Vec2 GetLocalPositionOfUnit(int fileIndex, int rankIndex)
		{
			if (this.UnitPositionsOnVanguardFileIndex == null)
			{
				this.UnitPositionsOnVanguardFileIndex = this.GetUnitPositionsOnVanguardFileIndex();
			}
			Vec2 orderPosition = (this.owner as Formation).OrderPosition;
			List<Vec2> unitPositionsOnVanguardFileIndex = this.UnitPositionsOnVanguardFileIndex;
			unitPositionsOnVanguardFileIndex.Insert(0, orderPosition);
			float num = this.Distance + this.owner.UnitDiameter;
			int i = rankIndex;
			int num2 = 1;
			Vec2 v = unitPositionsOnVanguardFileIndex[0];
			Vec2 v2 = v - unitPositionsOnVanguardFileIndex[num2];
			float num3 = v2.Normalize();
			while (i > 0)
			{
				if (num3 >= num)
				{
					v += -v2 * num;
					num3 -= num;
				}
				else
				{
					float num4 = num - num3;
					v += -v2 * num3;
					if (++num2 < unitPositionsOnVanguardFileIndex.Count)
					{
						v2 = v - unitPositionsOnVanguardFileIndex[num2];
					}
					num3 = v2.Normalize();
					v += -v2 * num4;
					num3 -= num4;
				}
				i--;
			}
			float num5 = (float)(this.FileCount - 1) * (this.Interval + this.owner.UnitDiameter);
			Vec2 v3 = -v2.TransformToParentUnitF(new Vec2((float)fileIndex * (this.Interval + this.owner.UnitDiameter) - num5 / 2f, 0f));
			v += v3;
			Vec2 result = (this.owner as Formation).Direction.TransformToLocalUnitF(v - unitPositionsOnVanguardFileIndex[0]);
			unitPositionsOnVanguardFileIndex.RemoveAt(0);
			return result;
		}

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0002B0E8 File Offset: 0x000292E8
		private Vec2 GetLocalDirectionOfUnit(int fileIndex, int rankIndex)
		{
			return Vec2.Forward;
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0002B0F0 File Offset: 0x000292F0
		private WorldPosition? GetWorldPositionOfUnit(int fileIndex, int rankIndex)
		{
			return null;
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0002B108 File Offset: 0x00029308
		public Vec2? GetLocalPositionOfUnitOrDefault(int unitIndex)
		{
			ValueTuple<int, int> valueTuple = this.GetOrderedUnitPositionIndices().ElementAtOrValue(unitIndex, new ValueTuple<int, int>(-1, -1));
			Vec2? result;
			if (valueTuple.Item1 != -1 && valueTuple.Item2 != -1)
			{
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				result = new Vec2?(this.GetLocalPositionOfUnit(item, item2));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x0002B164 File Offset: 0x00029364
		public Vec2? GetLocalDirectionOfUnitOrDefault(int unitIndex)
		{
			ValueTuple<int, int> valueTuple = (from i in this.GetOrderedUnitPositionIndices()
			where this.IsUnitPositionAvailable(i.Item1, i.Item2)
			select i).ElementAtOrValue(unitIndex, new ValueTuple<int, int>(-1, -1));
			Vec2? result;
			if (valueTuple.Item1 != -1 && valueTuple.Item2 != -1)
			{
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				result = new Vec2?(this.GetLocalDirectionOfUnit(item, item2));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0002B1D0 File Offset: 0x000293D0
		public WorldPosition? GetWorldPositionOfUnitOrDefault(int unitIndex)
		{
			ValueTuple<int, int> valueTuple = (from i in this.GetOrderedUnitPositionIndices()
			where this.IsUnitPositionAvailable(i.Item1, i.Item2)
			select i).ElementAtOrValue(unitIndex, new ValueTuple<int, int>(-1, -1));
			WorldPosition? result;
			if (valueTuple.Item1 != -1 && valueTuple.Item2 != -1)
			{
				int item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				result = this.GetWorldPositionOfUnit(item, item2);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x0002B236 File Offset: 0x00029436
		public Vec2? GetLocalPositionOfUnitOrDefault(IFormationUnit unit)
		{
			return new Vec2?(this.GetLocalPositionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex));
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0002B24F File Offset: 0x0002944F
		public Vec2? GetLocalPositionOfUnitOrDefaultWithAdjustment(IFormationUnit unit, float distanceBetweenAgentsAdjustment)
		{
			return new Vec2?(this.GetLocalPositionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex));
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x0002B268 File Offset: 0x00029468
		public WorldPosition? GetWorldPositionOfUnitOrDefault(IFormationUnit unit)
		{
			return this.GetWorldPositionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0002B27C File Offset: 0x0002947C
		public Vec2? GetLocalDirectionOfUnitOrDefault(IFormationUnit unit)
		{
			return new Vec2?(this.GetLocalDirectionOfUnit(unit.FormationFileIndex, unit.FormationRankIndex));
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x0002B298 File Offset: 0x00029498
		public List<IFormationUnit> GetUnitsToPop(int count)
		{
			List<IFormationUnit> list = new List<IFormationUnit>();
			for (int i = this.RankCount - 1; i >= 0; i--)
			{
				for (int j = this.ColumnCount - 1; j >= 0; j--)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(j, this.isExpandingFromRightSide);
					int index = this.VanguardFileIndex + columnOffsetFromColumnIndex;
					IFormationUnit formationUnit = this._units2D[index, i];
					if (formationUnit != null)
					{
						list.Add(formationUnit);
						count--;
						if (count == 0)
						{
							return list;
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0002B30F File Offset: 0x0002950F
		public List<IFormationUnit> GetUnitsToPop(int count, Vec3 targetPosition)
		{
			return this.GetUnitsToPop(count);
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x0002B318 File Offset: 0x00029518
		public IEnumerable<IFormationUnit> GetUnitsToPopWithCondition(int count, Func<IFormationUnit, bool> currentCondition)
		{
			int num;
			for (int rankIndex = this.RankCount - 1; rankIndex >= 0; rankIndex = num - 1)
			{
				for (int columnIndex = this.ColumnCount - 1; columnIndex >= 0; columnIndex = num - 1)
				{
					int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(columnIndex, this.isExpandingFromRightSide);
					int index = this.VanguardFileIndex + columnOffsetFromColumnIndex;
					IFormationUnit formationUnit = this._units2D[index, rankIndex];
					if (formationUnit != null && currentCondition(formationUnit))
					{
						yield return formationUnit;
						num = count;
						count = num - 1;
						if (count == 0)
						{
							yield break;
						}
					}
					num = columnIndex;
				}
				num = rankIndex;
			}
			yield break;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0002B336 File Offset: 0x00029536
		public void SwitchUnitLocations(IFormationUnit firstUnit, IFormationUnit secondUnit)
		{
			this.SwitchUnitLocationsAux(firstUnit, secondUnit);
			this.AdjustFollowDataOfUnitPosition(firstUnit.FormationFileIndex, firstUnit.FormationRankIndex);
			this.AdjustFollowDataOfUnitPosition(secondUnit.FormationFileIndex, secondUnit.FormationRankIndex);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x0002B364 File Offset: 0x00029564
		private void SwitchUnitLocationsAux(IFormationUnit firstUnit, IFormationUnit secondUnit)
		{
			int formationFileIndex = firstUnit.FormationFileIndex;
			int formationRankIndex = firstUnit.FormationRankIndex;
			int formationFileIndex2 = secondUnit.FormationFileIndex;
			int formationRankIndex2 = secondUnit.FormationRankIndex;
			this._units2D[formationFileIndex, formationRankIndex] = secondUnit;
			this._units2D[formationFileIndex2, formationRankIndex2] = firstUnit;
			this.ReconstructUnitsFromUnits2D();
			firstUnit.FormationFileIndex = formationFileIndex2;
			firstUnit.FormationRankIndex = formationRankIndex2;
			secondUnit.FormationFileIndex = formationFileIndex;
			secondUnit.FormationRankIndex = formationRankIndex;
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0002B3DB File Offset: 0x000295DB
		public void SwitchUnitLocationsWithUnpositionedUnit(IFormationUnit firstUnit, IFormationUnit secondUnit)
		{
			Debug.FailedAssert("Column formation should NOT have an unpositioned unit", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\ColumnFormation.cs", "SwitchUnitLocationsWithUnpositionedUnit", 1215);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0002B3F8 File Offset: 0x000295F8
		public void SwitchUnitLocationsWithBackMostUnit(IFormationUnit unit)
		{
			Agent agent;
			if (this.Vanguard == null || (agent = (this.Vanguard as Agent)) == null || agent != unit)
			{
				IFormationUnit lastUnit = this.GetLastUnit();
				if (lastUnit != null && unit != null && unit != lastUnit)
				{
					this.SwitchUnitLocations(unit, lastUnit);
				}
			}
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0002B439 File Offset: 0x00029639
		public float GetUnitsDistanceToFrontLine(IFormationUnit unit)
		{
			return -1f;
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0002B440 File Offset: 0x00029640
		public Vec2? GetLocalDirectionOfRelativeFormationLocation(IFormationUnit unit)
		{
			return null;
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0002B458 File Offset: 0x00029658
		public Vec2? GetLocalWallDirectionOfRelativeFormationLocation(IFormationUnit unit)
		{
			return null;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0002B46E File Offset: 0x0002966E
		public IEnumerable<Vec2> GetUnavailableUnitPositions()
		{
			yield break;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0002B477 File Offset: 0x00029677
		public float GetOccupationWidth(int unitCount)
		{
			return this.FlankWidth;
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x0002B480 File Offset: 0x00029680
		public Vec2? CreateNewPosition(int unitIndex)
		{
			int num = MathF.Ceiling((float)unitIndex * 1f / (float)this.ColumnCount) + ((unitIndex % this.ColumnCount == 0) ? 1 : 0);
			if (num > this.RankCount)
			{
				this._units2D.ResetWithNewCount(this.ColumnCount, num);
				this.ReconstructUnitsFromUnits2D();
			}
			Vec2? localPositionOfUnitOrDefault = this.GetLocalPositionOfUnitOrDefault(unitIndex);
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return localPositionOfUnitOrDefault;
			}
			onShapeChanged();
			return localPositionOfUnitOrDefault;
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0002B4EA File Offset: 0x000296EA
		public void InvalidateCacheOfUnitAux(Vec2 roundedLocalPosition)
		{
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x0002B4EC File Offset: 0x000296EC
		public void BeforeFormationFrameChange()
		{
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x0002B4EE File Offset: 0x000296EE
		public void OnFormationFrameChanged(bool updateCachedOrderedLocalPositions = false)
		{
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x0002B4F0 File Offset: 0x000296F0
		private Vec2 CalculateArrangementOrientation()
		{
			IFormationUnit formationUnit = this.Vanguard ?? this._units2D[this.GetMiddleFrontUnitPosition().Item1, this.GetMiddleFrontUnitPosition().Item2];
			if (formationUnit is Agent && this.owner is Formation)
			{
				return ((formationUnit as Agent).Position.AsVec2 - ((Formation)this.owner).CachedMedianPosition.AsVec2).Normalized();
			}
			Debug.FailedAssert("Unexpected case", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Formation\\ColumnFormation.cs", "CalculateArrangementOrientation", 1300);
			return this.GetLocalDirectionOfUnit(formationUnit.FormationFileIndex, formationUnit.FormationRankIndex);
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x0002B5A2 File Offset: 0x000297A2
		public void OnUnitLostMount(IFormationUnit unit)
		{
			this.RemoveUnit(unit);
			this.AddUnit(unit);
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x0002B5B4 File Offset: 0x000297B4
		public bool IsTurnBackwardsNecessary(Vec2 previousPosition, WorldPosition? newPosition, Vec2 previousDirection, bool hasNewDirection, Vec2? newDirection)
		{
			return newPosition != null && this.UnitCount > 0 && this.RankCount > 0 && (newPosition.Value.AsVec2 - previousPosition).LengthSquared >= this.RankDepth * this.RankDepth && MathF.Abs(MBMath.GetSmallestDifferenceBetweenTwoAngles(this.CalculateArrangementOrientation().RotationInRadians, (newPosition.Value.AsVec2 - (this.owner as Formation).CachedMedianPosition.AsVec2).Normalized().RotationInRadians)) >= 2.3561945f;
		}

		// Token: 0x06000FBD RID: 4029 RVA: 0x0002B674 File Offset: 0x00029874
		public void TurnBackwards()
		{
			if (!this.IsMiddleFrontUnitPositionReserved && !this._isMiddleFrontUnitPositionUsedByVanguardInFormation && this.RankCount > 1)
			{
				bool isMiddleFrontUnitPositionReserved = this.IsMiddleFrontUnitPositionReserved;
				IFormationUnit vanguard = this._vanguard;
				if (isMiddleFrontUnitPositionReserved)
				{
					this.ReleaseMiddleFrontUnitPosition();
				}
				int rankCount = this.RankCount;
				for (int i = 0; i < rankCount / 2; i++)
				{
					for (int j = 0; j < this.FileCount; j++)
					{
						IFormationUnit formationUnit = this._units2D[j, i];
						int num = rankCount - i - 1;
						int num2 = this.FileCount - j - 1;
						IFormationUnit formationUnit2 = this._units2D[num2, num];
						if (formationUnit2 == null)
						{
							this._units2D[num2, num] = formationUnit;
							this._units2D[j, i] = null;
							if (formationUnit != null)
							{
								formationUnit.FormationFileIndex = num2;
								formationUnit.FormationRankIndex = num;
							}
						}
						else if (formationUnit != null && formationUnit != formationUnit2)
						{
							this.SwitchUnitLocationsAux(formationUnit, formationUnit2);
						}
					}
				}
				for (int k = 0; k < this.FileCount; k++)
				{
					if (this._units2D[k, 0] == null && this._units2D[k, 1] != null)
					{
						for (int l = 1; l < rankCount; l++)
						{
							IFormationUnit formationUnit3 = this._units2D[k, l];
							IFormationUnit formationUnit4 = formationUnit3;
							int formationRankIndex = formationUnit4.FormationRankIndex;
							formationUnit4.FormationRankIndex = formationRankIndex - 1;
							this._units2D[k, l - 1] = formationUnit3;
							this._units2D[k, l] = null;
						}
					}
				}
				this.isExpandingFromRightSide = !this.isExpandingFromRightSide;
				this.ReconstructUnitsFromUnits2D();
				foreach (IFormationUnit unit in this.GetAllUnits())
				{
					int columnOffset;
					IFormationUnit unitToFollow = this.GetUnitToFollow(unit, out columnOffset);
					this.SetUnitToFollow(unit, unitToFollow, columnOffset);
				}
				Action onShapeChanged = this.OnShapeChanged;
				if (onShapeChanged != null)
				{
					onShapeChanged();
				}
				if (isMiddleFrontUnitPositionReserved)
				{
					this.ReserveMiddleFrontUnitPosition(vanguard);
				}
				Action onShapeChanged2 = this.OnShapeChanged;
				if (onShapeChanged2 == null)
				{
					return;
				}
				onShapeChanged2();
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x0002B8A0 File Offset: 0x00029AA0
		public void OnFormationDispersed()
		{
			foreach (IFormationUnit unit in this.GetAllUnits().ToArray())
			{
				this.SwitchUnitIfLeftBehind(unit);
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x0002B8D2 File Offset: 0x00029AD2
		public void Reset()
		{
			this._units2D.ResetWithNewCount(this.ColumnCount, 1);
			this.ReconstructUnitsFromUnits2D();
			Action onShapeChanged = this.OnShapeChanged;
			if (onShapeChanged == null)
			{
				return;
			}
			onShapeChanged();
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000FC0 RID: 4032 RVA: 0x0002B8FC File Offset: 0x00029AFC
		// (remove) Token: 0x06000FC1 RID: 4033 RVA: 0x0002B934 File Offset: 0x00029B34
		public event Action OnWidthChanged;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000FC2 RID: 4034 RVA: 0x0002B96C File Offset: 0x00029B6C
		// (remove) Token: 0x06000FC3 RID: 4035 RVA: 0x0002B9A4 File Offset: 0x00029BA4
		public event Action OnShapeChanged;

		// Token: 0x06000FC4 RID: 4036 RVA: 0x0002B9DC File Offset: 0x00029BDC
		public virtual void RearrangeFrom(IFormationArrangement arrangement)
		{
			if (arrangement is TransposedLineFormation)
			{
				this.FlankWidth = arrangement.FlankWidth;
				return;
			}
			if (arrangement is LineFormation)
			{
				this.FlankWidth = (float)MathF.Max(0, MathF.Ceiling(MathF.Sqrt((float)(arrangement.UnitCount / ColumnFormation.ArrangementAspectRatio))) - 1) * (this.owner.UnitDiameter + this.Interval) + this.owner.UnitDiameter;
			}
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x0002BA4B File Offset: 0x00029C4B
		public virtual void RearrangeTo(IFormationArrangement arrangement)
		{
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x0002BA50 File Offset: 0x00029C50
		public virtual void RearrangeTransferUnits(IFormationArrangement arrangement)
		{
			foreach (ValueTuple<int, int> valueTuple in this.GetOrderedUnitPositionIndices().ToList<ValueTuple<int, int>>())
			{
				IFormationUnit formationUnit = this._units2D[valueTuple.Item1, valueTuple.Item2];
				if (formationUnit != null)
				{
					formationUnit.FormationFileIndex = -1;
					formationUnit.FormationRankIndex = -1;
					this.SetUnitToFollow(formationUnit, null, 0);
					arrangement.AddUnit(formationUnit);
				}
			}
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x0002BADC File Offset: 0x00029CDC
		private void SetVanguard(IFormationUnit vanguard)
		{
			if (this.Vanguard != null || vanguard != null)
			{
				bool flag = false;
				bool flag2 = false;
				if (this.UnitCount > 0)
				{
					if (this.Vanguard == null && vanguard != null)
					{
						flag2 = true;
					}
					else if (this.Vanguard != null && vanguard == null)
					{
						flag = true;
					}
				}
				ValueTuple<int, int> middleFrontUnitPosition = this.GetMiddleFrontUnitPosition();
				if (flag)
				{
					Agent agent = this.Vanguard as Agent;
					if (((agent != null) ? agent.Formation : null) == this.owner)
					{
						this.RemoveUnit(this.Vanguard);
						this.AddUnit(this.Vanguard);
					}
					else if (this.RankCount > 0)
					{
						this.ShiftUnitsForward(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2);
					}
				}
				else if (flag2)
				{
					Agent agent2 = vanguard as Agent;
					if (((agent2 != null) ? agent2.Formation : null) == this.owner)
					{
						this.RemoveUnit(vanguard);
						this.ShiftUnitsBackwardForMakingRoomForVanguard(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2);
						if (this.RankCount > 0)
						{
							this._units2D[middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2] = vanguard;
							this.ReconstructUnitsFromUnits2D();
							vanguard.FormationFileIndex = middleFrontUnitPosition.Item1;
							vanguard.FormationRankIndex = middleFrontUnitPosition.Item2;
							if (this.RankCount == 2)
							{
								this.AdjustFollowDataOfUnitPosition(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2);
								this.AdjustFollowDataOfUnitPosition(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2 + 1);
								Action onShapeChanged = this.OnShapeChanged;
								if (onShapeChanged != null)
								{
									onShapeChanged();
								}
							}
						}
						else
						{
							this.AddUnit(vanguard);
						}
					}
					else
					{
						this.ShiftUnitsBackwardForMakingRoomForVanguard(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2);
					}
				}
				this._vanguard = vanguard;
				if (this.RankCount > 0)
				{
					this.AdjustFollowDataOfUnitPosition(middleFrontUnitPosition.Item1, middleFrontUnitPosition.Item2);
				}
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x0002BC85 File Offset: 0x00029E85
		public int UnitCount
		{
			get
			{
				return this.GetAllUnits().Count;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0002BC92 File Offset: 0x00029E92
		public int PositionedUnitCount
		{
			get
			{
				return this.UnitCount;
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0002BC9C File Offset: 0x00029E9C
		protected int GetUnitCountWithOverride()
		{
			int result;
			if (this.owner.OverridenUnitCount != null)
			{
				result = this.owner.OverridenUnitCount.Value;
			}
			else
			{
				result = this.UnitCount;
			}
			return result;
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x0002BCDC File Offset: 0x00029EDC
		private void SetColumnCount(int columnCount)
		{
			if (this.ColumnCount != columnCount)
			{
				IFormationUnit[] array = this.GetAllUnits().ToArray();
				this._units2D.ResetWithNewCount(columnCount, 1);
				this.ReconstructUnitsFromUnits2D();
				foreach (IFormationUnit formationUnit in array)
				{
					formationUnit.FormationFileIndex = -1;
					formationUnit.FormationRankIndex = -1;
					this.AddUnit(formationUnit);
				}
				Action onShapeChanged = this.OnShapeChanged;
				if (onShapeChanged == null)
				{
					return;
				}
				onShapeChanged();
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x0002BD49 File Offset: 0x00029F49
		public void FormFromWidth(float width)
		{
			this.ColumnCount = MathF.Ceiling(width);
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x0002BD58 File Offset: 0x00029F58
		public IFormationUnit GetNeighborUnitOfLeftSide(IFormationUnit unit)
		{
			int formationRankIndex = unit.FormationRankIndex;
			for (int i = unit.FormationFileIndex - 1; i >= 0; i--)
			{
				if (this._units2D[i, formationRankIndex] != null)
				{
					return this._units2D[i, formationRankIndex];
				}
			}
			return null;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0002BDA0 File Offset: 0x00029FA0
		public IFormationUnit GetNeighborUnitOfRightSide(IFormationUnit unit)
		{
			int formationRankIndex = unit.FormationRankIndex;
			for (int i = unit.FormationFileIndex + 1; i < this.FileCount; i++)
			{
				if (this._units2D[i, formationRankIndex] != null)
				{
					return this._units2D[i, formationRankIndex];
				}
			}
			return null;
		}

		// Token: 0x06000FCF RID: 4047 RVA: 0x0002BDEA File Offset: 0x00029FEA
		public void ReserveMiddleFrontUnitPosition(IFormationUnit vanguard)
		{
			Agent agent = vanguard as Agent;
			if (((agent != null) ? agent.Formation : null) != this.owner)
			{
				this.IsMiddleFrontUnitPositionReserved = true;
			}
			else
			{
				this._isMiddleFrontUnitPositionUsedByVanguardInFormation = true;
			}
			this.Vanguard = vanguard;
		}

		// Token: 0x06000FD0 RID: 4048 RVA: 0x0002BE1D File Offset: 0x0002A01D
		public void ReleaseMiddleFrontUnitPosition()
		{
			this.IsMiddleFrontUnitPositionReserved = false;
			this.Vanguard = null;
			this._isMiddleFrontUnitPositionUsedByVanguardInFormation = false;
		}

		// Token: 0x06000FD1 RID: 4049 RVA: 0x0002BE34 File Offset: 0x0002A034
		private ValueTuple<int, int> GetMiddleFrontUnitPosition()
		{
			return new ValueTuple<int, int>(this.VanguardFileIndex, 0);
		}

		// Token: 0x06000FD2 RID: 4050 RVA: 0x0002BE42 File Offset: 0x0002A042
		public Vec2 GetLocalPositionOfReservedUnitPosition()
		{
			return Vec2.Zero;
		}

		// Token: 0x06000FD3 RID: 4051 RVA: 0x0002BE4C File Offset: 0x0002A04C
		public void OnTickOccasionallyOfUnit(IFormationUnit unit, bool arrangementChangeAllowed)
		{
			if (arrangementChangeAllowed && unit.FollowedUnit != this._vanguard && unit.FollowedUnit is Agent && !((Agent)unit.FollowedUnit).IsAIControlled && unit.FollowedUnit.FormationFileIndex >= 0 && unit.FollowedUnit.FormationRankIndex >= 0)
			{
				IFormationUnit followedUnit = unit.FollowedUnit;
				this.RemoveUnit(unit.FollowedUnit);
				this.AddUnit(followedUnit);
			}
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x0002BEC0 File Offset: 0x0002A0C0
		public void OnTickOccasionally()
		{
		}

		// Token: 0x06000FD5 RID: 4053 RVA: 0x0002BEC4 File Offset: 0x0002A0C4
		private MBList<IFormationUnit> GetUnitsBehind(IFormationUnit unit)
		{
			MBList<IFormationUnit> mblist = new MBList<IFormationUnit>();
			bool flag = false;
			for (int i = 0; i < this.ColumnCount; i++)
			{
				int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
				int num = this.VanguardFileIndex + columnOffsetFromColumnIndex;
				if (num == unit.FormationFileIndex)
				{
					flag = true;
				}
				if (flag && this._units2D[num, unit.FormationRankIndex] != null)
				{
					mblist.Add(this._units2D[num, unit.FormationRankIndex]);
				}
			}
			for (int j = 0; j < this.FileCount; j++)
			{
				for (int k = unit.FormationRankIndex + 1; k < this.RankCount; k++)
				{
					if (this._units2D[j, k] != null)
					{
						mblist.Add(this._units2D[j, k]);
					}
				}
			}
			return mblist;
		}

		// Token: 0x06000FD6 RID: 4054 RVA: 0x0002BF98 File Offset: 0x0002A198
		private void SwitchUnitIfLeftBehind(IFormationUnit unit)
		{
			int columnOffset;
			IFormationUnit unitToFollow = this.GetUnitToFollow(unit, out columnOffset);
			if (unitToFollow == null)
			{
				float value = this.owner.UnitDiameter * 2f;
				IFormationUnit closestUnitTo = this.owner.GetClosestUnitTo(Vec2.Zero, new MBList<IFormationUnit>
				{
					unit
				}, new float?(value));
				if (closestUnitTo == null)
				{
					closestUnitTo = this.owner.GetClosestUnitTo(Vec2.Zero, this.GetUnitsAtRanks(0, this.RankCount - 1), null);
				}
				if (closestUnitTo != null && closestUnitTo != unit && closestUnitTo is Agent && (closestUnitTo as Agent).IsAIControlled)
				{
					this.SwitchUnitLocations(unit, closestUnitTo);
					return;
				}
			}
			else
			{
				float value2 = this.GetFollowVector(columnOffset).Length * 1.5f;
				IFormationUnit closestUnitTo2 = this.owner.GetClosestUnitTo(unitToFollow, new MBList<IFormationUnit>
				{
					unit
				}, new float?(value2));
				if (closestUnitTo2 == null)
				{
					closestUnitTo2 = this.owner.GetClosestUnitTo(unitToFollow, this.GetUnitsBehind(unit), null);
				}
				Agent agent;
				if (closestUnitTo2 != null && closestUnitTo2 != unit && (agent = (closestUnitTo2 as Agent)) != null && agent.IsAIControlled)
				{
					this.SwitchUnitLocations(unit, agent);
				}
			}
		}

		// Token: 0x06000FD7 RID: 4055 RVA: 0x0002C0CC File Offset: 0x0002A2CC
		private void SetUnitToFollow(IFormationUnit unit, IFormationUnit unitToFollow, int columnOffset = 0)
		{
			Vec2 followVector = this.GetFollowVector(columnOffset);
			this.owner.SetUnitToFollow(unit, unitToFollow, followVector);
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x0002C0F0 File Offset: 0x0002A2F0
		private Vec2 GetFollowVector(int columnOffset)
		{
			Vec2 result;
			if (columnOffset == 0)
			{
				result = -Vec2.Forward * (this.Distance + this.owner.UnitDiameter);
			}
			else
			{
				result = Vec2.Side * (float)columnOffset * (this.owner.UnitDiameter + this.Interval);
			}
			return result;
		}

		// Token: 0x06000FD9 RID: 4057 RVA: 0x0002C149 File Offset: 0x0002A349
		public float GetDirectionChangeTendencyOfUnit(IFormationUnit unit)
		{
			if (this.RankCount == 1 || unit.FormationRankIndex == -1)
			{
				return 0f;
			}
			return (float)unit.FormationRankIndex * 1f / (float)(this.RankCount - 1);
		}

		// Token: 0x06000FDA RID: 4058 RVA: 0x0002C17C File Offset: 0x0002A37C
		private MBList<IFormationUnit> GetUnitsAtRanks(int rankIndex1, int rankIndex2)
		{
			MBList<IFormationUnit> mblist = new MBList<IFormationUnit>();
			for (int i = 0; i < this.ColumnCount; i++)
			{
				int columnOffsetFromColumnIndex = ColumnFormation.GetColumnOffsetFromColumnIndex(i, this.isExpandingFromRightSide);
				int index = this.VanguardFileIndex + columnOffsetFromColumnIndex;
				if (this._units2D[index, rankIndex1] != null)
				{
					mblist.Add(this._units2D[index, rankIndex1]);
				}
			}
			for (int j = 0; j < this.ColumnCount; j++)
			{
				int columnOffsetFromColumnIndex2 = ColumnFormation.GetColumnOffsetFromColumnIndex(j, this.isExpandingFromRightSide);
				int index2 = this.VanguardFileIndex + columnOffsetFromColumnIndex2;
				if (this._units2D[index2, rankIndex2] != null)
				{
					mblist.Add(this._units2D[index2, rankIndex2]);
				}
			}
			return mblist;
		}

		// Token: 0x06000FDB RID: 4059 RVA: 0x0002C22C File Offset: 0x0002A42C
		public IEnumerable<T> GetUnitsAtVanguardFile<T>() where T : IFormationUnit
		{
			int fileIndex = this.VanguardFileIndex;
			int num;
			for (int rankIndex = 0; rankIndex < this.RankCount; rankIndex = num + 1)
			{
				if (rankIndex == 0 && this.Vanguard != null)
				{
					yield return (T)((object)this.Vanguard);
				}
				if (this._units2D[fileIndex, rankIndex] != null)
				{
					yield return (T)((object)this._units2D[fileIndex, rankIndex]);
				}
				num = rankIndex;
			}
			yield break;
		}

		// Token: 0x06000FDC RID: 4060 RVA: 0x0002C23C File Offset: 0x0002A43C
		public void UpdateLocalPositionErrors(bool recalculateErrors)
		{
		}

		// Token: 0x17000393 RID: 915
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x0002C23E File Offset: 0x0002A43E
		bool IFormationArrangement.AreLocalPositionsDirty
		{
			set
			{
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0002C240 File Offset: 0x0002A440
		public List<Vec2> GetUnitPositionsOnVanguardFileIndex()
		{
			IEnumerable<Agent> unitsAtVanguardFile = this.GetUnitsAtVanguardFile<Agent>();
			List<Vec2> list = new List<Vec2>(unitsAtVanguardFile.Count<Agent>());
			foreach (Agent agent in unitsAtVanguardFile)
			{
				list.Add(agent.Position.AsVec2);
			}
			return list;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0002C2B0 File Offset: 0x0002A4B0
		void IFormationArrangement.GetAllUnits(in MBList<IFormationUnit> allUnitsListToBeFilledIn)
		{
			this.GetAllUnits(allUnitsListToBeFilledIn);
		}

		// Token: 0x040003CA RID: 970
		public static readonly int ArrangementAspectRatio = 5;

		// Token: 0x040003CB RID: 971
		private readonly IFormation owner;

		// Token: 0x040003CC RID: 972
		private IFormationUnit _vanguard;

		// Token: 0x040003CD RID: 973
		private MBList2D<IFormationUnit> _units2D;

		// Token: 0x040003CE RID: 974
		private MBList2D<IFormationUnit> _units2DWorkspace;

		// Token: 0x040003CF RID: 975
		private MBList<IFormationUnit> _allUnits;

		// Token: 0x040003D0 RID: 976
		private bool isExpandingFromRightSide = true;

		// Token: 0x040003D1 RID: 977
		private bool IsMiddleFrontUnitPositionReserved;

		// Token: 0x040003D2 RID: 978
		private bool _isMiddleFrontUnitPositionUsedByVanguardInFormation;
	}
}

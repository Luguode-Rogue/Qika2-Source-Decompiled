using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000155 RID: 341
	public struct FormOrder
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x00037107 File Offset: 0x00035307
		// (set) Token: 0x060011EB RID: 4587 RVA: 0x0003710F File Offset: 0x0003530F
		public float CustomFlankWidth
		{
			get
			{
				return this._customFlankWidth;
			}
			set
			{
				this._customFlankWidth = value;
			}
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00037118 File Offset: 0x00035318
		private FormOrder(FormOrder.FormOrderEnum orderEnum, float customFlankWidth = -1f)
		{
			this.OrderEnum = orderEnum;
			this._customFlankWidth = customFlankWidth;
		}

		// Token: 0x060011ED RID: 4589 RVA: 0x00037128 File Offset: 0x00035328
		public static FormOrder FormOrderCustom(float customWidth)
		{
			return new FormOrder(FormOrder.FormOrderEnum.Custom, customWidth);
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x00037134 File Offset: 0x00035334
		public OrderType OrderType
		{
			get
			{
				switch (this.OrderEnum)
				{
				case FormOrder.FormOrderEnum.Wide:
					return OrderType.FormWide;
				case FormOrder.FormOrderEnum.Wider:
					return OrderType.FormWider;
				case FormOrder.FormOrderEnum.Custom:
					return OrderType.FormCustom;
				default:
					return OrderType.FormDeep;
				}
			}
		}

		// Token: 0x060011EF RID: 4591 RVA: 0x00037169 File Offset: 0x00035369
		public void OnApply(Formation formation)
		{
			this.OnApplyToArrangement(formation, formation.Arrangement);
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x00037178 File Offset: 0x00035378
		public static int GetUnitCountOf(Formation formation)
		{
			if (formation.OverridenUnitCount == null)
			{
				return formation.CountOfUnitsWithoutDetachedOnes;
			}
			return formation.OverridenUnitCount.Value;
		}

		// Token: 0x060011F1 RID: 4593 RVA: 0x000371AA File Offset: 0x000353AA
		public bool OnApplyToCustomArrangement(Formation formation, IFormationArrangement arrangement)
		{
			return false;
		}

		// Token: 0x060011F2 RID: 4594 RVA: 0x000371B0 File Offset: 0x000353B0
		private void OnApplyToArrangement(Formation formation, IFormationArrangement arrangement)
		{
			if (!this.OnApplyToCustomArrangement(formation, arrangement))
			{
				if (arrangement is ColumnFormation)
				{
					ColumnFormation columnFormation = arrangement as ColumnFormation;
					if (FormOrder.GetUnitCountOf(formation) > 0)
					{
						columnFormation.FormFromWidth((float)this.GetRankVerticalFormFileCount(formation));
					}
					if (this.OrderEnum == FormOrder.FormOrderEnum.Custom && MathF.Abs(this.CustomFlankWidth - arrangement.FlankWidth) > 0.01f)
					{
						ArrangementOrder.TransposeLineFormation(formation);
						formation.OnTick += formation.TickForColumnArrangementInitialPositioning;
						return;
					}
				}
				else
				{
					if (arrangement is RectilinearSchiltronFormation)
					{
						(arrangement as RectilinearSchiltronFormation).Form();
						return;
					}
					if (arrangement is CircularSchiltronFormation)
					{
						(arrangement as CircularSchiltronFormation).Form();
						return;
					}
					if (arrangement is CircularFormation)
					{
						CircularFormation circularFormation = arrangement as CircularFormation;
						int unitCountOf = FormOrder.GetUnitCountOf(formation);
						int? maxFileCount = this.GetMaxFileCount(unitCountOf);
						float circumference;
						if (maxFileCount != null)
						{
							int rankCount = MathF.Max(1, MathF.Ceiling((float)unitCountOf * 1f / (float)maxFileCount.Value));
							circumference = circularFormation.GetCircumferenceFromRankCount(rankCount);
						}
						else
						{
							circumference = 3.1415927f * this.CustomFlankWidth;
						}
						circularFormation.FormFromCircumference(circumference);
						return;
					}
					if (arrangement is SquareFormation)
					{
						SquareFormation squareFormation = arrangement as SquareFormation;
						int unitCountOf2 = FormOrder.GetUnitCountOf(formation);
						int? maxFileCount2 = this.GetMaxFileCount(unitCountOf2);
						if (maxFileCount2 != null)
						{
							int rankCount2 = MathF.Max(1, MathF.Ceiling((float)unitCountOf2 * 1f / (float)maxFileCount2.Value));
							squareFormation.FormFromRankCount(rankCount2);
							return;
						}
						squareFormation.FormFromBorderSideWidth(this.CustomFlankWidth);
						return;
					}
					else if (arrangement is SkeinFormation)
					{
						SkeinFormation skeinFormation = arrangement as SkeinFormation;
						int unitCountOf3 = FormOrder.GetUnitCountOf(formation);
						int? maxFileCount3 = this.GetMaxFileCount(unitCountOf3);
						if (maxFileCount3 != null)
						{
							skeinFormation.FormFromFlankWidth(maxFileCount3.Value, false);
							return;
						}
						skeinFormation.FlankWidth = this.CustomFlankWidth;
						return;
					}
					else if (arrangement is WedgeFormation)
					{
						WedgeFormation wedgeFormation = arrangement as WedgeFormation;
						int unitCountOf4 = FormOrder.GetUnitCountOf(formation);
						int? maxFileCount4 = this.GetMaxFileCount(unitCountOf4);
						if (maxFileCount4 != null)
						{
							wedgeFormation.FormFromFlankWidth(maxFileCount4.Value, false);
							return;
						}
						wedgeFormation.FlankWidth = this.CustomFlankWidth;
						return;
					}
					else if (arrangement is TransposedLineFormation)
					{
						TransposedLineFormation transposedLineFormation = arrangement as TransposedLineFormation;
						int unitCountOf5 = FormOrder.GetUnitCountOf(formation);
						if (unitCountOf5 > 0)
						{
							int? maxFileCount5 = this.GetMaxFileCount(unitCountOf5);
							if (maxFileCount5 == null)
							{
								maxFileCount5 = new int?(transposedLineFormation.GetFileCountFromWidth(this.CustomFlankWidth));
							}
							MathF.Ceiling((float)unitCountOf5 * 1f / (float)maxFileCount5.Value);
							transposedLineFormation.FormFromFlankWidth(this.GetRankVerticalFormFileCount(formation), false);
							return;
						}
					}
					else if (arrangement is LineFormation)
					{
						LineFormation lineFormation = arrangement as LineFormation;
						int unitCountOf6 = FormOrder.GetUnitCountOf(formation);
						int? maxFileCount6 = this.GetMaxFileCount(unitCountOf6);
						if (maxFileCount6 != null)
						{
							lineFormation.FormFromFlankWidth(maxFileCount6.Value, unitCountOf6 > 40);
							return;
						}
						lineFormation.FlankWidth = this.CustomFlankWidth;
						return;
					}
					else
					{
						Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\FormOrder.cs", "OnApplyToArrangement", 230);
					}
				}
			}
		}

		// Token: 0x060011F3 RID: 4595 RVA: 0x00037492 File Offset: 0x00035692
		private int? GetMaxFileCount(int unitCount)
		{
			return FormOrder.GetMaxFileCountStatic(this.OrderEnum, unitCount);
		}

		// Token: 0x060011F4 RID: 4596 RVA: 0x000374A0 File Offset: 0x000356A0
		public static int? GetMaxFileCountStatic(FormOrder.FormOrderEnum order, int unitCount)
		{
			return FormOrder.GetMaxFileCountAux(order, unitCount);
		}

		// Token: 0x060011F5 RID: 4597 RVA: 0x000374AC File Offset: 0x000356AC
		private int GetRankVerticalFormFileCount(IFormation formation)
		{
			int arrangementAspectRatio = ColumnFormation.ArrangementAspectRatio;
			int countOfUnitsWithoutLooseDetachedOnes = (formation as Formation).CountOfUnitsWithoutLooseDetachedOnes;
			switch (this.OrderEnum)
			{
			case FormOrder.FormOrderEnum.Deep:
				return MathF.Max(MathF.Round(MathF.Sqrt((float)countOfUnitsWithoutLooseDetachedOnes / ((float)arrangementAspectRatio * 2f))), 1);
			case FormOrder.FormOrderEnum.Wide:
				return MathF.Max(MathF.Round(MathF.Sqrt((float)countOfUnitsWithoutLooseDetachedOnes / ((float)arrangementAspectRatio * 1f))), 1);
			case FormOrder.FormOrderEnum.Wider:
				return MathF.Max(MathF.Round(MathF.Sqrt((float)countOfUnitsWithoutLooseDetachedOnes / ((float)arrangementAspectRatio * 0.5f))), 1);
			case FormOrder.FormOrderEnum.Custom:
				return MathF.Floor((this._customFlankWidth + formation.Interval) / (formation.UnitDiameter + formation.Interval));
			default:
				Debug.FailedAssert("false", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\AI\\Orders\\FormOrder.cs", "GetRankVerticalFormFileCount", 274);
				return 1;
			}
		}

		// Token: 0x060011F6 RID: 4598 RVA: 0x0003757C File Offset: 0x0003577C
		private static int? GetMaxFileCountAux(FormOrder.FormOrderEnum order, int unitCount)
		{
			if (order == FormOrder.FormOrderEnum.Custom)
			{
				return null;
			}
			int value = 0;
			switch (order)
			{
			case FormOrder.FormOrderEnum.Deep:
				value = MathF.Max(MathF.Round(MathF.Sqrt((float)unitCount / 4f)), 1) * 4;
				break;
			case FormOrder.FormOrderEnum.Wide:
				value = MathF.Max(MathF.Round(MathF.Sqrt((float)unitCount / 16f)), 1) * 16;
				break;
			case FormOrder.FormOrderEnum.Wider:
				value = MathF.Max(MathF.Round(MathF.Sqrt((float)unitCount / 64f)), 1) * 64;
				break;
			}
			return new int?(value);
		}

		// Token: 0x060011F7 RID: 4599 RVA: 0x0003760C File Offset: 0x0003580C
		public override bool Equals(object obj)
		{
			if (obj is FormOrder)
			{
				FormOrder f = (FormOrder)obj;
				return f == this;
			}
			return false;
		}

		// Token: 0x060011F8 RID: 4600 RVA: 0x00037638 File Offset: 0x00035838
		public override int GetHashCode()
		{
			return (int)this.OrderEnum;
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00037640 File Offset: 0x00035840
		public static bool operator !=(FormOrder f1, FormOrder f2)
		{
			return f1.OrderEnum != f2.OrderEnum;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00037653 File Offset: 0x00035853
		public static bool operator ==(FormOrder f1, FormOrder f2)
		{
			return f1.OrderEnum == f2.OrderEnum;
		}

		// Token: 0x04000457 RID: 1111
		private float _customFlankWidth;

		// Token: 0x04000458 RID: 1112
		public readonly FormOrder.FormOrderEnum OrderEnum;

		// Token: 0x04000459 RID: 1113
		public static readonly FormOrder FormOrderDeep = new FormOrder(FormOrder.FormOrderEnum.Deep, -1f);

		// Token: 0x0400045A RID: 1114
		public static readonly FormOrder FormOrderWide = new FormOrder(FormOrder.FormOrderEnum.Wide, -1f);

		// Token: 0x0400045B RID: 1115
		public static readonly FormOrder FormOrderWider = new FormOrder(FormOrder.FormOrderEnum.Wider, -1f);

		// Token: 0x0200047A RID: 1146
		public enum FormOrderEnum
		{
			// Token: 0x04001AAE RID: 6830
			Deep,
			// Token: 0x04001AAF RID: 6831
			Wide,
			// Token: 0x04001AB0 RID: 6832
			Wider,
			// Token: 0x04001AB1 RID: 6833
			Custom
		}
	}
}

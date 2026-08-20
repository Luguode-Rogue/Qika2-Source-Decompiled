using System;
using System.Numerics;
using TaleWorlds.GauntletUI.Layout;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x0200005A RID: 90
	public class GridWidget : Container
	{
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001AADF File Offset: 0x00018CDF
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0001AAE7 File Offset: 0x00018CE7
		public GridLayout GridLayout { get; private set; }

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0001AAF0 File Offset: 0x00018CF0
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0001AAF8 File Offset: 0x00018CF8
		[Editor(false)]
		public float DefaultCellWidth
		{
			get
			{
				return this._defaultCellWidth;
			}
			set
			{
				if (this._defaultCellWidth != value)
				{
					this._defaultCellWidth = value;
					base.OnPropertyChanged(value, "DefaultCellWidth");
				}
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0001AB16 File Offset: 0x00018D16
		public float DefaultScaledCellWidth
		{
			get
			{
				return this.DefaultCellWidth * base._scaleToUse;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0001AB25 File Offset: 0x00018D25
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0001AB2D File Offset: 0x00018D2D
		[Editor(false)]
		public float DefaultCellHeight
		{
			get
			{
				return this._defaultCellHeight;
			}
			set
			{
				if (this._defaultCellHeight != value)
				{
					this._defaultCellHeight = value;
					base.OnPropertyChanged(value, "DefaultCellHeight");
				}
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0001AB4B File Offset: 0x00018D4B
		public float DefaultScaledCellHeight
		{
			get
			{
				return this.DefaultCellHeight * base._scaleToUse;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0001AB5A File Offset: 0x00018D5A
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0001AB62 File Offset: 0x00018D62
		[Editor(false)]
		public int RowCount
		{
			get
			{
				return this._rowCount;
			}
			set
			{
				if (this._rowCount != value)
				{
					this._rowCount = value;
					base.OnPropertyChanged(value, "RowCount");
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0001AB80 File Offset: 0x00018D80
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0001AB88 File Offset: 0x00018D88
		[Editor(false)]
		public int ColumnCount
		{
			get
			{
				return this._columnCount;
			}
			set
			{
				if (this._columnCount != value)
				{
					this._columnCount = value;
					base.OnPropertyChanged(value, "ColumnCount");
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0001ABA6 File Offset: 0x00018DA6
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0001ABAE File Offset: 0x00018DAE
		[Editor(false)]
		public bool UseDynamicCellWidth
		{
			get
			{
				return this._useDynamicCellWidth;
			}
			set
			{
				if (this._useDynamicCellWidth != value)
				{
					this._useDynamicCellWidth = value;
					base.OnPropertyChanged(value, "UseDynamicCellWidth");
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001ABCC File Offset: 0x00018DCC
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0001ABD4 File Offset: 0x00018DD4
		[Editor(false)]
		public bool UseDynamicCellHeight
		{
			get
			{
				return this._useDynamicCellHeight;
			}
			set
			{
				if (this._useDynamicCellHeight != value)
				{
					this._useDynamicCellHeight = value;
					base.OnPropertyChanged(value, "UseDynamicCellHeight");
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0001ABF2 File Offset: 0x00018DF2
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0001ABFA File Offset: 0x00018DFA
		public override Predicate<Widget> AcceptDropPredicate { get; set; }

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0001AC03 File Offset: 0x00018E03
		public override bool IsDragHovering
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000635 RID: 1589 RVA: 0x0001AC06 File Offset: 0x00018E06
		public GridWidget(UIContext context) : base(context)
		{
			this.GridLayout = new GridLayout();
			base.LayoutImp = this.GridLayout;
			this.RowCount = -1;
			this.ColumnCount = -1;
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001AC34 File Offset: 0x00018E34
		public override Vector2 GetDropGizmoPosition(Vector2 draggedWidgetPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001AC3B File Offset: 0x00018E3B
		public override int GetIndexForDrop(Vector2 draggedWidgetPosition)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001AC44 File Offset: 0x00018E44
		public override void OnChildSelected(Widget widget)
		{
			int intValue = -1;
			for (int i = 0; i < base.ChildCount; i++)
			{
				if (widget == base.GetChild(i))
				{
					intValue = i;
				}
			}
			base.IntValue = intValue;
		}

		// Token: 0x040002EB RID: 747
		private float _defaultCellWidth;

		// Token: 0x040002EC RID: 748
		private float _defaultCellHeight;

		// Token: 0x040002ED RID: 749
		private int _rowCount;

		// Token: 0x040002EE RID: 750
		private int _columnCount;

		// Token: 0x040002EF RID: 751
		private bool _useDynamicCellWidth;

		// Token: 0x040002F0 RID: 752
		private bool _useDynamicCellHeight;

		// Token: 0x040002F1 RID: 753
		public const int DefaultRowCount = 3;

		// Token: 0x040002F2 RID: 754
		public const int DefaultColumnCount = 3;
	}
}

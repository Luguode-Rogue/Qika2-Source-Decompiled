using System;
using System.Numerics;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Inventory
{
	// Token: 0x02000137 RID: 311
	public class InventoryAlternativeUsageContainer : Container
	{
		// Token: 0x0600103E RID: 4158 RVA: 0x0002C93E File Offset: 0x0002AB3E
		public InventoryAlternativeUsageContainer(UIContext context) : base(context)
		{
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x0002C964 File Offset: 0x0002AB64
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

		// Token: 0x06001040 RID: 4160 RVA: 0x0002C998 File Offset: 0x0002AB98
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			foreach (Action<Widget, Widget> action in this.ItemAddEventHandlers)
			{
				action(this, child);
			}
			base.EventFired("ItemAdd", Array.Empty<object>());
			this.SetChildrenLayout();
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0002CA08 File Offset: 0x0002AC08
		protected override void OnBeforeChildRemoved(Widget child)
		{
			base.OnBeforeChildRemoved(child);
			foreach (Action<Widget, Widget> action in this.ItemRemoveEventHandlers)
			{
				action(this, child);
			}
			base.EventFired("ItemRemove", Array.Empty<object>());
			this.SetChildrenLayout();
		}

		// Token: 0x06001042 RID: 4162 RVA: 0x0002CA78 File Offset: 0x0002AC78
		private void SetChildrenLayout()
		{
			if (base.ChildCount == 0)
			{
				return;
			}
			int num = MathF.Ceiling((float)base.ChildCount / (float)this.ColumnLimit);
			for (int i = 0; i < num; i++)
			{
				int num2 = MathF.Min(this.ColumnLimit, base.ChildCount - (num - 1) * this.ColumnLimit);
				int num3 = i * (int)this.CellHeight;
				for (int j = 0; j < num2; j++)
				{
					int num4 = (int)(((float)j - ((float)num2 - 1f) / 2f) * this.CellWidth);
					int i2 = i * this.ColumnLimit + j;
					Widget child = base.GetChild(i2);
					if (num4 > 0)
					{
						child.MarginLeft = (float)(num4 * 2);
					}
					else if (num4 < 0)
					{
						child.MarginRight = (float)(-(float)num4 * 2);
					}
					child.MarginTop = (float)num3;
				}
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0002CB4D File Offset: 0x0002AD4D
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x0002CB55 File Offset: 0x0002AD55
		[Editor(false)]
		public int ColumnLimit
		{
			get
			{
				return this._columnLimit;
			}
			set
			{
				if (this._columnLimit != value)
				{
					this._columnLimit = value;
					base.OnPropertyChanged(value, "ColumnLimit");
				}
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0002CB73 File Offset: 0x0002AD73
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x0002CB7B File Offset: 0x0002AD7B
		[Editor(false)]
		public float CellWidth
		{
			get
			{
				return this._cellWidth;
			}
			set
			{
				if (this._cellWidth != value)
				{
					this._cellWidth = value;
					base.OnPropertyChanged(value, "CellWidth");
				}
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0002CB99 File Offset: 0x0002AD99
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0002CBA1 File Offset: 0x0002ADA1
		[Editor(false)]
		public float CellHeight
		{
			get
			{
				return this._cellHeight;
			}
			set
			{
				if (this._cellHeight != value)
				{
					this._cellHeight = value;
					base.OnPropertyChanged(value, "CellHeight");
				}
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0002CBBF File Offset: 0x0002ADBF
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x0002CBC7 File Offset: 0x0002ADC7
		public override Predicate<Widget> AcceptDropPredicate { get; set; }

		// Token: 0x0600104B RID: 4171 RVA: 0x0002CBD0 File Offset: 0x0002ADD0
		public override Vector2 GetDropGizmoPosition(Vector2 draggedWidgetPosition)
		{
			return Vector2.Zero;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0002CBD7 File Offset: 0x0002ADD7
		public override int GetIndexForDrop(Vector2 draggedWidgetPosition)
		{
			return -1;
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0002CBDA File Offset: 0x0002ADDA
		public override bool IsDragHovering { get; }

		// Token: 0x0400075D RID: 1885
		private int _columnLimit = 2;

		// Token: 0x0400075E RID: 1886
		private float _cellWidth = 100f;

		// Token: 0x0400075F RID: 1887
		private float _cellHeight = 100f;
	}
}

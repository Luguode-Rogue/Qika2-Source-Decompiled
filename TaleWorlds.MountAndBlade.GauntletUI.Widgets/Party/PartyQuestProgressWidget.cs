using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x02000068 RID: 104
	public class PartyQuestProgressWidget : Widget
	{
		// Token: 0x0600058A RID: 1418 RVA: 0x00010A46 File Offset: 0x0000EC46
		public PartyQuestProgressWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00010A50 File Offset: 0x0000EC50
		private void UpdateDividers()
		{
			if (this.DividerContainer == null || this.DividerBrush == null)
			{
				return;
			}
			int itemCount = this.ItemCount;
			if (this.DividerContainer.ChildCount > itemCount)
			{
				int num = this.DividerContainer.ChildCount - itemCount;
				for (int i = 0; i < num; i++)
				{
					this.DividerContainer.RemoveChild(this.DividerContainer.GetChild(i));
				}
			}
			else if (itemCount > this.DividerContainer.ChildCount)
			{
				int num2 = itemCount - this.DividerContainer.ChildCount;
				for (int j = 0; j < num2; j++)
				{
					this.DividerContainer.AddChild(this.CreateDivider());
				}
			}
			this.UpdateDividerPositions();
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00010AFC File Offset: 0x0000ECFC
		private Widget CreateDivider()
		{
			Widget widget = new Widget(base.Context);
			widget.WidthSizePolicy = SizePolicy.StretchToParent;
			widget.HeightSizePolicy = SizePolicy.StretchToParent;
			BrushWidget brushWidget = new BrushWidget(base.Context);
			brushWidget.WidthSizePolicy = SizePolicy.Fixed;
			brushWidget.HeightSizePolicy = SizePolicy.Fixed;
			brushWidget.Brush = this.DividerBrush;
			brushWidget.SuggestedWidth = (float)brushWidget.ReadOnlyBrush.Sprite.Width;
			brushWidget.SuggestedHeight = (float)brushWidget.ReadOnlyBrush.Sprite.Height;
			brushWidget.HorizontalAlignment = HorizontalAlignment.Right;
			brushWidget.VerticalAlignment = VerticalAlignment.Center;
			brushWidget.PositionXOffset = (float)brushWidget.ReadOnlyBrush.Sprite.Width * 0.5f;
			widget.AddChild(brushWidget);
			return widget;
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00010BA8 File Offset: 0x0000EDA8
		private void UpdateDividerPositions()
		{
			int childCount = this.DividerContainer.ChildCount;
			float num = this.DividerContainer.Size.X / (float)(childCount + 1);
			for (int i = 0; i < childCount; i++)
			{
				Widget child = this.DividerContainer.GetChild(i);
				child.PositionXOffset = (float)i * num - child.Size.X / 2f;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00010C0C File Offset: 0x0000EE0C
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x00010C14 File Offset: 0x0000EE14
		[Editor(false)]
		public int ItemCount
		{
			get
			{
				return this._itemCount;
			}
			set
			{
				if (this._itemCount != value)
				{
					this._itemCount = value;
					base.OnPropertyChanged(value, "ItemCount");
					this.UpdateDividers();
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x00010C38 File Offset: 0x0000EE38
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x00010C40 File Offset: 0x0000EE40
		[Editor(false)]
		public ListPanel DividerContainer
		{
			get
			{
				return this._dividerContainer;
			}
			set
			{
				if (this._dividerContainer != value)
				{
					this._dividerContainer = value;
					base.OnPropertyChanged<ListPanel>(value, "DividerContainer");
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00010C5E File Offset: 0x0000EE5E
		// (set) Token: 0x06000593 RID: 1427 RVA: 0x00010C66 File Offset: 0x0000EE66
		[Editor(false)]
		public Brush DividerBrush
		{
			get
			{
				return this._dividerBrush;
			}
			set
			{
				if (this._dividerBrush != value)
				{
					this._dividerBrush = value;
					base.OnPropertyChanged<Brush>(value, "DividerBrush");
				}
			}
		}

		// Token: 0x0400025F RID: 607
		private int _itemCount;

		// Token: 0x04000260 RID: 608
		private ListPanel _dividerContainer;

		// Token: 0x04000261 RID: 609
		private Brush _dividerBrush;
	}
}

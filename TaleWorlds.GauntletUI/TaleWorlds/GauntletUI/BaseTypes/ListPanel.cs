using System;
using System.Numerics;
using TaleWorlds.GauntletUI.Layout;

namespace TaleWorlds.GauntletUI.BaseTypes
{
	// Token: 0x0200005E RID: 94
	public class ListPanel : Container
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0001B768 File Offset: 0x00019968
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0001B770 File Offset: 0x00019970
		public StackLayout StackLayout { get; private set; }

		// Token: 0x0600065A RID: 1626 RVA: 0x0001B779 File Offset: 0x00019979
		public ListPanel(UIContext context) : base(context)
		{
			this.StackLayout = new StackLayout();
			base.LayoutImp = this.StackLayout;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001B799 File Offset: 0x00019999
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			this.UpdateListPanel();
			if (this.ResetSelectedOnLosingFocus && !base.CheckIsMyChildRecursive(base.EventManager.LatestMouseDownWidget))
			{
				base.IntValue = -1;
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001B7CA File Offset: 0x000199CA
		private void UpdateListPanel()
		{
			if (base.AcceptDrop && this.IsDragHovering)
			{
				base.DragHoverInsertionIndex = this.GetIndexForDrop(base.EventManager.MousePosition * base.Context.CustomScale);
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0001B803 File Offset: 0x00019A03
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0001B80B File Offset: 0x00019A0B
		public override Predicate<Widget> AcceptDropPredicate { get; set; }

		// Token: 0x0600065F RID: 1631 RVA: 0x0001B814 File Offset: 0x00019A14
		public override int GetIndexForDrop(Vector2 draggedWidgetPosition)
		{
			return this.StackLayout.GetIndexForDrop(this, draggedWidgetPosition);
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001B823 File Offset: 0x00019A23
		public override Vector2 GetDropGizmoPosition(Vector2 draggedWidgetPosition)
		{
			return this.StackLayout.GetDropGizmoPosition(this, draggedWidgetPosition);
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001B834 File Offset: 0x00019A34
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

		// Token: 0x06000662 RID: 1634 RVA: 0x0001B867 File Offset: 0x00019A67
		protected internal override void OnDragHoverBegin()
		{
			this._dragHovering = true;
			base.SetMeasureAndLayoutDirty();
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001B876 File Offset: 0x00019A76
		protected internal override void OnDragHoverEnd()
		{
			this._dragHovering = false;
			base.SetMeasureAndLayoutDirty();
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001B885 File Offset: 0x00019A85
		protected override bool OnPreviewDragHover()
		{
			return base.AcceptDrop;
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0001B88D File Offset: 0x00019A8D
		public override bool IsDragHovering
		{
			get
			{
				return this._dragHovering;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0001B895 File Offset: 0x00019A95
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001B89D File Offset: 0x00019A9D
		[Editor(false)]
		public bool ResetSelectedOnLosingFocus
		{
			get
			{
				return this._resetSelectedOnLosingFocus;
			}
			set
			{
				if (this._resetSelectedOnLosingFocus != value)
				{
					this._resetSelectedOnLosingFocus = value;
					base.OnPropertyChanged(value, "ResetSelectedOnLosingFocus");
				}
			}
		}

		// Token: 0x040002FC RID: 764
		private bool _dragHovering;

		// Token: 0x040002FD RID: 765
		private bool _resetSelectedOnLosingFocus;
	}
}

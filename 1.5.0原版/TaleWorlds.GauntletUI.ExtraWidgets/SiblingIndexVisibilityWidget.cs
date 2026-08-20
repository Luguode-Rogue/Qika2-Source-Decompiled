using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000011 RID: 17
	public class SiblingIndexVisibilityWidget : Widget
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600010B RID: 267 RVA: 0x000065E3 File Offset: 0x000047E3
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000065EB File Offset: 0x000047EB
		public SiblingIndexVisibilityWidget.WatchTypes WatchType { get; set; }

		// Token: 0x0600010D RID: 269 RVA: 0x000065F4 File Offset: 0x000047F4
		public SiblingIndexVisibilityWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000065FD File Offset: 0x000047FD
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			this.UpdateVisibility();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000660C File Offset: 0x0000480C
		private void UpdateVisibility()
		{
			Widget widget = this.WidgetToWatch ?? this;
			if (((widget != null) ? widget.ParentWidget : null) != null)
			{
				switch (this.WatchType)
				{
				case SiblingIndexVisibilityWidget.WatchTypes.Equal:
					base.IsVisible = (widget.GetSiblingIndex() == this.IndexToBeVisible);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.BiggerThan:
					base.IsVisible = (widget.GetSiblingIndex() > this.IndexToBeVisible);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.BiggerThanEqual:
					base.IsVisible = (widget.GetSiblingIndex() >= this.IndexToBeVisible);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.LessThan:
					base.IsVisible = (widget.GetSiblingIndex() < this.IndexToBeVisible);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.LessThanEqual:
					base.IsVisible = (widget.GetSiblingIndex() <= this.IndexToBeVisible);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.Odd:
					base.IsVisible = (widget.GetSiblingIndex() % 2 == 1);
					return;
				case SiblingIndexVisibilityWidget.WatchTypes.Even:
					base.IsVisible = (widget.GetSiblingIndex() % 2 == 0);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000066F2 File Offset: 0x000048F2
		private void OnWidgetToWatchParentEventFired(Widget arg1, string arg2, object[] arg3)
		{
			if (arg2 == "ItemAdd" || arg2 == "ItemRemove")
			{
				this.UpdateVisibility();
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006714 File Offset: 0x00004914
		// (set) Token: 0x06000112 RID: 274 RVA: 0x0000671C File Offset: 0x0000491C
		[Editor(false)]
		public int IndexToBeVisible
		{
			get
			{
				return this._indexToBeVisible;
			}
			set
			{
				if (this._indexToBeVisible != value)
				{
					this._indexToBeVisible = value;
					base.OnPropertyChanged(value, "IndexToBeVisible");
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000113 RID: 275 RVA: 0x0000673A File Offset: 0x0000493A
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00006742 File Offset: 0x00004942
		[Editor(false)]
		public Widget WidgetToWatch
		{
			get
			{
				return this._widgetToWatch;
			}
			set
			{
				if (this._widgetToWatch != value)
				{
					this._widgetToWatch = value;
					base.OnPropertyChanged<Widget>(value, "WidgetToWatch");
					value.ParentWidget.EventFire += this.OnWidgetToWatchParentEventFired;
					this.UpdateVisibility();
				}
			}
		}

		// Token: 0x04000080 RID: 128
		private Widget _widgetToWatch;

		// Token: 0x04000081 RID: 129
		private int _indexToBeVisible;

		// Token: 0x0200001D RID: 29
		public enum WatchTypes
		{
			// Token: 0x040000C0 RID: 192
			Equal,
			// Token: 0x040000C1 RID: 193
			BiggerThan,
			// Token: 0x040000C2 RID: 194
			BiggerThanEqual,
			// Token: 0x040000C3 RID: 195
			LessThan,
			// Token: 0x040000C4 RID: 196
			LessThanEqual,
			// Token: 0x040000C5 RID: 197
			Odd,
			// Token: 0x040000C6 RID: 198
			Even
		}
	}
}

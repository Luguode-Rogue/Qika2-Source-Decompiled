using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Notification
{
	// Token: 0x02000120 RID: 288
	public class MapNotificationContainerWidget : Widget
	{
		// Token: 0x06000F3A RID: 3898 RVA: 0x0002A050 File Offset: 0x00028250
		public MapNotificationContainerWidget(UIContext context) : base(context)
		{
			this._newChildren = new List<Widget>();
		}

		// Token: 0x06000F3B RID: 3899 RVA: 0x0002A06C File Offset: 0x0002826C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._newChildren.Count > 0)
			{
				foreach (Widget widget in this._newChildren)
				{
					widget.PositionYOffset = this.DetermineChildTargetYOffset(widget, base.GetChildIndex(widget));
				}
				this.DetermineChildrenVisibility();
				this.DetermineMoreTextStatus();
				this.DetermineNavigationIndicies();
				this._newChildren.Clear();
			}
			for (int i = 0; i < base.ChildCount; i++)
			{
				Widget child = base.GetChild(i);
				if (i < this.MaxAmountOfNotificationsToShow)
				{
					float end = this.DetermineChildTargetYOffset(child, i);
					child.PositionYOffset = this.LocalLerp(child.PositionYOffset, end, dt * 18f);
				}
			}
		}

		// Token: 0x06000F3C RID: 3900 RVA: 0x0002A148 File Offset: 0x00028348
		private void DetermineNavigationIndicies()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				MapNotificationItemWidget mapNotificationItemWidget = base.GetChild(i) as MapNotificationItemWidget;
				if (i < this.MaxAmountOfNotificationsToShow)
				{
					mapNotificationItemWidget.NotificationRingWidget.GamepadNavigationIndex = base.ChildCount - 1 - i;
				}
				else
				{
					mapNotificationItemWidget.NotificationRingWidget.GamepadNavigationIndex = -1;
				}
			}
		}

		// Token: 0x06000F3D RID: 3901 RVA: 0x0002A19F File Offset: 0x0002839F
		protected override void OnChildAdded(Widget child)
		{
			base.OnChildAdded(child);
			this._newChildren.Add(child);
		}

		// Token: 0x06000F3E RID: 3902 RVA: 0x0002A1B4 File Offset: 0x000283B4
		protected override void OnAfterChildRemoved(Widget child, int previousIndexOfChild)
		{
			base.OnAfterChildRemoved(child, previousIndexOfChild);
			if (this._newChildren.Contains(child))
			{
				this._newChildren.Remove(child);
			}
			this.DetermineChildrenVisibility();
			this.DetermineMoreTextStatus();
			this.DetermineNavigationIndicies();
		}

		// Token: 0x06000F3F RID: 3903 RVA: 0x0002A1EC File Offset: 0x000283EC
		private void DetermineChildrenVisibility()
		{
			for (int i = 0; i < base.ChildCount; i++)
			{
				Widget child = base.GetChild(i);
				bool isVisible = child.IsVisible;
				child.IsVisible = (i < this.MaxAmountOfNotificationsToShow);
				if (!isVisible)
				{
					child.PositionYOffset = this.DetermineChildTargetYOffset(child, i);
				}
			}
		}

		// Token: 0x06000F40 RID: 3904 RVA: 0x0002A238 File Offset: 0x00028438
		private void DetermineMoreTextStatus()
		{
			this.MoreTextWidgetContainer.IsVisible = (base.ChildCount > this.MaxAmountOfNotificationsToShow);
			if (this.MoreTextWidgetContainer.IsVisible)
			{
				this.MoreTextWidget.Text = "+" + (base.ChildCount - this.MaxAmountOfNotificationsToShow);
				this.MoreTextWidgetContainer.BrushRenderer.RestartAnimation();
				this.MoreTextWidget.BrushRenderer.RestartAnimation();
			}
		}

		// Token: 0x06000F41 RID: 3905 RVA: 0x0002A2B2 File Offset: 0x000284B2
		private float DetermineChildTargetYOffset(Widget child, int childIndex)
		{
			if (childIndex < this.MaxAmountOfNotificationsToShow)
			{
				return -child.Size.Y * (float)childIndex * base._inverseScaleToUse;
			}
			return -child.Size.Y * (float)this.MaxAmountOfNotificationsToShow * base._inverseScaleToUse;
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x0002A2EF File Offset: 0x000284EF
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x0002A2F7 File Offset: 0x000284F7
		[Editor(false)]
		public BrushWidget MoreTextWidgetContainer
		{
			get
			{
				return this._moreTextWidgetContainer;
			}
			set
			{
				if (this._moreTextWidgetContainer != value)
				{
					this._moreTextWidgetContainer = value;
					base.OnPropertyChanged<BrushWidget>(value, "MoreTextWidgetContainer");
				}
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0002A315 File Offset: 0x00028515
		// (set) Token: 0x06000F45 RID: 3909 RVA: 0x0002A31D File Offset: 0x0002851D
		[Editor(false)]
		public TextWidget MoreTextWidget
		{
			get
			{
				return this._moreTextWidget;
			}
			set
			{
				if (this._moreTextWidget != value)
				{
					this._moreTextWidget = value;
					base.OnPropertyChanged<TextWidget>(value, "MoreTextWidget");
				}
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0002A33B File Offset: 0x0002853B
		// (set) Token: 0x06000F47 RID: 3911 RVA: 0x0002A343 File Offset: 0x00028543
		[Editor(false)]
		public int MaxAmountOfNotificationsToShow
		{
			get
			{
				return this._maxAmountOfNotificationsToShow;
			}
			set
			{
				if (this._maxAmountOfNotificationsToShow != value)
				{
					this._maxAmountOfNotificationsToShow = value;
					base.OnPropertyChanged(value, "MaxAmountOfNotificationsToShow");
				}
			}
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0002A361 File Offset: 0x00028561
		private float LocalLerp(float start, float end, float delta)
		{
			if (MathF.Abs(start - end) > 1E-45f)
			{
				return (end - start) * delta + start;
			}
			return end;
		}

		// Token: 0x040006ED RID: 1773
		private List<Widget> _newChildren;

		// Token: 0x040006EE RID: 1774
		private TextWidget _moreTextWidget;

		// Token: 0x040006EF RID: 1775
		private BrushWidget _moreTextWidgetContainer;

		// Token: 0x040006F0 RID: 1776
		private int _maxAmountOfNotificationsToShow = 5;
	}
}

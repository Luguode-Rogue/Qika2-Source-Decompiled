using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement
{
	// Token: 0x0200010B RID: 267
	public class DevelopmentQueueVisualIconWidget : Widget
	{
		// Token: 0x06000E47 RID: 3655 RVA: 0x0002787F File Offset: 0x00025A7F
		public DevelopmentQueueVisualIconWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x00027890 File Offset: 0x00025A90
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._animState == DevelopmentQueueVisualIconWidget.AnimState.Start)
			{
				this._tickCount += 1f;
				if (this._tickCount > 20f)
				{
					this._animState = DevelopmentQueueVisualIconWidget.AnimState.Starting;
					return;
				}
			}
			else if (this._animState == DevelopmentQueueVisualIconWidget.AnimState.Starting)
			{
				BrushWidget inProgressIconWidget = this.InProgressIconWidget;
				if (inProgressIconWidget != null)
				{
					inProgressIconWidget.BrushRenderer.RestartAnimation();
				}
				this._animState = DevelopmentQueueVisualIconWidget.AnimState.Playing;
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000278FC File Offset: 0x00025AFC
		private void UpdateVisual(int index)
		{
			if (this.InProgressIconWidget != null && this.QueueIconWidget != null)
			{
				base.IsVisible = (index >= 0);
				this.InProgressIconWidget.IsVisible = (index == 0);
				this._animState = (this.InProgressIconWidget.IsVisible ? DevelopmentQueueVisualIconWidget.AnimState.Start : DevelopmentQueueVisualIconWidget.AnimState.Idle);
				this._tickCount = 0f;
				this.QueueIconWidget.IsVisible = (index > 0);
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00027966 File Offset: 0x00025B66
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x0002796E File Offset: 0x00025B6E
		[Editor(false)]
		public int QueueIndex
		{
			get
			{
				return this._queueIndex;
			}
			set
			{
				if (this._queueIndex != value)
				{
					this._queueIndex = value;
					base.OnPropertyChanged(value, "QueueIndex");
					this.UpdateVisual(value);
				}
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00027993 File Offset: 0x00025B93
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x0002799B File Offset: 0x00025B9B
		[Editor(false)]
		public Widget QueueIconWidget
		{
			get
			{
				return this._queueIconWidget;
			}
			set
			{
				if (this._queueIconWidget != value)
				{
					this._queueIconWidget = value;
					base.OnPropertyChanged<Widget>(value, "QueueIconWidget");
					this.UpdateVisual(this.QueueIndex);
				}
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000279C5 File Offset: 0x00025BC5
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x000279CD File Offset: 0x00025BCD
		[Editor(false)]
		public BrushWidget InProgressIconWidget
		{
			get
			{
				return this._inProgressIconWidget;
			}
			set
			{
				if (this._inProgressIconWidget != value)
				{
					this._inProgressIconWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "InProgressIconWidget");
					this.UpdateVisual(this.QueueIndex);
				}
			}
		}

		// Token: 0x04000679 RID: 1657
		private DevelopmentQueueVisualIconWidget.AnimState _animState;

		// Token: 0x0400067A RID: 1658
		private float _tickCount;

		// Token: 0x0400067B RID: 1659
		private int _queueIndex = -1;

		// Token: 0x0400067C RID: 1660
		private Widget _queueIconWidget;

		// Token: 0x0400067D RID: 1661
		private BrushWidget _inProgressIconWidget;

		// Token: 0x020001C6 RID: 454
		public enum AnimState
		{
			// Token: 0x04000A26 RID: 2598
			Idle,
			// Token: 0x04000A27 RID: 2599
			Start,
			// Token: 0x04000A28 RID: 2600
			Starting,
			// Token: 0x04000A29 RID: 2601
			Playing
		}
	}
}

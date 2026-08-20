using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Credits
{
	// Token: 0x02000161 RID: 353
	public class CreditsWidget : Widget
	{
		// Token: 0x060012AA RID: 4778 RVA: 0x00033747 File Offset: 0x00031947
		public CreditsWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0003377C File Offset: 0x0003197C
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.RootItemWidget != null)
			{
				this.RootItemWidget.PositionYOffset = this._currentOffset;
				if (this._doNotScrollTimer > 0f)
				{
					this._doNotScrollTimer -= dt;
				}
				else
				{
					this._targetOffset -= dt * this.ScrollPixelsPerSecond;
				}
				this._currentOffset = MathF.Lerp(this._currentOffset, this._targetOffset, MathF.Min(1f, dt * 10f), 1E-05f);
				if (this._currentOffset < -this.RootItemWidget.Size.Y * base._inverseScaleToUse)
				{
					this._currentOffset = 1080f;
					this._targetOffset = 1080f;
				}
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x00033841 File Offset: 0x00031A41
		protected override bool OnPreviewMouseScroll()
		{
			return true;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x00033844 File Offset: 0x00031A44
		protected override bool OnPreviewRightStickMovement()
		{
			return true;
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00033847 File Offset: 0x00031A47
		protected override void OnMouseScroll()
		{
			base.OnMouseScroll();
			this.OnScroll(base.EventManager.DeltaMouseScroll * 0.5f);
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x00033866 File Offset: 0x00031A66
		protected override void OnRightStickMovement()
		{
			base.OnRightStickMovement();
			this.OnScroll(base.EventManager.RightStickVerticalScrollAmount);
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00033880 File Offset: 0x00031A80
		private void OnScroll(float scrollAmount)
		{
			if (this._targetOffset <= 0f || scrollAmount <= 0f)
			{
				this._targetOffset += scrollAmount;
				this._targetOffset = MathF.Min(this._targetOffset, 0f);
			}
			this._doNotScrollTimer = this.ManualScrollWaitTimer;
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x060012B1 RID: 4785 RVA: 0x000338D2 File Offset: 0x00031AD2
		// (set) Token: 0x060012B2 RID: 4786 RVA: 0x000338DA File Offset: 0x00031ADA
		[Editor(false)]
		public Widget RootItemWidget
		{
			get
			{
				return this._rootItemWidget;
			}
			set
			{
				if (this._rootItemWidget != value)
				{
					this._rootItemWidget = value;
					base.OnPropertyChanged<Widget>(value, "RootItemWidget");
				}
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x000338F8 File Offset: 0x00031AF8
		// (set) Token: 0x060012B4 RID: 4788 RVA: 0x00033900 File Offset: 0x00031B00
		[Editor(false)]
		public float ScrollPixelsPerSecond
		{
			get
			{
				return this._scrollPixelsPerSecond;
			}
			set
			{
				if (this._scrollPixelsPerSecond != value)
				{
					this._scrollPixelsPerSecond = value;
					base.OnPropertyChanged(value, "ScrollPixelsPerSecond");
				}
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x0003391E File Offset: 0x00031B1E
		// (set) Token: 0x060012B6 RID: 4790 RVA: 0x00033926 File Offset: 0x00031B26
		[Editor(false)]
		public float ManualScrollWaitTimer
		{
			get
			{
				return this._manualScrollWaitTimer;
			}
			set
			{
				if (this._manualScrollWaitTimer != value)
				{
					this._manualScrollWaitTimer = value;
					base.OnPropertyChanged(value, "ManualScrollWaitTimer");
				}
			}
		}

		// Token: 0x04000878 RID: 2168
		private float _currentOffset = 1080f;

		// Token: 0x04000879 RID: 2169
		private float _targetOffset = 1080f;

		// Token: 0x0400087A RID: 2170
		private float _doNotScrollTimer;

		// Token: 0x0400087B RID: 2171
		private Widget _rootItemWidget;

		// Token: 0x0400087C RID: 2172
		private float _scrollPixelsPerSecond = 75f;

		// Token: 0x0400087D RID: 2173
		private float _manualScrollWaitTimer = 1f;
	}
}

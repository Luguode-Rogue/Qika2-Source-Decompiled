using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Siege
{
	// Token: 0x0200011E RID: 286
	public class MapSiegeScreenWidget : Widget
	{
		// Token: 0x06000F25 RID: 3877 RVA: 0x00029CB3 File Offset: 0x00027EB3
		public MapSiegeScreenWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00029CBC File Offset: 0x00027EBC
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			Widget latestMouseUpWidget = base.EventManager.LatestMouseUpWidget;
			if (this._currentSelectedButton != null && latestMouseUpWidget != null && !(latestMouseUpWidget is MapSiegeMachineButtonWidget) && !this._currentSelectedButton.CheckIsMyChildRecursive(latestMouseUpWidget) && this.IsWidgetChildOfType<MapSiegeMachineButtonWidget>(latestMouseUpWidget) == null)
			{
				this.SetCurrentButton(null);
			}
			if (base.EventManager.LatestMouseUpWidget == null)
			{
				this.SetCurrentButton(null);
			}
			if (this.DeployableSiegeMachinesPopup != null)
			{
				this.DeployableSiegeMachinesPopup.IsVisible = (this._currentSelectedButton != null);
			}
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00029D40 File Offset: 0x00027F40
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._currentSelectedButton != null && this.DeployableSiegeMachinesPopup != null)
			{
				this.DeployableSiegeMachinesPopup.ScaledPositionXOffset = Mathf.Clamp(this._currentSelectedButton.GlobalPosition.X - this.DeployableSiegeMachinesPopup.Size.X / 2f + this._currentSelectedButton.Size.X / 2f, 0f, base.EventManager.PageSize.X - this.DeployableSiegeMachinesPopup.Size.X);
				this.DeployableSiegeMachinesPopup.ScaledPositionYOffset = Mathf.Clamp(this._currentSelectedButton.GlobalPosition.Y + this._currentSelectedButton.Size.Y + 10f * base._inverseScaleToUse, 0f, base.EventManager.PageSize.Y - this.DeployableSiegeMachinesPopup.Size.Y);
			}
		}

		// Token: 0x06000F28 RID: 3880 RVA: 0x00029E42 File Offset: 0x00028042
		public void SetCurrentButton(MapSiegeMachineButtonWidget button)
		{
			if (button == null)
			{
				this._currentSelectedButton = null;
				return;
			}
			if (this._currentSelectedButton == button || !button.IsDeploymentTarget)
			{
				this.SetCurrentButton(null);
				return;
			}
			this._currentSelectedButton = button;
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00029E6F File Offset: 0x0002806F
		protected override bool OnPreviewMousePressed()
		{
			this.SetCurrentButton(null);
			return false;
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00029E79 File Offset: 0x00028079
		protected override bool OnPreviewDragEnd()
		{
			return false;
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x00029E7C File Offset: 0x0002807C
		protected override bool OnPreviewDragBegin()
		{
			return false;
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00029E7F File Offset: 0x0002807F
		protected override bool OnPreviewDrop()
		{
			return false;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00029E82 File Offset: 0x00028082
		protected override bool OnPreviewDragHover()
		{
			return false;
		}

		// Token: 0x06000F2E RID: 3886 RVA: 0x00029E85 File Offset: 0x00028085
		protected override bool OnPreviewMouseMove()
		{
			return false;
		}

		// Token: 0x06000F2F RID: 3887 RVA: 0x00029E88 File Offset: 0x00028088
		protected override bool OnPreviewMouseReleased()
		{
			return false;
		}

		// Token: 0x06000F30 RID: 3888 RVA: 0x00029E8B File Offset: 0x0002808B
		protected override bool OnPreviewMouseScroll()
		{
			return false;
		}

		// Token: 0x06000F31 RID: 3889 RVA: 0x00029E8E File Offset: 0x0002808E
		protected override bool OnPreviewMouseAlternatePressed()
		{
			return false;
		}

		// Token: 0x06000F32 RID: 3890 RVA: 0x00029E91 File Offset: 0x00028091
		protected override bool OnPreviewMouseAlternateReleased()
		{
			return false;
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00029E94 File Offset: 0x00028094
		private T IsWidgetChildOfType<T>(Widget currentWidget) where T : Widget
		{
			while (currentWidget != null)
			{
				if (currentWidget is T)
				{
					return (T)((object)currentWidget);
				}
				currentWidget = currentWidget.ParentWidget;
			}
			return default(T);
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x00029EC6 File Offset: 0x000280C6
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x00029ECE File Offset: 0x000280CE
		[Editor(false)]
		public Widget DeployableSiegeMachinesPopup
		{
			get
			{
				return this._deployableSiegeMachinesPopup;
			}
			set
			{
				if (value != this._deployableSiegeMachinesPopup)
				{
					this._deployableSiegeMachinesPopup = value;
					base.OnPropertyChanged<Widget>(value, "DeployableSiegeMachinesPopup");
				}
			}
		}

		// Token: 0x040006E4 RID: 1764
		private Widget _deployableSiegeMachinesPopup;

		// Token: 0x040006E5 RID: 1765
		private MapSiegeMachineButtonWidget _currentSelectedButton;
	}
}

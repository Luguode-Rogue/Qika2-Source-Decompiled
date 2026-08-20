using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.MapBar
{
	// Token: 0x02000129 RID: 297
	public class MapBarGatherArmyBrushWidget : BrushWidget
	{
		// Token: 0x06000F9C RID: 3996 RVA: 0x0002B3D2 File Offset: 0x000295D2
		public MapBarGatherArmyBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0002B3DB File Offset: 0x000295DB
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				this.UpdateVisualState();
				this._initialized = true;
			}
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0002B3FC File Offset: 0x000295FC
		private void UpdateVisualState()
		{
			base.IsEnabled = this.IsGatherArmyVisible;
			if (!this.IsGatherArmyVisible)
			{
				this.SetState("Disabled");
				return;
			}
			if (this._isInfoBarExtended)
			{
				this.SetState("Extended");
				return;
			}
			this.SetState("Default");
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0002B448 File Offset: 0x00029648
		private void OnMapInfoBarExtendStateChange(bool newState)
		{
			this._isInfoBarExtended = newState;
			this.UpdateVisualState();
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x0002B457 File Offset: 0x00029657
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x0002B45F File Offset: 0x0002965F
		public MapInfoBarWidget InfoBarWidget
		{
			get
			{
				return this._infoBarWidget;
			}
			set
			{
				if (this._infoBarWidget != value)
				{
					this._infoBarWidget = value;
					this._infoBarWidget.OnMapInfoBarExtendStateChange += this.OnMapInfoBarExtendStateChange;
				}
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x0002B488 File Offset: 0x00029688
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x0002B490 File Offset: 0x00029690
		public bool IsGatherArmyEnabled
		{
			get
			{
				return this._isGatherArmyEnabled;
			}
			set
			{
				if (this._isGatherArmyEnabled != value)
				{
					this._isGatherArmyEnabled = value;
					this.UpdateVisualState();
				}
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0002B4A8 File Offset: 0x000296A8
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0002B4B0 File Offset: 0x000296B0
		public bool IsGatherArmyVisible
		{
			get
			{
				return this._isGatherArmyVisible;
			}
			set
			{
				if (this._isGatherArmyVisible != value)
				{
					this._isGatherArmyVisible = value;
					this.UpdateVisualState();
				}
			}
		}

		// Token: 0x04000716 RID: 1814
		private bool _isInfoBarExtended;

		// Token: 0x04000717 RID: 1815
		private bool _initialized;

		// Token: 0x04000718 RID: 1816
		private MapInfoBarWidget _infoBarWidget;

		// Token: 0x04000719 RID: 1817
		private bool _isGatherArmyEnabled;

		// Token: 0x0400071A RID: 1818
		private bool _isGatherArmyVisible;
	}
}

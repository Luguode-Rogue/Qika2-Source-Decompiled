using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.GauntletUI.ExtraWidgets;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Map.Menu.Overlay
{
	// Token: 0x02000124 RID: 292
	public class ArmyOverlayCohesionFillBarWidget : FillBarWidget
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x0002AEEA File Offset: 0x000290EA
		public ArmyOverlayCohesionFillBarWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0002AEFA File Offset: 0x000290FA
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isWarningDirty)
			{
				this.DetermineBarAnimState();
				this._isWarningDirty = false;
			}
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0002AF18 File Offset: 0x00029118
		private void DetermineBarAnimState()
		{
			BrushWidget brushWidget;
			if (base.FillWidget != null && (brushWidget = (base.FillWidget as BrushWidget)) != null)
			{
				brushWidget.RegisterBrushStatesOfWidget();
				if (this.IsCohesionWarningEnabled)
				{
					if (brushWidget.CurrentState == "WarningLeader")
					{
						brushWidget.BrushRenderer.RestartAnimation();
						return;
					}
					if (this.IsArmyLeader)
					{
						brushWidget.SetState("WarningLeader");
						return;
					}
					brushWidget.SetState("WarningNormal");
					return;
				}
				else
				{
					if (brushWidget.CurrentState == "Default")
					{
						brushWidget.BrushRenderer.RestartAnimation();
						return;
					}
					brushWidget.SetState("Default");
				}
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0002AFB4 File Offset: 0x000291B4
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x0002AFBC File Offset: 0x000291BC
		[Editor(false)]
		public bool IsCohesionWarningEnabled
		{
			get
			{
				return this._isCohesionWarningEnabled;
			}
			set
			{
				if (value != this._isCohesionWarningEnabled)
				{
					this._isCohesionWarningEnabled = value;
					base.OnPropertyChanged(value, "IsCohesionWarningEnabled");
					this.DetermineBarAnimState();
					this._isWarningDirty = true;
				}
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0002AFE7 File Offset: 0x000291E7
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0002AFEF File Offset: 0x000291EF
		[Editor(false)]
		public bool IsArmyLeader
		{
			get
			{
				return this._isArmyLeader;
			}
			set
			{
				if (value != this._isArmyLeader)
				{
					this._isArmyLeader = value;
					base.OnPropertyChanged(value, "IsArmyLeader");
					this.DetermineBarAnimState();
					this._isWarningDirty = true;
				}
			}
		}

		// Token: 0x0400070A RID: 1802
		private bool _isWarningDirty = true;

		// Token: 0x0400070B RID: 1803
		private bool _isCohesionWarningEnabled;

		// Token: 0x0400070C RID: 1804
		private bool _isArmyLeader;
	}
}

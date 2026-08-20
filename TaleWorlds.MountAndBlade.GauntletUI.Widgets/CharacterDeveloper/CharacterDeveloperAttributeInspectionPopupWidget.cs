using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterDeveloper
{
	// Token: 0x0200017B RID: 379
	public class CharacterDeveloperAttributeInspectionPopupWidget : Widget
	{
		// Token: 0x060013CE RID: 5070 RVA: 0x00035FA8 File Offset: 0x000341A8
		public CharacterDeveloperAttributeInspectionPopupWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00035FB4 File Offset: 0x000341B4
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (base.ParentWidget.IsVisible && this._latestMouseUpWidgetWhenActivated != base.EventManager.LatestMouseUpWidget && !base.CheckIsMyChildRecursive(base.EventManager.LatestMouseUpWidget))
			{
				this.Deactivate();
			}
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00036001 File Offset: 0x00034201
		private void Activate()
		{
			this._latestMouseUpWidgetWhenActivated = base.EventManager.LatestMouseDownWidget;
			base.ParentWidget.IsVisible = true;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00036020 File Offset: 0x00034220
		private void Deactivate()
		{
			base.EventFired("Deactivate", Array.Empty<object>());
			base.ParentWidget.IsVisible = false;
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x0003603E File Offset: 0x0003423E
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x00036046 File Offset: 0x00034246
		public bool IsActive
		{
			get
			{
				return this._isActive;
			}
			set
			{
				if (this._isActive != value)
				{
					this._isActive = value;
					base.OnPropertyChanged(value, "IsActive");
					if (this._isActive)
					{
						this.Activate();
						return;
					}
					this.Deactivate();
				}
			}
		}

		// Token: 0x040008FC RID: 2300
		private Widget _latestMouseUpWidgetWhenActivated;

		// Token: 0x040008FD RID: 2301
		private bool _isActive;
	}
}

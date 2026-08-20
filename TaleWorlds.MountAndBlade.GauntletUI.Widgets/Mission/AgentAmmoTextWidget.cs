using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D4 RID: 212
	public class AgentAmmoTextWidget : TextWidget
	{
		// Token: 0x06000AE7 RID: 2791 RVA: 0x0001EB20 File Offset: 0x0001CD20
		public AgentAmmoTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x0001EB29 File Offset: 0x0001CD29
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this.IsAlertEnabled)
			{
				this.SetState("Alert");
				return;
			}
			this.SetState("Default");
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0001EB51 File Offset: 0x0001CD51
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0001EB59 File Offset: 0x0001CD59
		public bool IsAlertEnabled
		{
			get
			{
				return this._isAlertEnabled;
			}
			set
			{
				if (this._isAlertEnabled != value)
				{
					this._isAlertEnabled = value;
					base.OnPropertyChanged(value, "IsAlertEnabled");
				}
			}
		}

		// Token: 0x040004F0 RID: 1264
		private bool _isAlertEnabled;
	}
}

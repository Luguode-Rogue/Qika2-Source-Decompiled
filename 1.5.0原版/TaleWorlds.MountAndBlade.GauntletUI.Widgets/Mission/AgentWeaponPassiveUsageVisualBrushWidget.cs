using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Mission
{
	// Token: 0x020000D7 RID: 215
	public class AgentWeaponPassiveUsageVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000B03 RID: 2819 RVA: 0x0001EFFD File Offset: 0x0001D1FD
		public AgentWeaponPassiveUsageVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0001F010 File Offset: 0x0001D210
		private void UpdateVisualState()
		{
			if (this._firstUpdate)
			{
				this.RegisterBrushStatesOfWidget();
				this._firstUpdate = false;
			}
			switch (this.CouchLanceState)
			{
			case 0:
				base.IsVisible = false;
				return;
			case 1:
				base.IsVisible = true;
				this.SetState("ConditionsNotMet");
				return;
			case 2:
				base.IsVisible = true;
				this.SetState("Possible");
				return;
			case 3:
				this.SetState("Active");
				base.IsVisible = true;
				return;
			default:
				return;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0001F090 File Offset: 0x0001D290
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0001F098 File Offset: 0x0001D298
		[Editor(false)]
		public int CouchLanceState
		{
			get
			{
				return this._couchLanceState;
			}
			set
			{
				if (this._couchLanceState != value)
				{
					this._couchLanceState = value;
					base.OnPropertyChanged(value, "CouchLanceState");
					this.UpdateVisualState();
				}
			}
		}

		// Token: 0x040004FD RID: 1277
		private bool _firstUpdate;

		// Token: 0x040004FE RID: 1278
		private int _couchLanceState = -1;
	}
}

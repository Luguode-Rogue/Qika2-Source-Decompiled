using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Clan
{
	// Token: 0x02000175 RID: 373
	public class ClanLordStatusWidget : Widget
	{
		// Token: 0x06001387 RID: 4999 RVA: 0x000352A9 File Offset: 0x000334A9
		public ClanLordStatusWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001388 RID: 5000 RVA: 0x000352BC File Offset: 0x000334BC
		private void SetVisualState(int type)
		{
			switch (type)
			{
			case 0:
				this.SetState("Dead");
				return;
			case 1:
				this.SetState("Married");
				return;
			case 2:
				this.SetState("Pregnant");
				return;
			case 3:
				this.SetState("InBattle");
				return;
			case 4:
				this.SetState("InSiege");
				return;
			case 5:
				this.SetState("Child");
				return;
			case 6:
				this.SetState("Prisoner");
				return;
			case 7:
				this.SetState("Sick");
				return;
			default:
				return;
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x0003534F File Offset: 0x0003354F
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x00035357 File Offset: 0x00033557
		[Editor(false)]
		public int StatusType
		{
			get
			{
				return this._statusType;
			}
			set
			{
				if (this._statusType != value)
				{
					this._statusType = value;
					base.OnPropertyChanged(value, "StatusType");
					this.SetVisualState(value);
				}
			}
		}

		// Token: 0x040008D8 RID: 2264
		private int _statusType = -1;
	}
}

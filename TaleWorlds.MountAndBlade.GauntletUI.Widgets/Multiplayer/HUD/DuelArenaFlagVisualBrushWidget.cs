using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.HUD
{
	// Token: 0x020000C3 RID: 195
	public class DuelArenaFlagVisualBrushWidget : BrushWidget
	{
		// Token: 0x06000A35 RID: 2613 RVA: 0x0001CBA0 File Offset: 0x0001ADA0
		public DuelArenaFlagVisualBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0001CBB0 File Offset: 0x0001ADB0
		private void UpdateVisual()
		{
			switch (this.ArenaType)
			{
			case 0:
				this.SetState("Infantry");
				return;
			case 1:
				this.SetState("Archery");
				return;
			case 2:
				this.SetState("Cavalry");
				return;
			default:
				this.SetState("Infantry");
				return;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0001CC07 File Offset: 0x0001AE07
		// (set) Token: 0x06000A38 RID: 2616 RVA: 0x0001CC0F File Offset: 0x0001AE0F
		[Editor(false)]
		public int ArenaType
		{
			get
			{
				return this._arenaType;
			}
			set
			{
				if (this._arenaType != value)
				{
					this._arenaType = value;
					base.OnPropertyChanged(value, "ArenaType");
					this.UpdateVisual();
				}
			}
		}

		// Token: 0x0400049C RID: 1180
		private int _arenaType = -1;
	}
}

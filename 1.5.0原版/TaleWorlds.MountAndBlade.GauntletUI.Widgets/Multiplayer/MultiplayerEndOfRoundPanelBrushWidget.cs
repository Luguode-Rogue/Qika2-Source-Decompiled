using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000089 RID: 137
	public class MultiplayerEndOfRoundPanelBrushWidget : BrushWidget
	{
		// Token: 0x060007AC RID: 1964 RVA: 0x000167E7 File Offset: 0x000149E7
		public MultiplayerEndOfRoundPanelBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x000167F0 File Offset: 0x000149F0
		private void IsShownUpdated()
		{
			if (this.IsShown)
			{
				string eventName = this.IsRoundWinner ? "Victory" : "Defeat";
				base.EventFired(eventName, Array.Empty<object>());
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060007AE RID: 1966 RVA: 0x00016826 File Offset: 0x00014A26
		// (set) Token: 0x060007AF RID: 1967 RVA: 0x0001682E File Offset: 0x00014A2E
		[DataSourceProperty]
		public bool IsShown
		{
			get
			{
				return this._isShown;
			}
			set
			{
				if (value != this._isShown)
				{
					this._isShown = value;
					base.OnPropertyChanged(value, "IsShown");
					this.IsShownUpdated();
				}
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00016852 File Offset: 0x00014A52
		// (set) Token: 0x060007B1 RID: 1969 RVA: 0x0001685A File Offset: 0x00014A5A
		[DataSourceProperty]
		public bool IsRoundWinner
		{
			get
			{
				return this._isRoundWinner;
			}
			set
			{
				if (value != this._isRoundWinner)
				{
					this._isRoundWinner = value;
					base.OnPropertyChanged(value, "IsRoundWinner");
				}
			}
		}

		// Token: 0x0400035C RID: 860
		private bool _isShown;

		// Token: 0x0400035D RID: 861
		private bool _isRoundWinner;
	}
}

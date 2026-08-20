using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008E RID: 142
	public class MultiplayerPollProgressionWidget : Widget
	{
		// Token: 0x060007D1 RID: 2001 RVA: 0x00016CDC File Offset: 0x00014EDC
		public MultiplayerPollProgressionWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00016CE5 File Offset: 0x00014EE5
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00016CEE File Offset: 0x00014EEE
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x00016CF6 File Offset: 0x00014EF6
		public bool HasOngoingPoll
		{
			get
			{
				return this._hasOngoingPoll;
			}
			set
			{
				if (value != this._hasOngoingPoll)
				{
					this._hasOngoingPoll = value;
					base.OnPropertyChanged(value, "HasOngoingPoll");
					ListPanel pollExtension = this.PollExtension;
					if (pollExtension == null)
					{
						return;
					}
					pollExtension.SetState(value ? "Active" : "Inactive");
				}
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00016D33 File Offset: 0x00014F33
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00016D3B File Offset: 0x00014F3B
		[Editor(false)]
		public ListPanel PollExtension
		{
			get
			{
				return this._pollExtension;
			}
			set
			{
				if (value != this._pollExtension)
				{
					this._pollExtension = value;
					base.OnPropertyChanged<ListPanel>(value, "PollExtension");
					this._pollExtension.SetState("Inactive");
				}
			}
		}

		// Token: 0x0400036C RID: 876
		private const string _activeState = "Active";

		// Token: 0x0400036D RID: 877
		private const string _inactiveState = "Inactive";

		// Token: 0x0400036E RID: 878
		private bool _hasOngoingPoll;

		// Token: 0x0400036F RID: 879
		private ListPanel _pollExtension;
	}
}

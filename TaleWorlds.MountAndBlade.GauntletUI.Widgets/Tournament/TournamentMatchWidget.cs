using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Tournament
{
	// Token: 0x02000051 RID: 81
	public class TournamentMatchWidget : Widget
	{
		// Token: 0x06000473 RID: 1139 RVA: 0x0000E3FE File Offset: 0x0000C5FE
		public TournamentMatchWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000E407 File Offset: 0x0000C607
		// (set) Token: 0x06000475 RID: 1141 RVA: 0x0000E410 File Offset: 0x0000C610
		[Editor(false)]
		public int State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					this._state = value;
					List<Widget> allChildrenRecursive = base.GetAllChildrenRecursive(null);
					for (int i = 0; i < allChildrenRecursive.Count; i++)
					{
						TournamentParticipantBrushWidget tournamentParticipantBrushWidget;
						if ((tournamentParticipantBrushWidget = (allChildrenRecursive[i] as TournamentParticipantBrushWidget)) != null)
						{
							tournamentParticipantBrushWidget.MatchState = this.State;
						}
					}
				}
			}
		}

		// Token: 0x040001E4 RID: 484
		private int _state;
	}
}

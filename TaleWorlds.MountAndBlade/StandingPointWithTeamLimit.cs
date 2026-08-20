using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200035E RID: 862
	public class StandingPointWithTeamLimit : StandingPoint
	{
		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x060031AD RID: 12717 RVA: 0x000CA489 File Offset: 0x000C8689
		// (set) Token: 0x060031AE RID: 12718 RVA: 0x000CA491 File Offset: 0x000C8691
		public Team UsableTeam { get; set; }

		// Token: 0x060031AF RID: 12719 RVA: 0x000CA49A File Offset: 0x000C869A
		public override bool IsDisabledForAgent(Agent agent)
		{
			return agent.Team != this.UsableTeam || base.IsDisabledForAgent(agent);
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x000CA4B3 File Offset: 0x000C86B3
		protected internal override bool IsUsableBySide(BattleSideEnum side)
		{
			return side == this.UsableTeam.Side && base.IsUsableBySide(side);
		}
	}
}

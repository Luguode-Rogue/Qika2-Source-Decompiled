using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000187 RID: 391
	public class TeamAiMultiplayerSiegeAttacker : TeamAISiegeComponent
	{
		// Token: 0x06001519 RID: 5401 RVA: 0x0004E23E File Offset: 0x0004C43E
		public TeamAiMultiplayerSiegeAttacker(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
		}

		// Token: 0x0600151A RID: 5402 RVA: 0x0004E24B File Offset: 0x0004C44B
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
		}
	}
}

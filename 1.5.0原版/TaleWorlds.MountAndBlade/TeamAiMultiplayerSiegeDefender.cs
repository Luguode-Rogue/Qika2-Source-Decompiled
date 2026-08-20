using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000188 RID: 392
	public class TeamAiMultiplayerSiegeDefender : TeamAISiegeComponent
	{
		// Token: 0x0600151B RID: 5403 RVA: 0x0004E24D File Offset: 0x0004C44D
		public TeamAiMultiplayerSiegeDefender(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0004E25A File Offset: 0x0004C45A
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
		}
	}
}

using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200027F RID: 639
	public class BattlePowerCalculationLogic : MissionLogic, IBattlePowerCalculationLogic, IMissionBehavior
	{
		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060023C5 RID: 9157 RVA: 0x0007FEFD File Offset: 0x0007E0FD
		// (set) Token: 0x060023C6 RID: 9158 RVA: 0x0007FF05 File Offset: 0x0007E105
		public bool IsTeamPowersCalculated { get; private set; }

		// Token: 0x060023C7 RID: 9159 RVA: 0x0007FF10 File Offset: 0x0007E110
		public BattlePowerCalculationLogic()
		{
			this._sidePowerData = new Dictionary<Team, float>[2];
			for (int i = 0; i < 2; i++)
			{
				this._sidePowerData[i] = new Dictionary<Team, float>();
			}
			this.IsTeamPowersCalculated = false;
		}

		// Token: 0x060023C8 RID: 9160 RVA: 0x0007FF4F File Offset: 0x0007E14F
		public float GetTotalTeamPower(Team team)
		{
			if (!this.IsTeamPowersCalculated)
			{
				this.CalculateTeamPowers();
			}
			return this._sidePowerData[(int)team.Side][team];
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x0007FF74 File Offset: 0x0007E174
		private void CalculateTeamPowers()
		{
			Mission.TeamCollection teams = base.Mission.Teams;
			foreach (Team team in teams)
			{
				this._sidePowerData[(int)team.Side].Add(team, 0f);
			}
			IMissionAgentSpawnLogic missionBehavior = base.Mission.GetMissionBehavior<IMissionAgentSpawnLogic>();
			for (int i = 0; i < 2; i++)
			{
				BattleSideEnum battleSideEnum = (BattleSideEnum)i;
				IEnumerable<IAgentOriginBase> allTroopsForSide = missionBehavior.GetAllTroopsForSide(battleSideEnum);
				Dictionary<Team, float> dictionary = this._sidePowerData[i];
				bool isPlayerSide = base.Mission.PlayerTeam != null && base.Mission.PlayerTeam.Side == battleSideEnum;
				foreach (IAgentOriginBase agentOriginBase in allTroopsForSide)
				{
					Team agentTeam = Mission.GetAgentTeam(agentOriginBase, isPlayerSide);
					BasicCharacterObject troop = agentOriginBase.Troop;
					Dictionary<Team, float> dictionary2 = dictionary;
					Team key = agentTeam;
					dictionary2[key] += troop.GetPower();
				}
			}
			foreach (Team team2 in teams)
			{
				team2.QuerySystem.Expire();
			}
			this.IsTeamPowersCalculated = true;
		}

		// Token: 0x04000DC6 RID: 3526
		private Dictionary<Team, float>[] _sidePowerData;
	}
}

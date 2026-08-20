using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000280 RID: 640
	public class BattleReinforcementsSpawnController : MissionLogic
	{
		// Token: 0x060023CA RID: 9162 RVA: 0x000800EC File Offset: 0x0007E2EC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<IMissionAgentSpawnLogic>();
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x00080108 File Offset: 0x0007E308
		public override void AfterStart()
		{
			foreach (Team team in base.Mission.Teams)
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					formation.OnBeforeMovementOrderApplied += this.OnBeforeFormationMovementOrderApplied;
				}
			}
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x000801A4 File Offset: 0x0007E3A4
		public override void OnMissionTick(float dt)
		{
			for (int i = 0; i < 2; i++)
			{
				if (this._sideRequiresUpdate[i])
				{
					this.UpdateSide((BattleSideEnum)i);
					this._sideRequiresUpdate[i] = false;
				}
			}
		}

		// Token: 0x060023CD RID: 9165 RVA: 0x000801D8 File Offset: 0x0007E3D8
		protected override void OnEndMission()
		{
			foreach (Team team in base.Mission.Teams)
			{
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					formation.OnBeforeMovementOrderApplied -= this.OnBeforeFormationMovementOrderApplied;
				}
			}
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x00080274 File Offset: 0x0007E474
		private void UpdateSide(BattleSideEnum side)
		{
			if (this.IsBattleSideRetreating(side))
			{
				if (!this._sideReinforcementSuspended[(int)side] && this._missionAgentSpawnLogic.IsSideSpawnEnabled(side))
				{
					this._missionAgentSpawnLogic.StopSpawner(side);
					this._sideReinforcementSuspended[(int)side] = true;
					return;
				}
			}
			else if (this._sideReinforcementSuspended[(int)side])
			{
				this._missionAgentSpawnLogic.StartSpawner(side);
				this._sideReinforcementSuspended[(int)side] = false;
			}
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000802DC File Offset: 0x0007E4DC
		private bool IsBattleSideRetreating(BattleSideEnum side)
		{
			bool result = true;
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == side)
				{
					foreach (Formation formation in team.FormationsIncludingEmpty)
					{
						if (formation.CountOfUnits > 0 && formation.GetReadonlyMovementOrderReference().OrderEnum != MovementOrder.MovementOrderEnum.Retreat)
						{
							result = false;
							break;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x00080394 File Offset: 0x0007E594
		private unsafe void OnBeforeFormationMovementOrderApplied(Formation formation, MovementOrder.MovementOrderEnum orderEnum)
		{
			if (formation.GetReadonlyMovementOrderReference()->OrderEnum == MovementOrder.MovementOrderEnum.Retreat || orderEnum == MovementOrder.MovementOrderEnum.Retreat)
			{
				int side = (int)formation.Team.Side;
				this._sideRequiresUpdate[side] = true;
			}
		}

		// Token: 0x04000DC7 RID: 3527
		private IMissionAgentSpawnLogic _missionAgentSpawnLogic;

		// Token: 0x04000DC8 RID: 3528
		private bool[] _sideReinforcementSuspended = new bool[2];

		// Token: 0x04000DC9 RID: 3529
		private bool[] _sideRequiresUpdate = new bool[2];
	}
}

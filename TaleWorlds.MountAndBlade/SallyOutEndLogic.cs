using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000299 RID: 665
	public class SallyOutEndLogic : MissionLogic
	{
		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x00086DE1 File Offset: 0x00084FE1
		// (set) Token: 0x0600250C RID: 9484 RVA: 0x00086DE9 File Offset: 0x00084FE9
		public bool IsSallyOutOver { get; private set; }

		// Token: 0x0600250D RID: 9485 RVA: 0x00086DF4 File Offset: 0x00084FF4
		public override void OnMissionTick(float dt)
		{
			if (this.CheckTimer(dt))
			{
				if (this._checkState == SallyOutEndLogic.EndConditionCheckState.Deactive)
				{
					using (IEnumerator<Team> enumerator = (from t in base.Mission.Teams
					where t.Side == BattleSideEnum.Defender
					select t).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Team team = enumerator.Current;
							foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
							{
								if (formation.CountOfUnits > 0 && formation.CountOfUnits > 0 && !TeamAISiegeComponent.IsFormationInsideCastle(formation, true, 0.1f))
								{
									this._checkState = SallyOutEndLogic.EndConditionCheckState.Active;
									return;
								}
							}
						}
						return;
					}
				}
				if (this._checkState == SallyOutEndLogic.EndConditionCheckState.Idle)
				{
					this._checkState = SallyOutEndLogic.EndConditionCheckState.Active;
				}
			}
		}

		// Token: 0x0600250E RID: 9486 RVA: 0x00086EEC File Offset: 0x000850EC
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			if (this.IsSallyOutOver)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, false);
				return true;
			}
			if (this._checkState != SallyOutEndLogic.EndConditionCheckState.Active)
			{
				return false;
			}
			foreach (Team team in base.Mission.Teams)
			{
				BattleSideEnum side = team.Side;
				if (side != BattleSideEnum.Defender)
				{
					if (side == BattleSideEnum.Attacker && TeamAISiegeComponent.IsFormationGroupInsideCastle(team.FormationsIncludingSpecialAndEmpty, false, 0.1f))
					{
						this._checkState = SallyOutEndLogic.EndConditionCheckState.Idle;
						return false;
					}
				}
				else if (team.FormationsIncludingEmpty.Any((Formation f) => f.CountOfUnits > 0 && !TeamAISiegeComponent.IsFormationInsideCastle(f, false, 0.9f)))
				{
					this._checkState = SallyOutEndLogic.EndConditionCheckState.Idle;
					return false;
				}
			}
			this.IsSallyOutOver = true;
			missionResult = MissionResult.CreateSuccessful(base.Mission, false);
			return true;
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x00086FDC File Offset: 0x000851DC
		private bool CheckTimer(float dt)
		{
			this._dtSum += dt;
			if (this._dtSum < this._nextCheckTime)
			{
				return false;
			}
			this._dtSum = 0f;
			this._nextCheckTime = 0.8f + MBRandom.RandomFloat * 0.4f;
			return true;
		}

		// Token: 0x04000E4D RID: 3661
		private SallyOutEndLogic.EndConditionCheckState _checkState;

		// Token: 0x04000E4F RID: 3663
		private float _nextCheckTime;

		// Token: 0x04000E50 RID: 3664
		private float _dtSum;

		// Token: 0x02000570 RID: 1392
		private enum EndConditionCheckState
		{
			// Token: 0x04001E61 RID: 7777
			Deactive,
			// Token: 0x04001E62 RID: 7778
			Active,
			// Token: 0x04001E63 RID: 7779
			Idle
		}
	}
}

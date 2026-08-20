using System;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000F2 RID: 242
	public class TeamAINavalRaidAttackerComponent : TeamAIComponent
	{
		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x00086A64 File Offset: 0x00084C64
		// (set) Token: 0x06001297 RID: 4759 RVA: 0x00086A6C File Offset: 0x00084C6C
		public NavalQuerySystem TeamNavalQuerySystem { get; protected set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x00086A75 File Offset: 0x00084C75
		public bool UseSpawnPathApproachPosition
		{
			get
			{
				return this._isRiverBattle && this._spawnPathData.IsValid;
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00086A8C File Offset: 0x00084C8C
		public TeamAINavalRaidAttackerComponent(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.TeamNavalQuerySystem = new NavalQuerySystem(currentTeam);
			this.Team.DisableDetachmentTicking();
			this._isRiverBattle = (Mission.Current.Scene.GetNavmeshFaceCountBetweenTwoIds(1, 1) > 0);
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00086ACC File Offset: 0x00084CCC
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			if (GameNetwork.IsServer)
			{
				formation.ForceCalculateCaches();
				if (formation.AI.GetBehavior<BehaviorCharge>() == null)
				{
					if (formation.FormationIndex == FormationClass.NumberOfRegularFormations)
					{
						formation.AI.AddAiBehavior(new BehaviorGeneral(formation));
					}
					else if (formation.FormationIndex == FormationClass.Bodyguard)
					{
						formation.AI.AddAiBehavior(new BehaviorProtectGeneral(formation));
					}
					formation.AI.AddAiBehavior(new BehaviorCharge(formation));
					formation.AI.AddAiBehavior(new BehaviorPullBack(formation));
					formation.AI.AddAiBehavior(new BehaviorRegroup(formation));
					formation.AI.AddAiBehavior(new BehaviorReserve(formation));
					formation.AI.AddAiBehavior(new BehaviorRetreat(formation));
					formation.AI.AddAiBehavior(new BehaviorStop(formation));
					formation.AI.AddAiBehavior(new BehaviorTacticalCharge(formation));
					formation.AI.AddAiBehavior(new BehaviorSergeantMPInfantry(formation));
					formation.AI.AddAiBehavior(new BehaviorSergeantMPLastFlagLastStand(formation));
					formation.AI.AddAiBehavior(new BehaviorSergeantMPMounted(formation));
					formation.AI.AddAiBehavior(new BehaviorSergeantMPMountedRanged(formation));
					formation.AI.AddAiBehavior(new BehaviorSergeantMPRanged(formation));
					return;
				}
			}
			else if (!GameNetwork.IsClientOrReplay)
			{
				formation.ForceCalculateCaches();
				if (formation.AI.GetBehavior<BehaviorCharge>() == null)
				{
					if (formation.FormationIndex == FormationClass.NumberOfRegularFormations)
					{
						formation.AI.AddAiBehavior(new BehaviorGeneral(formation));
					}
					else if (formation.FormationIndex == FormationClass.Bodyguard)
					{
						formation.AI.AddAiBehavior(new BehaviorProtectGeneral(formation));
					}
					formation.AI.AddAiBehavior(new BehaviorCharge(formation));
					formation.AI.AddAiBehavior(new BehaviorPullBack(formation));
					formation.AI.AddAiBehavior(new BehaviorRegroup(formation));
					formation.AI.AddAiBehavior(new BehaviorReserve(formation));
					formation.AI.AddAiBehavior(new BehaviorRetreat(formation));
					formation.AI.AddAiBehavior(new BehaviorStop(formation));
					formation.AI.AddAiBehavior(new BehaviorTacticalCharge(formation));
					formation.AI.AddAiBehavior(new BehaviorAdvance(formation));
					formation.AI.AddAiBehavior(new BehaviorCautiousAdvance(formation));
					formation.AI.AddAiBehavior(new BehaviorCavalryScreen(formation));
					formation.AI.AddAiBehavior(new BehaviorDefend(formation));
					formation.AI.AddAiBehavior(new BehaviorDefensiveRing(formation));
					formation.AI.AddAiBehavior(new BehaviorFireFromInfantryCover(formation));
					formation.AI.AddAiBehavior(new BehaviorFlank(formation));
					formation.AI.AddAiBehavior(new BehaviorHoldHighGround(formation));
					formation.AI.AddAiBehavior(new BehaviorHorseArcherSkirmish(formation));
					formation.AI.AddAiBehavior(new BehaviorMountedSkirmish(formation));
					formation.AI.AddAiBehavior(new BehaviorProtectFlank(formation));
					formation.AI.AddAiBehavior(new BehaviorScreenedSkirmish(formation));
					formation.AI.AddAiBehavior(new BehaviorSkirmish(formation));
					formation.AI.AddAiBehavior(new BehaviorSkirmishBehindFormation(formation));
					formation.AI.AddAiBehavior(new BehaviorSkirmishLine(formation));
					formation.AI.AddAiBehavior(new BehaviorVanguard(formation));
					formation.AI.AddAiBehavior(new BehaviorShootFromCliff(formation));
				}
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00086DEC File Offset: 0x00084FEC
		public override void OnDeploymentFinished()
		{
			foreach (Formation formation in this.Team.FormationsIncludingEmpty)
			{
				formation.OnDeploymentFinished();
			}
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (Mission.Current.IsBattleSpawnPathSelectorInitialized)
			{
				this._spawnPathData = Mission.Current.GetInitialSpawnPathData(this.Team.Side);
			}
		}

		// Token: 0x04000A89 RID: 2697
		private readonly bool _isRiverBattle;

		// Token: 0x04000A8A RID: 2698
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A8B RID: 2699
		private SpawnPathData _spawnPathData;
	}
}

using System;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.AI.TeamAI
{
	// Token: 0x020000F1 RID: 241
	public class TeamAINavalComponent : TeamAIComponent
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x000867D8 File Offset: 0x000849D8
		// (set) Token: 0x0600128E RID: 4750 RVA: 0x000867E0 File Offset: 0x000849E0
		public NavalQuerySystem TeamNavalQuerySystem { get; protected set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x000867E9 File Offset: 0x000849E9
		public bool UseSpawnPathApproachPosition
		{
			get
			{
				return this._isRiverBattle && this._spawnPathData != null && this._spawnPathData.IsValid;
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00086808 File Offset: 0x00084A08
		public TeamAINavalComponent(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.TeamNavalQuerySystem = new NavalQuerySystem(currentTeam);
			NavalOrderController customMasterOrderController = new NavalOrderController(this.Mission, this.Team, null);
			NavalOrderController customPlayerOrderController = new NavalOrderController(this.Mission, this.Team, (this.Team.IsPlayerTeam && this.Team.IsPlayerGeneral) ? Mission.Current.MainAgent : null);
			this.Team.SetCustomOrderController(customMasterOrderController, customPlayerOrderController);
			this.Team.DisableDetachmentTicking();
			this._isRiverBattle = (Mission.Current.Scene.GetNavmeshFaceCountBetweenTwoIds(1, 1) > 0);
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x000868AC File Offset: 0x00084AAC
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			if (formation.AI.GetBehavior<BehaviorNavalRemoveConnection>() == null)
			{
				formation.ForceCalculateCaches();
				formation.AI.AddAiBehavior(new BehaviorNavalRemoveConnection(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalEngageCorrespondingEnemy(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalDefendInLine(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalSkirmish(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalRamming(formation));
				formation.AI.AddAiBehavior(new BehaviorNavalApproachInLine(formation));
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00086934 File Offset: 0x00084B34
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

		// Token: 0x06001293 RID: 4755 RVA: 0x000869C0 File Offset: 0x00084BC0
		public Formation GetConnectedAllyFormation(ulong shipUniqueBitwiseID)
		{
			MissionShip connectedTeamShip = this._navalShipsLogic.GetConnectedTeamShip(this.Team.TeamSide, shipUniqueBitwiseID);
			if (connectedTeamShip == null)
			{
				return null;
			}
			return connectedTeamShip.Formation;
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x000869E4 File Offset: 0x00084BE4
		public Formation GetNearestAllyShipFormation(Agent agent)
		{
			Vec3 origin = agent.Frame.origin;
			MissionShip nearestTeamShip = this._navalShipsLogic.GetNearestTeamShip(this.Team.TeamSide, origin, float.MaxValue, (MissionShip ship) => ship.Physics.NavalSinkingState == NavalPhysics.SinkingState.Floating && !ship.BeingAbandoned);
			if (nearestTeamShip == null)
			{
				return null;
			}
			return nearestTeamShip.Formation;
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00086A44 File Offset: 0x00084C44
		public void GetRiverApproachPosition(out Vec2 position, out Vec2 direction)
		{
			this._spawnPathData.GetSpawnPathFrameFacingTarget(0f, 1f, false, out position, out direction, false, 0.2f);
		}

		// Token: 0x04000A85 RID: 2693
		private readonly bool _isRiverBattle;

		// Token: 0x04000A86 RID: 2694
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x04000A87 RID: 2695
		private SpawnPathData _spawnPathData;
	}
}

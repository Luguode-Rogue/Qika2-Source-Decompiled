using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200018D RID: 397
	public class TeamAISiegeDefender : TeamAISiegeComponent
	{
		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06001542 RID: 5442 RVA: 0x0004F628 File Offset: 0x0004D828
		public List<ArcherPosition> ArcherPositions { get; }

		// Token: 0x06001543 RID: 5443 RVA: 0x0004F630 File Offset: 0x0004D830
		public TeamAISiegeDefender(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			TeamAISiegeComponent.QuerySystem = new SiegeQuerySystem(this.Team, TeamAISiegeComponent.SiegeLanes);
			TeamAISiegeComponent.QuerySystem.Expire();
			IEnumerable<GameEntity> source = from ap in currentMission.Scene.FindEntitiesWithTag("archer_position")
			where ap.Parent == null || ap.Parent.IsVisibleIncludeParents()
			select ap;
			this.ArcherPositions = (from ap in source
			select new ArcherPosition(ap, TeamAISiegeComponent.QuerySystem, BattleSideEnum.Defender)).ToList<ArcherPosition>();
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x0004F6CC File Offset: 0x0004D8CC
		public override void OnUnitAddedToFormationForTheFirstTime(Formation formation)
		{
			if (formation.AI.GetBehavior<BehaviorCharge>() == null)
			{
				formation.ForceCalculateCaches();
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
				formation.AI.AddAiBehavior(new BehaviorDefendCastleKeyPosition(formation));
				formation.AI.AddAiBehavior(new BehaviorEliminateEnemyInsideCastle(formation));
				formation.AI.AddAiBehavior(new BehaviorRetakeCastleKeyPosition(formation));
				formation.AI.AddAiBehavior(new BehaviorRetreatToKeep(formation));
				formation.AI.AddAiBehavior(new BehaviorSallyOut(formation));
				formation.AI.AddAiBehavior(new BehaviorUseMurderHole(formation));
				formation.AI.AddAiBehavior(new BehaviorShootFromCastleWalls(formation));
				formation.AI.AddAiBehavior(new BehaviorSparseSkirmish(formation));
			}
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x0004F828 File Offset: 0x0004DA28
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			foreach (SiegeTower siegeTower in this.SiegeTowers)
			{
				base.DifficultNavmeshIDs.AddRange(siegeTower.CollectGetDifficultNavmeshIDsForDefenders());
			}
			List<SiegeLane> list = TeamAISiegeComponent.SiegeLanes.ToList<SiegeLane>();
			TeamAISiegeComponent.SiegeLanes.Clear();
			int i;
			int i2;
			for (i = 0; i < 3; i = i2 + 1)
			{
				TeamAISiegeComponent.SiegeLanes.Add(new SiegeLane((FormationAI.BehaviorSide)i, TeamAISiegeComponent.QuerySystem));
				SiegeLane siegeLane = TeamAISiegeComponent.SiegeLanes[i];
				siegeLane.SetPrimarySiegeWeapons((from psw in base.PrimarySiegeWeapons
				where psw.WeaponSide == (FormationAI.BehaviorSide)i
				select psw).ToList<IPrimarySiegeWeapon>());
				siegeLane.SetDefensePoints((from ckp in this.CastleKeyPositions
				where (ckp as ICastleKeyPosition).DefenseSide == (FormationAI.BehaviorSide)i
				select ckp into dp
				select dp as ICastleKeyPosition).ToList<ICastleKeyPosition>());
				siegeLane.RefreshLane();
				siegeLane.DetermineLaneState();
				siegeLane.DetermineOrigins();
				if (i < list.Count)
				{
					for (int j = 0; j < Mission.Current.Teams.Count; j++)
					{
						siegeLane.SetLastAssignedFormation(j, list[i].GetLastAssignedFormation(j));
					}
				}
				i2 = i;
			}
			TeamAISiegeComponent.QuerySystem = new SiegeQuerySystem(this.Team, TeamAISiegeComponent.SiegeLanes);
			TeamAISiegeComponent.QuerySystem.Expire();
			TeamAISiegeComponent.SiegeLanes.ForEach(delegate(SiegeLane sl)
			{
				sl.SetSiegeQuerySystem(TeamAISiegeComponent.QuerySystem);
			});
			this.ArcherPositions.ForEach(delegate(ArcherPosition ap)
			{
				ap.OnDeploymentFinished(TeamAISiegeComponent.QuerySystem, BattleSideEnum.Defender);
			});
		}

		// Token: 0x040005CC RID: 1484
		public const float InsideEnemyThresholdRatio = 0.5f;

		// Token: 0x040005CE RID: 1486
		public Vec3 MurderHolePosition;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000189 RID: 393
	public class TeamAISallyOutAttacker : TeamAISiegeComponent
	{
		// Token: 0x0600151D RID: 5405 RVA: 0x0004E25C File Offset: 0x0004C45C
		public TeamAISallyOutAttacker(Mission currentMission, Team currentTeam, float thinkTimerTime, float applyTimerTime) : base(currentMission, currentTeam, thinkTimerTime, applyTimerTime)
		{
			this.ArcherPositions = currentMission.Scene.FindEntitiesWithTag("archer_position").ToMBList<GameEntity>();
			this.BesiegerRangedSiegeWeapons = new List<UsableMachine>(from w in currentMission.ActiveMissionObjects.FindAllWithType<RangedSiegeWeapon>()
			where w.Side == BattleSideEnum.Attacker && !w.IsDisabled
			select w);
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0004E2CC File Offset: 0x0004C4CC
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
				formation.AI.AddAiBehavior(new BehaviorShootFromCastleWalls(formation));
				formation.AI.AddAiBehavior(new BehaviorDestroySiegeWeapons(formation));
				formation.AI.AddAiBehavior(new BehaviorSparseSkirmish(formation));
				formation.AI.AddAiBehavior(new BehaviorDefend(formation));
				formation.AI.AddAiBehavior(new BehaviorRetreatToCastle(formation));
				formation.AI.AddAiBehavior(new BehaviorRetreatToKeep(formation));
				formation.AI.AddAiBehavior(new BehaviorDefendCastleKeyPosition(formation));
			}
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0004E414 File Offset: 0x0004C614
		public override void OnDeploymentFinished()
		{
			base.OnDeploymentFinished();
			if (base.CurrentTactic != null)
			{
				base.CurrentTactic.ResetTactic();
			}
		}

		// Token: 0x040005B3 RID: 1459
		public MBList<GameEntity> ArcherPositions;

		// Token: 0x040005B4 RID: 1460
		public readonly List<UsableMachine> BesiegerRangedSiegeWeapons;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.MountAndBlade.Missions.Handlers;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200029D RID: 669
	public class SiegeDeploymentMissionController : DeploymentMissionController
	{
		// Token: 0x06002536 RID: 9526 RVA: 0x00087DAB File Offset: 0x00085FAB
		public SiegeDeploymentMissionController(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x00087DB4 File Offset: 0x00085FB4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._siegeDeploymentHandler = base.Mission.GetMissionBehavior<SiegeDeploymentHandler>();
			this.MissionAgentSpawnLogic = base.Mission.GetMissionBehavior<DefaultBattleMissionAgentSpawnLogic>();
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x00087DE0 File Offset: 0x00085FE0
		public List<ItemObject> GetSiegeMissiles()
		{
			List<ItemObject> list = new List<ItemObject>();
			foreach (WeakGameEntity weakGameEntity in Mission.Current.GetActiveEntitiesWithScriptComponentOfType<RangedSiegeWeapon>())
			{
				RangedSiegeWeapon firstScriptOfType = weakGameEntity.GetFirstScriptOfType<RangedSiegeWeapon>();
				if (!string.IsNullOrEmpty(firstScriptOfType.MissileItemID))
				{
					ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.MissileItemID);
					if (!list.Contains(@object))
					{
						list.Add(@object);
					}
				}
				foreach (ItemObject item in new List<ItemObject>
				{
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.MultipleProjectileId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.MultipleProjectileFlyingId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.MultipleFireProjectileId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.MultipleFireProjectileFlyingId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.SingleProjectileId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.SingleProjectileFlyingId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.SingleFireProjectileId),
					MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType.SingleFireProjectileFlyingId)
				})
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			foreach (WeakGameEntity weakGameEntity2 in Mission.Current.GetActiveEntitiesWithScriptComponentOfType<StonePile>())
			{
				StonePile firstScriptOfType2 = weakGameEntity2.GetFirstScriptOfType<StonePile>();
				if (!string.IsNullOrEmpty(firstScriptOfType2.GivenItemID))
				{
					ItemObject object2 = MBObjectManager.Instance.GetObject<ItemObject>(firstScriptOfType2.GivenItemID);
					if (!list.Contains(object2))
					{
						list.Add(object2);
					}
				}
			}
			return list;
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x00088008 File Offset: 0x00086208
		protected override void OnAfterStart()
		{
			this._siegeDeploymentHandler.InitializeDeploymentPoints();
			for (int i = 0; i < 2; i++)
			{
				this.MissionAgentSpawnLogic.SetSpawnTroops((BattleSideEnum)i, false, false);
			}
			this.MissionAgentSpawnLogic.SetReinforcementsSpawnEnabled(false, true);
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x00088048 File Offset: 0x00086248
		protected override void OnSetupTeamsOfSide(BattleSideEnum battleSide)
		{
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == battleSide && team.GeneralAgent != null && team.GeneralAgent != base.Mission.InitialPlayerAgent)
				{
					team.GeneralAgent.SetDetachableFromFormation(false);
				}
			}
			Team team2 = (battleSide == BattleSideEnum.Attacker) ? base.Mission.AttackerTeam : base.Mission.DefenderTeam;
			if (team2 == base.Mission.PlayerTeam)
			{
				this._siegeDeploymentHandler.RemoveUnavailableDeploymentPoints(battleSide);
				this._siegeDeploymentHandler.UnHideDeploymentPoints(battleSide);
				this._siegeDeploymentHandler.DeployAllSiegeWeaponsOfPlayer();
			}
			else
			{
				this._siegeDeploymentHandler.DeployAllSiegeWeaponsOfAi();
			}
			this.MissionAgentSpawnLogic.SetSpawnTroops(battleSide, true, true);
			foreach (WeakGameEntity weakGameEntity in base.Mission.GetActiveEntitiesWithScriptComponentOfType<SiegeWeapon>())
			{
				SiegeWeapon firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SiegeWeapon>();
				if (firstScriptOfType != null && firstScriptOfType.GetSide() == battleSide)
				{
					firstScriptOfType.TickAuxForInit();
				}
			}
			base.SetupAgentAIStatesForSide(battleSide);
			if (team2 == base.Mission.PlayerTeam)
			{
				foreach (Formation formation in team2.FormationsIncludingEmpty)
				{
					formation.SetControlledByAI(true, false);
				}
			}
			this.MissionAgentSpawnLogic.OnSideDeploymentOver(team2.Side);
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x000881F4 File Offset: 0x000863F4
		protected override void OnSetupTeamsFinished()
		{
			this._siegeDeploymentHandler.HandleGeneralsDeploymentFrames();
			base.Mission.IsTeleportingAgents = true;
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x00088210 File Offset: 0x00086410
		protected override void BeforeDeploymentFinished()
		{
			BattleSideEnum side = base.Mission.PlayerTeam.Side;
			this._siegeDeploymentHandler.RemoveDeploymentPoints(side);
			foreach (SiegeLadder siegeLadder in (from sl in Mission.Current.ActiveMissionObjects.FindAllWithType<SiegeLadder>()
			where !sl.GameEntity.IsVisibleIncludeParents()
			select sl).ToList<SiegeLadder>())
			{
				siegeLadder.SetDisabledSynched();
			}
			foreach (Team team in base.Mission.Teams)
			{
				if (team.GeneralAgent != null && team.GeneralAgent != base.Mission.InitialPlayerAgent)
				{
					team.GeneralAgent.SetDetachableFromFormation(true);
				}
			}
			base.Mission.IsTeleportingAgents = false;
		}

		// Token: 0x0600253D RID: 9533 RVA: 0x00088324 File Offset: 0x00086524
		protected override void AfterDeploymentFinished()
		{
			this.MissionAgentSpawnLogic.SetReinforcementsSpawnEnabled(true, true);
			base.Mission.RemoveMissionBehavior(this._siegeDeploymentHandler);
		}

		// Token: 0x04000E74 RID: 3700
		protected DefaultBattleMissionAgentSpawnLogic MissionAgentSpawnLogic;

		// Token: 0x04000E75 RID: 3701
		private SiegeDeploymentHandler _siegeDeploymentHandler;
	}
}

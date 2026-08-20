using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.AI;

namespace TaleWorlds.MountAndBlade.Missions.Handlers
{
	// Token: 0x020003F1 RID: 1009
	public class SiegeDeploymentHandler : BattleDeploymentHandler
	{
		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600379E RID: 14238 RVA: 0x000E66B0 File Offset: 0x000E48B0
		// (set) Token: 0x0600379F RID: 14239 RVA: 0x000E66B8 File Offset: 0x000E48B8
		public IEnumerable<DeploymentPoint> PlayerDeploymentPoints { get; private set; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x060037A0 RID: 14240 RVA: 0x000E66C1 File Offset: 0x000E48C1
		// (set) Token: 0x060037A1 RID: 14241 RVA: 0x000E66C9 File Offset: 0x000E48C9
		public IEnumerable<DeploymentPoint> AllDeploymentPoints { get; private set; }

		// Token: 0x060037A2 RID: 14242 RVA: 0x000E66D2 File Offset: 0x000E48D2
		public SiegeDeploymentHandler(bool isPlayerAttacker) : base(isPlayerAttacker)
		{
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x000E66DC File Offset: 0x000E48DC
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			MissionSiegeEnginesLogic missionBehavior = base.Mission.GetMissionBehavior<MissionSiegeEnginesLogic>();
			this._defenderSiegeWeaponsController = missionBehavior.GetSiegeWeaponsController(BattleSideEnum.Defender);
			this._attackerSiegeWeaponsController = missionBehavior.GetSiegeWeaponsController(BattleSideEnum.Attacker);
			this._defenderReferencePosition = WorldPosition.Invalid;
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x000E6720 File Offset: 0x000E4920
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			base.Mission.IsFormationUnitPositionAvailable_AdditionalCondition -= this.Mission_IsFormationUnitPositionAvailable_AdditionalCondition;
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x000E6740 File Offset: 0x000E4940
		public override void AfterStart()
		{
			base.AfterStart();
			this.AllDeploymentPoints = Mission.Current.ActiveMissionObjects.FindAllWithType<DeploymentPoint>();
			this.PlayerDeploymentPoints = from dp in this.AllDeploymentPoints
			where dp.Side == base.PlayerTeam.Side
			select dp;
			foreach (DeploymentPoint deploymentPoint in this.AllDeploymentPoints)
			{
				deploymentPoint.OnDeploymentStateChanged += this.OnDeploymentStateChange;
			}
			base.Mission.IsFormationUnitPositionAvailable_AdditionalCondition += this.Mission_IsFormationUnitPositionAvailable_AdditionalCondition;
			foreach (DeploymentPoint deploymentPoint2 in this.PlayerDeploymentPoints)
			{
				deploymentPoint2.OnDeployOrDisband += this.OnWeaponDeployOrDisband;
			}
			base.Mission.PlayerTeam.OnFormationsChangedInDeployment += this.OnFormationsChanged;
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x000E6848 File Offset: 0x000E4A48
		private void OnWeaponDeployOrDisband(DeploymentPoint deploymentPoint)
		{
			if (deploymentPoint.IsDeployed)
			{
				SiegeWeapon siegeWeapon = deploymentPoint.DeployedWeapon as SiegeWeapon;
				if (siegeWeapon != null)
				{
					siegeWeapon.TickAuxForInit();
				}
				this.AutoAssignDetachmentsForDeployment(base.PlayerTeam);
			}
			using (List<Formation>.Enumerator enumerator = base.PlayerTeam.FormationsIncludingEmpty.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					enumerator.Current.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						agent.ForceUpdateCachedAndFormationValues(false, false);
					}, null);
				}
			}
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x000E68E8 File Offset: 0x000E4AE8
		public override void FinishDeployment()
		{
			foreach (DeploymentPoint deploymentPoint in this.AllDeploymentPoints)
			{
				deploymentPoint.OnDeploymentStateChanged -= this.OnDeploymentStateChange;
			}
			foreach (DeploymentPoint deploymentPoint2 in this.PlayerDeploymentPoints)
			{
				deploymentPoint2.OnDeployOrDisband -= this.OnWeaponDeployOrDisband;
			}
			base.Mission.PlayerTeam.OnFormationsChangedInDeployment -= this.OnFormationsChanged;
			base.FinishDeployment();
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x000E69A8 File Offset: 0x000E4BA8
		public void DeployAllSiegeWeaponsOfPlayer()
		{
			BattleSideEnum side = this.IsPlayerAttacker ? BattleSideEnum.Attacker : BattleSideEnum.Defender;
			new SiegeWeaponAutoDeployer((from dp in base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>()
			where dp.Side == side
			select dp).ToList<DeploymentPoint>(), this.GetWeaponsControllerOfSide(side)).DeployAll(side);
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x000E6A0F File Offset: 0x000E4C0F
		public int GetMaxDeployableWeaponCountOfPlayer(Type weapon)
		{
			return this.GetWeaponsControllerOfSide(this.IsPlayerAttacker ? BattleSideEnum.Attacker : BattleSideEnum.Defender).GetMaxDeployableWeaponCount(weapon);
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x000E6A2C File Offset: 0x000E4C2C
		public void DeployAllSiegeWeaponsOfAi()
		{
			BattleSideEnum side = this.IsPlayerAttacker ? BattleSideEnum.Defender : BattleSideEnum.Attacker;
			new SiegeWeaponAutoDeployer((from dp in base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>()
			where dp.Side == side
			select dp).ToList<DeploymentPoint>(), this.GetWeaponsControllerOfSide(side)).DeployAll(side);
			this.RemoveDeploymentPoints(side);
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x000E6AA0 File Offset: 0x000E4CA0
		public void RemoveDeploymentPoints(BattleSideEnum side)
		{
			IEnumerable<DeploymentPoint> source = base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>();
			Func<DeploymentPoint, bool> <>9__0;
			Func<DeploymentPoint, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((DeploymentPoint dp) => dp.Side == side));
			}
			foreach (DeploymentPoint deploymentPoint in source.Where(predicate).ToArray<DeploymentPoint>())
			{
				foreach (SynchedMissionObject synchedMissionObject in deploymentPoint.DeployableWeapons.ToArray<SynchedMissionObject>())
				{
					if (deploymentPoint.DeployedWeapon == null || !synchedMissionObject.GameEntity.IsVisibleIncludeParents())
					{
						SiegeWeapon siegeWeapon = synchedMissionObject as SiegeWeapon;
						if (siegeWeapon != null)
						{
							siegeWeapon.SetDisabledSynched();
						}
					}
				}
				deploymentPoint.SetDisabledSynched();
			}
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x000E6B68 File Offset: 0x000E4D68
		public void RemoveUnavailableDeploymentPoints(BattleSideEnum side)
		{
			IMissionSiegeWeaponsController weapons = (side == BattleSideEnum.Defender) ? this._defenderSiegeWeaponsController : this._attackerSiegeWeaponsController;
			IEnumerable<DeploymentPoint> source = base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>();
			Func<DeploymentPoint, bool> <>9__0;
			Func<DeploymentPoint, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((DeploymentPoint dp) => dp.Side == side));
			}
			Func<Type, bool> <>9__1;
			foreach (DeploymentPoint deploymentPoint in source.Where(predicate).ToArray<DeploymentPoint>())
			{
				IEnumerable<Type> deployableWeaponTypes = deploymentPoint.DeployableWeaponTypes;
				Func<Type, bool> predicate2;
				if ((predicate2 = <>9__1) == null)
				{
					predicate2 = (<>9__1 = ((Type wt) => weapons.GetMaxDeployableWeaponCount(wt) > 0));
				}
				if (!deployableWeaponTypes.Any(predicate2))
				{
					foreach (SiegeWeapon siegeWeapon in from sw in deploymentPoint.DeployableWeapons
					select sw as SiegeWeapon)
					{
						siegeWeapon.SetDisabledSynched();
					}
					deploymentPoint.SetDisabledSynched();
				}
			}
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x000E6C90 File Offset: 0x000E4E90
		public void UnHideDeploymentPoints(BattleSideEnum side)
		{
			IEnumerable<DeploymentPoint> source = base.Mission.ActiveMissionObjects.FindAllWithType<DeploymentPoint>();
			Func<DeploymentPoint, bool> <>9__0;
			Func<DeploymentPoint, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((DeploymentPoint dp) => !dp.IsDisabled && dp.Side == side));
			}
			foreach (DeploymentPoint deploymentPoint in source.Where(predicate))
			{
				deploymentPoint.Show();
			}
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x000E6D18 File Offset: 0x000E4F18
		public int GetDeployableWeaponCountOfPlayer(Type weapon)
		{
			return this.GetWeaponsControllerOfSide(this.IsPlayerAttacker ? BattleSideEnum.Attacker : BattleSideEnum.Defender).GetMaxDeployableWeaponCount(weapon) - this.PlayerDeploymentPoints.Count((DeploymentPoint dp) => dp.IsDeployed && MissionSiegeWeaponsController.GetWeaponType(dp.DeployedWeapon) == weapon);
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x000E6D68 File Offset: 0x000E4F68
		public void AutoDeployTeamUsingTeamAI(Team team, bool autoAssignDetachments = true)
		{
			List<Formation> list = team.FormationsIncludingEmpty.ToList<Formation>();
			bool allowAiTicking = base.Mission.AllowAiTicking;
			bool forceTickOccasionally = base.Mission.ForceTickOccasionally;
			bool isTeleportingAgents = base.Mission.IsTeleportingAgents;
			base.Mission.AllowAiTicking = true;
			base.Mission.ForceTickOccasionally = true;
			base.Mission.IsTeleportingAgents = true;
			OrderController orderController = team.IsPlayerTeam ? team.PlayerOrderController : team.MasterOrderController;
			orderController.SelectAllFormations(false);
			base.SetDefaultFormationOrders(orderController);
			team.ResetTactic();
			team.Tick(0f);
			foreach (Formation formation in list)
			{
				formation.ApplyActionOnEachUnit(delegate(Agent agent)
				{
					agent.ForceUpdateCachedAndFormationValues(false, false);
				}, null);
				formation.SetHasPendingUnitPositions(false);
			}
			orderController.ClearSelectedFormations();
			if (autoAssignDetachments)
			{
				this.AutoAssignDetachmentsForDeployment(team);
			}
			base.Mission.IsTeleportingAgents = isTeleportingAgents;
			base.Mission.ForceTickOccasionally = forceTickOccasionally;
			base.Mission.AllowAiTicking = allowAiTicking;
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x000E6E98 File Offset: 0x000E5098
		public void AutoAssignDetachmentsForDeployment(Team team)
		{
			List<Formation> list = team.FormationsIncludingEmpty.ToList<Formation>();
			bool allowAiTicking = base.Mission.AllowAiTicking;
			bool isTeleportingAgents = base.Mission.IsTeleportingAgents;
			base.Mission.AllowAiTicking = true;
			base.Mission.IsTeleportingAgents = true;
			if (!team.DetachmentManager.Detachments.IsEmpty<ValueTuple<IDetachment, DetachmentData>>())
			{
				using (List<Formation>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							Formation formation2 = agent.Formation;
							if (formation2 == null)
							{
								return;
							}
							formation2.Team.DetachmentManager.TickAgent(agent);
						}, null);
					}
				}
				int num = 0;
				int num2 = 0;
				foreach (ValueTuple<IDetachment, DetachmentData> valueTuple in team.DetachmentManager.Detachments)
				{
					num += valueTuple.Item1.GetNumberOfUsableSlots();
				}
				foreach (Formation formation in team.FormationsIncludingEmpty)
				{
					num2 += formation.CountOfDetachableNonPlayerUnits;
				}
				for (int i = 0; i < MathF.Min(num, num2); i++)
				{
					team.DetachmentManager.TickDetachments();
				}
				using (List<Formation>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						enumerator.Current.ApplyActionOnEachUnit(delegate(Agent agent)
						{
							if (agent.Detachment != null)
							{
								agent.ForceUpdateCachedAndFormationValues(false, false);
							}
						}, null);
					}
				}
			}
			base.Mission.IsTeleportingAgents = isTeleportingAgents;
			base.Mission.AllowAiTicking = allowAiTicking;
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x000E708C File Offset: 0x000E528C
		private void OnFormationsChanged(Team team)
		{
			this.AutoAssignDetachmentsForDeployment(team);
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x000E7098 File Offset: 0x000E5298
		protected bool Mission_IsFormationUnitPositionAvailable_AdditionalCondition(WorldPosition position, Team team)
		{
			if (team != null && team.Side == BattleSideEnum.Defender)
			{
				Scene scene = base.Mission.Scene;
				if (!this._defenderReferencePosition.IsValid)
				{
					WeakGameEntity weakGameEntity = scene.FindWeakEntityWithTag("defender_infantry");
					this._defenderReferencePosition = new WorldPosition(scene, UIntPtr.Zero, weakGameEntity.GlobalPosition, false);
				}
				return scene.DoesPathExistBetweenPositions(this._defenderReferencePosition, position);
			}
			return true;
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x000E7100 File Offset: 0x000E5300
		private void OnDeploymentStateChange(DeploymentPoint deploymentPoint, SynchedMissionObject targetObject)
		{
			if (!deploymentPoint.IsDeployed && base.PlayerTeam.DetachmentManager.ContainsDetachment(deploymentPoint.DisbandedWeapon as IDetachment))
			{
				base.PlayerTeam.DetachmentManager.DestroyDetachment(deploymentPoint.DisbandedWeapon as IDetachment);
			}
			SiegeWeapon missionWeapon;
			if ((missionWeapon = (targetObject as SiegeWeapon)) != null)
			{
				IMissionSiegeWeaponsController weaponsControllerOfSide = this.GetWeaponsControllerOfSide(deploymentPoint.Side);
				if (deploymentPoint.IsDeployed)
				{
					weaponsControllerOfSide.OnWeaponDeployed(missionWeapon);
					return;
				}
				weaponsControllerOfSide.OnWeaponUndeployed(missionWeapon);
			}
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x000E717B File Offset: 0x000E537B
		private IMissionSiegeWeaponsController GetWeaponsControllerOfSide(BattleSideEnum side)
		{
			if (side != BattleSideEnum.Defender)
			{
				return this._attackerSiegeWeaponsController;
			}
			return this._defenderSiegeWeaponsController;
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x000E7190 File Offset: 0x000E5390
		public Vec2 GetEstimatedAverageDefenderPosition()
		{
			WorldPosition worldPosition;
			Vec2 vec;
			base.Mission.GetFormationSpawnFrame(Mission.Current.DefenderTeam, FormationClass.Infantry, false, out worldPosition, out vec, true);
			return worldPosition.AsVec2;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x000E71C0 File Offset: 0x000E53C0
		[Conditional("DEBUG")]
		private void AssertSiegeWeapons(IEnumerable<DeploymentPoint> allDeploymentPoints)
		{
			HashSet<SynchedMissionObject> hashSet = new HashSet<SynchedMissionObject>();
			foreach (SynchedMissionObject item in allDeploymentPoints.SelectMany((DeploymentPoint amo) => amo.DeployableWeapons))
			{
				if (!hashSet.Add(item))
				{
					break;
				}
			}
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x000E7238 File Offset: 0x000E5438
		public override void HandleGeneralsDeploymentFrames()
		{
			bool isTeleportingAgents = base.Mission.IsTeleportingAgents;
			base.Mission.IsTeleportingAgents = true;
			Agent initialPlayerAgent = base.Mission.InitialPlayerAgent;
			if (initialPlayerAgent != null)
			{
				Team team = initialPlayerAgent.Team;
				if (team != null)
				{
					if (base.Mission.DeploymentPlan.HasPlayerSpawnFrame(team.Side))
					{
						WorldPosition worldPosition;
						Vec2 vec;
						base.Mission.DeploymentPlan.GetPlayerSpawnFrame(team.Side, out worldPosition, out vec);
						if (worldPosition.GetNavMesh() != UIntPtr.Zero && worldPosition.IsValid)
						{
							initialPlayerAgent.TrySetFormationFrame(worldPosition, vec);
						}
					}
					else if (team.GeneralAgent == initialPlayerAgent)
					{
						WorldPosition worldPosition2;
						Vec2 vec2;
						base.Mission.GetFormationSpawnFrame(team, FormationClass.NumberOfRegularFormations, false, out worldPosition2, out vec2, true);
						if (worldPosition2.GetNavMesh() != UIntPtr.Zero && worldPosition2.IsValid)
						{
							initialPlayerAgent.TrySetFormationFrame(worldPosition2, vec2);
						}
					}
				}
			}
			base.Mission.IsTeleportingAgents = isTeleportingAgents;
		}

		// Token: 0x040017EA RID: 6122
		private IMissionSiegeWeaponsController _defenderSiegeWeaponsController;

		// Token: 0x040017EB RID: 6123
		private IMissionSiegeWeaponsController _attackerSiegeWeaponsController;

		// Token: 0x040017EC RID: 6124
		private WorldPosition _defenderReferencePosition;
	}
}

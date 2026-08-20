using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D4 RID: 212
	public class NavalRaidMissionController : MissionLogic
	{
		// Token: 0x0600100F RID: 4111 RVA: 0x0007A2E8 File Offset: 0x000784E8
		public override void OnBehaviorInitialize()
		{
			this._shipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._agentsLogic = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
			this._shipCollisionOutcomeLogic = Mission.Current.GetMissionBehavior<ShipCollisionOutcomeLogic>();
			this._shipsLogic.ShipPreparedForAbandonmentEvent += this.OnShipPreparedForAbandonment;
			this._shipsLogic.ShipSpawnedEvent += this.OnShipSpawned;
			this._shipsLogic.ShipCollisionEvent += this.OnShipCollision;
			this._landingFrames = new MatrixFrame[4][];
			for (int i = 0; i < this._landingFrames.Length; i++)
			{
				this._landingFrames[i] = new MatrixFrame[8];
			}
			foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTagExpression("landing(_\\d+)*"))
			{
				for (int j = 0; j < 8; j++)
				{
					string mainTag = string.Format("landing_00{0}", j + 1);
					string text = gameEntity.Tags.FirstOrDefault((string tag) => tag.Contains(mainTag));
					if (!string.IsNullOrEmpty(text))
					{
						int num;
						if (int.TryParse(text.Replace(mainTag + "_", ""), out num))
						{
							this._landingFrames[j][num] = gameEntity.GetGlobalFrame();
							break;
						}
						if (gameEntity.HasTag(text))
						{
							this._landingFrames[j][0] = gameEntity.GetGlobalFrame();
							break;
						}
					}
				}
			}
			this._jumpingFrames = new MatrixFrame[4];
			foreach (GameEntity gameEntity2 in Mission.Current.Scene.FindEntitiesWithTagExpression("jumping(_\\d+)*"))
			{
				for (int k = 0; k < 8; k++)
				{
					if (gameEntity2.HasTag(string.Format("jumping_00{0}", k + 1)))
					{
						this._jumpingFrames[k] = gameEntity2.GetGlobalFrame();
						break;
					}
				}
			}
			this._shipNextPathNodeIndices = new int[4];
			for (int l = 0; l < this._shipNextPathNodeIndices.Length; l++)
			{
				this._shipNextPathNodeIndices[l] = 8;
			}
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x0007A558 File Offset: 0x00078758
		private void OnShipCollision(MissionShip ship, WeakGameEntity targetEntity, BodyFlags bodyFlags, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			if (isFirstImpact && targetEntity == null && bodyFlags.HasAnyFlag(BodyFlags.BodyOwnerTerrain))
			{
				this._shipCollisionOutcomeLogic.ActivateCooldownForShip(ship, float.MaxValue);
			}
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x0007A588 File Offset: 0x00078788
		private void OnShipSpawned(MissionShip ship)
		{
			foreach (UsableMachine usableMachine in ship.GameEntity.CollectScriptComponentsIncludingChildrenRecursive<UsableMachine>())
			{
				foreach (StandingPoint standingPoint in usableMachine.StandingPoints)
				{
					standingPoint.SetIsDisabledForPlayersSynched(true);
				}
			}
			ship.ShipOrder.SetEnforcedSailUsage(-1);
			if (ship.ShipOrigin.IsPlayerShip)
			{
				WeakGameEntity firstChildEntityWithTagRecursive = ship.GameEntity.GetFirstChildEntityWithTagRecursive("sp_naval_raid_player_spawn");
				if (firstChildEntityWithTagRecursive != null)
				{
					GameEntity playerStandingPointEntity = GameEntity.CreateFromWeakEntity(firstChildEntityWithTagRecursive);
					ship.SetPlayerStandingPointEntity(playerStandingPointEntity);
				}
			}
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x0007A660 File Offset: 0x00078860
		private void OnShipPreparedForAbandonment(MissionShip ship)
		{
			Vec3 v = ship.Physics.PhysicsBoundingBoxWithoutChildren.center;
			v = ship.GlobalFrame.TransformToParent(v);
			SortedList<float, ShipAttachmentPointMachine> sortedList = new SortedList<float, ShipAttachmentPointMachine>();
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in ship.AttachmentPointMachines)
			{
				Vec3 globalPosition = shipAttachmentPointMachine.GameEntity.GlobalPosition;
				Vec3 f = this._jumpingFrames[ship.Index].rotation.f;
				f.Normalize();
				Vec3 v2 = globalPosition - v;
				v2 += shipAttachmentPointMachine.GameEntity.GetGlobalFrame().rotation.f;
				v2.Normalize();
				float key = Vec3.DotProduct(v2, f);
				sortedList.Add(key, shipAttachmentPointMachine);
			}
			int num = 0;
			switch (ship.ShipOrigin.Hull.Type)
			{
			case ShipHull.ShipType.Light:
				num = 4;
				break;
			case ShipHull.ShipType.Medium:
				num = 6;
				break;
			case ShipHull.ShipType.Heavy:
				num = 8;
				break;
			}
			for (int i = 0; i < sortedList.Count; i++)
			{
				ShipAttachmentPointMachine shipAttachmentPointMachine2 = sortedList.Values[i];
				if (i >= sortedList.Count - num)
				{
					shipAttachmentPointMachine2.SetJumpOffAction(ActionIndexCache.act_raid_jump);
				}
				else
				{
					shipAttachmentPointMachine2.SetIsDisabledForAI(true);
					shipAttachmentPointMachine2.SetScriptComponentToTick(shipAttachmentPointMachine2.GetTickRequirement());
					foreach (StandingPoint standingPoint in shipAttachmentPointMachine2.StandingPoints)
					{
						standingPoint.SetIsDisabledForPlayersSynched(true);
					}
				}
			}
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x0007A828 File Offset: 0x00078A28
		public override void OnDeploymentFinished()
		{
			foreach (MissionShip missionShip in this._shipsLogic.AllShips)
			{
				if (missionShip.IsPlayerShip)
				{
					missionShip.SetPlayerStandingPointEntity(null);
				}
				missionShip.GameEntity.UpdateBodyRestOffset(-missionShip.MissionShipObject.LandingDepth);
				for (int i = 7; i >= 0; i--)
				{
					if (!this._landingFrames[missionShip.Index][i].IsZero)
					{
						this._shipNextPathNodeIndices[missionShip.Index] = i;
						break;
					}
				}
				missionShip.SetController(ShipControllerType.AI, false);
				ShipOrder shipOrder = missionShip.ShipOrder;
				Vec2 asVec = this._landingFrames[missionShip.Index][this._shipNextPathNodeIndices[missionShip.Index]].origin.AsVec2;
				Vec2 vec = this._landingFrames[missionShip.Index][this._shipNextPathNodeIndices[missionShip.Index]].rotation.f.AsVec2;
				vec = vec.Normalized();
				shipOrder.SetShipMovementOrder(asVec, vec);
				missionShip.SetCanBeTakenOver(false);
				if (missionShip.ShipSiegeWeapon != null)
				{
					missionShip.ShipSiegeWeapon.SetDisabledSynched();
					WeakGameEntity weakGameEntity = missionShip.ShipSiegeWeapon.GameEntity;
					while (weakGameEntity != null && !weakGameEntity.HasTag("upgrade_slot"))
					{
						weakGameEntity = weakGameEntity.Parent;
					}
					missionShip.ShipSiegeWeapon.GameEntity.SetVisibilityExcludeParents(false);
					List<WeakGameEntity> list = new List<WeakGameEntity>();
					weakGameEntity.GetChildrenRecursive(ref list);
					foreach (WeakGameEntity weakGameEntity2 in list)
					{
						weakGameEntity2.SetVisibilityExcludeParents(false);
					}
				}
			}
			Formation formation = base.Mission.DefenderTeam.GetFormation(FormationClass.Ranged);
			if (formation != null)
			{
				formation.SetArrangementOrder(ArrangementOrder.ArrangementOrderScatter);
			}
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("player_spawn_frame");
			if (gameEntity != null)
			{
				this._warningBellsSoundEvent = SoundEvent.CreateEventFromString("event:/mission/ambient/detail/warning_bells", Mission.Current.Scene);
				this._warningBellsSoundEvent.PlayInPosition(gameEntity.GetGlobalFrame().origin);
			}
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x0007AA90 File Offset: 0x00078C90
		public override void OnMissionTick(float dt)
		{
			foreach (MissionShip missionShip in this._shipsLogic.AllShips)
			{
				if (missionShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Move)
				{
					Vec2 asVec = this._landingFrames[missionShip.Index][this._shipNextPathNodeIndices[missionShip.Index]].origin.AsVec2;
					MatrixFrame globalFrame = missionShip.GlobalFrame;
					float num = asVec.DistanceSquared(globalFrame.origin.AsVec2);
					if (this._shipNextPathNodeIndices[missionShip.Index] == 0)
					{
						if (num > 225f && num < 400f)
						{
							missionShip.GlobalFrame.rotation.u = Vec3.Up;
							NavalPhysics physics = missionShip.Physics;
							asVec = this._landingFrames[missionShip.Index][0].origin.AsVec2;
							Vec2 asVec2 = this._landingFrames[missionShip.Index][0].rotation.f.AsVec2;
							physics.SetAnchorFrame(asVec, asVec2, 1f);
							missionShip.SetAnchor(true, false, 1f);
							missionShip.EnableBlockers();
							if (this._approachingShoutsPlayed.Add(missionShip))
							{
								string eventFullName = "event:/alerts/naval/getting_rammed";
								globalFrame = missionShip.GlobalFrame;
								SoundManager.StartOneShotEvent(eventFullName, globalFrame.origin);
							}
						}
						else if (!missionShip.BeingAbandoned && num < 225f)
						{
							missionShip.ShipOrder.SetShipStopOrder();
							string eventFullName2 = (missionShip.ShipOrigin.Hull.Type == ShipHull.ShipType.Heavy) ? "event:/mission/movement/vessel/ship_ground_heavy" : "event:/mission/movement/vessel/ship_ground";
							globalFrame = missionShip.GlobalFrame;
							SoundManager.StartOneShotEvent(eventFullName2, globalFrame.origin);
							string eventFullName3 = "event:/alerts/report/battle_winning";
							globalFrame = missionShip.GlobalFrame;
							SoundManager.StartOneShotEvent(eventFullName3, globalFrame.origin);
							missionShip.PrepareForAbandonment();
							missionShip.Formation.SetMovementOrder(MovementOrder.MovementOrderCharge);
							this._hasLandingStarted = true;
							(base.Mission.DefenderTeam.TeamAI as TeamAINavalRaidDefenderComponent).OnShipLanded();
						}
					}
					else if (num < 2500f)
					{
						this._shipNextPathNodeIndices[missionShip.Index]--;
						ShipOrder shipOrder = missionShip.ShipOrder;
						Vec2 asVec3 = this._landingFrames[missionShip.Index][this._shipNextPathNodeIndices[missionShip.Index]].origin.AsVec2;
						asVec = this._landingFrames[missionShip.Index][this._shipNextPathNodeIndices[missionShip.Index]].rotation.f.AsVec2;
						shipOrder.SetShipMovementOrder(asVec3, asVec);
					}
				}
			}
			if (this._hasLandingStarted && !this._hasLandingCompleted)
			{
				this._hasLandingCompleted = true;
				foreach (Agent agent in Mission.Current.AttackerTeam.ActiveAgents)
				{
					if (agent.IsAIControlled && agent.GetSteppedEntity() != null)
					{
						this._hasLandingCompleted = false;
						break;
					}
				}
				if (this._hasLandingCompleted)
				{
					(base.Mission.DefenderTeam.TeamAI as TeamAINavalRaidDefenderComponent).OnLandingCompleted();
				}
			}
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x0007AE04 File Offset: 0x00079004
		public override void OnFixedMissionTick(float fixedDt)
		{
			foreach (MissionShip missionShip in this._shipsLogic.AllShips)
			{
				if (missionShip.ShipOrder.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Stop && missionShip.BeingAbandoned)
				{
					missionShip.SetAnchor(false, false, 1f);
					MatrixFrame bodyWorldTransform = missionShip.GameEntity.GetBodyWorldTransform();
					Vec3 u = bodyWorldTransform.rotation.u;
					Vec3 f = bodyWorldTransform.rotation.f;
					Vec3 vec = u - f * Vec3.DotProduct(u, f);
					vec.Normalize();
					Vec3 vec2 = Vec3.Up - f * Vec3.DotProduct(Vec3.Up, f);
					vec2.Normalize();
					float num = MathF.Atan2(Vec3.DotProduct(f, Vec3.CrossProduct(vec2, vec)), Vec3.DotProduct(vec2, vec));
					float num2 = Vec3.DotProduct(missionShip.Physics.AngularVelocity, f);
					float num3 = 1.8f;
					float num4 = 1f;
					float num5 = 240f / fixedDt / num3;
					float num6 = num5 * num5;
					float num7 = 2f * num4 * num5;
					Vec3 v = f * (-num * num6 - num2 * num7);
					v /= 4200000f;
					missionShip.Physics.ApplyTorque(v, GameEntityPhysicsExtensions.ForceMode.Acceleration);
				}
			}
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x0007AF88 File Offset: 0x00079188
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			Team team = agent.Team;
			if (agent.IsAIControlled && team.IsAttacker)
			{
				AgentNavalComponent component = agent.GetComponent<AgentNavalComponent>();
				component.SetBlockOffShipConsideration(false);
				component.SetBlockFormationCleanupOnShipAdabandonment(false);
				AgentNavalAIComponent component2 = agent.GetComponent<AgentNavalAIComponent>();
				int index = agent.Formation.Index;
				component2.ActivateSwimToShore(this._jumpingFrames[index]);
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x0007AFE2 File Offset: 0x000791E2
		public override void OnAgentControllerSetToPlayer(Agent agent)
		{
			agent.GetComponent<AgentNavalAIComponent>().DeactivateSwimToShore();
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x0007AFF0 File Offset: 0x000791F0
		public override void OnMissionStateFinalized()
		{
			this._shipsLogic.ShipPreparedForAbandonmentEvent -= this.OnShipPreparedForAbandonment;
			this._shipsLogic.ShipSpawnedEvent -= this.OnShipSpawned;
			this._shipsLogic.ShipCollisionEvent -= this.OnShipCollision;
			if (this._warningBellsSoundEvent != null)
			{
				this._warningBellsSoundEvent.Stop();
				this._warningBellsSoundEvent = null;
			}
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x0007B05C File Offset: 0x0007925C
		public override void OnMissionResultReady(MissionResult missionResult)
		{
			foreach (Agent agent in Mission.Current.Agents)
			{
				agent.SetAgentFlags(agent.GetAgentFlags() & ~AgentFlag.CanAttack);
			}
		}

		// Token: 0x040009C8 RID: 2504
		public const string PlayerStandingPointEntityTag = "sp_naval_raid_player_spawn";

		// Token: 0x040009C9 RID: 2505
		private const int MaxPathNodeCount = 8;

		// Token: 0x040009CA RID: 2506
		private const int MaxAllowedShipCount = 4;

		// Token: 0x040009CB RID: 2507
		public NavalShipsLogic _shipsLogic;

		// Token: 0x040009CC RID: 2508
		public NavalAgentsLogic _agentsLogic;

		// Token: 0x040009CD RID: 2509
		private ShipCollisionOutcomeLogic _shipCollisionOutcomeLogic;

		// Token: 0x040009CE RID: 2510
		public MatrixFrame[][] _landingFrames;

		// Token: 0x040009CF RID: 2511
		private int[] _shipNextPathNodeIndices;

		// Token: 0x040009D0 RID: 2512
		public MatrixFrame[] _jumpingFrames;

		// Token: 0x040009D1 RID: 2513
		private readonly HashSet<MissionShip> _approachingShoutsPlayed = new HashSet<MissionShip>();

		// Token: 0x040009D2 RID: 2514
		private SoundEvent _warningBellsSoundEvent;

		// Token: 0x040009D3 RID: 2515
		private bool _hasLandingStarted;

		// Token: 0x040009D4 RID: 2516
		private bool _hasLandingCompleted;
	}
}

using System;
using System.Collections.Generic;
using NavalDLC.Missions.Deployment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions
{
	// Token: 0x02000082 RID: 130
	public class ShipOrder
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00040B9B File Offset: 0x0003ED9B
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x00040BA4 File Offset: 0x0003EDA4
		public MissionShip TargetShip
		{
			get
			{
				return this._targetShip;
			}
			private set
			{
				if (this._targetShip != value)
				{
					if (value == null)
					{
						this._targetShip = null;
						this.SetBoardingTargetShip(null);
						return;
					}
					this._targetShip = value;
					if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage)
					{
						this.SetBoardingTargetShip(this._targetShip);
						return;
					}
					this.SetBoardingTargetShip(null);
				}
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00040BF0 File Offset: 0x0003EDF0
		public bool HasAIController
		{
			get
			{
				return this._ownerShip.IsAIControlled;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00040BFD File Offset: 0x0003EDFD
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x00040C05 File Offset: 0x0003EE05
		public bool IsAIControllableWithoutTroops { get; private set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00040C0E File Offset: 0x0003EE0E
		public bool IsAIControllable
		{
			get
			{
				return this._ownerShip.IsAIControlled && (this._ownerShip.AnyActiveFormationTroopOnShip || this.IsAIControllableWithoutTroops);
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00040C34 File Offset: 0x0003EE34
		public bool HasStaticOrder
		{
			get
			{
				return this.MovementOrderEnum < ShipOrder.ShipMovementOrderEnum.StaticOrderCount;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00040C3F File Offset: 0x0003EE3F
		public bool IsAutoSelectingTargetShip
		{
			get
			{
				return this._autoSelectTargetShip;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x00040C47 File Offset: 0x0003EE47
		// (set) Token: 0x06000950 RID: 2384 RVA: 0x00040C4F File Offset: 0x0003EE4F
		public int OarsmenLevel { get; private set; } = 2;

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x00040C58 File Offset: 0x0003EE58
		// (set) Token: 0x06000952 RID: 2386 RVA: 0x00040C60 File Offset: 0x0003EE60
		public bool TickDetachmentsNeeded { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x00040C69 File Offset: 0x0003EE69
		// (set) Token: 0x06000954 RID: 2388 RVA: 0x00040C71 File Offset: 0x0003EE71
		public bool BoardAtWill { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00040C7A File Offset: 0x0003EE7A
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x00040C82 File Offset: 0x0003EE82
		public bool IsBoardingAvailable { get; set; } = true;

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x00040C8B File Offset: 0x0003EE8B
		// (set) Token: 0x06000958 RID: 2392 RVA: 0x00040C93 File Offset: 0x0003EE93
		public ShipOrder.ShipMovementOrderEnum MovementOrderEnum { get; private set; }

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00040C9C File Offset: 0x0003EE9C
		public MissionShip ClosestEnemyShip
		{
			get
			{
				return this._closestEnemyShip.Value;
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00040CA9 File Offset: 0x0003EEA9
		public bool IsEnemyOnShip
		{
			get
			{
				return this._isEnemyOnShip.Value;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00040CB6 File Offset: 0x0003EEB6
		public int EnforceSailUsage
		{
			get
			{
				if (this._ownerFormation != null && this._ownerShip.IsAIControlled)
				{
					return this._enforceSailUsage;
				}
				return 0;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x00040CD5 File Offset: 0x0003EED5
		public Vec2 TargetPosition
		{
			get
			{
				return this._orderGlobalPosition;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00040CDD File Offset: 0x0003EEDD
		public Vec2 TargetDirection
		{
			get
			{
				return this._orderGlobalDirection;
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00040CE8 File Offset: 0x0003EEE8
		public ShipOrder(MissionShip missionShip, Formation ownerFormation)
		{
			this._ownerShip = missionShip;
			this.FormationJoinShip(ownerFormation);
			this._navalShipsLogic = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			this._navalShipsLogic.ShipControllerChanged += this.OnShipControllerChanged;
			this._navalShipsLogic.ShipRemovedEvent += this.OnShipRemoved;
			this._isEnemyOnShip = new QueryData<bool>(delegate()
			{
				if (this._ownerShip.Team == null)
				{
					return false;
				}
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.IsEnemyOf(this._ownerShip.Team))
					{
						foreach (Agent agent in team.ActiveAgents)
						{
							if (this._ownerShip.GetIsAgentOnShip(agent, false))
							{
								return true;
							}
						}
					}
				}
				return false;
			}, 3f);
			this._closestEnemyShip = new QueryData<MissionShip>(delegate()
			{
				float num = float.MaxValue;
				MissionShip result = null;
				Vec3 origin = this._ownerShip.GlobalFrame.origin;
				foreach (Team team in Mission.Current.Teams)
				{
					if (this._ownerFormation.Team.Side.IsOpponentOf(team.Side))
					{
						foreach (Formation formation in team.FormationsIncludingEmpty)
						{
							if (formation.CountOfUnits > 0)
							{
								MissionShip missionShip2;
								this._navalShipsLogic.GetShip(team.TeamSide, formation.FormationIndex, out missionShip2);
								float num2 = missionShip2.GlobalFrame.origin.DistanceSquared(origin);
								if (num2 < num)
								{
									num = num2;
									result = missionShip2;
								}
							}
						}
					}
				}
				return result;
			}, 5f);
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Stop;
			this._autoSelectTargetShip = false;
			this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
			this._detachmentTickTimer = new RandomTimer(Mission.Current.CurrentTime, 0.9f, 1.1f);
			this.TickDetachmentsNeeded = true;
			this._availableUnitList = new MBList<IFormationUnit>();
			this._orderTimer = new MissionTimer(1f);
			this._orderTimer.Set(MBRandom.RandomFloat * 1f);
			this._placementDetachmentTimer = new MissionTimer(5f);
			this._placementDetachmentTimer.Set(MBRandom.RandomFloat * 5f);
			Vec2 asVec = this._ownerShip.GlobalFrame.origin.AsVec2;
			this.SetTargetPosition(asVec, true);
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00040E74 File Offset: 0x0003F074
		public void MakeEnemyOnShipExpire()
		{
			this._isEnemyOnShip.Expire();
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00040E81 File Offset: 0x0003F081
		public void SetEnforcedSailUsage(int enforce)
		{
			this._enforceSailUsage = enforce;
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00040E8A File Offset: 0x0003F08A
		public void SetFormation(Formation formation)
		{
			this._ownerFormation = formation;
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00040E94 File Offset: 0x0003F094
		public void OnShipCaptured(MissionShip ship1, MissionShip ship2)
		{
			this._closestEnemyShip.Expire();
			this._isEnemyOnShip.Expire();
			MissionShip targetShip = this.TargetShip;
			TeamSideEnum? teamSideEnum;
			if (targetShip == null)
			{
				teamSideEnum = null;
			}
			else
			{
				Team team = targetShip.Team;
				teamSideEnum = ((team != null) ? new TeamSideEnum?(team.TeamSide) : null);
			}
			TeamSideEnum? teamSideEnum2 = teamSideEnum;
			Team team2 = this._ownerShip.Team;
			TeamSideEnum? teamSideEnum3 = (team2 != null) ? new TeamSideEnum?(team2.TeamSide) : null;
			if (!(teamSideEnum2.GetValueOrDefault() == teamSideEnum3.GetValueOrDefault() & teamSideEnum2 != null == (teamSideEnum3 != null)))
			{
				this.TargetShip = null;
				if (!this.HasStaticOrder)
				{
					this._orderTimer.Reset();
					this.UpdateDynamicMovementOrder();
				}
			}
			if (this._ownerShip == ship1 || this._ownerShip == ship2)
			{
				RangedSiegeWeapon shipSiegeWeapon = this._ownerShip.ShipSiegeWeapon;
				if (shipSiegeWeapon == null)
				{
					return;
				}
				shipSiegeWeapon.OnShipCaptured((this._ownerShip == ship1) ? ship1.BattleSide : ship2.BattleSide);
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00040F91 File Offset: 0x0003F191
		public void SetAIControllableWithoutTroops(bool value)
		{
			this.IsAIControllableWithoutTroops = value;
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00040F9A File Offset: 0x0003F19A
		public void FormationJoinShip(Formation formation)
		{
			if (formation != null && formation != this._ownerFormation)
			{
				this._ownerFormation = formation;
				this.StartUsingMachines();
			}
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00040FB8 File Offset: 0x0003F1B8
		private void StartUsingMachines()
		{
			if (!this._ownerShip.BeingAbandoned)
			{
				this._ownerFormation.JoinDetachment(this._ownerShip.ClimbingMachineDetachment);
				foreach (ShipOarMachine shipOarMachine in this._ownerShip.LeftSideShipOarMachines)
				{
					if (!shipOarMachine.IsDisabled)
					{
						this._ownerFormation.StartUsingMachine(shipOarMachine, true);
					}
				}
				foreach (ShipOarMachine shipOarMachine2 in this._ownerShip.RightSideShipOarMachines)
				{
					if (!shipOarMachine2.IsDisabled)
					{
						this._ownerFormation.StartUsingMachine(shipOarMachine2, true);
					}
				}
				if (this._ownerShip.ShipSiegeWeapon != null && !this._ownerShip.ShipSiegeWeapon.IsDisabled)
				{
					this._ownerFormation.StartUsingMachine(this._ownerShip.ShipSiegeWeapon, true);
				}
				if (!this._ownerShip.ShipControllerMachine.IsDisabled)
				{
					this._ownerFormation.StartUsingMachine(this._ownerShip.ShipControllerMachine, true);
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
				{
					if (!shipAttachmentMachine.IsDisabled)
					{
						this._ownerFormation.StartUsingMachine(shipAttachmentMachine, true);
						shipAttachmentMachine.SetIsDisabledForAI(true);
					}
				}
				this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
			}
			foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
			{
				if (!shipAttachmentPointMachine.IsDisabled)
				{
					this._ownerFormation.StartUsingMachine(shipAttachmentPointMachine, true);
					shipAttachmentPointMachine.SetIsDisabledForAI(true);
				}
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000411D0 File Offset: 0x0003F3D0
		public void StopUsingMachines(bool formationLeaving)
		{
			if (this._ownerFormation != null)
			{
				if (this._ownerFormation.Detachments.IndexOf(this._ownerShip.ClimbingMachineDetachment) >= 0)
				{
					this._ownerFormation.LeaveDetachment(this._ownerShip.ClimbingMachineDetachment);
				}
				foreach (ShipOarMachine shipOarMachine in this._ownerShip.LeftSideShipOarMachines)
				{
					if (this._ownerFormation.Detachments.IndexOf(shipOarMachine) >= 0)
					{
						this._ownerFormation.StopUsingMachine(shipOarMachine, true);
					}
				}
				foreach (ShipOarMachine shipOarMachine2 in this._ownerShip.RightSideShipOarMachines)
				{
					if (this._ownerFormation.Detachments.IndexOf(shipOarMachine2) >= 0)
					{
						this._ownerFormation.StopUsingMachine(shipOarMachine2, true);
					}
				}
				if (this._ownerShip.ShipSiegeWeapon != null && this._ownerFormation.Detachments.IndexOf(this._ownerShip.ShipSiegeWeapon) >= 0)
				{
					this._ownerFormation.StopUsingMachine(this._ownerShip.ShipSiegeWeapon, true);
				}
				if (this._ownerFormation.Detachments.IndexOf(this._ownerShip.ShipControllerMachine) >= 0)
				{
					this._ownerFormation.StopUsingMachine(this._ownerShip.ShipControllerMachine, true);
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
				{
					if (this._ownerFormation.Detachments.IndexOf(shipAttachmentMachine) >= 0)
					{
						this._ownerFormation.StopUsingMachine(shipAttachmentMachine, true);
						shipAttachmentMachine.SetIsDisabledForAI(true);
					}
				}
				if (formationLeaving || this._ownerShip.IsShipNavmeshDisabled || !this._ownerShip.BeingAbandoned)
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (this._ownerFormation.Detachments.IndexOf(shipAttachmentPointMachine) >= 0)
						{
							this._ownerFormation.StopUsingMachine(shipAttachmentPointMachine, true);
							shipAttachmentPointMachine.SetIsDisabledForAI(true);
						}
					}
				}
				if (this._ownerFormation.Detachments.IndexOf(this._ownerShip.ShipPlacementDetachment) >= 0)
				{
					this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
				}
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00041484 File Offset: 0x0003F684
		public void FormationLeaveShip()
		{
			if (this._ownerFormation != null)
			{
				this.StopUsingMachines(true);
				this._ownerFormation = null;
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0004149C File Offset: 0x0003F69C
		public bool GetIsChargeOrderOverridden()
		{
			return this._isChargeOrderOverridden;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x000414A4 File Offset: 0x0003F6A4
		public bool IsOarsmenLevelLocked()
		{
			return this._oarLevelOverridden;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x000414AC File Offset: 0x0003F6AC
		public void SetOrderOarsmenLevel(int newOarsmenLevel)
		{
			this._originalOarsmenLevel = newOarsmenLevel;
			if (!this._oarLevelOverridden)
			{
				this.SetOarsmenLevel(this._originalOarsmenLevel);
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x000414CC File Offset: 0x0003F6CC
		private void SetOarsmenLevel(int newOarsmenLevel)
		{
			if (this.OarsmenLevel != newOarsmenLevel)
			{
				if (newOarsmenLevel > this.OarsmenLevel)
				{
					this.TickDetachmentsNeeded = true;
					int num = 0;
					int num2 = int.MaxValue;
					if (this.OarsmenLevel == 1)
					{
						num2 = (this._ownerFormation.Arrangement.UnitCount + this._ownerShip.ShipPlacementDetachment.CountOfAgents) / 2;
					}
					for (int i = 0; i < this._ownerShip.LeftSideShipOarMachines.Count; i++)
					{
						if (i >= this._ownerShip.RightSideShipOarMachines.Count)
						{
							break;
						}
						this._ownerShip.LeftSideShipOarMachines[i].SetIsDisabledForAI(false);
						this._ownerShip.RightSideShipOarMachines[i].SetIsDisabledForAI(false);
						if (newOarsmenLevel == 1)
						{
							num += 2;
							if (num >= num2)
							{
								break;
							}
						}
					}
				}
				else
				{
					int num3 = this._ownerShip.LeftSideShipOarMachines.Count + this._ownerShip.RightSideShipOarMachines.Count;
					int num4;
					if (newOarsmenLevel == 0)
					{
						num4 = 0;
					}
					else if (newOarsmenLevel == 1)
					{
						int num5 = this._ownerFormation.CountOfUnits;
						if (this._ownerFormation.HasPlayerControlledTroop)
						{
							num5--;
						}
						num4 = Math.Min(num3, num5) / 2;
					}
					else
					{
						num4 = num3;
					}
					this.LowerOarsmenLevelForOarMachines(this._ownerShip.LeftSideShipOarMachines, num4 / 2);
					this.LowerOarsmenLevelForOarMachines(this._ownerShip.RightSideShipOarMachines, num4 - num4 / 2);
				}
				this.OarsmenLevel = newOarsmenLevel;
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00041634 File Offset: 0x0003F834
		private void LowerOarsmenLevelForOarMachines(MBReadOnlyList<ShipOarMachine> oars, int numberOfOarsNeedToBeActive)
		{
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < oars.Count; i++)
			{
				ShipOarMachine shipOarMachine = oars[i];
				if (shipOarMachine.PilotStandingPoint.HasUser || shipOarMachine.PilotStandingPoint.HasAIMovingTo)
				{
					num++;
				}
				if (shipOarMachine.DestructionComponent.HitPoint <= 0f)
				{
					num2++;
				}
			}
			int num3 = oars.Count - numberOfOarsNeedToBeActive;
			int num4 = num - numberOfOarsNeedToBeActive;
			num3 -= num2;
			int num5 = 0;
			int num6 = 0;
			while (num6 < oars.Count && num3 > 0)
			{
				int index = (num6 < (oars.Count + 1) / 2) ? (num6 * 2) : ((num6 - (oars.Count + 1) / 2) * 2 + 1);
				ShipOarMachine shipOarMachine2 = oars[index];
				if (num5 == numberOfOarsNeedToBeActive)
				{
					shipOarMachine2.SetIsDisabledForAI(true);
					Agent pilotAgent = shipOarMachine2.PilotAgent;
					if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					num3--;
				}
				else if (num4 <= 0)
				{
					if (!shipOarMachine2.PilotStandingPoint.HasUser && !shipOarMachine2.PilotStandingPoint.HasAIMovingTo)
					{
						shipOarMachine2.SetIsDisabledForAI(true);
						Agent pilotAgent2 = shipOarMachine2.PilotAgent;
						if (pilotAgent2 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent2.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
						if (shipOarMachine2.DestructionComponent.HitPoint > 0f)
						{
							num3--;
						}
					}
					else
					{
						num5++;
					}
				}
				else
				{
					if (shipOarMachine2.PilotStandingPoint.HasUser || shipOarMachine2.PilotStandingPoint.HasAIMovingTo)
					{
						num4--;
					}
					shipOarMachine2.SetIsDisabledForAI(true);
					Agent pilotAgent3 = shipOarMachine2.PilotAgent;
					if (pilotAgent3 != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent3.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					num3--;
				}
				num6++;
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000417F6 File Offset: 0x0003F9F6
		public bool GetIsCuttingLoose()
		{
			return this._cutLooseOrderActive && this._ownerShip.GetIsAnyBridgeActive();
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0004180D File Offset: 0x0003FA0D
		public void ToggleCutLoose()
		{
			this.SetCutLoose(!this._cutLooseOrderActive);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00041820 File Offset: 0x0003FA20
		public void SetCutLoose(bool enable)
		{
			if (this._cutLooseOrderActive != enable)
			{
				if (enable)
				{
					this.SetBoardingTargetShip(null);
					foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
					{
						if (!shipAttachmentMachine.IsShipAttachmentMachineBridged())
						{
							if (shipAttachmentMachine.PilotAgent != null)
							{
								shipAttachmentMachine.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
							else if (shipAttachmentMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
						}
					}
					this.TickDetachmentsNeeded = true;
				}
				this._cutLooseOrderActive = enable;
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.AttachmentMachines)
				{
					if (this._cutLooseOrderActive)
					{
						if (!shipAttachmentMachine2.IsShipAttachmentMachineBridged())
						{
							if (shipAttachmentMachine2.PilotAgent != null)
							{
								shipAttachmentMachine2.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
							else
							{
								Agent movingAgent = shipAttachmentMachine2.PilotStandingPoint.MovingAgent;
								if (movingAgent != null)
								{
									movingAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
								}
							}
						}
						shipAttachmentMachine2.SetIsDisabledForAI(false);
					}
					shipAttachmentMachine2.SetIsDisabledForAI(!enable);
				}
				foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
				{
					shipAttachmentPointMachine.SetIsDisabledForAI(!enable);
				}
				this._navalShipsLogic.OnCutLooseOrder(this._ownerShip);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000419C0 File Offset: 0x0003FBC0
		public bool GetIsAttemptingBoarding()
		{
			return this._boardingTargetShip != null && !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, true, false, false);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000419E4 File Offset: 0x0003FBE4
		public MissionShip GetBoardingTargetShip()
		{
			return this._boardingTargetShip;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000419EC File Offset: 0x0003FBEC
		public void SetBoardingTargetShip(MissionShip missionShip)
		{
			if (this._boardingTargetShip != missionShip && this.IsBoardingAvailable)
			{
				if (missionShip != null)
				{
					this._cutLooseOrderActive = false;
					foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
					{
						if (shipAttachmentMachine.IsShipAttachmentMachineBridged() || !shipAttachmentMachine.CalculateCanConnectToTargetShip(missionShip))
						{
							if (shipAttachmentMachine.PilotAgent != null)
							{
								shipAttachmentMachine.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
							else if (shipAttachmentMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged())
						{
							if (shipAttachmentPointMachine.PilotAgent != null)
							{
								shipAttachmentPointMachine.PilotAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
							else if (shipAttachmentPointMachine.PilotStandingPoint.MovingAgent != null)
							{
								shipAttachmentPointMachine.PilotStandingPoint.MovingAgent.StopUsingGameObjectMT(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							}
						}
					}
					this.TickDetachmentsNeeded = true;
					this._navalShipsLogic.OnBoardingOrder(this._ownerShip, missionShip);
				}
				foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.AttachmentMachines)
				{
					if (missionShip != null)
					{
						shipAttachmentMachine2.SetPreferredTargetShip(missionShip);
						shipAttachmentMachine2.SetIsDisabledForAI(false);
					}
					else
					{
						shipAttachmentMachine2.SetPreferredTargetShip(null);
						shipAttachmentMachine2.SetIsDisabledForAI(true);
					}
				}
				this._boardingTargetShip = missionShip;
			}
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00041BAC File Offset: 0x0003FDAC
		public void SetShipStopOrder()
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Stop;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetStopShipAux();
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x00041BCD File Offset: 0x0003FDCD
		public void SetShipMovementOrder(in Vec2 targetPosition)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Move;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetTargetPosition(targetPosition, false);
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x00041BF0 File Offset: 0x0003FDF0
		public void SetShipRetreatOrder()
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Retreat;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			Vec2 asVec = Mission.Current.GetClosestFleePositionForFormation(this._ownerFormation).AsVec2;
			this.SetTargetPosition(asVec, false);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00041C38 File Offset: 0x0003FE38
		public void Tick()
		{
			if (this.HasAIController && this._ownerShip.AIController.HasTarget && !this.IsAIControllable)
			{
				this._ownerShip.AIController.ClearTarget();
			}
			if (this._ownerFormation != null && this._ownerFormation.CountOfUnits > 0)
			{
				if (Mission.Current.IsDeploymentFinished)
				{
					if (this._ownerShip.GetIsConnected())
					{
						switch (this.MovementOrderEnum)
						{
						case ShipOrder.ShipMovementOrderEnum.Move:
						case ShipOrder.ShipMovementOrderEnum.Retreat:
						case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
						case ShipOrder.ShipMovementOrderEnum.Skirmish:
							if (this._boardingTargetShip == null || !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, false, false, true))
							{
								this.SetCutLoose(true);
							}
							break;
						case ShipOrder.ShipMovementOrderEnum.Engage:
							if (!this._autoSelectTargetShip)
							{
								MissionShip targetShip = this.TargetShip;
								if (((targetShip != null) ? targetShip.Formation : null) == null || this.TargetShip.Formation.CountOfUnits <= 0 || (!this.TargetShip.Formation.Team.Side.IsOpponentOf(this._ownerFormation.Team.Side) && !this.TargetShip.GetIsConnectedToEnemy()))
								{
									this._autoSelectTargetShip = true;
								}
							}
							if ((!this._autoSelectTargetShip && (this.TargetShip == null || !this._ownerShip.SearchShipConnection(this.TargetShip, true, false, false, true)) && (this._boardingTargetShip == null || !this._ownerShip.SearchShipConnection(this._boardingTargetShip, true, false, false, true))) || (this._autoSelectTargetShip && !this._ownerShip.SearchShipConnection(null, true, true, true, true)))
							{
								this.SetCutLoose(true);
							}
							break;
						}
					}
					else if (!this.HasStaticOrder && this._orderTimer.Check(true))
					{
						this.UpdateDynamicMovementOrder();
					}
				}
				this.CheckAndChangeIndependenceState();
				if (this.HasAIController)
				{
					this.DecideOarsmenLevel();
				}
				this.TickClimbingMachines();
				if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					Vec2 localDir;
					if (this._ownerShip.GetIsConnectedToEnemyWithSide(out localDir))
					{
						this._ownerShip.ShipPlacementDetachment.SetBoarding(true, localDir);
					}
					else
					{
						this._ownerShip.ShipPlacementDetachment.SetBoarding(false, localDir);
						this._ownerShip.ShipPlacementDetachment.SetUnderMissileFire(this._ownerFormation.QuerySystem.IsUnderRangedAttack);
					}
					if (this._ownerShip.ShipPlacementDetachment.IsTickRequired)
					{
						this._ownerShip.ShipPlacementDetachment.Tick();
					}
				}
				if (!this._ownerShip.IsSinking && (this.TickDetachmentsNeeded || this._detachmentTickTimer.Check(Mission.Current.CurrentTime)))
				{
					this.ManageShipDetachments();
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
				}
				if ((!this._ownerFormation.IsAIControlled || !this._ownerFormation.IsAIOwned) && this._ownerFormation.IsPlayerTroopInFormation)
				{
					MovementOrder.MovementOrderEnum orderEnum = this._ownerFormation.GetReadonlyMovementOrderReference().OrderEnum;
					if (orderEnum != MovementOrder.MovementOrderEnum.Charge)
					{
						if (orderEnum != MovementOrder.MovementOrderEnum.Follow)
						{
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
								return;
							}
							if (this._isChargeOrderOverridden && this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								this.SetChargeOrder(true);
								this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								this._isChargeOrderOverridden = false;
							}
						}
						else if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
							return;
						}
					}
					else if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
					{
						if (this._ownerShip.SearchShipConnection(null, true, true, true, true))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
							return;
						}
					}
					else if (!this._ownerShip.SearchShipConnection(null, true, true, true, true))
					{
						if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
						{
							this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
						}
						this._ownerShip.SetPositioningOrdersToRallyPoint(true, false);
						this._isChargeOrderOverridden = true;
						return;
					}
				}
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x0004208C File Offset: 0x0004028C
		public void SetShipSkirmishOrder(bool autoTargetClosest = true)
		{
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Skirmish;
				this._autoSelectTargetShip = autoTargetClosest;
				this._orderTimer.Reset();
				this.UpdateSkirmishOrder(closestEnemyShip);
				return;
			}
			this.SetShipStopOrder();
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000420CC File Offset: 0x000402CC
		public void SetShipFollowOrder(MissionShip shipToFollow, float offsetDistance)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.StaticOrderCount;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			Vec2 vec = new Vec2(offsetDistance, -15f);
			this.UpdateFollowOrder(shipToFollow, vec);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00042108 File Offset: 0x00040308
		public void SetShipMovementOrder(Vec2 targetPosition, in Vec2 targetDirection)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Move;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this.SetTargetState(targetPosition, targetDirection);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x0004212C File Offset: 0x0004032C
		public void SetShipEngageOrder(bool autoTargetClosest = true)
		{
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Engage;
				this._autoSelectTargetShip = autoTargetClosest;
				this._orderTimer.Reset();
				this._engageGivenTargetOrder = closestEnemyShip;
				this.UpdateEngageOrder(closestEnemyShip);
				return;
			}
			this.SetShipStopOrder();
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00042171 File Offset: 0x00040371
		public void SetShipEngageOrder(MissionShip shipToEngage)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Engage;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this._engageGivenTargetOrder = shipToEngage;
			this.UpdateEngageOrder(shipToEngage);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x0004219A File Offset: 0x0004039A
		public void SetShipSkirmishOrder(MissionShip shipToSkirmish)
		{
			this.MovementOrderEnum = ShipOrder.ShipMovementOrderEnum.Skirmish;
			this._autoSelectTargetShip = false;
			this._orderTimer.Reset();
			this._inSkirmishPosition = false;
			this.UpdateSkirmishOrder(shipToSkirmish);
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000421C4 File Offset: 0x000403C4
		private void ProjectOrderPositionToBoundaries(ref Vec2 orderPosition)
		{
			Mission mission = Mission.Current;
			bool flag = false;
			NavalMissionDeploymentPlanningLogic navalMissionDeploymentPlanningLogic;
			if (mission.IsDeploymentFinished)
			{
				flag = true;
			}
			else if (this._ownerShip.Team != null && mission.GetDeploymentPlan<NavalMissionDeploymentPlanningLogic>(out navalMissionDeploymentPlanningLogic))
			{
				if (!navalMissionDeploymentPlanningLogic.IsPositionInsideDeploymentBoundaries(this._ownerShip.Team, orderPosition))
				{
					Vec2 closestDeploymentBoundaryPosition = navalMissionDeploymentPlanningLogic.GetClosestDeploymentBoundaryPosition(this._ownerShip.Team, orderPosition);
					orderPosition = closestDeploymentBoundaryPosition;
				}
			}
			else
			{
				flag = true;
			}
			if (flag && !Mission.Current.IsPositionInsideBoundaries(orderPosition))
			{
				Vec2 closestBoundaryPosition = Mission.Current.GetClosestBoundaryPosition(orderPosition);
				orderPosition = closestBoundaryPosition;
			}
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00042260 File Offset: 0x00040460
		private Agent GetNextAgent(ref int currentIndex)
		{
			while (currentIndex >= 0)
			{
				List<IFormationUnit> availableUnitList = this._availableUnitList;
				int num = currentIndex;
				currentIndex = num - 1;
				Agent agent;
				if ((agent = (availableUnitList[num] as Agent)) != null && agent.IsAIControlled && agent.IsDetachableFromFormation && agent.CanBeAssignedForScriptedMovement() && (agent != Agent.Main || !this._ownerShip.HasPlayerStandingPointEntity))
				{
					return agent;
				}
			}
			return null;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x000422C1 File Offset: 0x000404C1
		private void UpdateStaticMovementOrder()
		{
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Stop)
			{
				this.SetShipStopOrder();
				return;
			}
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Move)
			{
				this.SetShipMovementOrder(this._orderGlobalPosition, this._orderGlobalDirection);
				return;
			}
			if (this.MovementOrderEnum == ShipOrder.ShipMovementOrderEnum.Retreat)
			{
				this.SetShipRetreatOrder();
			}
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x000422FD File Offset: 0x000404FD
		public void TickClimbingMachines()
		{
			this._ownerShip.ClimbingMachineDetachment.TickClimbingMachines();
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00042310 File Offset: 0x00040510
		private void UpdateDynamicMovementOrder()
		{
			switch (this.MovementOrderEnum)
			{
			case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateFollowOrder(this.TargetShip, this._offsetPosition);
				return;
			case ShipOrder.ShipMovementOrderEnum.Engage:
				if (this._autoSelectTargetShip && this.TargetShip == this._engageGivenTargetOrder)
				{
					this.TrySelectBetterTargetShip(4f);
				}
				else
				{
					MissionShip targetShip = this.TargetShip;
					if (((targetShip != null) ? targetShip.Formation : null) == null || this.TargetShip.Formation.CountOfUnits <= 0 || (!this.TargetShip.Formation.Team.Side.IsOpponentOf(this._ownerFormation.Team.Side) && !this.TargetShip.GetIsConnectedToEnemy()))
					{
						this._autoSelectTargetShip = true;
						this.TargetShip = this.ClosestEnemyShip;
					}
				}
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateEngageOrder(this._engageGivenTargetOrder);
				return;
			case ShipOrder.ShipMovementOrderEnum.Skirmish:
				if (this._autoSelectTargetShip)
				{
					this.TrySelectBetterTargetShip(4f);
				}
				if (this.TargetShip == null)
				{
					this.SetShipStopOrder();
					return;
				}
				this.UpdateSkirmishOrder(this.TargetShip);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0004243C File Offset: 0x0004063C
		private void TrySelectBetterTargetShip(float decisionDistance = 4f)
		{
			MissionShip targetShip = this.TargetShip;
			if (((targetShip != null) ? targetShip.Formation : null) == null || this.TargetShip.Formation.CountOfUnits <= 0 || (!this.TargetShip.Formation.Team.Side.IsOpponentOf(this._ownerFormation.Team.Side) && !this.TargetShip.GetIsConnectedToEnemy()))
			{
				this._engageGivenTargetOrder = this.ClosestEnemyShip;
				this.TargetShip = this.ClosestEnemyShip;
				return;
			}
			MissionShip closestEnemyShip = this.ClosestEnemyShip;
			if (closestEnemyShip != null)
			{
				MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
				Vec2 asVec = globalFrame.origin.AsVec2;
				globalFrame = this.TargetShip.GlobalFrame;
				float num = asVec.Distance(globalFrame.origin.AsVec2);
				globalFrame = closestEnemyShip.GlobalFrame;
				if (asVec.Distance(globalFrame.origin.AsVec2) + decisionDistance < num)
				{
					this._engageGivenTargetOrder = closestEnemyShip;
					this.TargetShip = closestEnemyShip;
				}
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x00042534 File Offset: 0x00040734
		private void DecideOarsmenLevel()
		{
			ShipOrder.ShipMovementOrderEnum movementOrderEnum = this.MovementOrderEnum;
			if (movementOrderEnum != ShipOrder.ShipMovementOrderEnum.Stop)
			{
				if (movementOrderEnum == ShipOrder.ShipMovementOrderEnum.Engage)
				{
					this.SetOrderOarsmenLevel(2);
					return;
				}
				if (movementOrderEnum != ShipOrder.ShipMovementOrderEnum.Skirmish)
				{
					return;
				}
				if (this.TargetShip != null)
				{
					if (this._originalOarsmenLevel != 0)
					{
						float num = this.TargetShip.GameEntity.GlobalPosition.DistanceSquared(this._ownerShip.GameEntity.GlobalPosition);
						float num2 = 4356f;
						float num3 = 3240f;
						if (num <= num2 && num >= num3)
						{
							this.SetOrderOarsmenLevel(0);
							return;
						}
					}
					else
					{
						float num4 = this.TargetShip.GameEntity.GlobalPosition.DistanceSquared(this._ownerShip.GameEntity.GlobalPosition);
						float num5 = 5184f;
						float num6 = 2304f;
						if (num4 > num5 || num4 < num6)
						{
							this.SetOrderOarsmenLevel(2);
							return;
						}
					}
				}
			}
			else
			{
				this.SetOrderOarsmenLevel(2);
			}
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0004261C File Offset: 0x0004081C
		private void UpdateFollowOrder(MissionShip shipToFollow, in Vec2 offsetPosition)
		{
			this.SetMovementTargetShip(shipToFollow, offsetPosition, 0f);
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x0004262C File Offset: 0x0004082C
		private void UpdateSkirmishOrder(MissionShip shipToSkirmish)
		{
			this.TargetShip = shipToSkirmish;
			if (this._ownerShip.IsAIControlled)
			{
				Vec3 vec = this._ownerShip.GlobalFrame.origin - shipToSkirmish.GlobalFrame.origin;
				Vec3 v = vec.NormalizedCopy();
				Vec3 v2 = shipToSkirmish.GlobalFrame.origin + v * 60f;
				Vec3 vec2 = v2 - this._ownerShip.GlobalFrame.origin;
				Vec2 vec3;
				MatrixFrame globalFrame;
				if (vec2.Length < 3f * (this._inSkirmishPosition ? 2f : 1f))
				{
					this._inSkirmishPosition = true;
					AIShipController aicontroller = this._ownerShip.AIController;
					vec3 = v.AsVec2;
					vec3 = vec3.LeftVec();
					globalFrame = this._ownerShip.GlobalFrame;
					NavalState navalState;
					if (vec3.DotProduct(globalFrame.rotation.f.AsVec2) <= 0f)
					{
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.origin.AsVec2;
						Vec2 vec4 = v.AsVec2;
						vec4 = vec4.RightVec();
						vec4 = vec4.Normalized();
						navalState = new NavalState(ref vec3, ref vec4, 0f);
					}
					else
					{
						globalFrame = this._ownerShip.GlobalFrame;
						Vec2 asVec = globalFrame.origin.AsVec2;
						Vec2 vec5 = v.AsVec2;
						vec5 = vec5.LeftVec();
						vec5 = vec5.Normalized();
						navalState = new NavalState(ref asVec, ref vec5, 0f);
					}
					NavalState navalState2 = navalState;
					aicontroller.SetTargetState(navalState2, false);
					return;
				}
				this._inSkirmishPosition = false;
				vec3 = vec.AsVec2;
				Vec2 vec6 = -vec3.Normalized();
				vec3 = vec2.AsVec2;
				Vec2 v3 = vec3.Normalized();
				float num = vec6.DotProduct(v3);
				globalFrame = this._ownerShip.GlobalFrame;
				vec3 = globalFrame.rotation.f.AsVec2;
				Vec2 v4 = vec3.Normalized();
				if (num >= 0f)
				{
					vec3 = vec2.AsVec2;
					if (vec3.Length >= 60f || vec6.DotProduct(v4) < 0.5f)
					{
						NavalState navalState2;
						if (vec.Length >= 120f)
						{
							AIShipController aicontroller2 = this._ownerShip.AIController;
							vec3 = v2.AsVec2;
							navalState2 = new NavalState(ref vec3, ref v3, this._ownerShip.Physics.LinearVelocity.Length);
							aicontroller2.SetTargetState(navalState2, false);
							return;
						}
						if (v4.DotProduct(v3) < 0.6f)
						{
							AIShipController aicontroller3 = this._ownerShip.AIController;
							vec3 = v2.AsVec2;
							navalState2 = new NavalState(ref vec3, ref v3, this._ownerShip.Physics.LinearVelocity.Length);
							aicontroller3.SetTargetState(navalState2, false);
							return;
						}
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.rotation.f.AsVec2;
						vec3 = vec3.RightVec();
						Vec2 vec7 = vec3.Normalized();
						float num2 = v3.DotProduct(vec7);
						if (MathF.Abs(num2) <= 0.1f)
						{
							AIShipController aicontroller4 = this._ownerShip.AIController;
							globalFrame = this._ownerShip.GlobalFrame;
							Vec2 v5 = globalFrame.origin.AsVec2 + v4 * 50f;
							float f = 10f;
							Vec2 v6;
							if (num2 < 0f)
							{
								v6 = vec7;
							}
							else
							{
								globalFrame = this._ownerShip.GlobalFrame;
								vec3 = globalFrame.rotation.f.AsVec2;
								vec3 = vec3.LeftVec();
								v6 = vec3.Normalized();
							}
							vec3 = v5 + f * v6;
							navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
							aicontroller4.SetTargetState(navalState2, false);
							return;
						}
						AIShipController aicontroller5 = this._ownerShip.AIController;
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.origin.AsVec2 + v4 * 50f;
						navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
						aicontroller5.SetTargetState(navalState2, false);
						return;
					}
					else
					{
						float num3 = vec6.DotProduct(v4);
						NavalState navalState2;
						if (MathF.Abs(num3) <= 0.8f)
						{
							AIShipController aicontroller6 = this._ownerShip.AIController;
							globalFrame = this._ownerShip.GlobalFrame;
							vec3 = globalFrame.origin.AsVec2 + v4 * 20f;
							navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
							aicontroller6.SetTargetState(navalState2, false);
							return;
						}
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.rotation.f.AsVec2;
						vec3 = vec3.LeftVec();
						Vec2 vec8 = vec3.Normalized();
						AIShipController aicontroller7 = this._ownerShip.AIController;
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.origin.AsVec2 + v4 * 20f + 6.66f * ((vec6.DotProduct(vec8) > 0f ^ num3 > 0f) ? vec8 : (-vec8));
						navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
						aicontroller7.SetTargetState(navalState2, false);
						return;
					}
				}
				else
				{
					float num4 = vec6.DotProduct(v4);
					NavalState navalState2;
					if (MathF.Abs(num4) <= 0.5f)
					{
						AIShipController aicontroller8 = this._ownerShip.AIController;
						globalFrame = this._ownerShip.GlobalFrame;
						vec3 = globalFrame.origin.AsVec2 + v4 * 20f;
						navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
						aicontroller8.SetTargetState(navalState2, false);
						return;
					}
					globalFrame = this._ownerShip.GlobalFrame;
					vec3 = globalFrame.rotation.f.AsVec2;
					vec3 = vec3.LeftVec();
					Vec2 vec9 = vec3.Normalized();
					AIShipController aicontroller9 = this._ownerShip.AIController;
					globalFrame = this._ownerShip.GlobalFrame;
					vec3 = globalFrame.origin.AsVec2 + v4 * 20f + 20f * ((vec6.DotProduct(vec9) > 0f ^ num4 > 0f) ? vec9 : (-vec9));
					navalState2 = new NavalState(ref vec3, ref v4, this._ownerShip.Physics.LinearVelocity.Length);
					aicontroller9.SetTargetState(navalState2, false);
				}
			}
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00042CE0 File Offset: 0x00040EE0
		private void UpdateEngageOrder(MissionShip shipToEngage)
		{
			MatrixFrame globalFrame = shipToEngage.GlobalFrame;
			bool flag = (this._ownerShip.GlobalFrame.origin - globalFrame.origin).AsVec2.DotProduct(globalFrame.rotation.f.AsVec2.RightVec()) > 0f;
			if (!this._ownerShip.GetIsConnected())
			{
				shipToEngage = shipToEngage.GetOutermostConnectedShipFromSide(flag, out flag, 0UL);
			}
			Vec2 vec = new Vec2(flag ? 12f : -12f, 0f);
			float directionOffset = (Vec2.DotProduct(this._ownerShip.GlobalFrame.rotation.f.AsVec2.Normalized(), globalFrame.rotation.f.AsVec2.Normalized()) >= 0f) ? 0f : 3.1415927f;
			this.SetMovementTargetShip(shipToEngage, vec, directionOffset);
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00042DDC File Offset: 0x00040FDC
		private void SetStopShipAux()
		{
			Vec2 asVec = this._ownerShip.GlobalFrame.origin.AsVec2;
			this.SetTargetPosition(asVec, false);
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00042E0C File Offset: 0x0004100C
		private void SetTargetPosition(in Vec2 targetPosition, bool isForced = false)
		{
			this.TargetShip = null;
			this._offsetPosition = Vec2.Zero;
			this._offsetDirection = 0f;
			Vec2 orderGlobalDirection = this._ownerShip.GlobalFrame.rotation.f.AsVec2.Normalized();
			this._orderGlobalPosition = targetPosition;
			this._orderGlobalDirection = orderGlobalDirection;
			if (!this._lastCheckedOrderPosition.IsValid || this._orderGlobalPosition.DistanceSquared(this._lastCheckedOrderPosition) >= 4f)
			{
				this.ProjectOrderPositionToBoundaries(ref this._orderGlobalPosition);
				this._lastCheckedOrderPosition = this._orderGlobalPosition;
			}
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				this.TryTeleportShipAux(this._orderGlobalPosition, this._orderGlobalDirection);
			}
			if (this.IsAIControllable || (this.HasAIController && isForced))
			{
				AIShipController aicontroller = this._ownerShip.AIController;
				NavalState navalState = new NavalState(ref this._orderGlobalPosition, ref this._orderGlobalDirection, 0f);
				aicontroller.SetTargetState(navalState, true);
			}
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00042F08 File Offset: 0x00041108
		private void SetTargetState(in Vec2 targetPosition, in Vec2 targetDirection)
		{
			this.TargetShip = null;
			this._offsetPosition = Vec2.Zero;
			this._offsetDirection = 0f;
			this._orderGlobalPosition = targetPosition;
			this._orderGlobalDirection = targetDirection;
			if (!this._lastCheckedOrderPosition.IsValid || this._orderGlobalPosition.DistanceSquared(this._lastCheckedOrderPosition) >= 4f)
			{
				this.ProjectOrderPositionToBoundaries(ref this._orderGlobalPosition);
				this._lastCheckedOrderPosition = this._orderGlobalPosition;
			}
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				this.TryTeleportShipAux(this._orderGlobalPosition, this._orderGlobalDirection);
			}
			if (this.IsAIControllable)
			{
				this._ownerShip.AIController.SetTargetState(this._orderGlobalPosition, this._orderGlobalDirection, false);
			}
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00042FCC File Offset: 0x000411CC
		private void SetMovementTargetShip(MissionShip targetShip, in Vec2 positionOffset, float directionOffset = 0f)
		{
			this.TargetShip = targetShip;
			this._offsetPosition = positionOffset;
			directionOffset = MBMath.WrapAngle(directionOffset);
			this._offsetDirection = directionOffset;
			MatrixFrame globalFrame = this.TargetShip.GlobalFrame;
			Vec2 v = globalFrame.rotation.s.AsVec2.Normalized();
			Vec2 v2 = globalFrame.rotation.f.AsVec2.Normalized();
			this._orderGlobalPosition = globalFrame.origin.AsVec2 + this._offsetPosition.X * v + this._offsetPosition.Y * v2;
			this._orderGlobalDirection = globalFrame.rotation.f.AsVec2;
			this._orderGlobalDirection.RotateCCW(this._offsetDirection);
			this._orderGlobalDirection.Normalize();
			if (this._navalShipsLogic.IsTeleportingShips)
			{
				Vec2 orderGlobalPosition = this._orderGlobalPosition;
				Vec2 vec = Mission.Current.IsDeploymentFinished ? this._orderGlobalDirection : (this._orderGlobalPosition - this._ownerShip.GlobalFrame.origin.AsVec2).Normalized();
				if (!Mission.Current.IsDeploymentFinished)
				{
					this.ProjectOrderPositionToBoundaries(ref orderGlobalPosition);
				}
				this.TryTeleportShipAux(orderGlobalPosition, vec);
			}
			if (this.IsAIControllable)
			{
				AIShipController aicontroller = this._ownerShip.AIController;
				MissionShip targetShip2 = this.TargetShip;
				NavalVec navalVec = new NavalVec(ref this._offsetPosition, this._offsetDirection, 0f);
				aicontroller.SetTargetShipWithOffset(targetShip2, navalVec, false, false);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00043160 File Offset: 0x00041360
		public void ManageShipDetachments()
		{
			if (this._ownerShip.IsShipNavmeshDisabled && this._ownerFormation.Detachments.Count > 0)
			{
				this.StopUsingMachines(false);
				return;
			}
			if (!this._ownerShip.IsShipNavmeshDisabled && this._ownerFormation.Detachments.Count == 0)
			{
				this.StartUsingMachines();
			}
			bool hasPlayerStandingPointEntity = this._ownerShip.HasPlayerStandingPointEntity;
			Agent main = Agent.Main;
			if (hasPlayerStandingPointEntity && main != null && this._ownerShip.IsPlayerShip)
			{
				if (main.IsUsingGameObject)
				{
					Agent.StopUsingGameObjectFlags stopUsingGameObjectFlags = Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject;
					if (main.IsAIControlled)
					{
						stopUsingGameObjectFlags |= Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject;
					}
					main.StopUsingGameObject(true, stopUsingGameObjectFlags);
				}
				else if (main.IsAIControlled)
				{
					main.TryAttachToFormation();
				}
			}
			foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
			{
				if (this._boardingTargetShip != null && MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) && shipAttachmentMachine.GetBestEnemyAttachment(false, true) == null)
				{
					if (shipAttachmentMachine.PilotAgent != null && shipAttachmentMachine.PilotAgent.IsAIControlled)
					{
						shipAttachmentMachine.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
					}
					else
					{
						Agent movingAgent = shipAttachmentMachine.PilotStandingPoint.MovingAgent;
						if (movingAgent != null)
						{
							movingAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
						}
					}
				}
			}
			Agent captain = this._ownerFormation.Captain;
			ShipControllerMachine shipControllerMachine = this._ownerShip.ShipControllerMachine;
			if ((shipControllerMachine.PilotAgent == null || shipControllerMachine.PilotAgent.IsAIControlled || this._navalShipsLogic.IsDeploymentMode) && captain != null && captain.IsAIControlled && (captain != Agent.Main || !hasPlayerStandingPointEntity) && (this._navalShipsLogic.IsDeploymentMode || ((captain.MovementMode & AgentMovementMode.WaterDiving) == AgentMovementMode.Land && (!captain.IsDetachedFromFormation || !(captain.Detachment is ClimbingMachineDetachment)))))
			{
				if (captain.IsDetachedFromFormation && captain.CurrentlyUsedGameObject != shipControllerMachine.PilotStandingPoint && captain.HumanAIComponent.GetCurrentlyMovingGameObject() != shipControllerMachine.PilotStandingPoint)
				{
					if (captain.IsUsingGameObject)
					{
						captain.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
					}
					else
					{
						captain.TryAttachToFormation();
					}
				}
				if (shipControllerMachine.PilotAgent != null && shipControllerMachine.PilotAgent != captain)
				{
					shipControllerMachine.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
				}
				if (captain.Detachment == null && !captain.IsUsingGameObject && !shipControllerMachine.IsDisabledForAI)
				{
					shipControllerMachine.AddAgentAtSlotIndex(captain, shipControllerMachine.PilotStandingPointSlotIndex);
				}
			}
			if (this._ownerFormation.CountOfDetachableNonPlayerUnits > 0)
			{
				this._ownerFormation.Arrangement.GetAllUnits(this._availableUnitList);
				int i = this._availableUnitList.Count - 1;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				if (this._boardingTargetShip != null)
				{
					while (i >= 0)
					{
						if (num >= this._ownerShip.AttachmentMachines.Count)
						{
							break;
						}
						ShipAttachmentMachine shipAttachmentMachine2 = this._ownerShip.AttachmentMachines[num++];
						if (shipAttachmentMachine2.PilotAgent == null && !shipAttachmentMachine2.PilotStandingPoint.HasAIMovingTo && shipAttachmentMachine2.CurrentAttachment == null && !shipAttachmentMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine2.CalculateCanConnectToTargetShip(this._boardingTargetShip) && (!MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || shipAttachmentMachine2.GetBestEnemyAttachment(false, true) != null))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentMachine2.AddAgentAtSlotIndex(nextAgent, shipAttachmentMachine2.PilotStandingPointSlotIndex);
						}
					}
				}
				else if (this._cutLooseOrderActive)
				{
					while (i >= 0)
					{
						if (num >= this._ownerShip.AttachmentMachines.Count)
						{
							break;
						}
						ShipAttachmentMachine shipAttachmentMachine3 = this._ownerShip.AttachmentMachines[num++];
						if (shipAttachmentMachine3.IsShipAttachmentMachineBridged() && !shipAttachmentMachine3.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine3.PilotAgent == null && !shipAttachmentMachine3.PilotStandingPoint.HasAIMovingTo)
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentMachine3.AddAgentAtSlotIndex(nextAgent, shipAttachmentMachine3.PilotStandingPointSlotIndex);
						}
					}
					while (i >= 0 && num2 < this._ownerShip.AttachmentPointMachines.Count)
					{
						ShipAttachmentPointMachine shipAttachmentPointMachine = this._ownerShip.AttachmentPointMachines[num2++];
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged() && !shipAttachmentPointMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentPointMachine.PilotAgent == null && !shipAttachmentPointMachine.PilotStandingPoint.HasAIMovingTo)
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipAttachmentPointMachine.AddAgentAtSlotIndex(nextAgent, shipAttachmentPointMachine.PilotStandingPointSlotIndex);
						}
					}
				}
				if (this._ownerShip.ShipSiegeWeapon != null)
				{
					RangedSiegeWeapon shipSiegeWeapon = this._ownerShip.ShipSiegeWeapon;
					if (shipSiegeWeapon.PilotAgent == null && !shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo && !shipSiegeWeapon.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
					{
						Agent nextAgent = this.GetNextAgent(ref i);
						if (nextAgent != null)
						{
							shipSiegeWeapon.AddAgentAtSlotIndex(nextAgent, shipSiegeWeapon.PilotStandingPointSlotIndex);
						}
					}
				}
				if (this._ownerShip.ShipControllerMachine.PilotAgent == null && !this._ownerShip.ShipControllerMachine.PilotStandingPoint.HasAIMovingTo && !this._ownerShip.ShipControllerMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && (!this._ownerShip.IsPlayerShip || Mission.Current.MainAgent == null || (this._ownerFormation != null && this._ownerFormation.IsAIControlled)))
				{
					Agent nextAgent = this.GetNextAgent(ref i);
					if (nextAgent != null)
					{
						this._ownerShip.ShipControllerMachine.AddAgentAtSlotIndex(nextAgent, this._ownerShip.ShipControllerMachine.PilotStandingPointSlotIndex);
					}
				}
				while (i >= 0 && (num3 < this._ownerShip.LeftSideShipOarMachines.Count || num3 < this._ownerShip.RightSideShipOarMachines.Count))
				{
					if (num3 < this._ownerShip.LeftSideShipOarMachines.Count)
					{
						ShipOarMachine shipOarMachine = this._ownerShip.LeftSideShipOarMachines[num3];
						if (shipOarMachine.PilotAgent == null && !shipOarMachine.PilotStandingPoint.HasAIMovingTo && !shipOarMachine.PilotStandingPoint.IsDeactivated && !shipOarMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipOarMachine.AddAgentAtSlotIndex(nextAgent, shipOarMachine.PilotStandingPointSlotIndex);
						}
					}
					if (num3 < this._ownerShip.RightSideShipOarMachines.Count)
					{
						ShipOarMachine shipOarMachine2 = this._ownerShip.RightSideShipOarMachines[num3];
						if (shipOarMachine2.PilotAgent == null && !shipOarMachine2.PilotStandingPoint.HasAIMovingTo && !shipOarMachine2.PilotStandingPoint.IsDeactivated && !shipOarMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
						{
							Agent nextAgent = this.GetNextAgent(ref i);
							if (nextAgent == null)
							{
								break;
							}
							shipOarMachine2.AddAgentAtSlotIndex(nextAgent, shipOarMachine2.PilotStandingPointSlotIndex);
						}
					}
					num3++;
				}
				if (this._ownerShip.ShipPlacementDetachment != null && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					while (i >= 0)
					{
						if (!this._ownerShip.ShipPlacementDetachment.HasAvailableSlots)
						{
							return;
						}
						Agent nextAgent = this.GetNextAgent(ref i);
						if (nextAgent == null)
						{
							break;
						}
						if (this._navalShipsLogic.IsDeploymentMode || (nextAgent.MovementMode & AgentMovementMode.WaterDiving) == AgentMovementMode.Land)
						{
							this._ownerShip.ShipPlacementDetachment.AddAgent(nextAgent);
						}
					}
				}
			}
			else
			{
				ShipOrder.ShipDetachmentPriority shipDetachmentPriority = ShipOrder.ShipDetachmentPriority.ConnectionMachine;
				IDetachment detachment = null;
				bool flag = false;
				if (this._cutLooseOrderActive)
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine2.IsShipAttachmentPointBridged() && !shipAttachmentPointMachine2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentPointMachine2.PilotAgent == null && !shipAttachmentPointMachine2.PilotStandingPoint.HasAIMovingTo)
						{
							detachment = shipAttachmentPointMachine2;
							break;
						}
					}
					if (detachment != null)
					{
						goto IL_AEA;
					}
				}
				if (this._cutLooseOrderActive || this._boardingTargetShip != null)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine4 in this._ownerShip.AttachmentMachines)
					{
						if (((this._cutLooseOrderActive && shipAttachmentMachine4.IsShipAttachmentMachineBridged()) || (this._boardingTargetShip != null && shipAttachmentMachine4.CurrentAttachment == null && shipAttachmentMachine4.CalculateCanConnectToTargetShip(this._boardingTargetShip) && (!MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || shipAttachmentMachine4.GetBestEnemyAttachment(false, true) != null))) && !shipAttachmentMachine4.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && shipAttachmentMachine4.PilotAgent == null && !shipAttachmentMachine4.PilotStandingPoint.HasAIMovingTo)
						{
							detachment = shipAttachmentMachine4;
							break;
						}
					}
					if (detachment != null)
					{
						goto IL_AEA;
					}
				}
				shipDetachmentPriority--;
				if (this._ownerShip.ShipSiegeWeapon != null)
				{
					RangedSiegeWeapon shipSiegeWeapon2 = this._ownerShip.ShipSiegeWeapon;
					if (shipSiegeWeapon2.PilotAgent == null && !shipSiegeWeapon2.PilotStandingPoint.HasAIMovingTo && !shipSiegeWeapon2.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
					{
						detachment = shipSiegeWeapon2;
						goto IL_AEA;
					}
				}
				if (detachment == null)
				{
					shipDetachmentPriority--;
					if (this._ownerShip.ShipControllerMachine.PilotAgent == null && !this._ownerShip.ShipControllerMachine.PilotStandingPoint.HasAIMovingTo && !this._ownerShip.ShipControllerMachine.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side) && (!this._ownerShip.IsPlayerShip || Mission.Current.MainAgent == null || (this._ownerFormation != null && this._ownerFormation.IsAIControlled)))
					{
						detachment = this._ownerShip.ShipControllerMachine;
					}
					else
					{
						shipDetachmentPriority--;
						int num4 = 0;
						while (num4 < this._ownerShip.LeftSideShipOarMachines.Count || num4 < this._ownerShip.RightSideShipOarMachines.Count)
						{
							if (num4 < this._ownerShip.LeftSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine3 = this._ownerShip.LeftSideShipOarMachines[num4];
								if (shipOarMachine3.PilotAgent == null && !shipOarMachine3.PilotStandingPoint.HasAIMovingTo && !shipOarMachine3.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
								{
									detachment = shipOarMachine3;
									break;
								}
							}
							if (num4 < this._ownerShip.RightSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine4 = this._ownerShip.RightSideShipOarMachines[num4];
								if (shipOarMachine4.PilotAgent == null && !shipOarMachine4.PilotStandingPoint.HasAIMovingTo && !shipOarMachine4.IsDisabledForBattleSideAI(this._ownerFormation.Team.Side))
								{
									detachment = shipOarMachine4;
									break;
								}
							}
							num4++;
						}
						if (detachment == null)
						{
							shipDetachmentPriority--;
						}
					}
				}
				IL_AEA:
				if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.PlacementDetachment)
				{
					UsableMachine usableMachine;
					int slotIndex = ((usableMachine = (detachment as UsableMachine)) != null) ? usableMachine.PilotStandingPointSlotIndex : 0;
					if (this._ownerShip.ShipPlacementDetachment.HasAgent)
					{
						Agent agent = this._ownerShip.ShipPlacementDetachment.PickLastAgent();
						detachment.AddAgentAtSlotIndex(agent, slotIndex);
						return;
					}
					if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.Oar)
					{
						int num5 = 0;
						while (num5 < this._ownerShip.LeftSideShipOarMachines.Count || num5 < this._ownerShip.RightSideShipOarMachines.Count)
						{
							if (num5 < this._ownerShip.LeftSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine5 = this._ownerShip.LeftSideShipOarMachines[num5];
								if (shipOarMachine5.PilotAgent != null && shipOarMachine5.PilotAgent.IsAIControlled)
								{
									Agent pilotAgent = shipOarMachine5.PilotAgent;
									pilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
									detachment.AddAgentAtSlotIndex(pilotAgent, slotIndex);
									flag = true;
									break;
								}
							}
							if (num5 < this._ownerShip.RightSideShipOarMachines.Count)
							{
								ShipOarMachine shipOarMachine6 = this._ownerShip.RightSideShipOarMachines[num5];
								if (shipOarMachine6.PilotAgent != null && shipOarMachine6.PilotAgent.IsAIControlled)
								{
									Agent pilotAgent2 = shipOarMachine6.PilotAgent;
									pilotAgent2.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
									detachment.AddAgentAtSlotIndex(pilotAgent2, slotIndex);
									flag = true;
									break;
								}
							}
							num5++;
						}
						if (flag)
						{
							return;
						}
						if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.ControllerMachine && this._ownerShip.ShipControllerMachine.PilotAgent != null && this._ownerShip.ShipControllerMachine.PilotAgent.IsAIControlled)
						{
							Agent pilotAgent3 = this._ownerShip.ShipControllerMachine.PilotAgent;
							pilotAgent3.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
							detachment.AddAgentAtSlotIndex(pilotAgent3, slotIndex);
							return;
						}
						if (shipDetachmentPriority > ShipOrder.ShipDetachmentPriority.SiegeWeapon)
						{
							RangedSiegeWeapon shipSiegeWeapon3 = this._ownerShip.ShipSiegeWeapon;
							if (((shipSiegeWeapon3 != null) ? shipSiegeWeapon3.PilotAgent : null) != null && shipSiegeWeapon3.PilotAgent.IsAIControlled)
							{
								Agent pilotAgent4 = shipSiegeWeapon3.PilotAgent;
								pilotAgent4.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject | Agent.StopUsingGameObjectFlags.DoNotWieldWeaponAfterStoppingUsingGameObject);
								detachment.AddAgentAtSlotIndex(pilotAgent4, slotIndex);
								return;
							}
						}
					}
					this.TickDetachmentsNeeded = false;
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
					return;
				}
				else
				{
					this.TickDetachmentsNeeded = false;
					this._detachmentTickTimer.Reset(Mission.Current.CurrentTime);
				}
			}
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00043EBC File Offset: 0x000420BC
		private void TryTeleportShipAux(in Vec2 position, in Vec2 direction)
		{
			MatrixFrame globalFrame = this._ownerShip.GlobalFrame;
			Vec2 vec = position;
			if (vec.DistanceSquared(globalFrame.origin.AsVec2) < 0.01f)
			{
				vec = direction;
				if (vec.AngleBetween(globalFrame.rotation.f.AsVec2.Normalized()) < 0.1f)
				{
					return;
				}
			}
			Vec2 vec2 = position;
			vec = direction;
			Vec2 vec3 = vec.IsValid ? direction : this._ownerShip.GameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized();
			Vec3 origin = vec2.ToVec3(0f);
			Vec3 f = vec3.ToVec3(0f).NormalizedCopy();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.f = f;
			identity.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			identity.origin = origin;
			bool anchorShip = this._ownerShip.Physics != null && this._ownerShip.Physics.IsAnchored;
			this._navalShipsLogic.TeleportShip(this._ownerShip, identity, true, anchorShip, true);
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00043FFF File Offset: 0x000421FF
		private void SetChargeOrder(bool applyToPlayerFormation)
		{
			if (applyToPlayerFormation || this._ownerFormation.PlayerOwner != Mission.Current.MainAgent || !this._ownerFormation.HasPlayerControlledTroop)
			{
				this._ownerFormation.SetMovementOrder(MovementOrder.MovementOrderCharge);
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00044038 File Offset: 0x00042238
		public void JoinPlayerFormationToPlacementDetachment(bool isPlayersOrder)
		{
			if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
			{
				this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
			}
			if (isPlayersOrder)
			{
				this._isChargeOrderOverridden = false;
			}
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x0004408A File Offset: 0x0004228A
		internal void RefreshOrders()
		{
			if (!this.HasAIController)
			{
				this.SetShipStopOrder();
				return;
			}
			if (this.HasStaticOrder)
			{
				this.UpdateStaticMovementOrder();
				return;
			}
			this._orderTimer.Reset();
			this.UpdateDynamicMovementOrder();
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000440BB File Offset: 0x000422BB
		internal void OnOwnerShipRemoved()
		{
			this._navalShipsLogic.ShipControllerChanged -= this.OnShipControllerChanged;
			this._navalShipsLogic.ShipRemovedEvent -= this.OnShipRemoved;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000440EC File Offset: 0x000422EC
		private void CheckAndChangeIndependenceState()
		{
			MissionShip boardingTargetShip = this._boardingTargetShip;
			bool flag = boardingTargetShip != null && boardingTargetShip.AnyActiveFormationTroopOnShip && MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip);
			bool flag2 = flag || this._isEnemyOnShip.Value;
			if (!flag2)
			{
				foreach (ShipAttachmentMachine shipAttachmentMachine in this._ownerShip.AttachmentMachines)
				{
					if (shipAttachmentMachine.IsShipAttachmentMachineBridged())
					{
						flag2 = true;
						flag = true;
						break;
					}
					if (!flag2 && ShipAttachmentMachine.DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(shipAttachmentMachine.CurrentAttachment))
					{
						flag2 = true;
					}
					if (shipAttachmentMachine.IsShipAttachmentMachineConnectedToEnemy())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine in this._ownerShip.AttachmentPointMachines)
					{
						if (shipAttachmentPointMachine.IsShipAttachmentPointBridged())
						{
							flag2 = true;
							flag = true;
							break;
						}
						if (!flag2 && ShipAttachmentMachine.DoesShipAttachmentMachineSatisfyOarsmenGetUpCondition(shipAttachmentPointMachine.CurrentAttachment))
						{
							flag2 = true;
						}
						if (shipAttachmentPointMachine.IsShipAttachmentPointConnectedToEnemy())
						{
							flag = true;
							break;
						}
					}
				}
			}
			switch (this._shipIndependenceState)
			{
			case ShipOrder.ShipIndependenceState.Independent:
				if (flag || this._isEnemyOnShip.Value)
				{
					if (flag2)
					{
						this._oarLevelOverridden = true;
						this._originalOarsmenLevel = this.OarsmenLevel;
						this.SetOarsmenLevel(0);
					}
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(true);
					Agent pilotAgent = this._ownerShip.ShipControllerMachine.PilotAgent;
					if (pilotAgent != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Connected;
				}
				if (this._isEnemyOnShip.Value)
				{
					foreach (ShipAttachmentMachine shipAttachmentMachine2 in this._ownerShip.AttachmentMachines)
					{
						shipAttachmentMachine2.SetIsDisabledForAI(true);
						Agent pilotAgent2 = shipAttachmentMachine2.PilotAgent;
						if (pilotAgent2 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent2.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine2 in this._ownerShip.AttachmentPointMachines)
					{
						shipAttachmentPointMachine2.SetIsDisabledForAI(true);
						Agent pilotAgent3 = shipAttachmentPointMachine2.PilotAgent;
						if (pilotAgent3 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent3.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.EnemyOnShip;
				}
				break;
			case ShipOrder.ShipIndependenceState.Connected:
				if (this._isEnemyOnShip.Value)
				{
					Agent pilotAgent4;
					foreach (ShipAttachmentMachine shipAttachmentMachine3 in this._ownerShip.AttachmentMachines)
					{
						shipAttachmentMachine3.SetIsDisabledForAI(true);
						pilotAgent4 = shipAttachmentMachine3.PilotAgent;
						if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent4.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					foreach (ShipAttachmentPointMachine shipAttachmentPointMachine3 in this._ownerShip.AttachmentPointMachines)
					{
						shipAttachmentPointMachine3.SetIsDisabledForAI(true);
						pilotAgent4 = shipAttachmentPointMachine3.PilotAgent;
						if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
						{
							pilotAgent4.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						}
					}
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(true);
					pilotAgent4 = this._ownerShip.ShipControllerMachine.PilotAgent;
					if (pilotAgent4 != null && this._navalShipsLogic.IsDeploymentMode)
					{
						pilotAgent4.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.EnemyOnShip;
					this.SetChargeOrder(false);
				}
				else if (!flag)
				{
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
					this.SetOarsmenLevel(this._originalOarsmenLevel);
					this._oarLevelOverridden = false;
					this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(false);
				}
				else if (!this._oarLevelOverridden && flag2)
				{
					this._oarLevelOverridden = true;
					this._originalOarsmenLevel = this.OarsmenLevel;
					this.SetOarsmenLevel(0);
				}
				break;
			case ShipOrder.ShipIndependenceState.EnemyOnShip:
				if (!this._isEnemyOnShip.Value)
				{
					if (this._cutLooseOrderActive)
					{
						foreach (ShipAttachmentPointMachine shipAttachmentPointMachine4 in this._ownerShip.AttachmentPointMachines)
						{
							shipAttachmentPointMachine4.SetIsDisabledForAI(false);
						}
					}
					if (this._cutLooseOrderActive || this._boardingTargetShip != null)
					{
						foreach (ShipAttachmentMachine shipAttachmentMachine4 in this._ownerShip.AttachmentMachines)
						{
							shipAttachmentMachine4.SetIsDisabledForAI(false);
						}
					}
					this._shipIndependenceState = ShipOrder.ShipIndependenceState.Connected;
					if (!flag)
					{
						this._shipIndependenceState = ShipOrder.ShipIndependenceState.Independent;
						this.SetOarsmenLevel(this._originalOarsmenLevel);
						this._oarLevelOverridden = false;
						this._ownerShip.ShipControllerMachine.SetIsDisabledForAI(false);
					}
				}
				break;
			}
			switch (this._shipIndependenceState)
			{
			case ShipOrder.ShipIndependenceState.Independent:
				if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && !this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
				{
					this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
				}
				this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
				return;
			case ShipOrder.ShipIndependenceState.Connected:
				if (this._ownerFormation.IsAIControlled)
				{
					if (this._boardingTargetShip != null && MissionShip.AreShipsConnected(this._boardingTargetShip, this._ownerShip) && this._boardingTargetShip.Formation != null && this._ownerShip.SearchShipConnection(null, true, true, true, true))
					{
						if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
						}
						this.SetChargeOrder(false);
						return;
					}
					if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && !this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
					{
						this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
					}
					this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
					return;
				}
				else if (!this._ownerFormation.HasPlayerControlledTroop)
				{
					switch (this.MovementOrderEnum)
					{
					case ShipOrder.ShipMovementOrderEnum.Move:
					case ShipOrder.ShipMovementOrderEnum.Retreat:
					case ShipOrder.ShipMovementOrderEnum.StaticOrderCount:
					case ShipOrder.ShipMovementOrderEnum.Skirmish:
						if (this._boardingTargetShip == null || !MissionShip.AreShipsConnected(this._ownerShip, this._boardingTargetShip) || !this._boardingTargetShip.AnyActiveFormationTroopOnShip)
						{
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
						{
							this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
						}
						this.SetChargeOrder(false);
						return;
					case ShipOrder.ShipMovementOrderEnum.Engage:
						if (!this._autoSelectTargetShip)
						{
							if (MissionShip.AreShipsConnected(this._ownerShip, this.TargetShip) && this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
								{
									this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								}
								this.SetChargeOrder(false);
								return;
							}
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						else
						{
							if (this._ownerShip.SearchShipConnection(null, true, true, true, true))
							{
								if (this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
								{
									this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
								}
								this.SetChargeOrder(false);
								return;
							}
							if (!this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation) && !this._ownerShip.IsShipNavmeshDisabled)
							{
								this._ownerFormation.JoinDetachment(this._ownerShip.ShipPlacementDetachment);
							}
							this._ownerShip.SetPositioningOrdersToRallyPoint(false, false);
							return;
						}
						break;
					default:
						return;
					}
				}
				break;
			case ShipOrder.ShipIndependenceState.EnemyOnShip:
				if ((this._ownerFormation.IsAIControlled || this._ownerFormation.IsAIOwned || !this._ownerFormation.HasPlayerControlledTroop) && this._ownerShip.ShipPlacementDetachment.IsUsedByFormation(this._ownerFormation))
				{
					this._ownerFormation.LeaveDetachment(this._ownerShip.ShipPlacementDetachment);
				}
				this.SetChargeOrder(false);
				break;
			default:
				return;
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00044A34 File Offset: 0x00042C34
		private void OnShipControllerChanged(MissionShip ship)
		{
			if (this._ownerShip == ship)
			{
				this.RefreshOrders();
				if (ship.IsPlayerShip && ship.IsAIControlled)
				{
					this.ManageShipDetachments();
				}
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x00044A5B File Offset: 0x00042C5B
		private void OnShipRemoved(MissionShip ship)
		{
			if (ship != this._ownerShip && this.TargetShip == ship)
			{
				this.TargetShip = null;
			}
			if (this._boardingTargetShip == ship)
			{
				this._boardingTargetShip = null;
			}
		}

		// Token: 0x0400056C RID: 1388
		private const float BoardingDistance = 12f;

		// Token: 0x0400056D RID: 1389
		private const float SkirmishDistance = 60f;

		// Token: 0x0400056E RID: 1390
		private const float TimerDuration = 1f;

		// Token: 0x0400056F RID: 1391
		private const float TargetCorrectionCheckDistance = 2f;

		// Token: 0x04000570 RID: 1392
		private readonly QueryData<bool> _isEnemyOnShip;

		// Token: 0x04000571 RID: 1393
		private readonly QueryData<MissionShip> _closestEnemyShip;

		// Token: 0x04000572 RID: 1394
		private readonly MissionShip _ownerShip;

		// Token: 0x04000573 RID: 1395
		private Vec2 _orderGlobalPosition = Vec2.Invalid;

		// Token: 0x04000574 RID: 1396
		private Vec2 _orderGlobalDirection = Vec2.Forward;

		// Token: 0x04000575 RID: 1397
		private bool _inSkirmishPosition;

		// Token: 0x04000576 RID: 1398
		private MissionShip _targetShip;

		// Token: 0x04000577 RID: 1399
		private MissionShip _engageGivenTargetOrder;

		// Token: 0x04000579 RID: 1401
		private float _offsetDirection;

		// Token: 0x0400057A RID: 1402
		private bool _autoSelectTargetShip;

		// Token: 0x0400057B RID: 1403
		private Vec2 _offsetPosition = Vec2.Zero;

		// Token: 0x0400057C RID: 1404
		private Formation _ownerFormation;

		// Token: 0x0400057E RID: 1406
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x0400057F RID: 1407
		private bool _cutLooseOrderActive;

		// Token: 0x04000580 RID: 1408
		private MissionShip _boardingTargetShip;

		// Token: 0x04000581 RID: 1409
		private ShipOrder.ShipIndependenceState _shipIndependenceState;

		// Token: 0x04000582 RID: 1410
		private RandomTimer _detachmentTickTimer;

		// Token: 0x04000584 RID: 1412
		private bool _oarLevelOverridden;

		// Token: 0x04000585 RID: 1413
		private int _originalOarsmenLevel = 2;

		// Token: 0x04000586 RID: 1414
		private bool _isChargeOrderOverridden;

		// Token: 0x04000587 RID: 1415
		private MBList<IFormationUnit> _availableUnitList;

		// Token: 0x04000588 RID: 1416
		private Vec2 _lastCheckedOrderPosition = Vec2.Invalid;

		// Token: 0x04000589 RID: 1417
		private int _enforceSailUsage;

		// Token: 0x0400058B RID: 1419
		private MissionTimer _orderTimer;

		// Token: 0x0400058C RID: 1420
		private MissionTimer _placementDetachmentTimer;

		// Token: 0x02000208 RID: 520
		public enum ShipMovementOrderEnum
		{
			// Token: 0x04000EE2 RID: 3810
			Stop,
			// Token: 0x04000EE3 RID: 3811
			Move,
			// Token: 0x04000EE4 RID: 3812
			Retreat,
			// Token: 0x04000EE5 RID: 3813
			StaticOrderCount,
			// Token: 0x04000EE6 RID: 3814
			Follow = 3,
			// Token: 0x04000EE7 RID: 3815
			Engage,
			// Token: 0x04000EE8 RID: 3816
			Skirmish
		}

		// Token: 0x02000209 RID: 521
		private enum ShipIndependenceState
		{
			// Token: 0x04000EEA RID: 3818
			Independent,
			// Token: 0x04000EEB RID: 3819
			Connected,
			// Token: 0x04000EEC RID: 3820
			EnemyOnShip
		}

		// Token: 0x0200020A RID: 522
		private enum ShipDetachmentPriority
		{
			// Token: 0x04000EEE RID: 3822
			PlacementDetachment = 1,
			// Token: 0x04000EEF RID: 3823
			Oar,
			// Token: 0x04000EF0 RID: 3824
			ControllerMachine,
			// Token: 0x04000EF1 RID: 3825
			SiegeWeapon,
			// Token: 0x04000EF2 RID: 3826
			ConnectionMachine
		}
	}
}

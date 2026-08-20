using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using NavalDLC.Missions.AI.Behaviors;
using NavalDLC.Missions.AI.TeamAI;
using NavalDLC.Missions.NavalPhysics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.MissionLogics
{
	// Token: 0x020000D7 RID: 215
	public class NavalShipsLogic : MissionLogic, IVehicleHandler, IMissionBehavior
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x0600105C RID: 4188 RVA: 0x0007C144 File Offset: 0x0007A344
		// (remove) Token: 0x0600105D RID: 4189 RVA: 0x0007C17C File Offset: 0x0007A37C
		public event Action<MissionShip> ShipSpawnedEvent;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600105E RID: 4190 RVA: 0x0007C1B4 File Offset: 0x0007A3B4
		// (remove) Token: 0x0600105F RID: 4191 RVA: 0x0007C1EC File Offset: 0x0007A3EC
		public event Action<MissionShip, Formation> BeforeShipTransferredToFormationEvent;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001060 RID: 4192 RVA: 0x0007C224 File Offset: 0x0007A424
		// (remove) Token: 0x06001061 RID: 4193 RVA: 0x0007C25C File Offset: 0x0007A45C
		public event Action<MissionShip, Formation> ShipTransferredToFormationEvent;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001062 RID: 4194 RVA: 0x0007C294 File Offset: 0x0007A494
		// (remove) Token: 0x06001063 RID: 4195 RVA: 0x0007C2CC File Offset: 0x0007A4CC
		public event Action<MissionShip, Team, Formation> BeforeShipTransferredToTeamEvent;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06001064 RID: 4196 RVA: 0x0007C304 File Offset: 0x0007A504
		// (remove) Token: 0x06001065 RID: 4197 RVA: 0x0007C33C File Offset: 0x0007A53C
		public event Action<MissionShip, Team, Formation> ShipTransferredToTeamEvent;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06001066 RID: 4198 RVA: 0x0007C374 File Offset: 0x0007A574
		// (remove) Token: 0x06001067 RID: 4199 RVA: 0x0007C3AC File Offset: 0x0007A5AC
		public event Action<MissionShip, MissionShip, Formation, Formation> ShipCapturedEvent;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001068 RID: 4200 RVA: 0x0007C3E4 File Offset: 0x0007A5E4
		// (remove) Token: 0x06001069 RID: 4201 RVA: 0x0007C41C File Offset: 0x0007A61C
		public event Action<MissionShip> ShipSunkEvent;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600106A RID: 4202 RVA: 0x0007C454 File Offset: 0x0007A654
		// (remove) Token: 0x0600106B RID: 4203 RVA: 0x0007C48C File Offset: 0x0007A68C
		public event Action<ShipAttachmentMachine, ShipAttachmentPointMachine> ShipAttachmentBrokenEvent;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600106C RID: 4204 RVA: 0x0007C4C4 File Offset: 0x0007A6C4
		// (remove) Token: 0x0600106D RID: 4205 RVA: 0x0007C4FC File Offset: 0x0007A6FC
		public event Action<MissionShip, MatrixFrame, MatrixFrame> ShipTeleportedEvent;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600106E RID: 4206 RVA: 0x0007C534 File Offset: 0x0007A734
		// (remove) Token: 0x0600106F RID: 4207 RVA: 0x0007C56C File Offset: 0x0007A76C
		public event Action<MissionShip> BeforeShipRemovedEvent;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06001070 RID: 4208 RVA: 0x0007C5A4 File Offset: 0x0007A7A4
		// (remove) Token: 0x06001071 RID: 4209 RVA: 0x0007C5DC File Offset: 0x0007A7DC
		public event Action<MissionShip> ShipRemovedEvent;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06001072 RID: 4210 RVA: 0x0007C614 File Offset: 0x0007A814
		// (remove) Token: 0x06001073 RID: 4211 RVA: 0x0007C64C File Offset: 0x0007A84C
		public event Action<MissionShip> ShipControllerChanged;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06001074 RID: 4212 RVA: 0x0007C684 File Offset: 0x0007A884
		// (remove) Token: 0x06001075 RID: 4213 RVA: 0x0007C6BC File Offset: 0x0007A8BC
		public event Action<MissionShip, MissionShip, float, bool, CapsuleData, int> ShipRammingEvent;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06001076 RID: 4214 RVA: 0x0007C6F4 File Offset: 0x0007A8F4
		// (remove) Token: 0x06001077 RID: 4215 RVA: 0x0007C72C File Offset: 0x0007A92C
		public event Action<MissionShip, MissionShip> ShipsConnectedEvent;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06001078 RID: 4216 RVA: 0x0007C764 File Offset: 0x0007A964
		// (remove) Token: 0x06001079 RID: 4217 RVA: 0x0007C79C File Offset: 0x0007A99C
		public event Action<MissionShip, WeakGameEntity, BodyFlags, Vec3, Vec3, bool> ShipCollisionEvent;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600107A RID: 4218 RVA: 0x0007C7D4 File Offset: 0x0007A9D4
		// (remove) Token: 0x0600107B RID: 4219 RVA: 0x0007C80C File Offset: 0x0007AA0C
		public event Action<MissionShip, MissionShip> ShipHookThrowEvent;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x0600107C RID: 4220 RVA: 0x0007C844 File Offset: 0x0007AA44
		// (remove) Token: 0x0600107D RID: 4221 RVA: 0x0007C87C File Offset: 0x0007AA7C
		public event Action MissionEndEvent;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600107E RID: 4222 RVA: 0x0007C8B4 File Offset: 0x0007AAB4
		// (remove) Token: 0x0600107F RID: 4223 RVA: 0x0007C8EC File Offset: 0x0007AAEC
		public event Action<MissionShip, Agent, int, Vec3, Vec3, MissionWeapon, int> ShipHitEvent;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x06001080 RID: 4224 RVA: 0x0007C924 File Offset: 0x0007AB24
		// (remove) Token: 0x06001081 RID: 4225 RVA: 0x0007C95C File Offset: 0x0007AB5C
		public event Action<MissionShip> ShipBurnedEvent;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001082 RID: 4226 RVA: 0x0007C994 File Offset: 0x0007AB94
		// (remove) Token: 0x06001083 RID: 4227 RVA: 0x0007C9CC File Offset: 0x0007ABCC
		public event Action<MissionShip> ShipPreparedForAbandonmentEvent;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001084 RID: 4228 RVA: 0x0007CA04 File Offset: 0x0007AC04
		// (remove) Token: 0x06001085 RID: 4229 RVA: 0x0007CA3C File Offset: 0x0007AC3C
		public event Action<MissionShip> SailsDeadEvent;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001086 RID: 4230 RVA: 0x0007CA74 File Offset: 0x0007AC74
		// (remove) Token: 0x06001087 RID: 4231 RVA: 0x0007CAAC File Offset: 0x0007ACAC
		public event Action<MissionShip> ShipLowHealthEvent;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06001088 RID: 4232 RVA: 0x0007CAE4 File Offset: 0x0007ACE4
		// (remove) Token: 0x06001089 RID: 4233 RVA: 0x0007CB1C File Offset: 0x0007AD1C
		public event Action<MissionShip, MissionShip, float, float> ShipAboutToBeRammedEvent;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x0600108A RID: 4234 RVA: 0x0007CB54 File Offset: 0x0007AD54
		// (remove) Token: 0x0600108B RID: 4235 RVA: 0x0007CB8C File Offset: 0x0007AD8C
		public event Action<MissionShip, MissionShip> ShipAttachmentLostEvent;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600108C RID: 4236 RVA: 0x0007CBC4 File Offset: 0x0007ADC4
		// (remove) Token: 0x0600108D RID: 4237 RVA: 0x0007CBFC File Offset: 0x0007ADFC
		public event Action<MissionShip, MissionShip> BridgeConnectedEvent;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600108E RID: 4238 RVA: 0x0007CC34 File Offset: 0x0007AE34
		// (remove) Token: 0x0600108F RID: 4239 RVA: 0x0007CC6C File Offset: 0x0007AE6C
		public event Action<MissionShip> CutLooseOrderEvent;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001090 RID: 4240 RVA: 0x0007CCA4 File Offset: 0x0007AEA4
		// (remove) Token: 0x06001091 RID: 4241 RVA: 0x0007CCDC File Offset: 0x0007AEDC
		public event Action<MissionShip, MissionShip> BoardingOrderEvent;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001092 RID: 4242 RVA: 0x0007CD14 File Offset: 0x0007AF14
		// (remove) Token: 0x06001093 RID: 4243 RVA: 0x0007CD4C File Offset: 0x0007AF4C
		public event Action<Mission.Missile> AddShipSiegeEngineMissileEvent;

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0007CD81 File Offset: 0x0007AF81
		// (set) Token: 0x06001095 RID: 4245 RVA: 0x0007CD89 File Offset: 0x0007AF89
		public MissionShip PlayerControlledShip { get; private set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06001096 RID: 4246 RVA: 0x0007CD92 File Offset: 0x0007AF92
		// (set) Token: 0x06001097 RID: 4247 RVA: 0x0007CD9A File Offset: 0x0007AF9A
		public bool SeaPathfindingEnabled { get; private set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001098 RID: 4248 RVA: 0x0007CDA3 File Offset: 0x0007AFA3
		// (set) Token: 0x06001099 RID: 4249 RVA: 0x0007CDAB File Offset: 0x0007AFAB
		public bool IsTeleportingShips { get; private set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600109A RID: 4250 RVA: 0x0007CDB4 File Offset: 0x0007AFB4
		// (set) Token: 0x0600109B RID: 4251 RVA: 0x0007CDBC File Offset: 0x0007AFBC
		public bool IsMissionEnding { get; private set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600109C RID: 4252 RVA: 0x0007CDC5 File Offset: 0x0007AFC5
		// (set) Token: 0x0600109D RID: 4253 RVA: 0x0007CDCD File Offset: 0x0007AFCD
		public bool IsDeploymentMode { get; private set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600109E RID: 4254 RVA: 0x0007CDD6 File Offset: 0x0007AFD6
		public MBReadOnlyList<MissionShip> AllShips
		{
			get
			{
				return this._allShips;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0007CDDE File Offset: 0x0007AFDE
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0007CDE6 File Offset: 0x0007AFE6
		public bool CanHaveConnectionCooldown { get; private set; } = true;

		// Token: 0x060010A1 RID: 4257 RVA: 0x0007CDF0 File Offset: 0x0007AFF0
		public NavalShipsLogic()
		{
			this._shipIndexGenerator = 0;
			this._allShips = new MBList<MissionShip>();
			this._tmpCollisionFreeFrameSearchQueue = new PriorityQueue<int, ValueTuple<int, Vec2i>>();
			this._removedShipsPool = new MBList<MissionShip>();
			this._shipAssignments = new ShipAssignment[3, 11];
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					this._shipAssignments[i, j] = ShipAssignment.Create((TeamSideEnum)i, (FormationClass)j, null);
				}
			}
			int num = 3;
			this._teamDeploymentLimits = new NavalShipDeploymentLimit[num];
			for (int k = 0; k < num; k++)
			{
				this._teamDeploymentLimits[k] = NavalShipDeploymentLimit.Invalid();
			}
			this._shipSiegeEngineMissileDictionary = new Dictionary<int, Mission.Missile>();
			this._missileHittingSailDictionary = new Dictionary<int, float>();
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0007CEAF File Offset: 0x0007B0AF
		public bool IsMissileFromShipSiegeEngine(int missileIndex)
		{
			return this._shipSiegeEngineMissileDictionary.ContainsKey(missileIndex);
		}

		// Token: 0x060010A3 RID: 4259 RVA: 0x0007CEBD File Offset: 0x0007B0BD
		public void AddShipSiegeEngineMissile(Mission.Missile missile)
		{
			if (!this._shipSiegeEngineMissileDictionary.ContainsKey(missile.Index))
			{
				this._shipSiegeEngineMissileDictionary.Add(missile.Index, missile);
				Action<Mission.Missile> addShipSiegeEngineMissileEvent = this.AddShipSiegeEngineMissileEvent;
				if (addShipSiegeEngineMissileEvent == null)
				{
					return;
				}
				addShipSiegeEngineMissileEvent(missile);
			}
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0007CEF8 File Offset: 0x0007B0F8
		private void AddMissileHittingSail(Mission.Missile missile)
		{
			if (!this._missileHittingSailDictionary.ContainsKey(missile.Index))
			{
				this._missileHittingSailDictionary.Add(missile.Index, missile.GetVelocity().Length);
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x0007CF38 File Offset: 0x0007B138
		public float GetMissileVelocityLengthOnFirstSailHit(int missileIndex)
		{
			float result;
			if (this._missileHittingSailDictionary.TryGetValue(missileIndex, out result))
			{
				return result;
			}
			return -1f;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x0007CF5C File Offset: 0x0007B15C
		public override void OnMissileRemoved(int MissileIndex)
		{
			base.OnMissileRemoved(MissileIndex);
			if (this._shipSiegeEngineMissileDictionary.ContainsKey(MissileIndex))
			{
				this._shipSiegeEngineMissileDictionary.Remove(MissileIndex);
				return;
			}
			if (this._missileHittingSailDictionary.ContainsKey(MissileIndex))
			{
				this._missileHittingSailDictionary.Remove(MissileIndex);
			}
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x0007CF9C File Offset: 0x0007B19C
		public override void OnDeploymentFinished()
		{
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x0007CF9E File Offset: 0x0007B19E
		public override void OnBehaviorInitialize()
		{
			Mission.Current.OnMissileRemovedEvent += this.OnMissileRemoved;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x0007CFB8 File Offset: 0x0007B1B8
		public override void AfterStart()
		{
			base.AfterStart();
			MissionShipFactory.ResetShipUniqueBitwiseIDNext();
			this.SeaPathfindingEnabled = ((base.Mission.IsNavalBattle || base.Mission.IsNavalRaidBattle) && base.Mission.Scene.SetAbilityOfFacesWithId(1, false) > 0);
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x0007D008 File Offset: 0x0007B208
		public override void OnMissionTick(float dt)
		{
			foreach (Mission.Missile missile in base.Mission.MissilesList)
			{
				MissionWeapon weapon = missile.Weapon;
				WeaponComponentData currentUsageItem = weapon.CurrentUsageItem;
				if (currentUsageItem != null && currentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.Burning))
				{
					Vec3 oldPosition = missile.GetOldPosition();
					Vec3 position = missile.GetPosition();
					foreach (MissionShip missionShip in this.AllShips)
					{
						MissionShip missionShip2 = missionShip;
						Agent shooterAgent = missile.ShooterAgent;
						Mission.Missile missile2 = missile;
						weapon = missile.Weapon;
						MissionSail missionSail = missionShip2.CheckHitSails(shooterAgent, missile2, oldPosition, position, weapon);
						if (missionSail != null)
						{
							this.HandleSailsHit(missionShip, missionSail, missile.ShooterAgent, missile, missile.Weapon);
							missile.PassThroughEntity(missionSail.SailEntity);
						}
					}
				}
			}
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x0007D120 File Offset: 0x0007B320
		protected override void OnEndMission()
		{
			base.OnEndMission();
			this.IsMissionEnding = true;
			Action missionEndEvent = this.MissionEndEvent;
			if (missionEndEvent != null)
			{
				missionEndEvent();
			}
			foreach (MissionShip ship in this._allShips.ToList<MissionShip>())
			{
				this.RemoveShip(ship);
			}
			this.SetDeploymentMode(false);
			Mission.Current.OnMissileRemovedEvent -= this.OnMissileRemoved;
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0007D1B4 File Offset: 0x0007B3B4
		public void OnShipControllerChanged(MissionShip ship)
		{
			if (ship.IsPlayerControlled && this.PlayerControlledShip != ship)
			{
				this.PlayerControlledShip = ship;
			}
			else if (!ship.IsPlayerControlled && this.PlayerControlledShip == ship)
			{
				this.PlayerControlledShip = null;
			}
			Action<MissionShip> shipControllerChanged = this.ShipControllerChanged;
			if (shipControllerChanged == null)
			{
				return;
			}
			shipControllerChanged(ship);
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0007D204 File Offset: 0x0007B404
		public void OnShipSunk(MissionShip ship)
		{
			Action<MissionShip> shipSunkEvent = this.ShipSunkEvent;
			if (shipSunkEvent == null)
			{
				return;
			}
			shipSunkEvent(ship);
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0007D217 File Offset: 0x0007B417
		public void OnAttachmentBroken(ShipAttachmentMachine attachmentMachine, ShipAttachmentPointMachine attachmentPointMachine)
		{
			Action<ShipAttachmentMachine, ShipAttachmentPointMachine> shipAttachmentBrokenEvent = this.ShipAttachmentBrokenEvent;
			if (shipAttachmentBrokenEvent == null)
			{
				return;
			}
			shipAttachmentBrokenEvent(attachmentMachine, attachmentPointMachine);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0007D22B File Offset: 0x0007B42B
		public void OnShipCollision(MissionShip ship, WeakGameEntity targetEntity, BodyFlags bodyFlags, Vec3 averageContactPoint, Vec3 totalImpulseOnShip, bool isFirstImpact)
		{
			Action<MissionShip, WeakGameEntity, BodyFlags, Vec3, Vec3, bool> shipCollisionEvent = this.ShipCollisionEvent;
			if (shipCollisionEvent == null)
			{
				return;
			}
			shipCollisionEvent(ship, targetEntity, bodyFlags, averageContactPoint, totalImpulseOnShip, isFirstImpact);
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0007D246 File Offset: 0x0007B446
		public void OnShipRamming(MissionShip rammingShip, MissionShip rammedShip, float damagePercent, bool isFirstImpact, CapsuleData capsuleData, int ramQuality)
		{
			Action<MissionShip, MissionShip, float, bool, CapsuleData, int> shipRammingEvent = this.ShipRammingEvent;
			if (shipRammingEvent == null)
			{
				return;
			}
			shipRammingEvent(rammingShip, rammedShip, damagePercent, isFirstImpact, capsuleData, ramQuality);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0007D261 File Offset: 0x0007B461
		public void OnShipsConnected(MissionShip ownerShip, MissionShip targetShip)
		{
			Action<MissionShip, MissionShip> shipsConnectedEvent = this.ShipsConnectedEvent;
			if (shipsConnectedEvent == null)
			{
				return;
			}
			shipsConnectedEvent(ownerShip, targetShip);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0007D275 File Offset: 0x0007B475
		public void OnSuccessfulHookThrow(MissionShip hookingShip, MissionShip hookedShip)
		{
			Action<MissionShip, MissionShip> shipHookThrowEvent = this.ShipHookThrowEvent;
			if (shipHookThrowEvent == null)
			{
				return;
			}
			shipHookThrowEvent(hookingShip, hookedShip);
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0007D289 File Offset: 0x0007B489
		public void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, in MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex)
		{
			Action<MissionShip, Agent, int, Vec3, Vec3, MissionWeapon, int> shipHitEvent = this.ShipHitEvent;
			if (shipHitEvent == null)
			{
				return;
			}
			shipHitEvent(ship, attackerAgent, damage, impactPosition, impactDirection, weapon, affectorWeaponSlotOrMissileIndex);
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0007D2AB File Offset: 0x0007B4AB
		public void OnShipPreparedForAbandonment(MissionShip ship)
		{
			Action<MissionShip> shipPreparedForAbandonmentEvent = this.ShipPreparedForAbandonmentEvent;
			if (shipPreparedForAbandonmentEvent == null)
			{
				return;
			}
			shipPreparedForAbandonmentEvent(ship);
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0007D2BE File Offset: 0x0007B4BE
		public void OnShipBurned(MissionShip ship)
		{
			Action<MissionShip> shipBurnedEvent = this.ShipBurnedEvent;
			if (shipBurnedEvent == null)
			{
				return;
			}
			shipBurnedEvent(ship);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0007D2D1 File Offset: 0x0007B4D1
		public void OnShipAttachmentLost(MissionShip hookingShip, MissionShip hookedShip)
		{
			Action<MissionShip, MissionShip> shipAttachmentLostEvent = this.ShipAttachmentLostEvent;
			if (shipAttachmentLostEvent == null)
			{
				return;
			}
			shipAttachmentLostEvent(hookingShip, hookedShip);
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0007D2E5 File Offset: 0x0007B4E5
		public void OnSailsDead(MissionShip ship)
		{
			Action<MissionShip> sailsDeadEvent = this.SailsDeadEvent;
			if (sailsDeadEvent == null)
			{
				return;
			}
			sailsDeadEvent(ship);
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0007D2F8 File Offset: 0x0007B4F8
		public void OnShipLowHealth(MissionShip ship)
		{
			Action<MissionShip> shipLowHealthEvent = this.ShipLowHealthEvent;
			if (shipLowHealthEvent == null)
			{
				return;
			}
			shipLowHealthEvent(ship);
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0007D30B File Offset: 0x0007B50B
		public void OnShipAboutToBeRammed(MissionShip rammingShip, MissionShip rammedShip, float distance, float speedInRamDirection)
		{
			Action<MissionShip, MissionShip, float, float> shipAboutToBeRammedEvent = this.ShipAboutToBeRammedEvent;
			if (shipAboutToBeRammedEvent == null)
			{
				return;
			}
			shipAboutToBeRammedEvent(rammingShip, rammedShip, distance, speedInRamDirection);
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0007D322 File Offset: 0x0007B522
		public void OnCutLooseOrder(MissionShip ship)
		{
			Action<MissionShip> cutLooseOrderEvent = this.CutLooseOrderEvent;
			if (cutLooseOrderEvent == null)
			{
				return;
			}
			cutLooseOrderEvent(ship);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0007D335 File Offset: 0x0007B535
		public void OnBoardingOrder(MissionShip boardingShip, MissionShip boardedShip)
		{
			Action<MissionShip, MissionShip> boardingOrderEvent = this.BoardingOrderEvent;
			if (boardingOrderEvent == null)
			{
				return;
			}
			boardingOrderEvent(boardingShip, boardedShip);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0007D349 File Offset: 0x0007B549
		public void OnBridgeConnected(MissionShip sourceShip, MissionShip targetShip)
		{
			Action<MissionShip, MissionShip> bridgeConnectedEvent = this.BridgeConnectedEvent;
			if (bridgeConnectedEvent == null)
			{
				return;
			}
			bridgeConnectedEvent(sourceShip, targetShip);
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0007D360 File Offset: 0x0007B560
		public void SetDeploymentMode(bool value)
		{
			if (value != this.IsDeploymentMode)
			{
				this.IsDeploymentMode = value;
				if (!value)
				{
					foreach (MissionShip missionShip in this._removedShipsPool)
					{
						base.Mission.Scene.RemoveEntity(missionShip.GameEntity, 121);
					}
					this._removedShipsPool.Clear();
				}
			}
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0007D3E4 File Offset: 0x0007B5E4
		public int GetNumTeamShips(TeamSideEnum teamSide)
		{
			int num = 0;
			for (int i = 0; i < 11; i++)
			{
				if (this._shipAssignments[(int)teamSide, i].HasMissionShip)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0007D419 File Offset: 0x0007B619
		public bool GetShip(Formation formation, out MissionShip ship)
		{
			return this.GetShip(formation.Team.TeamSide, formation.FormationIndex, out ship);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0007D434 File Offset: 0x0007B634
		public bool GetShip(TeamSideEnum teamSide, FormationClass formationIndex, out MissionShip ship)
		{
			ShipAssignment shipAssignment = this.GetShipAssignment(teamSide, formationIndex);
			if (shipAssignment.HasMissionShip)
			{
				ship = shipAssignment.MissionShip;
				return true;
			}
			ship = null;
			return false;
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0007D460 File Offset: 0x0007B660
		public void FillTeamShips(TeamSideEnum teamSide, MBList<MissionShip> teamShips)
		{
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[(int)teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					teamShips.Add(shipAssignment.MissionShip);
				}
			}
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0007D49C File Offset: 0x0007B69C
		public ShipAssignment GetShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex)
		{
			return this._shipAssignments[(int)teamSide, (int)formationIndex];
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0007D4AC File Offset: 0x0007B6AC
		public bool GetShipAssignmentWithShipIndex(int shipIndex, out ShipAssignment shipAssignment)
		{
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment2 = shipAssignments[i, j];
					if (shipAssignment2.HasMissionShip && shipAssignment2.MissionShip.Index == shipIndex)
					{
						shipAssignment = shipAssignment2;
						return true;
					}
				}
			}
			shipAssignment = null;
			return false;
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0007D528 File Offset: 0x0007B728
		public int GetCountOfSetShipAssignments(TeamSideEnum teamSide)
		{
			int num = 0;
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment = shipAssignments[i, j];
					if (shipAssignment.TeamSide == teamSide && shipAssignment.IsSet)
					{
						num++;
					}
				}
			}
			return num;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0007D5A0 File Offset: 0x0007B7A0
		public bool GetShipWithShipIndex(int shipIndex, out MissionShip missionShip)
		{
			ShipAssignment shipAssignment;
			if (this.GetShipAssignmentWithShipIndex(shipIndex, out shipAssignment))
			{
				missionShip = shipAssignment.MissionShip;
				return true;
			}
			missionShip = null;
			return false;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0007D5C8 File Offset: 0x0007B7C8
		internal MissionShip GetConnectedTeamShip(TeamSideEnum teamSide, ulong shipUniqueBitwiseID)
		{
			MissionShip result = null;
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[(int)teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					MissionShip missionShip = shipAssignment.MissionShip;
					if ((missionShip.ShipIslandCombinedID & shipUniqueBitwiseID) != 0UL)
					{
						if (missionShip.ShipUniqueBitwiseID == shipUniqueBitwiseID)
						{
							return missionShip;
						}
						result = missionShip;
					}
				}
			}
			return result;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0007D61C File Offset: 0x0007B81C
		internal MissionShip GetNearestTeamShip(TeamSideEnum teamSide, in Vec3 position, float maxDistance = 3.4028235E+38f, Func<MissionShip, bool> shipFilter = null)
		{
			MissionShip result = null;
			float num = maxDistance;
			for (int i = 0; i < 11; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[(int)teamSide, i];
				if (shipAssignment.HasMissionShip)
				{
					MissionShip missionShip = shipAssignment.MissionShip;
					if (shipFilter == null || shipFilter(missionShip))
					{
						float num2 = missionShip.GlobalFrame.origin.DistanceSquared(position);
						if (num2 <= num)
						{
							num = num2;
							result = missionShip;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0007D690 File Offset: 0x0007B890
		public void FillClosestShips(in MatrixFrame shipEntityGlobalFrame, float distanceLimit, [TupleElementNames(new string[]
		{
			"ship",
			"shipSide"
		})] MBList<ValueTuple<MissionShip, OarSidePhaseController.OarSide>> closestShips, MissionShip ignoreShip = null)
		{
			foreach (MissionShip missionShip in this._allShips)
			{
				if (missionShip != null && missionShip != ignoreShip)
				{
					BoundingBox physicsBoundingBoxWithChildren = missionShip.Physics.PhysicsBoundingBoxWithChildren;
					Vec2 v = Vec2.Abs(physicsBoundingBoxWithChildren.max.AsVec2);
					physicsBoundingBoxWithChildren = missionShip.Physics.PhysicsBoundingBoxWithChildren;
					float num = distanceLimit + Vec2.Max(v, Vec2.Abs(physicsBoundingBoxWithChildren.min.AsVec2)).Length;
					Vec3 origin = missionShip.GameEntity.GetBodyWorldTransform().origin;
					Vec3 origin2 = shipEntityGlobalFrame.origin;
					if (origin2.DistanceSquared(origin) <= num * num)
					{
						Vec3 vb = origin - shipEntityGlobalFrame.origin;
						OarSidePhaseController.OarSide item = (Vec3.CrossProduct(shipEntityGlobalFrame.rotation.f, vb).z >= 0f) ? OarSidePhaseController.OarSide.Left : OarSidePhaseController.OarSide.Right;
						closestShips.Add(new ValueTuple<MissionShip, OarSidePhaseController.OarSide>(missionShip, item));
					}
				}
			}
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0007D7AC File Offset: 0x0007B9AC
		public MatrixFrame GetMeanFrameOfTeamShips(TeamSideEnum teamSide)
		{
			Vec3 v = Vec3.Zero;
			Vec3 vec = Vec3.Forward;
			int num = 0;
			ShipAssignment[,] shipAssignments = this._shipAssignments;
			int upperBound = shipAssignments.GetUpperBound(0);
			int upperBound2 = shipAssignments.GetUpperBound(1);
			for (int i = shipAssignments.GetLowerBound(0); i <= upperBound; i++)
			{
				for (int j = shipAssignments.GetLowerBound(1); j <= upperBound2; j++)
				{
					ShipAssignment shipAssignment = shipAssignments[i, j];
					if (shipAssignment.HasMissionShip && shipAssignment.TeamSide == teamSide)
					{
						MatrixFrame globalFrame = shipAssignment.MissionShip.GlobalFrame;
						v += globalFrame.origin;
						float percent = 1f / ((float)num + 1f);
						vec = Vec3.Slerp(vec, globalFrame.rotation.f, percent);
						num++;
					}
				}
			}
			Mat3 identity = Mat3.Identity;
			identity.f = vec;
			identity.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			return new MatrixFrame(ref identity, ref v);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0007D89C File Offset: 0x0007BA9C
		public bool GetCollisionFreeShipFrame(in MatrixFrame shipFrame, in Vec2 shipDimensions, out MatrixFrame collisionFreeFrame, bool checkBoundaries = true, NavalShipsLogic.NavalBoundaryCheckType boundaryToCheck = NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, Team team = null, float searchCellWidth = 10f, int searchCellDistance = 10, float clearanceMargin = 1f, int ignoreShipIndex = -1)
		{
			Vec3 vec = shipFrame.rotation.f;
			Vec2 vec2 = vec.AsVec2.Normalized();
			vec = shipFrame.origin;
			Vec2 asVec = vec.AsVec2;
			searchCellWidth = MathF.Max(1f, searchCellWidth);
			searchCellDistance = MathF.Max(0, searchCellDistance);
			clearanceMargin = MathF.Max(0f, clearanceMargin);
			this._tmpCollisionFreeFrameSearchQueue.Clear();
			this._tmpCollisionFreeFrameSearchQueue.Enqueue(0, new ValueTuple<int, Vec2i>(0, Vec2i.Zero));
			Oriented2DArea oriented2DArea = new Oriented2DArea(ref Vec2.Zero, ref vec2, ref shipDimensions);
			bool flag2;
			do
			{
				ValueTuple<int, Vec2i> value = this._tmpCollisionFreeFrameSearchQueue.Dequeue().Value;
				Vec2i item = value.Item2;
				Vec2 vec3 = asVec + oriented2DArea.GlobalForward.RightVec() * searchCellWidth * (float)item.X + oriented2DArea.GlobalForward * searchCellWidth * (float)item.Y;
				oriented2DArea.SetGlobalCenter(vec3);
				bool flag = !checkBoundaries || NavalShipsLogic.IsPositionInsideBoundaries(vec3, boundaryToCheck, team);
				flag2 = (flag && this.IsAreaFreeOfShipCollision(oriented2DArea, clearanceMargin, ignoreShipIndex));
				if (!flag2 && value.Item1 < searchCellDistance)
				{
					int num = value.Item1 + 1;
					int priority = num + (flag ? 0 : searchCellDistance);
					if (item.X <= 0)
					{
						this._tmpCollisionFreeFrameSearchQueue.Enqueue(priority, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X - 1, item.Y)));
					}
					if (item.X >= 0)
					{
						this._tmpCollisionFreeFrameSearchQueue.Enqueue(priority, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X + 1, item.Y)));
					}
					if (item.X == 0)
					{
						if (item.Y >= 0)
						{
							this._tmpCollisionFreeFrameSearchQueue.Enqueue(priority, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X, item.Y + 1)));
						}
						if (item.Y <= 0)
						{
							this._tmpCollisionFreeFrameSearchQueue.Enqueue(priority, new ValueTuple<int, Vec2i>(num, new Vec2i(item.X, item.Y - 1)));
						}
					}
				}
			}
			while (!this._tmpCollisionFreeFrameSearchQueue.IsEmpty<KeyValuePair<int, ValueTuple<int, Vec2i>>>() && !flag2);
			collisionFreeFrame = MatrixFrame.Identity;
			if (flag2)
			{
				Vec3 origin = oriented2DArea.GlobalCenter.ToVec3(0f);
				origin.z = base.Mission.Scene.GetWaterLevelAtPosition(oriented2DArea.GlobalCenter, true, false);
				collisionFreeFrame.origin = origin;
				collisionFreeFrame.rotation.f = vec2.ToVec3(0f);
				collisionFreeFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
			}
			return flag2;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0007DB50 File Offset: 0x0007BD50
		public bool IsShipFrameCollisionFree(in MatrixFrame frame, in Vec2 localDimensions, bool checkBoundaries = true, NavalShipsLogic.NavalBoundaryCheckType boundaryToCheck = NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, Team team = null, float clearanceMargin = 1f, int ignoreShipIndex = -1)
		{
			Vec3 vec = frame.origin;
			Vec2 asVec = vec.AsVec2;
			vec = frame.rotation.f;
			Vec2 vec2 = vec.AsVec2.Normalized();
			Oriented2DArea oriented2DArea = new Oriented2DArea(ref asVec, ref vec2, ref localDimensions);
			return (!checkBoundaries || NavalShipsLogic.IsPositionInsideBoundaries(asVec, boundaryToCheck, team)) && this.IsAreaFreeOfShipCollision(oriented2DArea, clearanceMargin, ignoreShipIndex);
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0007DBB8 File Offset: 0x0007BDB8
		public float ComputeSpawnPathDeploymentOffset(Path path)
		{
			int num = 0;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					if (this._shipAssignments[i, j].IsSet)
					{
						num++;
					}
				}
			}
			float num2 = 400f;
			if (num > 2)
			{
				int num3 = 14;
				float x = (float)Math.Min(num - 2, num3) / (float)num3;
				num2 += 460f * MathF.Pow(x, 0.6f);
			}
			num2 = MathF.Min(path.GetTotalLength(), num2);
			return -num2 / 2f + 1f;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0007DC48 File Offset: 0x0007BE48
		public bool FindAssignmentOfShipOrigin(IShipOrigin shipOrigin, out ShipAssignment shipAssignment)
		{
			shipAssignment = null;
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					ShipAssignment shipAssignment2 = this._shipAssignments[i, j];
					if (shipAssignment2.HasMissionShip && shipAssignment2.MissionShip.ShipOrigin == shipOrigin)
					{
						shipAssignment = shipAssignment2;
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0007DC9B File Offset: 0x0007BE9B
		public void SetTeleportShips(bool value)
		{
			this.IsTeleportingShips = value;
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0007DCA4 File Offset: 0x0007BEA4
		public void TeleportShip(MissionShip ship, MatrixFrame targetFrame, bool checkFreeArea, bool anchorShip = false, bool snapToWater = true)
		{
			MatrixFrame globalFrame = ship.GameEntity.GetGlobalFrame();
			this.TeleportShipAux(ship, ref targetFrame, checkFreeArea, anchorShip, snapToWater);
			Action<MissionShip, MatrixFrame, MatrixFrame> shipTeleportedEvent = this.ShipTeleportedEvent;
			if (shipTeleportedEvent == null)
			{
				return;
			}
			shipTeleportedEvent(ship, globalFrame, targetFrame);
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0007DCE4 File Offset: 0x0007BEE4
		public bool IsAreaFreeOfShipCollision(in Oriented2DArea area, float clearanceMargin = 1f, int ignoreShipIndex = -1)
		{
			foreach (MissionShip missionShip in this._allShips)
			{
				if (missionShip.Index != ignoreShipIndex && missionShip.Physics.NavalSinkingState != NavalPhysics.SinkingState.Sunk)
				{
					Oriented2DArea globalMaximal2DArea = missionShip.Physics.GetGlobalMaximal2DArea();
					Oriented2DArea oriented2DArea = area;
					if (oriented2DArea.Overlaps(globalMaximal2DArea, clearanceMargin))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0007DD70 File Offset: 0x0007BF70
		public bool IsAShipAssignedToFormation(Formation formation)
		{
			return this.GetShipAssignment(formation.Team.TeamSide, formation.FormationIndex).HasMissionShip;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0007DD90 File Offset: 0x0007BF90
		public bool IsShipAssignedToFormation(MissionShip ship, Formation formation)
		{
			ShipAssignment shipAssignment = this.GetShipAssignment(formation.Team.TeamSide, formation.FormationIndex);
			return shipAssignment.HasMissionShip && shipAssignment.MissionShip == ship;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0007DDC8 File Offset: 0x0007BFC8
		public void ClearShipAssignments()
		{
			for (int i = 0; i < 3; i++)
			{
				for (int j = 0; j < 11; j++)
				{
					TeamSideEnum teamSide = (TeamSideEnum)i;
					this.ClearShipAssignment(teamSide, j);
				}
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0007DDF8 File Offset: 0x0007BFF8
		public ShipAssignment SetShipAssignment(TeamSideEnum teamSide, FormationClass formationIndex, IShipOrigin shipOrigin)
		{
			ShipAssignment shipAssignment = this._shipAssignments[(int)teamSide, (int)formationIndex];
			shipAssignment.Set(shipOrigin);
			return shipAssignment;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0007DE10 File Offset: 0x0007C010
		public MissionShip SpawnShip(IShipOrigin shipOrigin, in MatrixFrame shipFrame, Team team, Formation formation = null, bool spawnAnchored = false, FormationClass formationSearchRange = FormationClass.NumberOfRegularFormations, bool checkForFreeArea = true)
		{
			if (formation == null)
			{
				formation = this.FindFirstFormationWithoutShip(team, formationSearchRange);
			}
			TeamSideEnum teamSide = team.TeamSide;
			FormationClass formationIndex = formation.FormationIndex;
			this.GetShipAssignment(teamSide, formationIndex).Set(shipOrigin);
			return this.SpawnShip(formation, shipFrame, spawnAnchored, checkForFreeArea);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0007DE58 File Offset: 0x0007C058
		public MissionShip SpawnShip(Formation formation, in MatrixFrame spawnFrame, bool spawnAnchored = true, bool checkForFreeArea = true)
		{
			TeamSideEnum teamSide = formation.Team.TeamSide;
			FormationClass formationIndex = formation.FormationIndex;
			int num = (int)teamSide;
			ShipAssignment shipAssignment = this._shipAssignments[num, (int)formationIndex];
			MatrixFrame matrixFrame = spawnFrame;
			IMissionDeploymentPlan deploymentPlan = base.Mission.DeploymentPlan;
			bool flag = deploymentPlan.IsPlanMade(formation.Team);
			if (matrixFrame.IsZero && flag)
			{
				Vec2 deploymentArea;
				matrixFrame = deploymentPlan.GetFormationsCenterFrameAndExtents(formation.Team, out deploymentArea, true);
			}
			if (matrixFrame.IsZero)
			{
				matrixFrame = this.GetMeanFrameOfTeamShips(teamSide);
			}
			if (checkForFreeArea)
			{
				Vec2 deploymentArea = shipAssignment.MissionShipObject.DeploymentArea;
				MatrixFrame matrixFrame2;
				if (this.GetCollisionFreeShipFrame(matrixFrame, deploymentArea, out matrixFrame2, true, flag ? NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary : NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, formation.Team, 1f, 400, 1f, -1))
				{
					matrixFrame = matrixFrame2;
				}
			}
			float waterLevelAtPosition = base.Mission.Scene.GetWaterLevelAtPosition(matrixFrame.origin.AsVec2, true, true);
			matrixFrame.origin.z = waterLevelAtPosition;
			MissionShip missionShip = this._removedShipsPool.FirstOrDefaultQ((MissionShip ship) => ship.ShipOrigin == shipAssignment.ShipOrigin);
			MissionShip missionShip2;
			if (missionShip != null)
			{
				this._removedShipsPool.Remove(missionShip);
				missionShip.SetRemoved(false);
				missionShip.SetEnabledAndMakeVisible(true, true);
				missionShip.SetFormation(formation);
				shipAssignment.SetMissionShip(missionShip);
				missionShip2 = missionShip;
				missionShip2.ResetFormationPositioning();
			}
			else
			{
				ValueTuple<uint, uint>? defaultSailColors = null;
				if (formation.Team != null)
				{
					defaultSailColors = new ValueTuple<uint, uint>?(new ValueTuple<uint, uint>(formation.Team.Color, formation.Team.Color2));
				}
				MissionShipFactory.CreateMissionShip(this._shipIndexGenerator, shipAssignment, this, matrixFrame, defaultSailColors);
				this._shipIndexGenerator++;
				missionShip2 = shipAssignment.MissionShip;
			}
			missionShip2.SetOriginalTeamSide(formation.Team.TeamSide);
			this._allShips.Add(missionShip2);
			if (missionShip != null)
			{
				this.TeleportShipAux(missionShip2, ref matrixFrame, false, false, true);
			}
			if (spawnAnchored)
			{
				missionShip2.SetAnchor(true, true, 1f);
			}
			Action<MissionShip> shipSpawnedEvent = this.ShipSpawnedEvent;
			if (shipSpawnedEvent != null)
			{
				shipSpawnedEvent(missionShip2);
			}
			return missionShip2;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0007E078 File Offset: 0x0007C278
		public void RemoveShip(MissionShip ship)
		{
			ShipAssignment shipAssignment;
			this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			if (shipAssignment != null)
			{
				this.RemoveShipAux(shipAssignment);
			}
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0007E0A0 File Offset: 0x0007C2A0
		public void RemoveShip(Formation formation)
		{
			TeamSideEnum teamSide = formation.Team.TeamSide;
			ShipAssignment shipAssignment = this.GetShipAssignment(teamSide, formation.FormationIndex);
			this.RemoveShipAux(shipAssignment);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0007E0D0 File Offset: 0x0007C2D0
		public void TransferShipToFormation(MissionShip ship, Formation toFormation)
		{
			ShipAssignment shipAssignment;
			this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			this.TransferShipToFormation(ship.ShipOrigin, shipAssignment.Formation, toFormation);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0007E100 File Offset: 0x0007C300
		public void TransferShipToTeam(MissionShip ship, Team targetTeam, Formation targetFormation = null, FormationClass searchRange = FormationClass.NumberOfRegularFormations)
		{
			ShipAssignment shipAssignment;
			bool flag = this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			if (targetFormation == null)
			{
				targetFormation = this.FindFirstFormationWithoutShip(targetTeam, searchRange);
			}
			Action<MissionShip, Team, Formation> beforeShipTransferredToTeamEvent = this.BeforeShipTransferredToTeamEvent;
			if (beforeShipTransferredToTeamEvent != null)
			{
				beforeShipTransferredToTeamEvent(ship, targetTeam, targetFormation);
			}
			Team team = ship.Team;
			Formation formation = ship.Formation;
			ShipAssignment shipAssignment2 = this.GetShipAssignment(targetFormation.Team.TeamSide, targetFormation.FormationIndex);
			if (flag)
			{
				shipAssignment.RemoveShip();
				shipAssignment.Clear();
			}
			shipAssignment2.Set(ship.ShipOrigin);
			shipAssignment2.SetMissionShip(ship);
			ship.SetFormation(targetFormation);
			Action<MissionShip, Team, Formation> shipTransferredToTeamEvent = this.ShipTransferredToTeamEvent;
			if (shipTransferredToTeamEvent == null)
			{
				return;
			}
			shipTransferredToTeamEvent(ship, team, formation);
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0007E1A0 File Offset: 0x0007C3A0
		private void RefreshTeamAIBehaviorShipReferences(Team team)
		{
			foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
			{
				if (formation.AI != null)
				{
					for (int i = 0; i < formation.AI.BehaviorCount; i++)
					{
						NavalBehaviorComponent navalBehaviorComponent;
						if ((navalBehaviorComponent = (formation.AI.GetBehaviorAtIndex(i) as NavalBehaviorComponent)) != null)
						{
							navalBehaviorComponent.RefreshShipReferences();
						}
					}
				}
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0007E228 File Offset: 0x0007C428
		public void OnShipCaptured(MissionShip ship, Formation targetFormation)
		{
			Formation formation = ship.Formation;
			ShipAssignment shipAssignment;
			bool flag = this.FindAssignmentOfShipOrigin(ship.ShipOrigin, out shipAssignment);
			ShipAssignment shipAssignment2 = this.GetShipAssignment(targetFormation.Team.TeamSide, targetFormation.FormationIndex);
			MissionShip missionShip = shipAssignment2.MissionShip;
			shipAssignment2.SetMissionShip(ship);
			ship.SetFormation(null);
			missionShip.SetFormation(null);
			if (flag)
			{
				shipAssignment.RemoveShip();
				shipAssignment.Clear();
			}
			ship.SetFormation(targetFormation);
			ShipController controller = missionShip.Controller;
			ship.SetController((controller != null) ? controller.ControllerType : ShipControllerType.None, true);
			missionShip.SetController(ShipControllerType.None, true);
			foreach (MissionShip missionShip2 in this.AllShips)
			{
				missionShip2.ShipOrder.OnShipCaptured(ship, missionShip);
			}
			TeamAINavalComponent teamAINavalComponent = (TeamAINavalComponent)((formation != null) ? formation.Team.TeamAI : null);
			if (teamAINavalComponent != null)
			{
				teamAINavalComponent.TeamNavalQuerySystem.ForceExpireAll();
			}
			((TeamAINavalComponent)targetFormation.Team.TeamAI).TeamNavalQuerySystem.ForceExpireAll();
			Action<MissionShip, MissionShip, Formation, Formation> shipCapturedEvent = this.ShipCapturedEvent;
			if (shipCapturedEvent != null)
			{
				shipCapturedEvent(ship, missionShip, formation, targetFormation);
			}
			if (formation != null)
			{
				this.RefreshTeamAIBehaviorShipReferences(formation.Team);
			}
			this.RefreshTeamAIBehaviorShipReferences(targetFormation.Team);
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0007E36C File Offset: 0x0007C56C
		public Formation FindFirstFormationWithoutShip(Team team, FormationClass searchRange = FormationClass.NumberOfRegularFormations)
		{
			int teamSide = (int)team.TeamSide;
			FormationClass formationClass = FormationClass.NumberOfAllFormationsWithUnset;
			for (int i = 0; i < (int)searchRange; i++)
			{
				ShipAssignment shipAssignment = this._shipAssignments[teamSide, i];
				if (!shipAssignment.IsSet && !shipAssignment.HasMissionShip)
				{
					formationClass = shipAssignment.FormationIndex;
					break;
				}
			}
			Formation result;
			if (formationClass != FormationClass.NumberOfAllFormationsWithUnset)
			{
				result = team.GetFormation(formationClass);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0007E3CC File Offset: 0x0007C5CC
		public void SetTeamShipDeploymentLimit(TeamSideEnum teamSide, NavalShipDeploymentLimit deploymentLimit)
		{
			this._teamDeploymentLimits[(int)teamSide] = deploymentLimit;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0007E3DC File Offset: 0x0007C5DC
		public void TransferShipToFormation(IShipOrigin shipOrigin, Formation fromFormation, Formation toFormation)
		{
			int teamSide = (int)fromFormation.Team.TeamSide;
			int formationIndex = (int)fromFormation.FormationIndex;
			int formationIndex2 = (int)toFormation.FormationIndex;
			ShipAssignment shipAssignment = this._shipAssignments[teamSide, formationIndex];
			ShipAssignment shipAssignment2 = this._shipAssignments[teamSide, formationIndex2];
			MissionShip missionShip = shipAssignment.MissionShip;
			Action<MissionShip, Formation> beforeShipTransferredToFormationEvent = this.BeforeShipTransferredToFormationEvent;
			if (beforeShipTransferredToFormationEvent != null)
			{
				beforeShipTransferredToFormationEvent(missionShip, toFormation);
			}
			if (!shipAssignment2.IsSet)
			{
				shipAssignment2.Set(missionShip.ShipOrigin);
			}
			shipAssignment2.SetMissionShip(missionShip);
			shipAssignment.RemoveShip();
			shipAssignment.Clear();
			missionShip.SetFormation(toFormation);
			missionShip.ResetFormationPositioning();
			Action<MissionShip, Formation> shipTransferredToFormationEvent = this.ShipTransferredToFormationEvent;
			if (shipTransferredToFormationEvent == null)
			{
				return;
			}
			shipTransferredToFormationEvent(missionShip, fromFormation);
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0007E484 File Offset: 0x0007C684
		public int GetShipDeploymentLimit(TeamSideEnum teamSide, out NavalShipDeploymentLimit deploymentLimit)
		{
			deploymentLimit = this._teamDeploymentLimits[(int)teamSide];
			return deploymentLimit.NetDeploymentLimit;
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0007E49E File Offset: 0x0007C69E
		public void SetCanHaveConnectionCooldown(bool value)
		{
			this.CanHaveConnectionCooldown = value;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0007E4A8 File Offset: 0x0007C6A8
		private void ClearShipAssignment(TeamSideEnum teamSide, int formationIndex)
		{
			this._shipAssignments[(int)teamSide, formationIndex];
			this._shipAssignments[(int)teamSide, formationIndex].Clear();
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0007E4D8 File Offset: 0x0007C6D8
		bool IVehicleHandler.IsAgentInVehicle(Agent agent, out WeakGameEntity vehicleEntity)
		{
			foreach (MissionShip missionShip in this.AllShips)
			{
				if (missionShip.GetIsAgentOnShip(agent, false))
				{
					vehicleEntity = missionShip.GameEntity;
					return true;
				}
			}
			vehicleEntity = WeakGameEntity.Invalid;
			return false;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0007E54C File Offset: 0x0007C74C
		private void RemoveShipAux(ShipAssignment shipAssignment)
		{
			MissionShip shipToRemove = shipAssignment.MissionShip;
			Action<MissionShip> beforeShipRemovedEvent = this.BeforeShipRemovedEvent;
			if (beforeShipRemovedEvent != null)
			{
				beforeShipRemovedEvent(shipToRemove);
			}
			shipAssignment.RemoveShip();
			shipAssignment.Clear();
			this._allShips.RemoveAll((MissionShip s) => s == shipToRemove);
			Action<MissionShip> shipRemovedEvent = this.ShipRemovedEvent;
			if (shipRemovedEvent != null)
			{
				shipRemovedEvent(shipToRemove);
			}
			shipToRemove.SetFormation(null);
			shipToRemove.SetRemoved(true);
			WeakGameEntity gameEntity = shipToRemove.GameEntity;
			if (this.IsDeploymentMode && !this.IsMissionEnding)
			{
				MatrixFrame globalFrame = shipToRemove.GlobalFrame;
				globalFrame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
				gameEntity.SetGlobalFrame(globalFrame, true);
				gameEntity.SetAngularVelocity(Vec3.Zero);
				gameEntity.SetLinearVelocity(Vec3.Zero);
				shipToRemove.SetDisabledAndMakeInvisible(true, true);
				this._removedShipsPool.Add(shipToRemove);
			}
			else
			{
				base.Mission.Scene.RemoveEntity(gameEntity, 121);
			}
			foreach (MissionShip missionShip in this.AllShips)
			{
				if (missionShip != shipToRemove)
				{
					if (missionShip.HasController && missionShip.Controller.IsAIControlled && missionShip.AIController.TargetShip == shipToRemove)
					{
						missionShip.AIController.ClearTarget();
					}
					if (missionShip.ShipSiegeWeapon != null && missionShip.ShipSiegeWeapon.Ai != null)
					{
						(missionShip.ShipSiegeWeapon.Ai as RangedSiegeWeaponAi).ResetThreatSeeker();
					}
				}
			}
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0007E70C File Offset: 0x0007C90C
		private void TeleportShipAux(MissionShip ship, ref MatrixFrame targetFrame, bool checkFreeArea, bool anchorShip = false, bool snapToWater = true)
		{
			if (checkFreeArea)
			{
				Vec2 deploymentArea = ship.MissionShipObject.DeploymentArea;
				MatrixFrame matrixFrame;
				if (this.GetCollisionFreeShipFrame(targetFrame, deploymentArea, out matrixFrame, true, (base.Mission.Mode == MissionMode.Deployment) ? NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary : NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, ship.Team, 1f, 400, 1f, ship.Index))
				{
					targetFrame = matrixFrame;
				}
			}
			if (snapToWater)
			{
				targetFrame.origin.z = base.Mission.Scene.GetWaterLevelAtPosition(new Vec2(targetFrame.origin.x, targetFrame.origin.y), true, false);
				targetFrame.origin.z = targetFrame.origin.z - ship.Physics.StabilitySubmergedHeightOfShip;
			}
			ship.GameEntity.SetGlobalFrame(targetFrame, true);
			ship.GameEntity.UpdateAttachedNavigationMeshFaces();
			ship.ResetFormationPositioning();
			if (anchorShip)
			{
				ship.SetAnchor(true, true, 1f);
			}
			if (ship.ShipOrder != null)
			{
				ship.ShipOrder.RefreshOrders();
			}
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0007E808 File Offset: 0x0007CA08
		internal void HandleSailsHit(MissionShip ship, MissionSail sail, Agent attackerAgent, Mission.Missile missile, MissionWeapon missileWeapon)
		{
			float num = (float)missileWeapon.CurrentUsageItem.FireDamage;
			float missileVelocityLengthOnFirstSailHit = this.GetMissileVelocityLengthOnFirstSailHit(missile.Index);
			if (missileVelocityLengthOnFirstSailHit < 0f)
			{
				this.AddMissileHittingSail(missile);
			}
			else
			{
				float length = missile.GetVelocity().Length;
				num *= length / missileVelocityLengthOnFirstSailHit;
			}
			float inflictedDamage = MissionGameModels.Current.AgentApplyDamageModel.CalculateSailFireDamage(attackerAgent, ship.ShipOrigin, num, this.IsMissileFromShipSiegeEngine(missile.Index));
			ship.DealDamageToSails(attackerAgent, num, inflictedDamage, sail);
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0007E88A File Offset: 0x0007CA8A
		public static bool IsPositionInsideBoundaries(in Vec2 position, NavalShipsLogic.NavalBoundaryCheckType boundaryType = NavalShipsLogic.NavalBoundaryCheckType.HardBoundary, Team team = null)
		{
			if (boundaryType == NavalShipsLogic.NavalBoundaryCheckType.HardBoundary)
			{
				return Mission.Current.IsPositionInsideHardBoundaries(position);
			}
			return boundaryType == NavalShipsLogic.NavalBoundaryCheckType.DeploymentBoundary && Mission.Current.DeploymentPlan.IsPositionInsideDeploymentBoundaries(team, position);
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0007E8B8 File Offset: 0x0007CAB8
		private static bool FindAndRemoveClosestDeckFrameToPosition(MBList<MatrixFrame> deckFrames, in Vec3 position, out MatrixFrame foundFrame)
		{
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < deckFrames.Count; i++)
			{
				float lengthSquared = (deckFrames[i].origin - position).LengthSquared;
				if (lengthSquared <= num2)
				{
					num = i;
					num2 = lengthSquared;
				}
			}
			if (num >= 0)
			{
				foundFrame = deckFrames[num];
				Vec3 v = 1f * Vec3.Up;
				foundFrame.origin += v;
				deckFrames.RemoveAt(num);
				return true;
			}
			foundFrame = MatrixFrame.Identity;
			return false;
		}

		// Token: 0x04000A03 RID: 2563
		public const int MaxTeamShipDeploymentLimit = 8;

		// Token: 0x04000A09 RID: 2569
		private readonly Dictionary<int, Mission.Missile> _shipSiegeEngineMissileDictionary;

		// Token: 0x04000A0A RID: 2570
		private readonly Dictionary<int, float> _missileHittingSailDictionary;

		// Token: 0x04000A0B RID: 2571
		private readonly ShipAssignment[,] _shipAssignments;

		// Token: 0x04000A0C RID: 2572
		private readonly MBList<MissionShip> _allShips;

		// Token: 0x04000A0D RID: 2573
		private readonly NavalShipDeploymentLimit[] _teamDeploymentLimits;

		// Token: 0x04000A0E RID: 2574
		private readonly MBList<MissionShip> _removedShipsPool;

		// Token: 0x04000A0F RID: 2575
		private int _shipIndexGenerator;

		// Token: 0x04000A10 RID: 2576
		[TupleElementNames(new string[]
		{
			"distance",
			"index"
		})]
		private readonly PriorityQueue<int, ValueTuple<int, Vec2i>> _tmpCollisionFreeFrameSearchQueue;

		// Token: 0x02000266 RID: 614
		public enum NavalBoundaryCheckType
		{
			// Token: 0x040010F5 RID: 4341
			HardBoundary,
			// Token: 0x040010F6 RID: 4342
			DeploymentBoundary
		}

		// Token: 0x02000267 RID: 615
		// (Invoke) Token: 0x06001C73 RID: 7283
		public delegate bool ShipFilter(ShipAssignment assignment);
	}
}

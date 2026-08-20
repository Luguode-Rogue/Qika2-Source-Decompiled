using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.AI.UsableMachineAIs;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Quest4;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x0200002C RID: 44
	public class FloatingFortressSetPieceBattleMissionController : MissionLogic
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000B69C File Offset: 0x0000989C
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000B6A4 File Offset: 0x000098A4
		public bool IsPhaseOneCompleted { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000B6AD File Offset: 0x000098AD
		public bool IsStartedFromCheckpoint { get; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x0000B6B5 File Offset: 0x000098B5
		public MBReadOnlyList<MissionShip> EnemyShipsOrdered
		{
			get
			{
				return this._enemyMissionShipsOrdered;
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000B6C0 File Offset: 0x000098C0
		public FloatingFortressSetPieceBattleMissionController(bool startFromCheckpoint)
		{
			this.IsStartedFromCheckpoint = startFromCheckpoint;
			this._playerShipStandingStillLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=PRzT0o1t}Keep rowing! The next hit might punch right through our deck!", 0f, MBInformationManager.NotificationPriority.Medium),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=3067dlpE}Keep moving! That last hit made our timbers groan!", 0f, MBInformationManager.NotificationPriority.Medium),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=jaKW2HIJ}Unless you want to swim, I suggest you keep moving!", 0f, MBInformationManager.NotificationPriority.Medium),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=BV06pwuU}Standing still? You planning to go down with the mast?", 0f, MBInformationManager.NotificationPriority.Medium)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 10f, false);
			this._playerShipHitLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=qA4pYH6z}That hit us! We're still afloat, but the next time we might not be so lucky", 0f, MBInformationManager.NotificationPriority.High),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=Yv3BQ7cT}Stamp out those sparks, lads! Let's not get hit again.", 0f, MBInformationManager.NotificationPriority.High)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 15f, false);
			this._playerTookMangonelDownLine = new FloatingFortressSetPieceBattleMissionController.VariantConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=bdpsa5CC}One mangonel down!", 0f, MBInformationManager.NotificationPriority.Highest),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=k5NjdC48}You smashed that mangonel! Look at it, like a broken toy!", 0f, MBInformationManager.NotificationPriority.Highest)
			}, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered, 0f, true);
			this._playerTookAllMangonelsDownLine = new FloatingFortressSetPieceBattleMissionController.SequencedConversationLine(new FloatingFortressSetPieceBattleMissionController.ConversationLine[]
			{
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=75khXDaR}You silenced those mangonels! Now let's all move in and board them!", 0f, MBInformationManager.NotificationPriority.Medium),
				new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Gunnar.CharacterObject, "{=4r2IhSCi}We're right behind you! Row, lads, row!", 0f, MBInformationManager.NotificationPriority.Medium)
			}, 10000f);
			this._playerShipTooCloseLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=tl473Yje}Let's keep our distance! Their decks are packed with bowmen!", 15f, MBInformationManager.NotificationPriority.Medium);
			this._playerShipLowHpLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=eAabzGkE}Our timbers are groaning like a sick man.", 10000f, MBInformationManager.NotificationPriority.Medium);
			this._playerShipSailDestroyedLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=gzvtND1s}Our sail is down!", 10000f, MBInformationManager.NotificationPriority.High);
			this._playerShipRemainingAmmoLine = new FloatingFortressSetPieceBattleMissionController.SimpleConversationLine(NavalStorylineData.Bjolgur.CharacterObject, "{=O4oqNTAl}Choose your targets! Take out the mangonels before we run out of bolts!", 10000f, MBInformationManager.NotificationPriority.High);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000BF1C File Offset: 0x0000A11C
		public override void AfterStart()
		{
			this._navalShipsLogic = base.Mission.GetMissionBehavior<NavalShipsLogic>();
			this._navalAgentsLogic = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
			base.Mission.Scene.SetAtmosphereWithName("TOD_naval_09_00_Overcast");
			this._navalShipsLogic.ShipHitEvent += this.OnShipHit;
			base.Mission.Teams.Add(BattleSideEnum.Attacker, base.Mission.PlayerTeam.Color, base.Mission.PlayerTeam.Color2, base.Mission.PlayerTeam.Banner, true, false, true);
			this._navalAgentsLogic.UpdateTeamAgentsData();
			MBMusicManager.Current.StartTheme(MusicTheme.MediterraneanSeaBattle1, 0.5f, false);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		public override void OnMissionTick(float dt)
		{
			if (!this._isPhaseOneInitialized)
			{
				this.TickPhaseOneInitialization();
			}
			if (this._shouldStartPhaseTwo && !this._isPhaseTwoInitialized)
			{
				this.TickPhaseTwoInitialization();
			}
			if (this._isPhaseOneInitialized && !this._isPhaseTwoInitialized)
			{
				this.TickPhaseOneLogic(dt);
			}
			if (this._isPhaseTwoInitialized)
			{
				this.TickPhaseTwoLogic(dt);
			}
			if (this._isPhaseOneInitialized && this.IsStartedFromCheckpoint && !this._isPhaseTwoInitialized)
			{
				Agent.Main.Controller = AgentControllerType.Player;
				this._shouldStartPhaseTwo = true;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000C074 File Offset: 0x0000A274
		private void TickPhaseOneInitialization()
		{
			this._currentPhaseOneInitializationTick++;
			if (this._currentPhaseOneInitializationTick == 1)
			{
				this.UpdateEntityReferences();
				GameEntity gameEntity = base.Mission.Scene.FindEntityWithTag("sp_wind");
				if (gameEntity != null)
				{
					this.SetWindStrengthAndDirection(gameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized(), gameEntity.GetGlobalScale().z);
				}
				base.Mission.Scene.SetWaterStrength(2f);
				this.SpawnPlayerShip();
				this.SpawnEnemyShips();
				this.ConnectEnemyShips();
				using (List<MissionShip>.Enumerator enumerator = this._enemyMissionShipsOrdered.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Ship ship;
						if ((ship = (enumerator.Current.ShipOrigin as Ship)) != null)
						{
							ship.IsInvulnerable = true;
						}
					}
				}
				base.Mission.PlayerTeam.SetPlayerRole(true, true);
				this.UpdateEntityReferences();
			}
			if (this._currentPhaseOneInitializationTick == 2)
			{
				this.SpawnPlayerShipAgents();
				this.SpawnPlayer();
				for (int i = 0; i < this._enemyMissionShipsOrdered.Count; i++)
				{
					ValueTuple<string, int>[] source = this._initialEnemyShipAgents[i];
					this.SpawnEnemyShipAgents(this._enemyMissionShipsOrdered[i], source);
				}
				this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(Agent.Main, this._playerShip, this._playerShip);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(TeamSideEnum.PlayerTeam);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(TeamSideEnum.EnemyTeam);
				if (Agent.Main != null && Agent.Main.IsUsingGameObject)
				{
					Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				this._navalShipsLogic.SetDeploymentMode(false);
				base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					missionShip.SetAnchor(true, true, 1f);
					missionShip.BlockConnection();
					if (missionShip.ShipSiegeWeapon != null)
					{
						this._cachedMangonelAgents[missionShip.ShipSiegeWeapon] = missionShip.ShipSiegeWeapon.PilotAgent;
						missionShip.ShipSiegeWeapon.PilotAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
						missionShip.ShipSiegeWeapon.SetIsDisabledForAI(true);
					}
				}
				this._playerShip.OnSetRangedWeaponControlMode(true);
				this._isPhaseOneInitialized = true;
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000C300 File Offset: 0x0000A500
		private void TickPhaseOneLogic(float dt)
		{
			if (this._playerShip.IsSinking)
			{
				this.OnMissionFailed();
				return;
			}
			if (this._playerShip.SailHitPoints <= 0f)
			{
				this._playerShipSailDestroyedLine.TryPlayLine();
			}
			if (this._playerShip.HitPoints <= this._playerShip.MaxHealth * 0.65f)
			{
				this._playerShipLowHpLine.TryPlayLine();
			}
			if (this._enemySiegeWeaponDestructables.Count == 0)
			{
				return;
			}
			if (this._playerShip.ShipSiegeWeapon.DestructionComponent.IsDestroyed || this._playerShip.ShipSiegeWeapon.AmmoCount == 0)
			{
				this._playerLoseRemainingTime -= dt;
				if (this._playerLoseRemainingTime <= 0f)
				{
					this.OnMissionFailed();
					return;
				}
			}
			bool flag = this._playerShip.GameEntity.GlobalPosition.Distance(this._trailingTargetObject.GlobalPosition) < 15f;
			foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
			{
				if (Agent.Main != null && missionShip.GetIsAgentOnShip(Agent.Main, false))
				{
					this.OnMissionFailed();
				}
				if (this._playerShip.GameEntity.GlobalPosition.DistanceSquared(missionShip.GameEntity.GlobalPosition) <= 10000f)
				{
					this._playerShipTooCloseLine.TryPlayLine();
				}
				if (missionShip.ShipSiegeWeapon != null && !missionShip.ShipSiegeWeapon.IsDisabledForAI)
				{
					RangedSiegeWeapon shipSiegeWeapon = missionShip.ShipSiegeWeapon;
					if (!shipSiegeWeapon.IsDestroyed)
					{
						shipSiegeWeapon.GameEntity.SetContourColor(new uint?(new Color(1f, 0.68f, 0.44f, (MathF.Sin(base.Mission.CurrentTime * 2f) + 1f) / 2f).ToUnsignedInteger()), true);
					}
					if (flag && !shipSiegeWeapon.PilotStandingPoint.IsDisabled && shipSiegeWeapon.PilotAgent != null && shipSiegeWeapon.CanShootAtPoint(this._trailingTargetObject.GlobalPosition))
					{
						this._playerShipStandingStillLine.TryPlayLine();
					}
					if (!shipSiegeWeapon.IsDestroyed && !shipSiegeWeapon.PilotStandingPoint.IsDisabled && (shipSiegeWeapon.PilotStandingPoint.UserAgent == null || !shipSiegeWeapon.PilotStandingPoint.UserAgent.IsActive()) && !shipSiegeWeapon.PilotStandingPoint.HasAIMovingTo && shipSiegeWeapon.State == RangedSiegeWeapon.WeaponState.Idle)
					{
						float num = 1000000f;
						Agent agent = null;
						foreach (Agent agent2 in this._navalAgentsLogic.GetActiveAgentsOfShip(missionShip))
						{
							if (!agent2.IsHero && agent2.Detachment == null)
							{
								float num2 = agent2.Position.DistanceSquared(shipSiegeWeapon.GameEntity.GlobalPosition);
								if (num2 < num)
								{
									num = num2;
									agent = agent2;
								}
							}
						}
						if (agent != null)
						{
							shipSiegeWeapon.AddAgentAtSlotIndex(agent, shipSiegeWeapon.PilotStandingPointSlotIndex);
						}
					}
				}
			}
			RangedSiegeWeapon shipSiegeWeapon2 = this._playerShip.ShipSiegeWeapon;
			if (shipSiegeWeapon2 != null)
			{
				if ((float)shipSiegeWeapon2.AmmoCount <= (float)this._enemySiegeWeaponDestructables.Count * 3f)
				{
					this._playerShipRemainingAmmoLine.TryPlayLine();
				}
				if (shipSiegeWeapon2.AmmoCount == 0)
				{
					this.OnMissionFailed();
				}
				if (!shipSiegeWeapon2.IsDestroyed && (shipSiegeWeapon2.PilotStandingPoint.UserAgent == null || !shipSiegeWeapon2.PilotStandingPoint.UserAgent.IsActive()) && !shipSiegeWeapon2.PilotStandingPoint.HasAIMovingTo && shipSiegeWeapon2.State == RangedSiegeWeapon.WeaponState.Idle)
				{
					float num3 = 1000000f;
					Agent agent3 = null;
					foreach (Agent agent4 in this._navalAgentsLogic.GetActiveAgentsOfShip(this._playerShip))
					{
						if (!agent4.IsHero && agent4.Detachment == null)
						{
							float num4 = agent4.Position.DistanceSquared(shipSiegeWeapon2.GameEntity.GlobalPosition);
							if (num4 < num3)
							{
								num3 = num4;
								agent3 = agent4;
							}
						}
					}
					if (agent3 != null)
					{
						shipSiegeWeapon2.AddAgentAtSlotIndex(agent3, shipSiegeWeapon2.PilotStandingPointSlotIndex);
					}
				}
			}
			this._playerShipTargetObjectTrailController.RecordPosition(this._playerShip.GameEntity.GlobalPosition, base.Mission.CurrentTime);
			this._trailingTargetObject.WeakEntity.SetGlobalPosition(this._playerShipTargetObjectTrailController.GetTrailEndPosition(base.Mission.CurrentTime));
			if (flag)
			{
				this._playerShipTargetObject.GameEntity.SetGlobalPosition(this._playerShip.GameEntity.GlobalPosition);
				return;
			}
			if (this._lastRandomAttackPointPickTime + 1f < base.Mission.CurrentTime)
			{
				this._randomAttackPoint = this.GetRandomPointOnCircle(Vec3.Zero, 15f);
				this._lastRandomAttackPointPickTime = base.Mission.CurrentTime;
			}
			Vec3 globalPosition = this._playerShip.GameEntity.GlobalPosition + this._randomAttackPoint;
			this._playerShipTargetObject.GameEntity.SetGlobalPosition(globalPosition);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000C890 File Offset: 0x0000AA90
		private void TickPhaseTwoLogic(float dt)
		{
			if (this._boardFloatingFortressObjective.IsCompleted && this._defeatTheEnemyCrewObjective == null)
			{
				this._defeatTheEnemyCrewObjective = new DefeatTheEnemyCrewObjective(base.Mission);
				this._missionObjectiveLogic.StartObjective(this._defeatTheEnemyCrewObjective);
			}
			for (int i = 0; i < this._playerAllyShipAnchorState.Count; i++)
			{
				ValueTuple<MissionShip, bool> valueTuple = this._playerAllyShipAnchorState[i];
				Vec3 globalPosition = valueTuple.Item1.GameEntity.GlobalPosition;
				if (valueTuple.Item2)
				{
					if (valueTuple.Item1.GetIsConnectedToEnemy() && valueTuple.Item1.Physics.IsAnchored)
					{
						valueTuple.Item1.SetAnchor(false, false, 1f);
					}
				}
				else if (valueTuple.Item1.Physics.IsAnchored)
				{
					if (valueTuple.Item1.Physics.AnchorGlobalFrame.origin.DistanceSquared(globalPosition) < 200f)
					{
						valueTuple.Item1.SetAnchor(true, true, 1f);
						valueTuple.Item2 = true;
						this._playerAllyShipAnchorState[i] = valueTuple;
					}
				}
				else
				{
					if (valueTuple.Item1.ShipOrder.TargetShip == null)
					{
						MissionShip missionShip = this._enemyMissionShipsOrdered.MinBy((MissionShip x) => x.GameEntity.GlobalPosition.DistanceSquared(valueTuple.Item1.GameEntity.GlobalPosition));
						valueTuple.Item1.ShipOrder.SetShipEngageOrder(missionShip);
						valueTuple.Item1.ShipOrder.SetBoardingTargetShip(missionShip);
					}
					Vec3 globalPosition2 = valueTuple.Item1.ShipOrder.TargetShip.GameEntity.GlobalPosition;
					if (globalPosition.DistanceSquared(globalPosition2) < 900f)
					{
						Vec3 vec = (globalPosition2 - globalPosition).NormalizedCopy();
						valueTuple.Item1.SetAnchor(true, false, 1f);
						MissionShip item = valueTuple.Item1;
						Vec2 asVec = globalPosition2.AsVec2;
						Vec2 asVec2 = vec.AsVec2;
						item.SetAnchorFrame(asVec, asVec2, 0.2f);
					}
				}
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		private void SpawnPlayerShip()
		{
			Formation formation = Mission.GetTeam(TeamSideEnum.PlayerTeam).GetFormation(FormationClass.Infantry);
			ShipHull playerShipHull = Campaign.Current.ObjectManager.GetObject<ShipHull>("naval_storyline_quest_4_player_medit_ship");
			Ship ship;
			if ((ship = PartyBase.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == playerShipHull)) == null)
			{
				Ship ship2 = new Ship(playerShipHull);
				ship2.IsTradeable = false;
				ship2.IsUsedByQuest = true;
				ship2.Owner = PartyBase.MainParty;
				ship = ship2;
				ship2.CanHaveUnlockedPieces = true;
			}
			Ship ship3 = ship;
			ship3.HitPoints = ship3.MaxHitPoints;
			foreach (KeyValuePair<string, string> keyValuePair in this._playerShipUpgradePieces)
			{
				ship3.EquipUpgradePiece(keyValuePair.Key, Campaign.Current.ObjectManager.GetObject<ShipUpgradePiece>(keyValuePair.Value));
			}
			this._playerShip = this.CreateMissionShip(ship3, this.IsStartedFromCheckpoint ? "sp_player_phase_two_start" : "sp_player_ship", formation);
			this._playerShip.SetShipOrderActive(false);
			this._trailingTargetObject = GameEntity.CreateEmpty(base.Mission.Scene, true, true, true);
			this._playerShipTargetObject = this._playerShip.GameEntity.GetFirstScriptInFamilyDescending<ShipTargetMissionObject>();
			((ShipBallistaAI)this._playerShip.ShipSiegeWeapon.Ai).SetCanAiUpdateAim(false);
			this._playerShip.ShipSiegeWeapon.SetStartAmmo(30);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000CC60 File Offset: 0x0000AE60
		private void TickPhaseTwoInitialization()
		{
			this._currentPhaseTwoInitializationTick++;
			if (this._currentPhaseTwoInitializationTick == 1)
			{
				if (!this.IsStartedFromCheckpoint)
				{
					InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=BWSp3Uyj}Checkpoint reached.", null).ToString(), new Color(0f, 1f, 0f, 1f)));
					GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_player_phase_two_start"));
					this._navalShipsLogic.TeleportShip(this._playerShip, gameEntity.GetGlobalFrame(), false, false, true);
				}
				((ShipBallistaAI)this._playerShip.ShipSiegeWeapon.Ai).SetCanAiUpdateAim(true);
				using (List<MissionShip>.Enumerator enumerator = this._enemyMissionShipsOrdered.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Ship ship;
						if ((ship = (enumerator.Current.ShipOrigin as Ship)) != null)
						{
							ship.IsInvulnerable = false;
						}
					}
				}
				this.SpawnAllyShips();
				if (Agent.Main.CurrentlyUsedGameObject != null)
				{
					Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				}
				this._playerShip.SetShipOrderActive(true);
			}
			if (this._currentPhaseTwoInitializationTick == 2)
			{
				for (int i = 0; i < this._playerAllyMissionShips.Count; i++)
				{
					this.SpawnAllyShipAgents(this._playerAllyMissionShips[i], this._allyShipAgents[i]);
				}
				for (int j = 0; j < this._enemyMissionShipsOrdered.Count; j++)
				{
					ValueTuple<string, int>[] source = this._reinforcementEnemyShipAgents[j];
					this.SpawnEnemyShipAgents(this._enemyMissionShipsOrdered[j], source);
				}
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					missionShip.ResetConnectionBlock();
					missionShip.ShipOrder.SetOrderOarsmenLevel(0);
					missionShip.ShipOrder.SetCutLoose(false);
				}
				List<MissionShip> list = this._enemyMissionShipsOrdered.ToList<MissionShip>();
				using (List<MissionShip>.Enumerator enumerator = this._playerAllyMissionShips.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						MissionShip playerAllyMissionShip = enumerator.Current;
						MissionShip missionShip2 = list.MinBy((MissionShip x) => x.GameEntity.GlobalPosition.DistanceSquared(playerAllyMissionShip.GameEntity.GlobalPosition));
						list.Remove(missionShip2);
						playerAllyMissionShip.ShipOrder.SetShipEngageOrder(missionShip2);
						playerAllyMissionShip.ShipOrder.SetBoardingTargetShip(missionShip2);
					}
				}
				this._navalAgentsLogic.SetDeploymentMode(true);
				this._navalShipsLogic.SetDeploymentMode(true);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(TeamSideEnum.PlayerTeam);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(TeamSideEnum.EnemyTeam);
				this._navalAgentsLogic.AssignAndTeleportCrewToShipMachines(TeamSideEnum.PlayerAllyTeam);
				this._navalAgentsLogic.SetDeploymentMode(false);
				this._navalShipsLogic.SetDeploymentMode(false);
				CampaignInformationManager.ClearAllDialogNotifications(false);
				this._playerTookAllMangonelsDownLine.TryPlayLine();
				this._boardFloatingFortressObjective = new BoardFloatingFortressObjective(base.Mission, this._playerShip, this._enemyMissionShipsOrdered);
				this._missionObjectiveLogic.StartObjective(this._boardFloatingFortressObjective);
				this._isPhaseTwoInitialized = true;
			}
			Agent.Main.Health = Agent.Main.HealthLimit;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000CFC0 File Offset: 0x0000B1C0
		private void SpawnAllyShips()
		{
			List<Formation> list = (from x in Mission.GetTeam(TeamSideEnum.PlayerAllyTeam).FormationsIncludingEmpty
			where x != this._playerShip.Formation
			select x).ToList<Formation>();
			for (int i = 0; i < this._allyShipHulls.Count; i++)
			{
				ShipHull hull = Campaign.Current.ObjectManager.GetObject<ShipHull>(this._allyShipHulls[i]);
				Ship ship = PartyBase.MainParty.Ships.FirstOrDefault((Ship x) => x.ShipHull == hull);
				if (ship == null || PartyBase.MainParty.Ships.CountQ((Ship x) => x.ShipHull == hull) < this._allyShipHulls.CountQ((string x) => x == hull.StringId))
				{
					ship = new Ship(hull)
					{
						IsTradeable = false,
						IsUsedByQuest = true,
						Owner = PartyBase.MainParty,
						CanHaveUnlockedPieces = true
					};
				}
				ship.HitPoints = ship.MaxHitPoints;
				foreach (ValueTuple<string, string> valueTuple in FloatingFortressSetPieceBattleMissionController.AllyShipUpgrades[i])
				{
					string item = valueTuple.Item1;
					string item2 = valueTuple.Item2;
					if (ship.HasSlot(item))
					{
						ship.EquipUpgradePiece(item, MBObjectManager.Instance.GetObject<ShipUpgradePiece>(item2));
					}
				}
				ship.ChangeFigurehead(this._allyShipFigureheads[i]);
				string allySpawnPoint = FloatingFortressSetPieceBattleMissionController.GetAllySpawnPoint(i);
				MissionShip missionShip = this.CreateMissionShip(ship, allySpawnPoint, list[i]);
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(allySpawnPoint);
				this._navalShipsLogic.TeleportShip(missionShip, gameEntity.GetGlobalFrame(), false, false, true);
				this._playerAllyMissionShips.Add(missionShip);
				this._playerAllyShipAnchorState.Add(new ValueTuple<MissionShip, bool>(missionShip, false));
			}
			foreach (MissionShip missionShip2 in this._playerAllyMissionShips)
			{
				missionShip2.FinalizeDeployment(true);
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000D1D0 File Offset: 0x0000B3D0
		private void OnEnemyShipBallistaDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			if (this.IsPhaseOneCompleted)
			{
				return;
			}
			this._enemySiegeWeaponDestructables.Remove(target);
			this._playerTookMangonelDownLine.TryPlayLine();
			target.GameEntity.SetContourColor(null, true);
			if (this._enemySiegeWeaponDestructables.Count == 0)
			{
				this.IsPhaseOneCompleted = true;
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000D22C File Offset: 0x0000B42C
		private void OnEnemyShipBallistaCoverDestroyed(DestructableComponent target, Agent attackerAgent, in MissionWeapon weapon, ScriptComponentBehavior attackerScriptComponentBehavior, int inflictedDamage)
		{
			DestructableComponent destructableComponent = this._enemySiegeWeaponByCover[target];
			if (!destructableComponent.IsDestroyed)
			{
				int internalValue = (int)Game.Current.ObjectManager.GetObject<ItemObject>("ballista_projectile").Id.InternalValue;
				DestructableComponent destructableComponent2 = destructableComponent;
				Agent main = Agent.Main;
				int inflictedDamage2 = 10000;
				Vec3 globalPosition = destructableComponent.GameEntity.GlobalPosition;
				Vec3 one = Vec3.One;
				MissionWeapon missionWeapon = new MissionWeapon(ItemObject.GetItemFromWeaponKind(internalValue), null, null);
				destructableComponent2.TriggerOnHit(main, inflictedDamage2, globalPosition, one, missionWeapon, -1, null);
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000D2A8 File Offset: 0x0000B4A8
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
			Team team = Mission.GetTeam(TeamSideEnum.PlayerTeam);
			base.Mission.Teams.Add(team.Side, team.Color, team.Color2, team.Banner, true, false, true);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000D2F4 File Offset: 0x0000B4F4
		private void UpdateEntityReferences()
		{
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000D30C File Offset: 0x0000B50C
		private MissionShip CreateMissionShip(Ship ship, string spawnPointId, Formation formation)
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag(spawnPointId));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			MissionShip missionShip = missionBehavior.SpawnShip(ship, globalFrame, formation.Team, formation, false, FormationClass.NumberOfRegularFormations, true);
			missionShip.ShipOrder.FormationJoinShip(formation);
			return missionShip;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000D3B8 File Offset: 0x0000B5B8
		private void SpawnEnemyShips()
		{
			MBList<Formation> formationsIncludingEmpty = Mission.GetTeam(TeamSideEnum.EnemyTeam).FormationsIncludingEmpty;
			this._enemyMissionShipsOrdered = new MBList<MissionShip>();
			for (int i = 0; i < this._enemyShipHulls.Length; i++)
			{
				ValueTuple<string, string> valueTuple = this._enemyShipHulls[i];
				string item = valueTuple.Item1;
				string item2 = valueTuple.Item2;
				ShipHull shipHullObject = Campaign.Current.ObjectManager.GetObject<ShipHull>(item);
				Ship ship;
				if ((ship = MapEvent.PlayerMapEvent.GetLeaderParty(Mission.Current.PlayerEnemyTeam.Side).Ships.FirstOrDefault((Ship x) => x.ShipHull == shipHullObject)) == null)
				{
					Ship ship2 = new Ship(shipHullObject);
					ship2.IsTradeable = false;
					ship2.IsUsedByQuest = true;
					ship = ship2;
					ship2.Owner = MapEvent.PlayerMapEvent.GetLeaderParty(Mission.Current.PlayerEnemyTeam.Side);
				}
				Ship ship3 = ship;
				if (ship3.HasSlot("fore"))
				{
					bool flag = !this.IsStartedFromCheckpoint && this._enemyShipsToAddBallista.ContainsKey(i + 1);
					ship3.EquipUpgradePiece("fore", flag ? Campaign.Current.ObjectManager.GetObject<ShipUpgradePiece>(this._enemyShipsToAddBallista[i + 1]) : null);
				}
				MissionShip missionShip = this.CreateMissionShip(ship3, item2, formationsIncludingEmpty[i]);
				GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag(item2);
				missionShip.SetShipOrderActive(false);
				missionShip.ShipOrder.SetOrderOarsmenLevel(0);
				missionShip.SetCustomSailSetting(true, SailInput.Raised);
				missionShip.SetController(ShipControllerType.None, false);
				missionShip.ShipControllerMachine.PilotStandingPoint.SetDisabled(false);
				missionShip.SetCanBeTakenOver(false);
				this._navalShipsLogic.TeleportShip(missionShip, gameEntity.GetGlobalFrame(), false, true, true);
				if (missionShip.ShipSiegeWeapon != null)
				{
					this._enemySiegeWeaponDestructables.Add(missionShip.ShipSiegeWeapon.DestructionComponent);
				}
				this._enemyMissionShipsOrdered.Add(missionShip);
			}
			foreach (DestructableComponent destructableComponent in this._enemySiegeWeaponDestructables)
			{
				destructableComponent.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnEnemyShipBallistaDestroyed);
				DestructableComponent firstScriptOfType = destructableComponent.GameEntity.GetFirstChildEntityWithTag("ballista_cover").GetFirstScriptOfType<DestructableComponent>();
				if (firstScriptOfType != null)
				{
					this._enemySiegeWeaponByCover.Add(firstScriptOfType, destructableComponent);
					firstScriptOfType.OnDestroyed += new DestructableComponent.OnHitTakenAndDestroyedDelegate(this.OnEnemyShipBallistaCoverDestroyed);
				}
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000D638 File Offset: 0x0000B838
		private void ConnectEnemyShips()
		{
			for (int i = 0; i < this._enemyMissionShipsOrdered.Count; i++)
			{
				int index = i + 1;
				if (i == this._enemyMissionShipsOrdered.Count - 1)
				{
					index = 0;
				}
				this.TryMaintainConnection(this._enemyMissionShipsOrdered[i], this._enemyMissionShipsOrdered[index]);
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000D690 File Offset: 0x0000B890
		private void TryMaintainConnection(MissionShip ship, MissionShip otherShip)
		{
			int num = 0;
			foreach (ShipAttachmentMachine shipAttachmentMachine in ship.AttachmentMachines)
			{
				if (shipAttachmentMachine.CurrentAttachment != null && shipAttachmentMachine.CurrentAttachment.AttachmentTarget.OwnerShip == otherShip)
				{
					num++;
				}
			}
			if (num >= 1)
			{
				return;
			}
			Vec3 fortressCenter = Vec3.Zero;
			foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
			{
				fortressCenter += missionShip.GameEntity.GlobalPosition;
			}
			fortressCenter /= (float)this._enemyMissionShipsOrdered.Count;
			foreach (ShipAttachmentMachine shipAttachmentMachine2 in from x in ship.AttachmentMachines
			orderby x.GameEntity.GlobalPosition.DistanceSquared(fortressCenter)
			select x)
			{
				if (shipAttachmentMachine2.CurrentAttachment == null)
				{
					shipAttachmentMachine2.SetPreferredTargetShip(otherShip);
					if (shipAttachmentMachine2.LinkedAttachmentPointMachine.CurrentAttachment == null)
					{
						shipAttachmentMachine2.SetCanConnectToFriends(true);
						ShipAttachmentPointMachine bestEnemyAttachment = shipAttachmentMachine2.GetBestEnemyAttachment(true, true);
						if (bestEnemyAttachment != null)
						{
							shipAttachmentMachine2.ConnectWithAttachmentPointMachine(bestEnemyAttachment, true, true, false);
							num++;
							if (num >= 1)
							{
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000D828 File Offset: 0x0000BA28
		private void SpawnPlayer()
		{
			this._navalAgentsLogic.AddReservedTroopToShip(new PartyAgentOrigin(PartyBase.MainParty, CharacterObject.PlayerCharacter, -1, default(UniqueTroopDescriptor), false, false), this._playerShip);
			this._navalAgentsLogic.SpawnNextBatch(TeamSideEnum.PlayerTeam, false, null);
			Agent main = Agent.Main;
			this._navalAgentsLogic.AssignCaptainToShipForDeploymentMode(main, this._playerShip, null);
			Mission.Current.PlayerTeam.PlayerOrderController.Owner = main;
			base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry).PlayerOwner = main;
			main.OnAgentHealthChanged += this.OnMainAgentHealthChanged;
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000D8C8 File Offset: 0x0000BAC8
		private void SpawnPlayerShipAgents()
		{
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in this._playerShipTroops)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(this._playerShip, list.Count + 1);
			int deckFrameCount = this._playerShip.DeckFrameCount;
			list.Shuffle<CharacterObject>();
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				MatrixFrame nextOuterInnerSpawnGlobalFrame = this._playerShip.GetNextOuterInnerSpawnGlobalFrame();
				CharacterObject characterObject = list.ElementAtOrDefault(num);
				if (characterObject == null)
				{
					return;
				}
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam).Formation(this._playerShip.Formation).InitialPosition(nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false, null, null);
				agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
				missionBehavior.AddAgentToShip(agent, this._playerShip);
				num++;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000DA5C File Offset: 0x0000BC5C
		private void SetWindStrengthAndDirection(Vec2 direction, float strength)
		{
			Scene scene = Mission.Current.Scene;
			Vec2 vec = strength * direction;
			scene.SetGlobalWindVelocity(vec);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000DA84 File Offset: 0x0000BC84
		private void SpawnEnemyShipAgents(MissionShip ship, ValueTuple<string, int>[] source)
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, source.Sum((ValueTuple<string, int> x) => x.Item2));
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in source)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			list.Shuffle<CharacterObject>();
			int deckFrameCount = ship.DeckFrameCount;
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				CharacterObject characterObject = list[num];
				if (characterObject == null)
				{
					return;
				}
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam).InitialPosition(nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).Formation(ship.Formation).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false, null, null);
				agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
				missionBehavior.AddAgentToShip(agent, ship);
				num++;
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000DBFC File Offset: 0x0000BDFC
		private void SpawnAllyShipAgents(MissionShip ship, ValueTuple<string, int>[] source)
		{
			NavalAgentsLogic missionBehavior = base.Mission.GetMissionBehavior<NavalAgentsLogic>();
			missionBehavior.SetDesiredTroopCountOfShip(ship, source.Sum((ValueTuple<string, int> x) => x.Item2));
			List<CharacterObject> list = new List<CharacterObject>();
			foreach (ValueTuple<string, int> valueTuple in source)
			{
				string item = valueTuple.Item1;
				int item2 = valueTuple.Item2;
				list.AddRange(Enumerable.Repeat<CharacterObject>(Campaign.Current.ObjectManager.GetObject<CharacterObject>(item), item2));
			}
			list.Shuffle<CharacterObject>();
			int deckFrameCount = ship.DeckFrameCount;
			int num = 0;
			while (num < deckFrameCount && num < list.Count)
			{
				MatrixFrame nextOuterInnerSpawnGlobalFrame = ship.GetNextOuterInnerSpawnGlobalFrame();
				CharacterObject characterObject = list[num];
				if (characterObject == null)
				{
					return;
				}
				AgentBuildData agentBuildData = new AgentBuildData(characterObject).TroopOrigin(new SimpleAgentOrigin(characterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerAllyTeam).InitialPosition(nextOuterInnerSpawnGlobalFrame.origin);
				Vec2 vec = nextOuterInnerSpawnGlobalFrame.rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData2, false, null, null);
				agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
				missionBehavior.AddAgentToShip(agent, ship);
				num++;
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000DD68 File Offset: 0x0000BF68
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if ((base.Mission.PlayerTeam.ActiveAgents.IsEmpty<Agent>() || (affectedAgent.IsMainAgent && !this._shouldStartPhaseTwo)) && !this._isMissionSuccessful)
			{
				this.OnMissionFailed();
				return;
			}
			if (base.Mission.PlayerEnemyTeam.ActiveAgents.IsEmpty<Agent>() && !this._isMissionFailed && !this._isMissionSuccessful)
			{
				this.OnMissionSucceeded();
			}
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000DDD8 File Offset: 0x0000BFD8
		private void OnMainAgentHealthChanged(Agent agent, float oldHealth, float newHealth)
		{
			if (!this._shouldStartPhaseTwo && newHealth <= 0f)
			{
				this.OnMissionFailed();
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
		private void OnMissionSucceeded()
		{
			if (this._isMissionSuccessful || this._isMissionFailed || Mission.Current.CurrentState == Mission.State.EndingNextFrame)
			{
				return;
			}
			this._isMissionSuccessful = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(BattleState.AttackerVictory, false);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000DE23 File Offset: 0x0000C023
		private void OnMissionFailed()
		{
			if (this._isMissionFailed || this._isMissionSuccessful || Mission.Current.CurrentState == Mission.State.EndingNextFrame)
			{
				return;
			}
			this._isMissionFailed = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(BattleState.DefenderVictory, false);
			base.Mission.EndMission();
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000DE64 File Offset: 0x0000C064
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool result = false;
			if (this._isMissionSuccessful)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, true);
				result = true;
			}
			else if (this._isMissionFailed)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				result = true;
			}
			MBMusicManager.Current.ForceStopThemeWithFadeOut();
			return result;
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000DEB0 File Offset: 0x0000C0B0
		public void OnViewFadeOut(int reason)
		{
			switch (reason)
			{
			case 0:
				break;
			case 1:
			{
				this._playerShip.SetShipOrderActive(true);
				MBList<ShipMangonel> mblist = new MBList<ShipMangonel>();
				foreach (MissionShip missionShip in this._enemyMissionShipsOrdered)
				{
					if (missionShip.ShipSiegeWeapon != null)
					{
						mblist.Add(missionShip.ShipSiegeWeapon as ShipMangonel);
						missionShip.ShipSiegeWeapon.SetIsDisabledForAI(false);
						Agent agent;
						if (this._cachedMangonelAgents.TryGetValue(missionShip.ShipSiegeWeapon, out agent))
						{
							agent.Formation.StartUsingMachine(missionShip.ShipSiegeWeapon, false);
							missionShip.ShipSiegeWeapon.AddAgentAtSlotIndex(agent, missionShip.ShipSiegeWeapon.PilotStandingPointSlotIndex);
						}
					}
				}
				this._missionObjectiveLogic.StartObjective(new DestroyMangonelsObjective(base.Mission, mblist));
				Agent.Main.Controller = AgentControllerType.Player;
				return;
			}
			case 2:
			{
				CaptureTheImperialMerchantPrusas captureTheImperialMerchantPrusas = Campaign.Current.QuestManager.Quests.FirstOrDefault((QuestBase x) => x is CaptureTheImperialMerchantPrusas) as CaptureTheImperialMerchantPrusas;
				if (captureTheImperialMerchantPrusas != null)
				{
					captureTheImperialMerchantPrusas.OnCheckPointReached();
				}
				this._shouldStartPhaseTwo = true;
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		public override void OnRetreatMission()
		{
			this._isMissionFailed = true;
			PlayerEncounter.CampaignBattleResult = CampaignBattleResult.GetResult(BattleState.DefenderVictory, false);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000E00C File Offset: 0x0000C20C
		private void OnShipHit(MissionShip ship, Agent attackerAgent, int damage, Vec3 impactPosition, Vec3 impactDirection, MissionWeapon weapon, int affectorWeaponSlotOrMissileIndex)
		{
			if (weapon.CurrentUsageItem == null)
			{
				return;
			}
			if (weapon.CurrentUsageItem.WeaponFlags.HasAnyFlag(WeaponFlags.CanPenetrateShield) && ship == this._playerShip && !this._isPhaseTwoInitialized)
			{
				this._playerShipHitLine.TryPlayLine();
			}
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000E058 File Offset: 0x0000C258
		private void DestroyEnemyBallistas()
		{
			int internalValue = (int)Game.Current.ObjectManager.GetObject<ItemObject>("ballista_projectile").Id.InternalValue;
			for (int i = this._enemySiegeWeaponDestructables.Count - 1; i >= 0; i--)
			{
				DestructableComponent destructableComponent = this._enemySiegeWeaponDestructables[i];
				Agent main = Agent.Main;
				int inflictedDamage = 1000;
				Vec3 globalPosition = this._enemySiegeWeaponDestructables[i].GameEntity.GlobalPosition;
				Vec3 one = Vec3.One;
				MissionWeapon missionWeapon = new MissionWeapon(ItemObject.GetItemFromWeaponKind(internalValue), null, null);
				destructableComponent.TriggerOnHit(main, inflictedDamage, globalPosition, one, missionWeapon, -1, null);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000E0EB File Offset: 0x0000C2EB
		private static string GetAllySpawnPoint(int i)
		{
			return string.Format("sp_player_reinforcement_{0}", i + 1);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000E100 File Offset: 0x0000C300
		private Vec3 GetRandomPointOnCircle(Vec3 center, float radius)
		{
			float x = MBRandom.RandomFloat * 3.1415927f * 2f;
			float x2 = center.x + radius * MathF.Cos(x);
			float y = center.y + radius * MathF.Sin(x);
			return new Vec3(x2, y, center.z, -1f);
		}

		// Token: 0x040000BC RID: 188
		private const float PlayerShipTargetingWarningDistance = 15f;

		// Token: 0x040000BD RID: 189
		private const float TimeToLoseAfterLastBallistaShot = 5f;

		// Token: 0x040000BE RID: 190
		private const float BallistaRandomAttackRadius = 15f;

		// Token: 0x040000BF RID: 191
		private const float BallistaRandomAttackPointSelectionTime = 1f;

		// Token: 0x040000C0 RID: 192
		private const string PlayerPhaseOneSpawnPointTag = "sp_player_ship";

		// Token: 0x040000C1 RID: 193
		private const string PlayerPhaseTwoSpawnPointTag = "sp_player_phase_two_start";

		// Token: 0x040000C2 RID: 194
		private const float PlayerShipTooCloseThresholdDistanceSquared = 10000f;

		// Token: 0x040000C3 RID: 195
		private const float PlayerShipLowHpThresholdRatio = 0.65f;

		// Token: 0x040000C4 RID: 196
		private const float PlayerRemainingAmmoThresholdRatio = 3f;

		// Token: 0x040000C5 RID: 197
		private const float AllyShipAnchorFrameConnectionDistanceSquared = 900f;

		// Token: 0x040000C6 RID: 198
		private const string PlayerStartingShipHull = "naval_storyline_quest_4_player_medit_ship";

		// Token: 0x040000C7 RID: 199
		private const float AllyShipDistanceToSelfAnchor = 200f;

		// Token: 0x040000C8 RID: 200
		private const int PlayerBallistaStartingAmmo = 30;

		// Token: 0x040000C9 RID: 201
		private static readonly List<ValueTuple<string, string>[]> AllyShipUpgrades = new List<ValueTuple<string, string>[]>
		{
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl2"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl1")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl3"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl2")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl2"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl2")
			},
			new ValueTuple<string, string>[]
			{
				new ValueTuple<string, string>("sail", "sails_lvl3"),
				new ValueTuple<string, string>("side", "side_northern_shields_lvl3")
			}
		};

		// Token: 0x040000CA RID: 202
		private const int BridgesBetweenEnemyShips = 1;

		// Token: 0x040000CB RID: 203
		private readonly List<Figurehead> _allyShipFigureheads = new List<Figurehead>
		{
			DefaultFigureheads.Raven,
			DefaultFigureheads.Turtle,
			DefaultFigureheads.Boar,
			DefaultFigureheads.Dragon
		};

		// Token: 0x040000CC RID: 204
		private readonly Dictionary<string, string> _playerShipUpgradePieces = new Dictionary<string, string>
		{
			{
				"fore",
				"fore_heavy_ballista_stone"
			},
			{
				"aft",
				""
			},
			{
				"hull",
				""
			},
			{
				"deck",
				""
			},
			{
				"oars",
				""
			},
			{
				"sail",
				"sails_lvl3"
			},
			{
				"roof",
				"roof_8"
			}
		};

		// Token: 0x040000CD RID: 205
		private readonly List<string> _allyShipHulls = new List<string>
		{
			"northern_medium_ship",
			"northern_medium_ship",
			"northern_light_ship",
			"northern_medium_ship"
		};

		// Token: 0x040000CE RID: 206
		private readonly List<ValueTuple<string, int>> _playerShipTroops = new List<ValueTuple<string, int>>
		{
			new ValueTuple<string, int>("skolderbrotva_tier_2", 2),
			new ValueTuple<string, int>("skolderbrotva_tier_3", 28)
		};

		// Token: 0x040000CF RID: 207
		private readonly List<ValueTuple<string, int>[]> _allyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 40)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 39)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("skolderbrotva_tier_3", 16),
				new ValueTuple<string, int>("skolderbrotva_tier_2", 3)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("gangradirs_kin_melee", 20),
				new ValueTuple<string, int>("gangradirs_kin_ranged", 20)
			}
		};

		// Token: 0x040000D0 RID: 208
		private readonly ValueTuple<string, string>[] _enemyShipHulls = new ValueTuple<string, string>[]
		{
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_1"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_2"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_3"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_round_ship", "sp_enemy_ship_4"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_5"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_7"),
			new ValueTuple<string, string>("naval_storyline_quest_4_boss_light_ship", "sp_enemy_ship_6"),
			new ValueTuple<string, string>("ship_storyline_quest_4_boss_cog_ship", "sp_enemy_ship_8")
		};

		// Token: 0x040000D1 RID: 209
		private readonly List<ValueTuple<string, int>[]> _initialEnemyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 5),
				new ValueTuple<string, int>("sea_hounds", 10)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 6),
				new ValueTuple<string, int>("sea_hounds_pups", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 9),
				new ValueTuple<string, int>("sea_hounds_pups", 14)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 4),
				new ValueTuple<string, int>("sea_hounds", 11)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 3),
				new ValueTuple<string, int>("sea_hounds", 9)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 3),
				new ValueTuple<string, int>("sea_hounds_pups", 6)
			}
		};

		// Token: 0x040000D2 RID: 210
		private readonly List<ValueTuple<string, int>[]> _reinforcementEnemyShipAgents = new List<ValueTuple<string, int>[]>
		{
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 5),
				new ValueTuple<string, int>("sea_hounds_pups", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 1),
				new ValueTuple<string, int>("sea_hounds_pups", 3)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 6),
				new ValueTuple<string, int>("sea_hounds", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 1),
				new ValueTuple<string, int>("sea_hounds_pups", 2)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds", 4)
			},
			new ValueTuple<string, int>[]
			{
				new ValueTuple<string, int>("sea_hounds_marksman", 2),
				new ValueTuple<string, int>("sea_hounds_pups", 4)
			}
		};

		// Token: 0x040000D3 RID: 211
		private readonly Dictionary<int, string> _enemyShipsToAddBallista = new Dictionary<int, string>
		{
			{
				2,
				"fore_mangonel"
			},
			{
				4,
				"fore_mangonel"
			},
			{
				6,
				"fore_mangonel"
			},
			{
				8,
				"fore_mangonel"
			}
		};

		// Token: 0x040000D4 RID: 212
		private MissionShip _playerShip;

		// Token: 0x040000D7 RID: 215
		private GameEntity _trailingTargetObject;

		// Token: 0x040000D8 RID: 216
		private ShipTargetMissionObject _playerShipTargetObject;

		// Token: 0x040000D9 RID: 217
		private readonly FloatingFortressSetPieceBattleMissionController.TrailController _playerShipTargetObjectTrailController = new FloatingFortressSetPieceBattleMissionController.TrailController(6f, 0.25f);

		// Token: 0x040000DA RID: 218
		private MBList<MissionShip> _enemyMissionShipsOrdered;

		// Token: 0x040000DB RID: 219
		private bool _isPhaseOneInitialized;

		// Token: 0x040000DC RID: 220
		private int _currentPhaseOneInitializationTick;

		// Token: 0x040000DD RID: 221
		private float _playerLoseRemainingTime = 5f;

		// Token: 0x040000DE RID: 222
		private float _lastRandomAttackPointPickTime;

		// Token: 0x040000DF RID: 223
		private Vec3 _randomAttackPoint;

		// Token: 0x040000E0 RID: 224
		private bool _shouldStartPhaseTwo;

		// Token: 0x040000E1 RID: 225
		private bool _isPhaseTwoInitialized;

		// Token: 0x040000E2 RID: 226
		private int _currentPhaseTwoInitializationTick;

		// Token: 0x040000E3 RID: 227
		private bool _isMissionSuccessful;

		// Token: 0x040000E4 RID: 228
		private bool _isMissionFailed;

		// Token: 0x040000E5 RID: 229
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x040000E6 RID: 230
		private readonly MBList<MissionShip> _playerAllyMissionShips = new MBList<MissionShip>();

		// Token: 0x040000E7 RID: 231
		private readonly MBList<ValueTuple<MissionShip, bool>> _playerAllyShipAnchorState = new MBList<ValueTuple<MissionShip, bool>>();

		// Token: 0x040000E8 RID: 232
		private readonly MBList<DestructableComponent> _enemySiegeWeaponDestructables = new MBList<DestructableComponent>();

		// Token: 0x040000E9 RID: 233
		private readonly Dictionary<DestructableComponent, DestructableComponent> _enemySiegeWeaponByCover = new Dictionary<DestructableComponent, DestructableComponent>();

		// Token: 0x040000EA RID: 234
		private readonly Dictionary<RangedSiegeWeapon, Agent> _cachedMangonelAgents = new Dictionary<RangedSiegeWeapon, Agent>();

		// Token: 0x040000EB RID: 235
		private NavalAgentsLogic _navalAgentsLogic;

		// Token: 0x040000EC RID: 236
		private NavalShipsLogic _navalShipsLogic;

		// Token: 0x040000ED RID: 237
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipTooCloseLine;

		// Token: 0x040000EE RID: 238
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipLowHpLine;

		// Token: 0x040000EF RID: 239
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipRemainingAmmoLine;

		// Token: 0x040000F0 RID: 240
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipStandingStillLine;

		// Token: 0x040000F1 RID: 241
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipHitLine;

		// Token: 0x040000F2 RID: 242
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerShipSailDestroyedLine;

		// Token: 0x040000F3 RID: 243
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerTookMangonelDownLine;

		// Token: 0x040000F4 RID: 244
		private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine _playerTookAllMangonelsDownLine;

		// Token: 0x040000F5 RID: 245
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x040000F6 RID: 246
		private BoardFloatingFortressObjective _boardFloatingFortressObjective;

		// Token: 0x040000F7 RID: 247
		private DefeatTheEnemyCrewObjective _defeatTheEnemyCrewObjective;

		// Token: 0x0200019A RID: 410
		private abstract class ConversationLine
		{
			// Token: 0x060019C3 RID: 6595 RVA: 0x000B5459 File Offset: 0x000B3659
			public void TryPlayLine()
			{
				if (!this.CanBePlayed())
				{
					return;
				}
				this.Play();
			}

			// Token: 0x060019C4 RID: 6596
			protected abstract void Play();

			// Token: 0x060019C5 RID: 6597
			public abstract void Stop();

			// Token: 0x060019C6 RID: 6598
			public abstract bool IsPlaying();

			// Token: 0x060019C7 RID: 6599
			protected abstract bool CanBePlayed();
		}

		// Token: 0x0200019B RID: 411
		private class SimpleConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060019C9 RID: 6601 RVA: 0x000B5472 File Offset: 0x000B3672
			public SimpleConversationLine(CharacterObject speaker, string line, float cooldown, MBInformationManager.NotificationPriority priority)
			{
				this._speaker = speaker;
				this._cooldown = cooldown;
				this._priority = priority;
				this._line = new TextObject(line, null);
				this._blockedTime = 0f;
			}

			// Token: 0x060019CA RID: 6602 RVA: 0x000B54A8 File Offset: 0x000B36A8
			protected override void Play()
			{
				this._handle = CampaignInformationManager.AddDialogLine(this._line, this._speaker, null, 0, this._priority);
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060019CB RID: 6603 RVA: 0x000B54E0 File Offset: 0x000B36E0
			public override void Stop()
			{
				CampaignInformationManager.ClearDialogNotification(this._handle, false);
			}

			// Token: 0x060019CC RID: 6604 RVA: 0x000B54EE File Offset: 0x000B36EE
			public override bool IsPlaying()
			{
				return this._handle != null && CampaignInformationManager.GetStatusOfDialogNotification(this._handle) == MBInformationManager.NotificationStatus.CurrentlyActive;
			}

			// Token: 0x060019CD RID: 6605 RVA: 0x000B5508 File Offset: 0x000B3708
			protected override bool CanBePlayed()
			{
				return this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000CCE RID: 3278
			private readonly TextObject _line;

			// Token: 0x04000CCF RID: 3279
			private readonly CharacterObject _speaker;

			// Token: 0x04000CD0 RID: 3280
			private readonly float _cooldown;

			// Token: 0x04000CD1 RID: 3281
			private readonly MBInformationManager.NotificationPriority _priority;

			// Token: 0x04000CD2 RID: 3282
			private MBInformationManager.DialogNotificationHandle _handle;

			// Token: 0x04000CD3 RID: 3283
			private float _blockedTime;
		}

		// Token: 0x0200019C RID: 412
		private class VariantConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060019CE RID: 6606 RVA: 0x000B5520 File Offset: 0x000B3720
			public VariantConversationLine(FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines, FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType variationType, float cooldown, bool canShowEachLineOnce = false)
			{
				this._lines = lines.ToList<FloatingFortressSetPieceBattleMissionController.ConversationLine>();
				this._variationType = variationType;
				this._cooldown = cooldown;
				this._canShowEachLineOnce = canShowEachLineOnce;
				this._current = -1;
				this._active = null;
				this._blockedTime = 0f;
			}

			// Token: 0x060019CF RID: 6607 RVA: 0x000B5570 File Offset: 0x000B3770
			protected override void Play()
			{
				FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType variationType = this._variationType;
				if (variationType != FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Ordered)
				{
					if (variationType != FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType.Random)
					{
						Debug.FailedAssert("Unknown variation type!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\FloatingFortressSetPieceBattleMissionController.cs", "Play", 138);
						throw new ArgumentOutOfRangeException();
					}
					this._current = MBRandom.RandomInt(0, this._lines.Count);
				}
				else
				{
					this._current = (this._current + 1) % this._lines.Count;
				}
				this._active = this._lines[this._current];
				this._active.TryPlayLine();
				if (this._canShowEachLineOnce)
				{
					this._lines.RemoveAt(this._current);
				}
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060019D0 RID: 6608 RVA: 0x000B5633 File Offset: 0x000B3833
			public override void Stop()
			{
				this._active.Stop();
				this._active = null;
			}

			// Token: 0x060019D1 RID: 6609 RVA: 0x000B5647 File Offset: 0x000B3847
			public override bool IsPlaying()
			{
				return this._active != null && this._active.IsPlaying();
			}

			// Token: 0x060019D2 RID: 6610 RVA: 0x000B565E File Offset: 0x000B385E
			protected override bool CanBePlayed()
			{
				return this._lines.Count > 0 && this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000CD4 RID: 3284
			private int _current;

			// Token: 0x04000CD5 RID: 3285
			private FloatingFortressSetPieceBattleMissionController.ConversationLine _active;

			// Token: 0x04000CD6 RID: 3286
			private float _blockedTime;

			// Token: 0x04000CD7 RID: 3287
			private readonly List<FloatingFortressSetPieceBattleMissionController.ConversationLine> _lines;

			// Token: 0x04000CD8 RID: 3288
			private readonly float _cooldown;

			// Token: 0x04000CD9 RID: 3289
			private readonly FloatingFortressSetPieceBattleMissionController.VariantConversationLine.VariationType _variationType;

			// Token: 0x04000CDA RID: 3290
			private readonly bool _canShowEachLineOnce;

			// Token: 0x020002C6 RID: 710
			public enum VariationType
			{
				// Token: 0x040012AE RID: 4782
				Ordered,
				// Token: 0x040012AF RID: 4783
				Random
			}
		}

		// Token: 0x0200019D RID: 413
		private class SequencedConversationLine : FloatingFortressSetPieceBattleMissionController.ConversationLine
		{
			// Token: 0x060019D3 RID: 6611 RVA: 0x000B5685 File Offset: 0x000B3885
			public SequencedConversationLine(FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines, float cooldown)
			{
				this._lines = lines;
				this._cooldown = cooldown;
				this._blockedTime = 0f;
			}

			// Token: 0x060019D4 RID: 6612 RVA: 0x000B56A8 File Offset: 0x000B38A8
			protected override void Play()
			{
				FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines = this._lines;
				for (int i = 0; i < lines.Length; i++)
				{
					lines[i].TryPlayLine();
				}
				this._blockedTime = Mission.Current.CurrentTime + this._cooldown;
			}

			// Token: 0x060019D5 RID: 6613 RVA: 0x000B56EC File Offset: 0x000B38EC
			public override void Stop()
			{
				FloatingFortressSetPieceBattleMissionController.ConversationLine[] lines = this._lines;
				for (int i = 0; i < lines.Length; i++)
				{
					lines[i].Stop();
				}
			}

			// Token: 0x060019D6 RID: 6614 RVA: 0x000B5716 File Offset: 0x000B3916
			public override bool IsPlaying()
			{
				return this._lines.Any((FloatingFortressSetPieceBattleMissionController.ConversationLine x) => x.IsPlaying());
			}

			// Token: 0x060019D7 RID: 6615 RVA: 0x000B5742 File Offset: 0x000B3942
			protected override bool CanBePlayed()
			{
				return this._blockedTime <= Mission.Current.CurrentTime;
			}

			// Token: 0x04000CDB RID: 3291
			private float _blockedTime;

			// Token: 0x04000CDC RID: 3292
			private readonly float _cooldown;

			// Token: 0x04000CDD RID: 3293
			private readonly FloatingFortressSetPieceBattleMissionController.ConversationLine[] _lines;
		}

		// Token: 0x0200019E RID: 414
		private class CircularBuffer<T>
		{
			// Token: 0x060019D8 RID: 6616 RVA: 0x000B5759 File Offset: 0x000B3959
			public CircularBuffer(int capacity)
			{
				this._capacity = capacity;
				this._buffer = new T[capacity];
				this._head = 0;
				this._tail = 0;
				this.Count = 0;
			}

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x060019D9 RID: 6617 RVA: 0x000B5789 File Offset: 0x000B3989
			// (set) Token: 0x060019DA RID: 6618 RVA: 0x000B5791 File Offset: 0x000B3991
			public int Count { get; private set; }

			// Token: 0x060019DB RID: 6619 RVA: 0x000B579C File Offset: 0x000B399C
			public void Add(T item)
			{
				this._buffer[this._tail] = item;
				this._tail = (this._tail + 1) % this._capacity;
				if (this.Count < this._capacity)
				{
					int count = this.Count;
					this.Count = count + 1;
					return;
				}
				this._head = (this._head + 1) % this._capacity;
			}

			// Token: 0x170003FD RID: 1021
			public T this[int index]
			{
				get
				{
					int num = (this._head + index) % this._capacity;
					return this._buffer[num];
				}
				set
				{
					int num = (this._head + index) % this._capacity;
					this._buffer[num] = value;
				}
			}

			// Token: 0x04000CDE RID: 3294
			private readonly T[] _buffer;

			// Token: 0x04000CDF RID: 3295
			private int _head;

			// Token: 0x04000CE0 RID: 3296
			private int _tail;

			// Token: 0x04000CE1 RID: 3297
			private readonly int _capacity;
		}

		// Token: 0x0200019F RID: 415
		private class TrailController
		{
			// Token: 0x060019DE RID: 6622 RVA: 0x000B585C File Offset: 0x000B3A5C
			public TrailController(float trailDelay, float recordInterval)
			{
				this._trailDelay = trailDelay;
				this._recordInterval = recordInterval;
				this._lastRecordTime = 0f;
				int num = (int)Math.Ceiling((double)(trailDelay / recordInterval));
				num = Math.Max(num, 10) + 1;
				this._positions = new FloatingFortressSetPieceBattleMissionController.CircularBuffer<Vec3>(num);
				this._timestamps = new FloatingFortressSetPieceBattleMissionController.CircularBuffer<float>(num);
			}

			// Token: 0x060019DF RID: 6623 RVA: 0x000B58B6 File Offset: 0x000B3AB6
			public void RecordPosition(Vec3 position, float currentTime)
			{
				if (currentTime - this._lastRecordTime >= this._recordInterval)
				{
					this._positions.Add(position);
					this._timestamps.Add(currentTime);
					this._lastRecordTime = currentTime;
				}
			}

			// Token: 0x060019E0 RID: 6624 RVA: 0x000B58E8 File Offset: 0x000B3AE8
			public Vec3 GetTrailEndPosition(float currentTime)
			{
				if (this._positions.Count == 0)
				{
					return default(Vec3);
				}
				float num = currentTime - this._trailDelay;
				for (int i = this._timestamps.Count - 1; i >= 1; i--)
				{
					float num2 = this._timestamps[i - 1];
					float num3 = this._timestamps[i];
					if (num >= num2 && num <= num3)
					{
						float alpha = (num - num2) / (num3 - num2);
						Vec3 v = this._positions[i - 1];
						Vec3 v2 = this._positions[i];
						return Vec3.Lerp(v, v2, alpha);
					}
				}
				if (num > this._timestamps[0])
				{
					return this._positions[this._positions.Count - 1];
				}
				return this._positions[0];
			}

			// Token: 0x04000CE3 RID: 3299
			private readonly FloatingFortressSetPieceBattleMissionController.CircularBuffer<Vec3> _positions;

			// Token: 0x04000CE4 RID: 3300
			private readonly FloatingFortressSetPieceBattleMissionController.CircularBuffer<float> _timestamps;

			// Token: 0x04000CE5 RID: 3301
			private readonly float _trailDelay;

			// Token: 0x04000CE6 RID: 3302
			private readonly float _recordInterval;

			// Token: 0x04000CE7 RID: 3303
			private float _lastRecordTime;
		}
	}
}

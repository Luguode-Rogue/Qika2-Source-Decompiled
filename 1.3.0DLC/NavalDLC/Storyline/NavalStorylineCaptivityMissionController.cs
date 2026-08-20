using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using NavalDLC.Missions.Objects.UsableMachines;
using NavalDLC.Missions.ShipActuators;
using NavalDLC.Missions.ShipControl;
using NavalDLC.Missions.ShipInput;
using NavalDLC.Storyline.Objectives.Captivity;
using SandBox;
using SandBox.Missions.AgentBehaviors;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.MissionLogics;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.Storyline
{
	// Token: 0x02000030 RID: 48
	public class NavalStorylineCaptivityMissionController : MissionLogic
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00011271 File Offset: 0x0000F471
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00011279 File Offset: 0x0000F479
		public MissionShip MissionShip { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00011282 File Offset: 0x0000F482
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0001128A File Offset: 0x0000F48A
		public bool IsPlayerFree { get; private set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00011293 File Offset: 0x0000F493
		public bool HasTalkedToGunnar
		{
			get
			{
				return this._hasTalkedToGunnar;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0001129B File Offset: 0x0000F49B
		// (set) Token: 0x06000262 RID: 610 RVA: 0x000112A3 File Offset: 0x0000F4A3
		public bool WasPlayerKnockedOut { get; private set; }

		// Token: 0x06000263 RID: 611 RVA: 0x000112AC File Offset: 0x0000F4AC
		public NavalStorylineCaptivityMissionController(CharacterObject allyCharacter, BasicCharacterObject enemyCharacter, CharacterObject crewCharacter)
		{
			this._allyCharacterObject = allyCharacter;
			this._enemyCharacterObject = enemyCharacter;
			this._crewCharacterObject = crewCharacter;
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0001132C File Offset: 0x0000F52C
		public override void OnBehaviorInitialize()
		{
			if (!SailWindProfile.IsSailWindProfileInitialized)
			{
				SailWindProfile.InitializeProfile();
			}
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0001133A File Offset: 0x0000F53A
		public bool IsInitialized()
		{
			return this._missionInitializationPeriod > 1;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00011348 File Offset: 0x0000F548
		public override void OnMissionTick(float dt)
		{
			if (this._missionInitializationPeriod == 0)
			{
				if (!SailWindProfile.IsSailWindProfileInitialized)
				{
					SailWindProfile.InitializeProfile();
				}
				this._missionInitializationPeriod++;
				this._missionObjectiveLogic = base.Mission.GetMissionBehavior<MissionObjectiveLogic>();
				this.UpdateEntityReferences();
				base.Mission.PlayerTeam.DisableDetachmentTicking();
				base.Mission.Scene.SetWaterStrength(0f);
				this.MissionShip = this.CreateShip();
				this.UpdateEntityReferences();
				this.CategorizeOars();
				this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(false);
				this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(false);
				this.MissionShip.SetController(ShipControllerType.AI, false);
				this.MissionShip.SetCustomSailSetting(true, SailInput.Raised);
				MatrixFrame globalFrame = this.MissionShip.GlobalFrame;
				ShipOrder shipOrder = this.MissionShip.ShipOrder;
				Vec2 vec = globalFrame.origin.AsVec2 + globalFrame.rotation.f.AsVec2 * 50f;
				shipOrder.SetShipMovementOrder(vec);
				GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("sp_wind"));
				if (gameEntity != null)
				{
					Vec3 f = gameEntity.GetGlobalFrame().rotation.f;
					Vec2 vec2 = f.AsVec2.Normalized() * 1.1f;
					Mission.Current.Scene.SetGlobalWindStrengthVector(vec2);
				}
				base.Mission.Scene.SetWaterStrength(1f);
				base.Mission.OnInitialSpawnCompleted(BattleSideEnum.None);
				MBMusicManager.Current.StartThemeWithConstantIntensity(MusicTheme.StealthA, false);
				MBMusicManager.Current.ChangeCurrentThemeIntensity(-1f);
				MBMusicManager.Current.ChangeCurrentThemeIntensity(0.5f);
			}
			else if (this._missionInitializationPeriod == 1)
			{
				this._missionInitializationPeriod++;
				this.SpawnPlayerAgent();
				this.SpawnAllyAgent();
				this.SpawnEnemyAgents();
				this.SpawnCrewAgents();
				this.SpawnWeapon();
				this.InitializeUsableMachines();
				this.SetOarForceMultipliers(0.01f);
				this.MissionShip.Formation.SetFacingOrder(FacingOrder.FacingOrderLookAtDirection((-this.MissionShip.GameEntity.GetGlobalFrame().rotation.f).AsVec2));
				TextObject textObject = new TextObject("{=lRLE9fpA}{PLAYER.NAME}! Your chain is loose. It's now or never! Get up and strike them down!", null);
				textObject.SetCharacterProperties("PLAYER", Hero.MainHero.CharacterObject, false);
				CampaignInformationManager.AddDialogLine(textObject, this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
				CaptivityEscapeCaptivityObjective objective = new CaptivityEscapeCaptivityObjective(Mission.Current, this);
				this._missionObjectiveLogic.StartObjective(objective);
			}
			this.CheckEnemyAlarmedState();
			this.CheckIfCrewmenAreNearby();
			if (this._isPlayerTinkeringWithTheBindsMachine)
			{
				this.CheckIfPlayerIsReleasedFromOar();
			}
			if (this._hasSavedOarsmen && !this._hasTalkedToGunnar)
			{
				this._speechDelayTimer += dt;
				if (!this._isConversationSetupInProgress && this._speechDelayTimer > 0.75f)
				{
					this.SetupPostFightConversation();
				}
				if (this._speechDelayTimer > 1.75f)
				{
					this.StartPostFightConversation();
					this.ReenableAllOars();
				}
			}
			if (this._allScatteredCrewMembersAreSaved && !this._hasTalkedToGunnarOutro)
			{
				this._outroSpeechDelayTimer += dt;
				if (!this._isConversationSetupInProgress && this._outroSpeechDelayTimer > 0.75f)
				{
					this.SetupSavedCrewConversation();
				}
				if (this._outroSpeechDelayTimer > 1.75f)
				{
					this.StartSavedCrewConversation();
				}
			}
			if (this.HasTalkedToGunnar)
			{
				if (this.MissionShip.ShipOrder.OarsmenLevel > 0)
				{
					foreach (Agent agent in this._crewAgents)
					{
						if (agent.IsActive())
						{
							this.MakeAgentUseAssignedOarMachine(agent);
						}
					}
					foreach (Agent agent2 in this._savedScatteredAgents)
					{
						if (agent2.IsActive() && agent2 != this._crewConversationAgent)
						{
							this.MakeAgentUseAssignedOarMachine(agent2);
						}
					}
					if (!this._allScatteredCrewMembersAreSaved && !Campaign.Current.ConversationManager.IsAgentInConversation(this._gunnarAgent))
					{
						this.MakeAgentUseAssignedOarMachine(this._gunnarAgent);
					}
				}
				int oarsmenLevel = this.MissionShip.ShipOrder.OarsmenLevel;
				if (this._previousOarsmenLevel != oarsmenLevel)
				{
					this.OnOarsmenLevelChanged(oarsmenLevel);
					this._previousOarsmenLevel = oarsmenLevel;
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00011818 File Offset: 0x0000FA18
		private void MakeAgentUseAssignedOarMachine(Agent agent)
		{
			if (!agent.IsDetachedFromFormation)
			{
				ShipOarMachine oarMachineToUse;
				this._oarAssignments.TryGetValue(agent, out oarMachineToUse);
				if (oarMachineToUse == null)
				{
					oarMachineToUse = this.GetOarMachineToUse();
					if (oarMachineToUse != null)
					{
						this._oarAssignments.Add(agent, oarMachineToUse);
					}
				}
				if (!oarMachineToUse.IsDisabledForBattleSideAI(agent.Team.Side))
				{
					oarMachineToUse.AddAgentAtSlotIndex(agent, 0);
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00011874 File Offset: 0x0000FA74
		private void CheckIfCrewmenAreNearby()
		{
			if (this._hasSavedOarsmen && !this._allScatteredCrewMembersAreSaved && this._scatteredCrew.Count > 0)
			{
				Vec3 origin = this.MissionShip.GlobalFrame.origin;
				for (int i = this._scatteredCrew.Count - 1; i >= 0; i--)
				{
					ValueTuple<Agent, bool> valueTuple = this._scatteredCrew[i];
					Agent item = valueTuple.Item1;
					if (this.MissionShip.GetIsAgentOnShip(item, false) && item.CurrentlyUsedGameObject == null)
					{
						this._scatteredCrew.RemoveAt(i);
						this._savedScatteredAgents.Add(item);
						if (this._savedScatteredAgents.Count == 2)
						{
							this.OnFirstHighlightClearedEvent();
							this.OnFirstHighlightCleared();
						}
						if (this._savedScatteredAgents.Count == this._saveTargetAgentCount)
						{
							this.OnAllCrewSaved();
						}
					}
					else if (!valueTuple.Item2 && origin.DistanceSquared(valueTuple.Item1.Position) <= 900f)
					{
						this._scatteredCrew[i] = new ValueTuple<Agent, bool>(valueTuple.Item1, true);
						valueTuple.Item1.ClearTargetFrame();
						valueTuple.Item1.Formation = base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry);
						this.MissionShip.SetShipClimbingOrderStandAloneTickingActive(true);
						NavalAgentsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalAgentsLogic>();
						missionBehavior.AddAgentToShip(valueTuple.Item1, this.MissionShip);
						missionBehavior.TransferAgentToShip(valueTuple.Item1, this.MissionShip);
						this.OnPlayerReachedFirstZone();
						if (item.Position.DistanceSquared(this._spawnZone1.GlobalPosition) > item.Position.DistanceSquared(this._spawnZone2.GlobalPosition))
						{
							if (this._spawnZone2HelpSoundEvent != null)
							{
								this._spawnZone2HelpSoundEvent.Stop();
								this._spawnZone2HelpSoundEvent = null;
							}
						}
						else if (this._spawnZone1HelpSoundEvent != null)
						{
							this._spawnZone1HelpSoundEvent.Stop();
							this._spawnZone1HelpSoundEvent = null;
						}
					}
				}
				if (!this._allScatteredCrewMembersAreSaved)
				{
					if (this._spawnZone1.GlobalPosition.DistanceSquared(origin) <= 900f)
					{
						this._entities.First((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(false);
					}
					if (this._spawnZone2.GlobalPosition.DistanceSquared(origin) <= 900f)
					{
						this._entities.First((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(false);
					}
				}
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00011B15 File Offset: 0x0000FD15
		private void UpdateEntityReferences()
		{
			this._entities.Clear();
			base.Mission.Scene.GetEntities(ref this._entities);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00011B38 File Offset: 0x0000FD38
		private void CheckEnemyAlarmedState()
		{
			foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
			{
				if (!agent.IsAlarmed())
				{
					foreach (Agent agent2 in base.Mission.PlayerTeam.ActiveAgents)
					{
						bool flag = agent.GetComponent<CampaignAgentComponent>().AgentNavigator.CanSeeAgent(agent2);
						float num = agent.Position.DistanceSquared(agent2.Position);
						if (num <= 5f || (num <= 10f && flag))
						{
							this.OnAgentEntersFight(agent, agent2);
						}
					}
				}
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00011C30 File Offset: 0x0000FE30
		public override InquiryData OnEndMissionRequest(out bool canLeave)
		{
			canLeave = this._isFinalized;
			return null;
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00011C3C File Offset: 0x0000FE3C
		private MissionShip CreateShip()
		{
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawnpoint_ship"));
			MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
			float waterLevelAtPosition = Mission.Current.Scene.GetWaterLevelAtPosition(gameEntity.GlobalPosition.AsVec2, true, false);
			globalFrame.origin = new Vec3(gameEntity.GlobalPosition.x, gameEntity.GlobalPosition.y, waterLevelAtPosition, -1f);
			Team team = Mission.GetTeam(TeamSideEnum.PlayerTeam);
			Formation formation = team.GetFormation(FormationClass.Infantry);
			Ship shipOrigin = PartyBase.MainParty.Ships.FirstOrDefault((Ship s) => s.ShipHull.StringId == "ship_knarr_storyline") ?? PartyBase.MainParty.Ships.First<Ship>();
			MissionShip missionShip = missionBehavior.SpawnShip(shipOrigin, globalFrame, team, formation, false, FormationClass.NumberOfRegularFormations, true);
			missionShip.ShipOrder.SetAIControllableWithoutTroops(true);
			missionShip.ShipOrder.SetOrderOarsmenLevel(2);
			missionShip.SetShipOrderActive(false);
			return missionShip;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00011D50 File Offset: 0x0000FF50
		private void SpawnPlayerAgent()
		{
			ShipOarMachine firstScriptOfType = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("target_player")).Parent.GetFirstScriptOfType<ShipOarMachine>();
			firstScriptOfType.PilotStandingPoint.AddComponent(new ResetAnimationOnStopUsageComponent(ActionIndexCache.act_none, true));
			this._oarUsedByPlayer = firstScriptOfType;
			WeakGameEntity gameEntity = this._oarUsedByPlayer.PilotStandingPoint.GameEntity;
			Formation formation = base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry);
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("item_set_player_captivity");
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 asVec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(asVec).NoHorses(true).NoWeapons(true).Formation(formation).Equipment(@object.DefaultEquipment);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			agent.Controller = AgentControllerType.Player;
			agent.UseGameObject(this._oarUsedByPlayer.PilotStandingPoint, -1);
			this._oarUsedByPlayer.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00011EB0 File Offset: 0x000100B0
		private void SpawnAllyAgent()
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("target_ally"));
			this._oarUsedByAlly = gameEntity.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_ally")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType.SetOarMachine(this._oarUsedByAlly);
			this._agentBindMachines.Add(firstScriptOfType);
			WeakGameEntity gameEntity2 = this._oarUsedByAlly.PilotStandingPoint.GameEntity;
			MBEquipmentRoster @object = Game.Current.ObjectManager.GetObject<MBEquipmentRoster>("item_set_gangradir_captivity");
			Formation formation = base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry);
			AgentBuildData agentBuildData = new AgentBuildData(this._allyCharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, this._allyCharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = gameEntity2.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 asVec = gameEntity2.GetGlobalFrame().rotation.f.AsVec2;
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(asVec).NoHorses(true).NoWeapons(false).Equipment(@object.DefaultEquipment).Formation(formation);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
			this._gunnarAgent = agent;
			this.OnAgentAssignedToOarOnSpawn(agent, this._oarUsedByAlly);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00012034 File Offset: 0x00010234
		private Agent SpawnAllyCrewAgent(Vec3 globalPosition, Vec2 globalDirection)
		{
			AgentBuildData agentBuildData = new AgentBuildData(this._crewCharacterObject).TroopOrigin(new SimpleAgentOrigin(this._crewCharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerTeam).InitialPosition(globalPosition).InitialDirection(globalDirection).NoHorses(true).NoWeapons(false);
			Agent agent = Mission.Current.SpawnAgent(agentBuildData, false, null, null);
			agent.GetComponent<AgentNavalComponent>().SetCanDrown(false);
			agent.SetTargetPosition(agent.Position.AsVec2);
			VisualTrackerMissionBehavior missionBehavior = Mission.Current.GetMissionBehavior<VisualTrackerMissionBehavior>();
			if (missionBehavior != null)
			{
				missionBehavior.RegisterLocalOnlyObject(agent);
			}
			return agent;
		}

		// Token: 0x06000270 RID: 624 RVA: 0x000120D8 File Offset: 0x000102D8
		private void SpawnEnemyAgents()
		{
			foreach (GameEntity gameEntity in (from t in this._entities
			where t.HasTag("spawnpoint_guard")
			select t).ToList<GameEntity>())
			{
				AgentBuildData agentBuildData = new AgentBuildData(this._enemyCharacterObject).TroopOrigin(new SimpleAgentOrigin(this._enemyCharacterObject, -1, null, default(UniqueTroopDescriptor))).Team(base.Mission.PlayerEnemyTeam);
				Vec3 globalPosition = gameEntity.GlobalPosition;
				AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
				Vec2 vec = gameEntity.GetGlobalFrame().rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
				CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
				if (component.AgentNavigator == null)
				{
					component.CreateAgentNavigator();
				}
				string actName = "act_drunk_trio_right";
				if (gameEntity.HasTag("guard_1"))
				{
					actName = "act_drunk_trio_middle";
				}
				else if (gameEntity.HasTag("guard_2"))
				{
					actName = "act_drunk_trio_left";
				}
				else if (gameEntity.HasTag("guard_3"))
				{
					actName = "act_drunk_trio_right";
				}
				MBActionSet actionSet = MBGlobals.GetActionSet("as_human_hideout_bandit");
				AnimationSystemData animationSystemData = agentBuildData3.AgentMonster.FillAnimationSystemData(actionSet, NavalStorylineData.Gunnar.CharacterObject.GetStepSize(), false);
				agent.SetActionSet(ref animationSystemData);
				int channelNo = 0;
				ActionIndexCache actionIndexCache = ActionIndexCache.Create(actName);
				agent.SetActionChannel(channelNo, actionIndexCache, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x000122B4 File Offset: 0x000104B4
		private void SpawnCrewAgents()
		{
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_1"));
			ShipOarMachine firstScriptOfType = gameEntity.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType2 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_1")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType2.SetOarMachine(firstScriptOfType);
			this._agentBindMachines.Add(firstScriptOfType2);
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_2"));
			ShipOarMachine firstScriptOfType3 = gameEntity2.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType4 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_2")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType4.SetOarMachine(firstScriptOfType3);
			this._agentBindMachines.Add(firstScriptOfType4);
			GameEntity gameEntity3 = this._entities.First((GameEntity t) => t.HasTag("spawnpoint_neutral_npc_3"));
			ShipOarMachine firstScriptOfType5 = gameEntity3.Parent.GetFirstScriptOfType<ShipOarMachine>();
			AgentBindsMachine firstScriptOfType6 = this._entities.First((GameEntity t) => t.HasTag("agentbind_neutral_3")).GetFirstScriptOfType<AgentBindsMachine>();
			firstScriptOfType6.SetOarMachine(firstScriptOfType5);
			this._agentBindMachines.Add(firstScriptOfType6);
			foreach (GameEntity gameEntity4 in new GameEntity[]
			{
				gameEntity,
				gameEntity2,
				gameEntity3
			})
			{
				PartyBase.MainParty.AddMember(this._crewCharacterObject, 1, 0);
				Formation formation = base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry);
				AgentBuildData agentBuildData = new AgentBuildData(this._crewCharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, this._crewCharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
				Vec3 globalPosition = gameEntity4.GlobalPosition;
				AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
				Vec2 vec = gameEntity4.GetGlobalFrame().rotation.f.AsVec2;
				vec = vec.Normalized();
				AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false).Formation(formation);
				Agent agent = Mission.Current.SpawnAgent(agentBuildData3, false, null, null);
				this._crewAgents.Add(agent);
				ShipOarMachine firstScriptOfType7 = gameEntity4.Parent.GetFirstScriptOfType<ShipOarMachine>();
				this.OnAgentAssignedToOarOnSpawn(agent, firstScriptOfType7);
				this._spawnedOarsmenCount++;
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00012568 File Offset: 0x00010768
		private void OnAgentAssignedToOarOnSpawn(Agent agent, ShipOarMachine oarMachine)
		{
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, false);
			}
			agent.Detachment = oarMachine;
			agent.UseGameObject(oarMachine.PilotStandingPoint, -1);
			this._oarAssignments.Add(agent, oarMachine);
			oarMachine.OnPilotAssignedDuringSpawn();
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000125A4 File Offset: 0x000107A4
		private void SpawnWeapon()
		{
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("pickup_weapon"));
			ItemObject @object = MBObjectManager.Instance.GetObject<ItemObject>("shackle");
			MissionWeapon missionWeapon = new MissionWeapon(@object, null, null);
			this._weaponEntity = Mission.Current.SpawnWeaponWithNewEntity(ref missionWeapon, Mission.WeaponSpawnFlags.WithPhysics, gameEntity.GetGlobalFrame()).GetFirstScriptOfType<SpawnedItemEntity>();
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00012614 File Offset: 0x00010814
		public override void OnObjectUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			if (userAgent.IsPlayerControlled)
			{
				this.OnMarkedObjectStatusChangedEvent();
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001262C File Offset: 0x0001082C
		public override void OnObjectStoppedBeingUsed(Agent userAgent, UsableMissionObject usedObject)
		{
			if (this._isFinalized)
			{
				return;
			}
			if (userAgent.IsPlayerControlled && usedObject == this._oarUsedByPlayer.PilotStandingPoint)
			{
				this.OnPlayerStartedEscape();
			}
			else if (userAgent == this._gunnarAgent || userAgent.Character == this._crewCharacterObject)
			{
				if (!this.HasTalkedToGunnar)
				{
					this._savedOarsmenCount++;
					AgentBindsMachine agentBindsMachine = this._agentBindMachines.FirstOrDefault((AgentBindsMachine t) => t.ShipOarMachine.PilotStandingPoint == usedObject);
					if (agentBindsMachine != null)
					{
						agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = true;
					}
					if (!this._hasSavedOarsmen && this._savedOarsmenCount >= this._spawnedOarsmenCount + 1)
					{
						this._hasSavedOarsmen = true;
						this.OnStartFadeOutEvent(0.75f, 1f, 0.75f);
					}
				}
				UsableMissionObject usedObject2 = usedObject;
				if (usedObject2 != null && usedObject2.GameEntity.Parent.HasScriptOfType<ShipOarMachine>())
				{
					Vec3 origin = usedObject.GameEntity.GetGlobalFrame().origin;
					WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, origin);
					userAgent.SetScriptedPosition(ref worldPosition, true, Agent.AIScriptedFrameFlags.None);
				}
				else
				{
					WorldPosition worldPosition2 = userAgent.GetWorldPosition();
					userAgent.SetScriptedPosition(ref worldPosition2, true, Agent.AIScriptedFrameFlags.None);
				}
			}
			this.OnMarkedObjectStatusChangedEvent();
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00012780 File Offset: 0x00010980
		private void HandleChainVisualsAfterDialogue()
		{
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.Deactivate();
				agentBindsMachine.GameEntity.SetVisibilityExcludeParents(false);
			}
			GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_ally_broken"));
			if (gameEntity != null)
			{
				gameEntity.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_1_broken"));
			if (gameEntity2 != null)
			{
				gameEntity2.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity3 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_2_broken"));
			if (gameEntity3 != null)
			{
				gameEntity3.SetVisibilityExcludeParents(true);
			}
			GameEntity gameEntity4 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("agentbind_neutral_3_broken"));
			if (gameEntity4 == null)
			{
				return;
			}
			gameEntity4.SetVisibilityExcludeParents(true);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x000128B8 File Offset: 0x00010AB8
		private void OnPlayerStartedEscape()
		{
			this.OnPlayerStartedEscapeEvent();
			this._tinkeringAction = ActionIndexCache.Create("act_cutscene_break_chains_1");
			Agent.Main.SetActionChannel(0, this._tinkeringAction, false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			this._isPlayerTinkeringWithTheBindsMachine = true;
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00012920 File Offset: 0x00010B20
		private void CheckIfPlayerIsReleasedFromOar()
		{
			if (Agent.Main.GetCurrentAction(0) == this._tinkeringAction && Agent.Main.GetCurrentActionProgress(0) > 0.95f)
			{
				Agent.Main.ClearHandInverseKinematics();
				CampaignInformationManager.AddDialogLine(new TextObject("{=g1PnXEDa}{PLAYER.NAME}! It's now or never! Go, cut those bastards down!", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
				bool flag;
				Agent.Main.OnItemPickup(this._weaponEntity, EquipmentIndex.WeaponItemBeginSlot, out flag);
				this._isPlayerTinkeringWithTheBindsMachine = false;
				this.IsPlayerFree = true;
				GameEntity gameEntity = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("player_shackle"));
				if (gameEntity != null)
				{
					gameEntity.SetVisibilityExcludeParents(false);
				}
				this._oarUsedByPlayer.PilotStandingPoint.IsDisabledForPlayers = true;
				CaptivityDefeatCaptorsObjective objective = new CaptivityDefeatCaptorsObjective(Mission.Current, this);
				this._missionObjectiveLogic.StartObjective(objective);
				this.MissionShip.ShipOrder.SetShipStopOrder();
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00012A24 File Offset: 0x00010C24
		private void TriggerEnemies()
		{
			foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
			{
				if (agent.IsAIControlled && !agent.IsUsingGameObject && !agent.IsAlarmed())
				{
					this.OnAgentEntersFight(agent, null);
				}
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00012A9C File Offset: 0x00010C9C
		private void OnAgentEntersFight(Agent agent, Agent targetAgent = null)
		{
			AgentFlag agentFlags = agent.GetAgentFlags();
			agent.SetAgentFlags(agentFlags | AgentFlag.CanGetAlarmed);
			agent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
			CampaignAgentComponent component = agent.GetComponent<CampaignAgentComponent>();
			AgentNavigator agentNavigator = component.AgentNavigator ?? component.CreateAgentNavigator();
			AlarmedBehaviorGroup alarmedBehaviorGroup = agentNavigator.GetBehaviorGroup<AlarmedBehaviorGroup>();
			if (alarmedBehaviorGroup == null)
			{
				alarmedBehaviorGroup = agentNavigator.AddBehaviorGroup<AlarmedBehaviorGroup>();
				alarmedBehaviorGroup.AddBehavior<FightBehavior>();
			}
			alarmedBehaviorGroup.SetScriptedBehavior<FightBehavior>();
			agent.SetAutomaticTargetSelection(false);
			if (targetAgent == null)
			{
				targetAgent = Agent.Main;
			}
			if (targetAgent != null)
			{
				agent.SetTargetAgent(targetAgent);
				AlarmedBehaviorGroup.AlarmAgent(agent);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00012B48 File Offset: 0x00010D48
		public override void OnEarlyAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (this._scatteredCrew != null && this._scatteredCrew.Any((ValueTuple<Agent, bool> x) => x.Item1 == affectedAgent))
			{
				Debug.FailedAssert("Should crew to save agent be removed", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\Storyline\\MissionControllers\\NavalStorylineCaptivityMissionController.cs", "OnEarlyAgentRemoved", 796);
			}
			if (affectedAgent.Team == base.Mission.PlayerEnemyTeam)
			{
				this.TriggerEnemies();
				if (base.Mission.PlayerEnemyTeam.ActiveAgents.IsEmpty<Agent>())
				{
					CampaignInformationManager.AddDialogLine(new TextObject("{=bu8MRgpS}Well done! Now, help us get these chains off.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
					foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
					{
						agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = false;
					}
					this.OnMarkedObjectStatusChangedEvent();
					CaptivityFreePrisonersObjective objective = new CaptivityFreePrisonersObjective(Mission.Current, this);
					this._missionObjectiveLogic.StartObjective(objective);
					foreach (Agent agent in this._crewAgents)
					{
						SkinVoiceManager.CombatVoiceNetworkPredictionType predictionType = SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction;
						agent.MakeVoice(SkinVoiceManager.VoiceType.Victory, predictionType);
					}
				}
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00012CB4 File Offset: 0x00010EB4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent == Agent.Main)
			{
				this.FinalizeMission();
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00012CC4 File Offset: 0x00010EC4
		private void SpawnScatteredCrew()
		{
			this._saveTargetAgentCount = 0;
			this._spawnZone1 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("crewmen_spawn_zone_alt_1"));
			this._spawnZone2 = this._entities.FirstOrDefault((GameEntity t) => t.HasTag("crewmen_spawn_zone_alt_2"));
			this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_1")).SetVisibilityExcludeParents(true);
			this._entities.FirstOrDefault((GameEntity t) => t.HasTag("spawn_highlight_2")).SetVisibilityExcludeParents(true);
			Vec3 globalPosition = this._spawnZone1.GlobalPosition;
			MatrixFrame globalFrame = this._spawnZone1.GetGlobalFrame();
			this.SpawnCrewAroundPosition(globalPosition, globalFrame.rotation.f.AsVec2.Normalized());
			Vec3 globalPosition2 = this._spawnZone2.GlobalPosition;
			globalFrame = this._spawnZone2.GetGlobalFrame();
			this.SpawnCrewAroundPosition(globalPosition2, globalFrame.rotation.f.AsVec2.Normalized());
			int eventGlobalIndex = SoundManager.GetEventGlobalIndex("event:/mission/ambient/special/storyline/drowning_save_us");
			this._spawnZone1HelpSoundEvent = SoundEvent.CreateEvent(eventGlobalIndex, Mission.Current.Scene);
			this._spawnZone1HelpSoundEvent.SetPosition(this._spawnZone1.GlobalPosition);
			this._spawnZone1HelpSoundEvent.Play();
			this._spawnZone2HelpSoundEvent = SoundEvent.CreateEvent(eventGlobalIndex, Mission.Current.Scene);
			this._spawnZone2HelpSoundEvent.SetPosition(this._spawnZone2.GlobalPosition);
			this._spawnZone2HelpSoundEvent.Play();
			CaptivitySaveTheCrewmenObjective objective = new CaptivitySaveTheCrewmenObjective(Mission.Current, this);
			this._missionObjectiveLogic.StartObjective(objective);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00012E98 File Offset: 0x00011098
		private void SpawnCrewAroundPosition(Vec3 spawnGlobalPosition, Vec2 spawnGlobalDirection)
		{
			spawnGlobalPosition.z = base.Mission.Scene.GetWaterLevelAtPosition(spawnGlobalPosition.AsVec2, false, false) - 3f;
			for (int i = 0; i < 2; i++)
			{
				Agent item = this.SpawnAllyCrewAgent(spawnGlobalPosition + new Vec3(MBRandom.RandomFloatRanged(1f, 4f), MBRandom.RandomFloatRanged(1f, 4f), 0f, -1f), spawnGlobalDirection);
				this._scatteredCrew.Add(new ValueTuple<Agent, bool>(item, false));
				this._saveTargetAgentCount++;
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00012F34 File Offset: 0x00011134
		private void SetupPostFightConversation()
		{
			this._isConversationSetupInProgress = true;
			this.MissionShip.SetAnchor(true, true, 1f);
			this.MissionShip.ShipOrder.SetOrderOarsmenLevel(0);
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("conversation_player"));
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("conversation_ally"));
			if (Agent.Main == null || !Agent.Main.IsActive())
			{
				this.RespawnMainAgent(gameEntity);
			}
			Agent.Main.AgentVisuals.SetVisible(false);
			for (int i = base.Mission.PlayerEnemyTeam.ActiveAgents.Count - 1; i >= 0; i--)
			{
				base.Mission.PlayerEnemyTeam.ActiveAgents[i].FadeOut(true, true);
			}
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled && agent != this._gunnarAgent)
				{
					agent.AgentVisuals.SetVisible(false);
				}
			}
			if (this._gunnarAgent.IsUsingGameObject)
			{
				this._gunnarAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gunnarAgent.SetActionChannel(1, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			this._gunnarAgent.TeleportToPosition(gameEntity2.GlobalPosition);
			Agent.Main.AgentVisuals.SetVisible(true);
			Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
			Vec3 obj = gameEntity2.GlobalPosition - Agent.Main.Position;
			this.OnConversationSetupEvent(obj);
			WorldPosition worldPosition = new WorldPosition(Mission.Current.Scene, gameEntity2.GlobalPosition);
			Agent gunnarAgent = this._gunnarAgent;
			Vec2 vec = obj.AsVec2;
			gunnarAgent.SetScriptedPositionAndDirection(ref worldPosition, -vec.RotationInRadians, false, Agent.AIScriptedFrameFlags.None);
			Agent gunnarAgent2 = this._gunnarAgent;
			vec = obj.AsVec2;
			vec = -vec.Normalized();
			gunnarAgent2.SetMovementDirection(vec);
			this._gunnarAgent.Controller = AgentControllerType.None;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x000131DC File Offset: 0x000113DC
		private void StartPostFightConversation()
		{
			this._hasTalkedToGunnar = true;
			this._isConversationSetupInProgress = false;
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._gunnarAgent, base.Mission.MainAgent, true);
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.Deactivate();
				agentBindsMachine.GameEntity.SetVisibilityExcludeParents(false);
			}
			this.SetOarForceMultipliers(0.95f);
			foreach (GameEntity gameEntity in from t in this._entities
			where t.HasScriptOfType<ShipControllerMachine>()
			select t)
			{
				ShipControllerMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<ShipControllerMachine>();
				if (firstScriptOfType != null)
				{
					firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = false;
				}
			}
			this.OnMarkedObjectStatusChangedEvent();
			Mission.Current.SetMissionMode(MissionMode.Conversation, true);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x000132FC File Offset: 0x000114FC
		private void SetOarForceMultipliers(float forceMultiplier)
		{
			this.MissionShip.SetOarAppliedForceMultiplierForStoryMission(forceMultiplier);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001330C File Offset: 0x0001150C
		private void CategorizeOars()
		{
			foreach (GameEntity gameEntity in this._entities.FirstOrDefault((GameEntity t) => t.HasTag("left_oar")).GetChildren())
			{
				IEnumerable<ShipOarMachine> scriptComponents = gameEntity.GetScriptComponents<ShipOarMachine>();
				if (!scriptComponents.IsEmpty<ShipOarMachine>())
				{
					ShipOarMachine item = scriptComponents.FirstOrDefault<ShipOarMachine>();
					this._leftOars.Add(item);
				}
			}
			foreach (GameEntity gameEntity2 in this._entities.FirstOrDefault((GameEntity t) => t.HasTag("right_oar")).GetChildren())
			{
				IEnumerable<ShipOarMachine> scriptComponents2 = gameEntity2.GetScriptComponents<ShipOarMachine>();
				if (!scriptComponents2.IsEmpty<ShipOarMachine>())
				{
					ShipOarMachine item2 = scriptComponents2.FirstOrDefault<ShipOarMachine>();
					this._rightOars.Add(item2);
				}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0001341C File Offset: 0x0001161C
		private ShipOarMachine GetOarMachineToUse()
		{
			IEnumerable<ShipOarMachine> source = from t in this._leftOars
			where !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo && this._oarAssignments.All((KeyValuePair<Agent, ShipOarMachine> k) => k.Value != t)
			select t;
			IEnumerable<ShipOarMachine> source2 = from t in this._rightOars
			where !t.PilotStandingPoint.HasUser && !t.PilotStandingPoint.HasAIMovingTo && this._oarAssignments.All((KeyValuePair<Agent, ShipOarMachine> k) => k.Value != t)
			select t;
			if (source.Count<ShipOarMachine>() <= source2.Count<ShipOarMachine>())
			{
				return source2.FirstOrDefault<ShipOarMachine>();
			}
			return source.FirstOrDefault<ShipOarMachine>();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00013474 File Offset: 0x00011674
		private void RespawnMainAgent(GameEntity respawnPositionEntity)
		{
			this.WasPlayerKnockedOut = true;
			AgentBuildData agentBuildData = new AgentBuildData(Hero.MainHero.CharacterObject).TroopOrigin(new PartyAgentOrigin(PartyBase.MainParty, Hero.MainHero.CharacterObject, -1, default(UniqueTroopDescriptor), false, false)).Team(base.Mission.PlayerTeam);
			Vec3 globalPosition = respawnPositionEntity.GlobalPosition;
			AgentBuildData agentBuildData2 = agentBuildData.InitialPosition(globalPosition);
			Vec2 vec = respawnPositionEntity.GetGlobalFrame().rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData3 = agentBuildData2.InitialDirection(vec).NoHorses(true).NoWeapons(false);
			Mission.Current.SpawnAgent(agentBuildData3, false, null, null).Controller = AgentControllerType.Player;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00013528 File Offset: 0x00011728
		private void ReenableAllOars()
		{
			IEnumerable<GameEntity> enumerable = from t in this._entities
			where t.HasScriptOfType<UsableMachine>()
			select t;
			Formation formation = base.Mission.PlayerTeam.GetFormation(FormationClass.Infantry);
			foreach (GameEntity gameEntity in enumerable)
			{
				UsableMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType is ShipOarMachine && !formation.Detachments.Contains(firstScriptOfType))
				{
					formation.StartUsingMachine(firstScriptOfType, false);
				}
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000135C8 File Offset: 0x000117C8
		private void InitializeUsableMachines()
		{
			foreach (GameEntity gameEntity in from t in this._entities
			where t.HasScriptOfType<UsableMachine>()
			select t)
			{
				UsableMachine firstScriptOfType = gameEntity.GetFirstScriptOfType<UsableMachine>();
				if (firstScriptOfType is ShipOarMachine)
				{
					firstScriptOfType.SetEnemyRangeToStopUsing(-1f);
					if (firstScriptOfType != this._oarUsedByPlayer)
					{
						firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = true;
					}
				}
				if (firstScriptOfType is ShipControllerMachine)
				{
					firstScriptOfType.PilotStandingPoint.IsDisabledForPlayers = true;
				}
			}
			foreach (AgentBindsMachine agentBindsMachine in this._agentBindMachines)
			{
				agentBindsMachine.PilotStandingPoint.IsDisabledForPlayers = true;
			}
		}

		// Token: 0x06000287 RID: 647 RVA: 0x000136B8 File Offset: 0x000118B8
		public override void OnAgentAlarmedStateChanged(Agent agent, Agent.AIStateFlag flag)
		{
			if (agent.Character == this._enemyCharacterObject && (agent.IsUsingGameObject || agent.AIInterestedInAnyGameObject()))
			{
				agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000136E0 File Offset: 0x000118E0
		public void FinalizeMission()
		{
			this._isFinalized = true;
			MBMusicManager.Current.ForceStopThemeWithFadeOut();
			base.Mission.EndMission();
		}

		// Token: 0x06000289 RID: 649 RVA: 0x000136FE File Offset: 0x000118FE
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			if (this._isFinalized)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, false);
				return true;
			}
			return false;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0001371C File Offset: 0x0001191C
		public void OnShipCaptured()
		{
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled || agent != this._gunnarAgent)
				{
					agent.AgentVisuals.SetVisible(true);
				}
			}
			this._gunnarAgent.Controller = AgentControllerType.AI;
			this._gunnarAgent.ClearTargetFrame();
			base.Mission.SetMissionMode(MissionMode.Battle, true);
			this.SpawnScatteredCrew();
			this.MissionShip.SetController(ShipControllerType.None, true);
			this.MissionShip.ShipOrder.SetShipStopOrder();
			MissionShip missionShip = this.MissionShip;
			ShipInputRecord shipInputRecord = ShipInputRecord.None();
			missionShip.SetInputRecord(shipInputRecord);
			this.MissionShip.SetCustomSailSetting(false, SailInput.Raised);
			this.MissionShip.SetShipOrderActive(false);
			Formation formation = Mission.GetTeam(TeamSideEnum.PlayerTeam).GetFormation(FormationClass.Infantry);
			this.MissionShip.ShipOrder.SetFormation(formation);
			if (this._oarUsedByAlly.PilotStandingPoint.UserAgent != null && this._oarUsedByAlly.PilotStandingPoint.UserAgent != this._gunnarAgent)
			{
				this._oarUsedByAlly.PilotStandingPoint.UserAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			this.HandleChainVisualsAfterDialogue();
			this.MissionShip.SetAnchor(false, false, 1f);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0001387C File Offset: 0x00011A7C
		public bool IsSavedCrew(IAgent agent)
		{
			return this._savedScatteredAgents.Contains(agent);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0001388C File Offset: 0x00011A8C
		private void OnAllCrewSaved()
		{
			this._allScatteredCrewMembersAreSaved = true;
			this.OnStartFadeOutEvent(0.75f, 1f, 0.75f);
			this._crewConversationAgent = this._savedScatteredAgents[this._savedScatteredAgents.Count - 1];
			if (this.MissionShip.IsPlayerControlled)
			{
				Agent.Main.HandleStopUsingAction();
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000138F0 File Offset: 0x00011AF0
		private void SetupSavedCrewConversation()
		{
			this._isConversationSetupInProgress = true;
			GameEntity gameEntity = this._entities.First((GameEntity t) => t.HasTag("conversation_player"));
			GameEntity gameEntity2 = this._entities.First((GameEntity t) => t.HasTag("conversation_ally"));
			GameEntity gameEntity3 = this._entities.First((GameEntity t) => t.HasTag("conversation_crew"));
			Agent.Main.AgentVisuals.SetVisible(true);
			foreach (Agent agent in base.Mission.PlayerTeam.ActiveAgents)
			{
				if (!agent.IsPlayerControlled && agent != this._gunnarAgent && agent != this._crewConversationAgent)
				{
					agent.AgentVisuals.SetVisible(false);
				}
			}
			if (this._gunnarAgent.IsUsingGameObject)
			{
				this._gunnarAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				this._gunnarAgent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._gunnarAgent.SetActionChannel(1, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			if (this._crewConversationAgent.IsUsingGameObject)
			{
				this._crewConversationAgent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
				this._crewConversationAgent.SetActionChannel(0, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
				this._crewConversationAgent.SetActionChannel(1, ActionIndexCache.act_none, true, (AnimFlags)0UL, 0f, 1f, 0f, 0.4f, 0f, false, -0.2f, 0, true);
			}
			if (Agent.Main.IsUsingGameObject)
			{
				Agent.Main.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.AutoAttachAfterStoppingUsingGameObject);
			}
			if (!this.MissionShip.HasController)
			{
				MissionShip missionShip = this.MissionShip;
				ShipInputRecord shipInputRecord = ShipInputRecord.None();
				missionShip.SetInputRecord(shipInputRecord);
			}
			else if (this.MissionShip.IsAIControlled)
			{
				this.MissionShip.ShipOrder.SetShipStopOrder();
			}
			if (!this.MissionShip.Physics.IsAnchored)
			{
				this.MissionShip.Physics.SetAnchor(true, false, 1f);
			}
			this._gunnarAgent.ClearTargetFrame();
			this._gunnarAgent.TeleportToPosition(gameEntity2.GlobalPosition);
			Agent.Main.TeleportToPosition(gameEntity.GlobalPosition);
			this._crewConversationAgent.TeleportToPosition(gameEntity3.GlobalPosition);
			this._crewConversationAgent.ClearTargetFrame();
			WorldPosition worldPosition = new WorldPosition(base.Mission.Scene, gameEntity3.GlobalPosition);
			this._crewConversationAgent.SetScriptedPosition(ref worldPosition, true, Agent.AIScriptedFrameFlags.DoNotRun);
			Vec3 obj = this._crewConversationAgent.Position - Agent.Main.Position;
			this.OnConversationSetupEvent(obj);
			Agent crewConversationAgent = this._crewConversationAgent;
			Vec2 vec = obj.AsVec2;
			vec = -vec.Normalized();
			crewConversationAgent.SetMovementDirection(vec);
			this._crewConversationAgent.Controller = AgentControllerType.None;
			WorldPosition worldPosition2 = new WorldPosition(Mission.Current.Scene, gameEntity2.GlobalPosition);
			Agent gunnarAgent = this._gunnarAgent;
			vec = obj.AsVec2;
			gunnarAgent.SetScriptedPositionAndDirection(ref worldPosition2, -vec.RotationInRadians, false, Agent.AIScriptedFrameFlags.None);
			Vec3 vec2 = Agent.Main.Position - gameEntity2.GlobalPosition;
			Agent gunnarAgent2 = this._gunnarAgent;
			vec = vec2.AsVec2;
			vec = vec.Normalized();
			gunnarAgent2.SetMovementDirection(vec);
			this._gunnarAgent.Controller = AgentControllerType.None;
			this.MissionShip.ShipOrder.SetShipStopOrder();
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00013CEC File Offset: 0x00011EEC
		private void OnPlayerReachedFirstZone()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=wYMz91k4}Right - now let's slow down so that they can climb aboard.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00013D16 File Offset: 0x00011F16
		private void OnFirstHighlightCleared()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=HuChgeJp}There's two more of them over there. Let's go fish them out.", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00013D40 File Offset: 0x00011F40
		private void StartSavedCrewConversation()
		{
			this._hasTalkedToGunnarOutro = true;
			this._isConversationSetupInProgress = false;
			Mission.Current.SetMissionMode(MissionMode.Conversation, true);
			Campaign.Current.ConversationManager.SetupAndStartMissionConversation(this._crewConversationAgent, base.Mission.MainAgent, true);
			Campaign.Current.ConversationManager.AddConversationAgents(new List<IAgent>
			{
				this._gunnarAgent
			}, true);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00013DA9 File Offset: 0x00011FA9
		public override void OnTutorialCompleted(string completedTutorialIdentifier)
		{
			if (completedTutorialIdentifier == "ShipCameraTutorial")
			{
				this.OnCameraTutorialFinished();
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00013DBE File Offset: 0x00011FBE
		private void OnCameraTutorialFinished()
		{
			CampaignInformationManager.AddDialogLine(new TextObject("{=o8Jj8RJ1}Can you see those poor lads thrashing in the water over there?", null), this._allyCharacterObject, this._allyCharacterObject.FirstCivilianEquipment, 1000, MBInformationManager.NotificationPriority.Medium);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00013DE8 File Offset: 0x00011FE8
		public ShipControllerMachine GetMarkedShipControllerMachine()
		{
			if (this.HasTalkedToGunnar)
			{
				Agent userAgent = this.MissionShip.ShipControllerMachine.PilotStandingPoint.UserAgent;
				if (userAgent == null || !userAgent.IsPlayerControlled)
				{
					return this.MissionShip.ShipControllerMachine;
				}
			}
			return null;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00013E25 File Offset: 0x00012025
		public List<AgentBindsMachine> GetMarkedAgentBinds()
		{
			return (from t in this._agentBindMachines
			where !t.PilotStandingPoint.IsDisabledForPlayers
			select t).ToList<AgentBindsMachine>();
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00013E56 File Offset: 0x00012056
		public List<Agent> GetScatteredCrewmen()
		{
			return (from t in this._scatteredCrew
			select t.Item1).ToList<Agent>();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00013E87 File Offset: 0x00012087
		public List<Agent> GetCaptorAgents()
		{
			return Mission.Current.PlayerEnemyTeam.ActiveAgents.ToList<Agent>();
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00013E9D File Offset: 0x0001209D
		public bool IsFirstHighlightCleared()
		{
			return this._savedScatteredAgents.Count((Agent t) => t.IsOnLand()) == 2;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00013ECC File Offset: 0x000120CC
		public bool IsReadyToCloseSails()
		{
			return this.IsFirstHighlightCleared() && this._scatteredCrew.Count > 0 && (this._scatteredCrew.FirstOrDefault<ValueTuple<Agent, bool>>().Item1.Position - this.MissionShip.GlobalFrame.origin).LengthSquared <= 8100f;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x00013F2D File Offset: 0x0001212D
		public float GetStoppedShipSpeedThreshold()
		{
			return 2f;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x00013F34 File Offset: 0x00012134
		public bool IsPlayerInShipControls()
		{
			return this.MissionShip != null && Agent.Main != null && this.MissionShip.ShipControllerMachine.PilotStandingPoint.UserAgent == Agent.Main;
		}

		// Token: 0x04000165 RID: 357
		private const int ScatteredCrewCountPerArea = 2;

		// Token: 0x04000166 RID: 358
		private const string PlayerEquipmentId = "item_set_player_captivity";

		// Token: 0x04000167 RID: 359
		private const string GunnarEquipmentId = "item_set_gangradir_captivity";

		// Token: 0x04000168 RID: 360
		private const float InitialOarForceMultiplier = 0.01f;

		// Token: 0x04000169 RID: 361
		private const float FinalOarForceMultiplier = 0.95f;

		// Token: 0x0400016A RID: 362
		private const float CloseSailsDistanceToFinalHighlight = 90f;

		// Token: 0x0400016B RID: 363
		private const float WindStrength = 1.1f;

		// Token: 0x0400016C RID: 364
		private const float FadeInDuration = 0.75f;

		// Token: 0x0400016D RID: 365
		private const float BlackDuration = 1f;

		// Token: 0x0400016E RID: 366
		private const float FadeOutDuration = 0.75f;

		// Token: 0x0400016F RID: 367
		private int _missionInitializationPeriod;

		// Token: 0x04000170 RID: 368
		private MissionObjectiveLogic _missionObjectiveLogic;

		// Token: 0x04000171 RID: 369
		private Agent _gunnarAgent;

		// Token: 0x04000172 RID: 370
		private readonly List<Agent> _crewAgents = new List<Agent>();

		// Token: 0x04000173 RID: 371
		private readonly CharacterObject _allyCharacterObject;

		// Token: 0x04000174 RID: 372
		private readonly BasicCharacterObject _enemyCharacterObject;

		// Token: 0x04000175 RID: 373
		private readonly CharacterObject _crewCharacterObject;

		// Token: 0x04000176 RID: 374
		private ShipOarMachine _oarUsedByPlayer;

		// Token: 0x04000177 RID: 375
		private ShipOarMachine _oarUsedByAlly;

		// Token: 0x04000178 RID: 376
		private List<GameEntity> _entities = new List<GameEntity>();

		// Token: 0x04000179 RID: 377
		private readonly List<ValueTuple<Agent, bool>> _scatteredCrew = new List<ValueTuple<Agent, bool>>();

		// Token: 0x0400017A RID: 378
		private readonly List<Agent> _savedScatteredAgents = new List<Agent>();

		// Token: 0x0400017B RID: 379
		private bool _allScatteredCrewMembersAreSaved;

		// Token: 0x0400017C RID: 380
		private bool _hasTalkedToGunnarOutro;

		// Token: 0x0400017D RID: 381
		private float _outroSpeechDelayTimer;

		// Token: 0x0400017E RID: 382
		private SpawnedItemEntity _weaponEntity;

		// Token: 0x04000180 RID: 384
		private GameEntity _spawnZone1;

		// Token: 0x04000181 RID: 385
		private GameEntity _spawnZone2;

		// Token: 0x04000182 RID: 386
		private bool _isFinalized;

		// Token: 0x04000183 RID: 387
		private bool _hasSavedOarsmen;

		// Token: 0x04000184 RID: 388
		private SoundEvent _spawnZone1HelpSoundEvent;

		// Token: 0x04000185 RID: 389
		private SoundEvent _spawnZone2HelpSoundEvent;

		// Token: 0x04000186 RID: 390
		private int _savedOarsmenCount;

		// Token: 0x04000187 RID: 391
		private bool _hasTalkedToGunnar;

		// Token: 0x04000188 RID: 392
		private bool _isConversationSetupInProgress;

		// Token: 0x04000189 RID: 393
		private int _spawnedOarsmenCount;

		// Token: 0x0400018A RID: 394
		private float _speechDelayTimer;

		// Token: 0x0400018B RID: 395
		private int _saveTargetAgentCount;

		// Token: 0x0400018C RID: 396
		private ActionIndexCache _tinkeringAction;

		// Token: 0x0400018D RID: 397
		private bool _isPlayerTinkeringWithTheBindsMachine;

		// Token: 0x0400018F RID: 399
		private int _previousOarsmenLevel;

		// Token: 0x04000190 RID: 400
		private List<AgentBindsMachine> _agentBindMachines = new List<AgentBindsMachine>();

		// Token: 0x04000191 RID: 401
		private List<ShipOarMachine> _leftOars = new List<ShipOarMachine>();

		// Token: 0x04000192 RID: 402
		private List<ShipOarMachine> _rightOars = new List<ShipOarMachine>();

		// Token: 0x04000193 RID: 403
		private Dictionary<Agent, ShipOarMachine> _oarAssignments = new Dictionary<Agent, ShipOarMachine>();

		// Token: 0x04000194 RID: 404
		private Agent _crewConversationAgent;

		// Token: 0x04000195 RID: 405
		public Action OnMarkedObjectStatusChangedEvent;

		// Token: 0x04000196 RID: 406
		public Action OnPlayerStartedEscapeEvent;

		// Token: 0x04000197 RID: 407
		public Action<Vec3> OnConversationSetupEvent;

		// Token: 0x04000198 RID: 408
		public Action<int> OnOarsmenLevelChanged;

		// Token: 0x04000199 RID: 409
		public Action<float, float, float> OnStartFadeOutEvent;

		// Token: 0x0400019A RID: 410
		public Action OnFirstHighlightClearedEvent;
	}
}

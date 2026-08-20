using System;
using System.Collections.Generic;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002D6 RID: 726
	public abstract class SpawningBehaviorBase
	{
		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06002A07 RID: 10759 RVA: 0x0009FAAA File Offset: 0x0009DCAA
		// (set) Token: 0x06002A08 RID: 10760 RVA: 0x0009FAB2 File Offset: 0x0009DCB2
		private protected MultiplayerMissionAgentVisualSpawnComponent AgentVisualSpawnComponent { protected get; private set; }

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x0009FABB File Offset: 0x0009DCBB
		protected Mission Mission
		{
			get
			{
				return this.SpawnComponent.Mission;
			}
		}

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06002A0A RID: 10762 RVA: 0x0009FAC8 File Offset: 0x0009DCC8
		// (remove) Token: 0x06002A0B RID: 10763 RVA: 0x0009FB00 File Offset: 0x0009DD00
		protected event Action<MissionPeer> OnAllAgentsFromPeerSpawnedFromVisuals;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06002A0C RID: 10764 RVA: 0x0009FB38 File Offset: 0x0009DD38
		// (remove) Token: 0x06002A0D RID: 10765 RVA: 0x0009FB70 File Offset: 0x0009DD70
		protected event Action<MissionPeer> OnPeerSpawnedFromVisuals;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06002A0E RID: 10766 RVA: 0x0009FBA8 File Offset: 0x0009DDA8
		// (remove) Token: 0x06002A0F RID: 10767 RVA: 0x0009FBE0 File Offset: 0x0009DDE0
		public event SpawningBehaviorBase.OnSpawningEndedEventDelegate OnSpawningEnded;

		// Token: 0x06002A10 RID: 10768 RVA: 0x0009FC18 File Offset: 0x0009DE18
		public virtual void Initialize(SpawnComponent spawnComponent)
		{
			this.SpawnComponent = spawnComponent;
			this.AgentVisualSpawnComponent = this.Mission.GetMissionBehavior<MultiplayerMissionAgentVisualSpawnComponent>();
			this.GameMode = this.Mission.GetMissionBehavior<MissionMultiplayerGameModeBase>();
			this.MissionLobbyComponent = this.Mission.GetMissionBehavior<MissionLobbyComponent>();
			this.MissionLobbyEquipmentNetworkComponent = this.Mission.GetMissionBehavior<MissionLobbyEquipmentNetworkComponent>();
			this.MissionLobbyEquipmentNetworkComponent.OnEquipmentRefreshed += this.OnPeerEquipmentUpdated;
			this.SpawnCheckTimer = new Timer(Mission.Current.CurrentTime, 0.2f, true);
			this._agentsToBeSpawnedCache = new List<AgentBuildData>();
			this._nextTimeToCleanUpMounts = MissionTime.Now;
			this._botsCountForSides = new int[2];
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x0009FCC4 File Offset: 0x0009DEC4
		public virtual void Clear()
		{
			this.MissionLobbyEquipmentNetworkComponent.OnEquipmentRefreshed -= this.OnPeerEquipmentUpdated;
			this._agentsToBeSpawnedCache = null;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x0009FCE4 File Offset: 0x0009DEE4
		public virtual void OnTick(float dt)
		{
			int count = Mission.Current.AllAgents.Count;
			int num = 0;
			this._agentsToBeSpawnedCache.Clear();
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			BasicCultureObject object2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(@object, object2);
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
			{
				if (networkCommunicator.IsSynchronized)
				{
					MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
					if (component != null && component.ControlledAgent == null && component.HasSpawnedAgentVisuals && !this.CanUpdateSpawnEquipment(component))
					{
						MultiplayerClassDivisions.MPHeroClass mpheroClassForPeer = MultiplayerClassDivisions.GetMPHeroClassForPeer(component, false);
						MPPerkObject.MPOnSpawnPerkHandler onSpawnPerkHandler = MPPerkObject.GetOnSpawnPerkHandler(component);
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SyncPerksForCurrentlySelectedTroop(networkCommunicator, component.Perks[component.SelectedTroopIndex]));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeOtherTeamPlayers, networkCommunicator);
						int num2 = 0;
						bool flag = false;
						int intValue = MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						if (intValue > 0 && (this.GameMode.WarmupComponent == null || !this.GameMode.WarmupComponent.IsInWarmup))
						{
							num2 = MPPerkObject.GetTroopCount(mpheroClassForPeer, intValue, onSpawnPerkHandler);
							using (List<MPPerkObject>.Enumerator enumerator2 = component.SelectedPerks.GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									if (enumerator2.Current.HasBannerBearer)
									{
										flag = true;
										break;
									}
								}
							}
						}
						if (num2 > 0)
						{
							num2 = (int)((float)num2 * this.GameMode.GetTroopNumberMultiplierForMissingPlayer(component));
						}
						num2 += (flag ? 2 : 1);
						IEnumerable<ValueTuple<EquipmentIndex, EquipmentElement>> enumerable = (onSpawnPerkHandler != null) ? onSpawnPerkHandler.GetAlternativeEquipments(false) : null;
						int i = 0;
						while (i < num2)
						{
							bool flag2 = i == 0;
							BasicCharacterObject basicCharacterObject = flag2 ? mpheroClassForPeer.HeroCharacter : ((flag && i == 1) ? mpheroClassForPeer.BannerBearerCharacter : mpheroClassForPeer.TroopCharacter);
							MultiplayerBattleColors.MultiplayerCultureColorInfo peerColors = multiplayerBattleColors.GetPeerColors(component);
							uint clothingColor1Uint = peerColors.ClothingColor1Uint;
							uint clothingColor2Uint = peerColors.ClothingColor2Uint;
							uint bannerBackgroundColorUint = peerColors.BannerBackgroundColorUint;
							uint bannerForegroundColorUint = peerColors.BannerForegroundColorUint;
							Banner banner = new Banner(component.Peer.BannerCode, bannerBackgroundColorUint, bannerForegroundColorUint);
							AgentBuildData agentBuildData = new AgentBuildData(basicCharacterObject).VisualsIndex(i).Team(component.Team).TroopOrigin(new BasicBattleAgentOrigin(basicCharacterObject)).Formation(component.ControlledFormation).IsFemale(flag2 ? component.Peer.IsFemale : basicCharacterObject.IsFemale).ClothingColor1(clothingColor1Uint).ClothingColor2(clothingColor2Uint).Banner(banner);
							if (flag2)
							{
								agentBuildData.MissionPeer(component);
							}
							else
							{
								agentBuildData.OwningMissionPeer(component);
							}
							Equipment equipment = flag2 ? basicCharacterObject.Equipment.Clone(false) : Equipment.GetRandomEquipmentElements(basicCharacterObject, false, Equipment.EquipmentType.Battle, MBRandom.RandomInt());
							IEnumerable<ValueTuple<EquipmentIndex, EquipmentElement>> enumerable2 = flag2 ? ((onSpawnPerkHandler != null) ? onSpawnPerkHandler.GetAlternativeEquipments(true) : null) : enumerable;
							if (enumerable2 != null)
							{
								foreach (ValueTuple<EquipmentIndex, EquipmentElement> valueTuple in enumerable2)
								{
									equipment[valueTuple.Item1] = valueTuple.Item2;
								}
							}
							agentBuildData.Equipment(equipment);
							if (flag2)
							{
								this.GameMode.AddCosmeticItemsToEquipment(equipment, this.GameMode.GetUsedCosmeticsFromPeer(component, basicCharacterObject));
							}
							if (flag2)
							{
								agentBuildData.BodyProperties(this.GetBodyProperties(component, component.Culture));
								agentBuildData.Age((int)agentBuildData.AgentBodyProperties.Age);
							}
							else
							{
								agentBuildData.EquipmentSeed(this.MissionLobbyComponent.GetRandomFaceSeedForCharacter(basicCharacterObject, agentBuildData.AgentVisualsIndex));
								agentBuildData.BodyProperties(BodyProperties.GetRandomBodyProperties(agentBuildData.AgentRace, agentBuildData.AgentIsFemale, basicCharacterObject.GetBodyPropertiesMin(false), basicCharacterObject.GetBodyPropertiesMax(false), (int)agentBuildData.AgentOverridenSpawnEquipment.HairCoverType, agentBuildData.AgentEquipmentSeed, basicCharacterObject.BodyPropertyRange.HairTags, basicCharacterObject.BodyPropertyRange.BeardTags, basicCharacterObject.BodyPropertyRange.TattooTags, 0f));
							}
							if (component.ControlledFormation != null && component.ControlledFormation.Banner == null)
							{
								component.ControlledFormation.Banner = banner;
							}
							MatrixFrame spawnFrame = this.SpawnComponent.GetSpawnFrame(component.Team, equipment[EquipmentIndex.ArmorItemEndSlot].Item != null, component.SpawnCountThisRound == 0);
							if (spawnFrame.IsIdentity)
							{
								goto IL_4FF;
							}
							Vec2 v;
							if (!(spawnFrame.origin != agentBuildData.AgentInitialPosition))
							{
								v = spawnFrame.rotation.f.AsVec2.Normalized();
								Vec2? agentInitialDirection = agentBuildData.AgentInitialDirection;
								if (!(v != agentInitialDirection))
								{
									goto IL_4FF;
								}
							}
							agentBuildData.InitialPosition(spawnFrame.origin);
							AgentBuildData agentBuildData2 = agentBuildData;
							v = spawnFrame.rotation.f.AsVec2;
							v = v.Normalized();
							agentBuildData2.InitialDirection(v);
							IL_518:
							if (component.ControlledAgent != null && !flag2)
							{
								MatrixFrame frame = component.ControlledAgent.Frame;
								frame.rotation.OrthonormalizeAccordingToForwardAndKeepUpAsZAxis();
								MatrixFrame matrixFrame = frame;
								matrixFrame.origin -= matrixFrame.rotation.f.NormalizedCopy() * 3.5f;
								Mat3 rotation = matrixFrame.rotation;
								rotation.MakeUnit();
								bool flag3 = !basicCharacterObject.Equipment[EquipmentIndex.ArmorItemEndSlot].IsEmpty;
								int num3 = MathF.Min(num2, 10);
								MatrixFrame matrixFrame2 = Formation.GetFormationFramesForBeforeFormationCreation((float)num3 * Formation.GetDefaultUnitDiameter(flag3) + (float)(num3 - 1) * Formation.GetDefaultMinimumUnitInterval(flag3), num2, flag3, new WorldPosition(Mission.Current.Scene, matrixFrame.origin), rotation)[i - 1].ToGroundMatrixFrame();
								agentBuildData.InitialPosition(matrixFrame2.origin);
								AgentBuildData agentBuildData3 = agentBuildData;
								v = matrixFrame2.rotation.f.AsVec2;
								v = v.Normalized();
								agentBuildData3.InitialDirection(v);
							}
							this._agentsToBeSpawnedCache.Add(agentBuildData);
							num++;
							if (!agentBuildData.AgentOverridenSpawnEquipment[EquipmentIndex.ArmorItemEndSlot].IsEmpty)
							{
								num++;
							}
							i++;
							continue;
							IL_4FF:
							Debug.FailedAssert("Spawn frame could not be found.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\SpawnBehaviors\\SpawningBehaviors\\SpawningBehaviorBase.cs", "OnTick", 213);
							goto IL_518;
						}
					}
				}
			}
			int num4 = num + count;
			if (num4 > SpawningBehaviorBase._agentCountThreshold && this._nextTimeToCleanUpMounts.IsPast)
			{
				this._nextTimeToCleanUpMounts = MissionTime.SecondsFromNow(5f);
				for (int j = Mission.Current.MountsWithoutRiders.Count - 1; j >= 0; j--)
				{
					KeyValuePair<Agent, MissionTime> keyValuePair = Mission.Current.MountsWithoutRiders[j];
					Agent key = keyValuePair.Key;
					if (keyValuePair.Value.ElapsedSeconds > 30f)
					{
						key.FadeOut(false, false);
					}
				}
			}
			int num5 = SpawningBehaviorBase._maxAgentCount - num4;
			if (num5 >= 0)
			{
				for (int k = this._agentsToBeSpawnedCache.Count - 1; k >= 0; k--)
				{
					AgentBuildData agentBuildData4 = this._agentsToBeSpawnedCache[k];
					bool flag4 = agentBuildData4.AgentMissionPeer != null;
					MissionPeer missionPeer = flag4 ? agentBuildData4.AgentMissionPeer : agentBuildData4.OwningAgentMissionPeer;
					MPPerkObject.MPOnSpawnPerkHandler onSpawnPerkHandler2 = MPPerkObject.GetOnSpawnPerkHandler(missionPeer);
					Agent agent = this.Mission.SpawnAgent(agentBuildData4, true, null, null);
					agent.AddComponent(new MPPerksAgentComponent(agent));
					Agent mountAgent = agent.MountAgent;
					if (mountAgent != null)
					{
						mountAgent.UpdateAgentProperties();
					}
					agent.HealthLimit += ((onSpawnPerkHandler2 != null) ? onSpawnPerkHandler2.GetHitpoints(flag4) : 0f);
					agent.Health = agent.HealthLimit;
					if (!flag4)
					{
						agent.SetWatchState(Agent.WatchState.Alarmed);
					}
					agent.WieldInitialWeapons(Agent.WeaponWieldActionType.InstantAfterPickUp, Equipment.InitialWeaponEquipPreference.Any);
					if (flag4)
					{
						MissionPeer missionPeer2 = missionPeer;
						int spawnCountThisRound = missionPeer2.SpawnCountThisRound;
						missionPeer2.SpawnCountThisRound = spawnCountThisRound + 1;
						Action<MissionPeer> onPeerSpawnedFromVisuals = this.OnPeerSpawnedFromVisuals;
						if (onPeerSpawnedFromVisuals != null)
						{
							onPeerSpawnedFromVisuals(missionPeer);
						}
						Action<MissionPeer> onAllAgentsFromPeerSpawnedFromVisuals = this.OnAllAgentsFromPeerSpawnedFromVisuals;
						if (onAllAgentsFromPeerSpawnedFromVisuals != null)
						{
							onAllAgentsFromPeerSpawnedFromVisuals(missionPeer);
						}
						this.AgentVisualSpawnComponent.RemoveAgentVisuals(missionPeer, true);
						if (GameNetwork.IsServerOrRecorder)
						{
							GameNetwork.BeginBroadcastModuleEvent();
							GameNetwork.WriteMessage(new RemoveAgentVisualsForPeer(missionPeer.GetNetworkPeer()));
							GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
						}
						missionPeer.HasSpawnedAgentVisuals = false;
						MPPerkObject.MPPerkHandler perkHandler = MPPerkObject.GetPerkHandler(missionPeer);
						if (perkHandler != null)
						{
							perkHandler.OnEvent(MPPerkCondition.PerkEventFlags.SpawnEnd);
						}
					}
				}
				int intValue2 = MultiplayerOptions.OptionType.NumberOfBotsTeam1.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				int intValue3 = MultiplayerOptions.OptionType.NumberOfBotsTeam2.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
				if (this.GameMode.IsGameModeUsingOpposingTeams && (intValue2 > 0 || intValue3 > 0))
				{
					ValueTuple<Team, BasicCultureObject, int>[] array = new ValueTuple<Team, BasicCultureObject, int>[]
					{
						new ValueTuple<Team, BasicCultureObject, int>(this.Mission.DefenderTeam, MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)), intValue3 - this._botsCountForSides[0]),
						new ValueTuple<Team, BasicCultureObject, int>(this.Mission.AttackerTeam, MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions)), intValue2 - this._botsCountForSides[1])
					};
					if (num5 >= 4)
					{
						int l = Math.Min(num5 / 2, array[0].Item3 + array[1].Item3);
						BattleSideEnum battleSideEnum = BattleSideEnum.Defender;
						while (l > 0)
						{
							int num6 = (int)battleSideEnum;
							if (array[num6].Item3 > 0)
							{
								this.SpawnBot(array[num6].Item1, array[num6].Item2);
								ValueTuple<Team, BasicCultureObject, int>[] array2 = array;
								int num7 = num6;
								array2[num7].Item3 = array2[num7].Item3 - 1;
								l--;
							}
							battleSideEnum = battleSideEnum.GetOppositeSide();
						}
					}
				}
			}
			if (!this.IsSpawningEnabled && this.IsRoundInProgress())
			{
				if (this.SpawningDelayTimer >= this.SpawningEndDelay && !this._hasCalledSpawningEnded)
				{
					Mission.Current.AllowAiTicking = true;
					if (this.OnSpawningEnded != null)
					{
						this.OnSpawningEnded();
					}
					this._hasCalledSpawningEnded = true;
				}
				this.SpawningDelayTimer += dt;
			}
		}

		// Token: 0x06002A13 RID: 10771 RVA: 0x000A0754 File Offset: 0x0009E954
		public bool AreAgentsSpawning()
		{
			return this.IsSpawningEnabled;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000A075C File Offset: 0x0009E95C
		protected void ResetSpawnCounts()
		{
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (component != null)
				{
					component.SpawnCountThisRound = 0;
				}
			}
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x000A07B8 File Offset: 0x0009E9B8
		protected void ResetSpawnTimers()
		{
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (component != null)
				{
					component.SpawnTimer.Reset(Mission.Current.CurrentTime, 0f);
				}
			}
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x000A0828 File Offset: 0x0009EA28
		public virtual void RequestStartSpawnSession()
		{
			this.IsSpawningEnabled = true;
			this.SpawningDelayTimer = 0f;
			this._hasCalledSpawningEnded = false;
			this.ResetSpawnCounts();
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x000A084C File Offset: 0x0009EA4C
		public void RequestStopSpawnSession()
		{
			this.IsSpawningEnabled = false;
			this.SpawningDelayTimer = 0f;
			this._hasCalledSpawningEnded = false;
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (component != null)
				{
					this.AgentVisualSpawnComponent.RemoveAgentVisuals(component, true);
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new RemoveAgentVisualsForPeer(component.GetNetworkPeer()));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
					component.HasSpawnedAgentVisuals = false;
				}
			}
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.DisconnectedNetworkPeers)
			{
				MissionPeer missionPeer = (networkCommunicator != null) ? networkCommunicator.GetComponent<MissionPeer>() : null;
				if (missionPeer != null)
				{
					this.AgentVisualSpawnComponent.RemoveAgentVisuals(missionPeer, false);
					if (GameNetwork.IsServerOrRecorder)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new RemoveAgentVisualsForPeer(missionPeer.GetNetworkPeer()));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
					missionPeer.HasSpawnedAgentVisuals = false;
				}
			}
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x000A0970 File Offset: 0x0009EB70
		public void SetRemainingAgentsInvulnerable()
		{
			foreach (Agent agent in this.Mission.Agents)
			{
				agent.SetMortalityState(Agent.MortalityState.Invulnerable);
			}
		}

		// Token: 0x06002A19 RID: 10777
		protected abstract void SpawnAgents();

		// Token: 0x06002A1A RID: 10778 RVA: 0x000A09C8 File Offset: 0x0009EBC8
		protected BodyProperties GetBodyProperties(MissionPeer missionPeer, BasicCultureObject cultureLimit)
		{
			NetworkCommunicator networkPeer = missionPeer.GetNetworkPeer();
			if (networkPeer != null)
			{
				return networkPeer.PlayerConnectionInfo.GetParameter<PlayerData>("PlayerData").BodyProperties;
			}
			Debug.FailedAssert("networkCommunicator != null", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\Multiplayer\\SpawnBehaviors\\SpawningBehaviors\\SpawningBehaviorBase.cs", "GetBodyProperties", 518);
			Team team = missionPeer.Team;
			BasicCharacterObject troopCharacter = MultiplayerClassDivisions.GetMPHeroClasses(cultureLimit).ToMBList<MultiplayerClassDivisions.MPHeroClass>().GetRandomElement<MultiplayerClassDivisions.MPHeroClass>().TroopCharacter;
			MatrixFrame spawnFrame = this.SpawnComponent.GetSpawnFrame(team, troopCharacter.HasMount(), true);
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			BasicCultureObject object2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(@object, object2);
			MultiplayerBattleColors.MultiplayerCultureColorInfo multiplayerCultureColorInfo = (cultureLimit == @object) ? multiplayerBattleColors.AttackerColors : multiplayerBattleColors.DefenderColors;
			AgentBuildData agentBuildData = new AgentBuildData(troopCharacter).Team(team).InitialPosition(spawnFrame.origin);
			Vec2 vec = spawnFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).TroopOrigin(new BasicBattleAgentOrigin(troopCharacter)).EquipmentSeed(this.MissionLobbyComponent.GetRandomFaceSeedForCharacter(troopCharacter, 0)).ClothingColor1(multiplayerCultureColorInfo.ClothingColor1Uint).ClothingColor2(multiplayerCultureColorInfo.ClothingColor2Uint).IsFemale(troopCharacter.IsFemale);
			agentBuildData2.Equipment(Equipment.GetRandomEquipmentElements(troopCharacter, !GameNetwork.IsMultiplayer, Equipment.EquipmentType.Battle, agentBuildData2.AgentEquipmentSeed));
			agentBuildData2.BodyProperties(BodyProperties.GetRandomBodyProperties(agentBuildData2.AgentRace, agentBuildData2.AgentIsFemale, troopCharacter.GetBodyPropertiesMin(false), troopCharacter.GetBodyPropertiesMax(false), (int)agentBuildData2.AgentOverridenSpawnEquipment.HairCoverType, agentBuildData2.AgentEquipmentSeed, troopCharacter.BodyPropertyRange.HairTags, troopCharacter.BodyPropertyRange.BeardTags, troopCharacter.BodyPropertyRange.TattooTags, 0f));
			return agentBuildData2.AgentBodyProperties;
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x000A0B90 File Offset: 0x0009ED90
		protected void SpawnBot(Team agentTeam, BasicCultureObject cultureLimit)
		{
			BasicCharacterObject troopCharacter = MultiplayerClassDivisions.GetMPHeroClasses(cultureLimit).ToMBList<MultiplayerClassDivisions.MPHeroClass>().GetRandomElement<MultiplayerClassDivisions.MPHeroClass>().TroopCharacter;
			MatrixFrame spawnFrame = this.SpawnComponent.GetSpawnFrame(agentTeam, troopCharacter.HasMount(), true);
			BasicCultureObject @object = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam1.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			BasicCultureObject object2 = MBObjectManager.Instance.GetObject<BasicCultureObject>(MultiplayerOptions.OptionType.CultureTeam2.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions));
			MultiplayerBattleColors multiplayerBattleColors = MultiplayerBattleColors.CreateWith(@object, object2);
			MultiplayerBattleColors.MultiplayerCultureColorInfo multiplayerCultureColorInfo = (cultureLimit == @object) ? multiplayerBattleColors.AttackerColors : multiplayerBattleColors.DefenderColors;
			AgentBuildData agentBuildData = new AgentBuildData(troopCharacter).Team(agentTeam).InitialPosition(spawnFrame.origin);
			Vec2 vec = spawnFrame.rotation.f.AsVec2;
			vec = vec.Normalized();
			AgentBuildData agentBuildData2 = agentBuildData.InitialDirection(vec).TroopOrigin(new BasicBattleAgentOrigin(troopCharacter)).EquipmentSeed(this.MissionLobbyComponent.GetRandomFaceSeedForCharacter(troopCharacter, 0)).ClothingColor1(multiplayerCultureColorInfo.ClothingColor1Uint).ClothingColor2(multiplayerCultureColorInfo.ClothingColor2Uint).IsFemale(troopCharacter.IsFemale);
			agentBuildData2.Equipment(Equipment.GetRandomEquipmentElements(troopCharacter, !GameNetwork.IsMultiplayer, Equipment.EquipmentType.Battle, agentBuildData2.AgentEquipmentSeed));
			agentBuildData2.BodyProperties(BodyProperties.GetRandomBodyProperties(agentBuildData2.AgentRace, agentBuildData2.AgentIsFemale, troopCharacter.GetBodyPropertiesMin(false), troopCharacter.GetBodyPropertiesMax(false), (int)agentBuildData2.AgentOverridenSpawnEquipment.HairCoverType, agentBuildData2.AgentEquipmentSeed, troopCharacter.BodyPropertyRange.HairTags, troopCharacter.BodyPropertyRange.BeardTags, troopCharacter.BodyPropertyRange.TattooTags, 0f));
			Agent agent = this.Mission.SpawnAgent(agentBuildData2, false, null, null);
			agent.SetAlarmState(Agent.AIStateFlag.Alarmed);
			this._botsCountForSides[(int)agent.Team.Side]++;
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000A0D40 File Offset: 0x0009EF40
		private void OnPeerEquipmentUpdated(MissionPeer peer)
		{
			if (this.IsSpawningEnabled && this.CanUpdateSpawnEquipment(peer))
			{
				peer.HasSpawnedAgentVisuals = false;
				Debug.Print("HasSpawnedAgentVisuals = false for peer: " + peer.Name + " because he just updated his equipment", 0, Debug.DebugColor.White, 17592186044416UL);
				if (peer.ControlledFormation != null)
				{
					peer.ControlledFormation.HasBeenPositioned = false;
					peer.ControlledFormation.SetSpawnIndex(0);
				}
			}
		}

		// Token: 0x06002A1D RID: 10781 RVA: 0x000A0DAB File Offset: 0x0009EFAB
		public virtual bool CanUpdateSpawnEquipment(MissionPeer missionPeer)
		{
			return !missionPeer.EquipmentUpdatingExpired && !this._equipmentUpdatingExpired;
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x000A0DC0 File Offset: 0x0009EFC0
		public void ToggleUpdatingSpawnEquipment(bool canUpdate)
		{
			this._equipmentUpdatingExpired = !canUpdate;
		}

		// Token: 0x06002A1F RID: 10783
		public abstract bool AllowEarlyAgentVisualsDespawning(MissionPeer missionPeer);

		// Token: 0x06002A20 RID: 10784 RVA: 0x000A0DCC File Offset: 0x0009EFCC
		public virtual int GetMaximumReSpawnPeriodForPeer(MissionPeer peer)
		{
			return 3;
		}

		// Token: 0x06002A21 RID: 10785
		protected abstract bool IsRoundInProgress();

		// Token: 0x06002A22 RID: 10786 RVA: 0x000A0DD0 File Offset: 0x0009EFD0
		public virtual void OnClearScene()
		{
			for (int i = 0; i < this._botsCountForSides.Length; i++)
			{
				this._botsCountForSides[i] = 0;
			}
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000A0DF9 File Offset: 0x0009EFF9
		public void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			if (affectedAgent.IsHuman && affectedAgent.MissionPeer == null && affectedAgent.OwningAgentMissionPeer == null)
			{
				this._botsCountForSides[(int)affectedAgent.Team.Side]--;
			}
		}

		// Token: 0x04001023 RID: 4131
		private const float SecondsToWaitForEachMountBeforeSelectingToFadeOut = 30f;

		// Token: 0x04001024 RID: 4132
		private const float SecondsToWaitBeforeNextMountCleanup = 5f;

		// Token: 0x04001025 RID: 4133
		private static readonly int _maxAgentCount = MBAPI.IMBAgent.GetMaximumNumberOfAgents();

		// Token: 0x04001026 RID: 4134
		private static readonly int _agentCountThreshold = (int)((float)SpawningBehaviorBase._maxAgentCount * 0.9f);

		// Token: 0x04001028 RID: 4136
		protected MissionMultiplayerGameModeBase GameMode;

		// Token: 0x04001029 RID: 4137
		protected SpawnComponent SpawnComponent;

		// Token: 0x0400102A RID: 4138
		private bool _equipmentUpdatingExpired;

		// Token: 0x0400102B RID: 4139
		protected bool IsSpawningEnabled;

		// Token: 0x0400102C RID: 4140
		protected Timer SpawnCheckTimer;

		// Token: 0x0400102D RID: 4141
		protected float SpawningEndDelay = 1f;

		// Token: 0x0400102E RID: 4142
		protected float SpawningDelayTimer;

		// Token: 0x0400102F RID: 4143
		private bool _hasCalledSpawningEnded;

		// Token: 0x04001030 RID: 4144
		protected MissionLobbyComponent MissionLobbyComponent;

		// Token: 0x04001031 RID: 4145
		protected MissionLobbyEquipmentNetworkComponent MissionLobbyEquipmentNetworkComponent;

		// Token: 0x04001034 RID: 4148
		private List<AgentBuildData> _agentsToBeSpawnedCache;

		// Token: 0x04001035 RID: 4149
		private MissionTime _nextTimeToCleanUpMounts;

		// Token: 0x04001037 RID: 4151
		private int[] _botsCountForSides;

		// Token: 0x020005BF RID: 1471
		// (Invoke) Token: 0x06003EBE RID: 16062
		public delegate void OnSpawningEndedEventDelegate();
	}
}

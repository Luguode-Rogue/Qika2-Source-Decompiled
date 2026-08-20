using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002AC RID: 684
	public abstract class MissionLobbyComponent : MissionNetwork
	{
		// Token: 0x14000046 RID: 70
		// (add) Token: 0x060025D0 RID: 9680 RVA: 0x000894F4 File Offset: 0x000876F4
		// (remove) Token: 0x060025D1 RID: 9681 RVA: 0x0008952C File Offset: 0x0008772C
		public event Action OnPostMatchEnded;

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060025D2 RID: 9682 RVA: 0x00089564 File Offset: 0x00087764
		// (remove) Token: 0x060025D3 RID: 9683 RVA: 0x0008959C File Offset: 0x0008779C
		public event Action OnCultureSelectionRequested;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x060025D4 RID: 9684 RVA: 0x000895D4 File Offset: 0x000877D4
		// (remove) Token: 0x060025D5 RID: 9685 RVA: 0x0008960C File Offset: 0x0008780C
		public event Action<string, bool> OnAdminMessageRequested;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x060025D6 RID: 9686 RVA: 0x00089644 File Offset: 0x00087844
		// (remove) Token: 0x060025D7 RID: 9687 RVA: 0x0008967C File Offset: 0x0008787C
		public event Action OnClassRestrictionChanged;

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x000896B1 File Offset: 0x000878B1
		public bool IsInWarmup
		{
			get
			{
				return this._warmupComponent != null && this._warmupComponent.IsInWarmup;
			}
		}

		// Token: 0x060025D9 RID: 9689 RVA: 0x000896C8 File Offset: 0x000878C8
		static MissionLobbyComponent()
		{
			MissionLobbyComponent.AddLobbyComponentType(typeof(MissionBattleSchedulerClientComponent), LobbyMissionType.Matchmaker, false);
			MissionLobbyComponent.AddLobbyComponentType(typeof(MissionCustomGameClientComponent), LobbyMissionType.Custom, false);
			MissionLobbyComponent.AddLobbyComponentType(typeof(MissionCommunityClientComponent), LobbyMissionType.Community, false);
		}

		// Token: 0x060025DA RID: 9690 RVA: 0x00089726 File Offset: 0x00087926
		public static void AddLobbyComponentType(Type type, LobbyMissionType missionType, bool isSeverComponent)
		{
			MissionLobbyComponent._lobbyComponentTypes.Add(new Tuple<LobbyMissionType, bool>(missionType, isSeverComponent), type);
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x0008973C File Offset: 0x0008793C
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this.CurrentMultiplayerState = MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers;
			if (GameNetwork.IsServerOrRecorder)
			{
				MissionMultiplayerGameModeBase missionBehavior = Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBase>();
				if (missionBehavior != null && !missionBehavior.AllowCustomPlayerBanners())
				{
					this._usingFixedBanners = true;
					return;
				}
			}
			else
			{
				this._inactivityTimer = new Timer(base.Mission.CurrentTime, MissionLobbyComponent.InactivityThreshold, true);
			}
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x00089798 File Offset: 0x00087998
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			if (GameNetwork.IsClient)
			{
				registerer.RegisterBaseHandler<KillDeathCountChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventKillDeathCountChangeEvent));
				registerer.RegisterBaseHandler<MissionStateChange>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventMissionStateChange));
				registerer.RegisterBaseHandler<NetworkMessages.FromServer.CreateBanner>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventCreateBannerForPeer));
				registerer.RegisterBaseHandler<ChangeCulture>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventChangeCulture));
				registerer.RegisterBaseHandler<ChangeClassRestrictions>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventChangeClassRestrictions));
				return;
			}
			if (GameNetwork.IsClientOrReplay)
			{
				registerer.RegisterBaseHandler<ChangeCulture>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventChangeCulture));
				return;
			}
			if (GameNetwork.IsServer)
			{
				registerer.RegisterBaseHandler<NetworkMessages.FromClient.CreateBanner>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventCreateBannerForPeer));
				registerer.RegisterBaseHandler<RequestCultureChange>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventRequestCultureChange));
				registerer.RegisterBaseHandler<RequestChangeCharacterMessage>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventRequestChangeCharacterMessage));
			}
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x0008985E File Offset: 0x00087A5E
		protected override void OnUdpNetworkHandlerClose()
		{
			if (GameNetwork.IsServerOrRecorder || this._usingFixedBanners)
			{
				this._usingFixedBanners = false;
			}
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x00089876 File Offset: 0x00087A76
		public static MissionLobbyComponent CreateBehavior()
		{
			return (MissionLobbyComponent)Activator.CreateInstance(MissionLobbyComponent._lobbyComponentTypes[new Tuple<LobbyMissionType, bool>(BannerlordNetwork.LobbyMissionType, GameNetwork.IsDedicatedServer)]);
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x0008989B File Offset: 0x00087A9B
		public virtual void QuitMission()
		{
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000898A0 File Offset: 0x00087AA0
		public override void AfterStart()
		{
			base.Mission.DeploymentPlan.MakeDefaultDeploymentPlans();
			this._missionScoreboardComponent = base.Mission.GetMissionBehavior<MissionScoreboardComponent>();
			this._gameMode = base.Mission.GetMissionBehavior<MissionMultiplayerGameModeBase>();
			this._timerComponent = base.Mission.GetMissionBehavior<MultiplayerTimerComponent>();
			this._roundComponent = base.Mission.GetMissionBehavior<IRoundComponent>();
			this._warmupComponent = base.Mission.GetMissionBehavior<MultiplayerWarmupComponent>();
			if (GameNetwork.IsClient)
			{
				base.Mission.GetMissionBehavior<MissionNetworkComponent>().OnMyClientSynchronized += this.OnMyClientSynchronized;
			}
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x00089938 File Offset: 0x00087B38
		private void OnMyClientSynchronized()
		{
			base.Mission.GetMissionBehavior<MissionNetworkComponent>().OnMyClientSynchronized -= this.OnMyClientSynchronized;
			MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
			if (component != null && component.Culture == null)
			{
				this.RequestCultureSelection();
			}
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x00089980 File Offset: 0x00087B80
		public override void EarlyStart()
		{
			if (GameNetwork.IsServer)
			{
				base.Mission.SpectatorTeam = base.Mission.Teams.Add(BattleSideEnum.None, uint.MaxValue, uint.MaxValue, null, true, false, true);
			}
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000899B8 File Offset: 0x00087BB8
		public override void OnMissionTick(float dt)
		{
			if (GameNetwork.IsClient && this._inactivityTimer.Check(base.Mission.CurrentTime))
			{
				NetworkMain.GameClient.IsInCriticalState = (MBAPI.IMBNetwork.ElapsedTimeSinceLastUdpPacketArrived() > (double)MissionLobbyComponent.InactivityThreshold);
			}
			if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers)
			{
				if (GameNetwork.IsServer && (this._warmupComponent == null || (!this._warmupComponent.IsInWarmup && this._timerComponent.CheckIfTimerPassed())))
				{
					int num = GameNetwork.NetworkPeers.Count((NetworkCommunicator x) => x.IsSynchronized);
					int num2 = MultiplayerOptions.OptionType.NumberOfBotsTeam1.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) + MultiplayerOptions.OptionType.NumberOfBotsTeam2.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					int intValue = MultiplayerOptions.OptionType.MinNumberOfPlayersForMatchStart.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
					if (num + num2 >= intValue || MBCommon.CurrentGameType == MBCommon.GameType.MultiClientServer)
					{
						this.SetStatePlayingAsServer();
						return;
					}
				}
			}
			else if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Playing)
			{
				bool flag = this._timerComponent.CheckIfTimerPassed();
				if (GameNetwork.IsServerOrRecorder && this._gameMode.RoundController == null && (flag || this._gameMode.CheckForMatchEnd()))
				{
					this._gameMode.GetWinnerTeam();
					this._gameMode.SpawnComponent.SpawningBehavior.RequestStopSpawnSession();
					this._gameMode.SpawnComponent.SpawningBehavior.SetRemainingAgentsInvulnerable();
					this.SetStateEndingAsServer();
				}
			}
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x00089B0A File Offset: 0x00087D0A
		protected override void OnUdpNetworkHandlerTick()
		{
			if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Ending && this._timerComponent.CheckIfTimerPassed() && GameNetwork.IsServer)
			{
				this.EndGameAsServer();
			}
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x00089B2F File Offset: 0x00087D2F
		public override void OnRemoveBehavior()
		{
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			this.QuitMission();
			base.OnRemoveBehavior();
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x00089B43 File Offset: 0x00087D43
		public bool IsClassAvailable(FormationClass formationClass)
		{
			return !this._classRestrictions[(int)formationClass];
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x00089B50 File Offset: 0x00087D50
		public void ChangeClassRestriction(FormationClass classToChangeRestriction, bool value)
		{
			this._classRestrictions[(int)classToChangeRestriction] = value;
			Action onClassRestrictionChanged = this.OnClassRestrictionChanged;
			if (onClassRestrictionChanged == null)
			{
				return;
			}
			onClassRestrictionChanged();
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x00089B6C File Offset: 0x00087D6C
		private void HandleServerEventMissionStateChange(GameNetworkMessage baseMessage)
		{
			MissionStateChange missionStateChange = (MissionStateChange)baseMessage;
			this.CurrentMultiplayerState = missionStateChange.CurrentState;
			if (this.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers)
			{
				if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Playing && this._warmupComponent != null)
				{
					base.Mission.RemoveMissionBehavior(this._warmupComponent);
					this._warmupComponent = null;
				}
				float duration = (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Playing) ? ((float)(MultiplayerOptions.OptionType.MapTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) * 60)) : MissionLobbyComponent.PostMatchWaitDuration;
				this._timerComponent.StartTimerAsClient(missionStateChange.StateStartTimeInSeconds, duration);
			}
			if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Ending)
			{
				this.SetStateEndingAsClient();
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00089BFC File Offset: 0x00087DFC
		private void HandleServerEventKillDeathCountChangeEvent(GameNetworkMessage baseMessage)
		{
			KillDeathCountChange killDeathCountChange = (KillDeathCountChange)baseMessage;
			if (killDeathCountChange.VictimPeer != null)
			{
				MissionPeer component = killDeathCountChange.VictimPeer.GetComponent<MissionPeer>();
				NetworkCommunicator attackerPeer = killDeathCountChange.AttackerPeer;
				MissionPeer missionPeer = (attackerPeer != null) ? attackerPeer.GetComponent<MissionPeer>() : null;
				if (component != null)
				{
					component.KillCount = killDeathCountChange.KillCount;
					component.AssistCount = killDeathCountChange.AssistCount;
					component.DeathCount = killDeathCountChange.DeathCount;
					component.Score = killDeathCountChange.Score;
					if (missionPeer != null)
					{
						missionPeer.OnKillAnotherPeer(component);
					}
					if (killDeathCountChange.KillCount == 0 && killDeathCountChange.AssistCount == 0 && killDeathCountChange.DeathCount == 0 && killDeathCountChange.Score == 0)
					{
						component.ResetKillRegistry();
					}
				}
				if (this._missionScoreboardComponent != null)
				{
					this._missionScoreboardComponent.PlayerPropertiesChanged(killDeathCountChange.VictimPeer);
				}
			}
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x00089CB8 File Offset: 0x00087EB8
		private void HandleServerEventCreateBannerForPeer(GameNetworkMessage baseMessage)
		{
			NetworkMessages.FromServer.CreateBanner createBanner = (NetworkMessages.FromServer.CreateBanner)baseMessage;
			MissionPeer component = createBanner.Peer.GetComponent<MissionPeer>();
			if (component != null)
			{
				component.Peer.BannerCode = createBanner.BannerCode;
			}
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x00089CEC File Offset: 0x00087EEC
		private void HandleServerEventChangeCulture(GameNetworkMessage baseMessage)
		{
			ChangeCulture changeCulture = (ChangeCulture)baseMessage;
			MissionPeer component = changeCulture.Peer.GetComponent<MissionPeer>();
			if (component != null)
			{
				component.Culture = changeCulture.Culture;
			}
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x00089D1C File Offset: 0x00087F1C
		private void HandleServerEventChangeClassRestrictions(GameNetworkMessage baseMessage)
		{
			ChangeClassRestrictions changeClassRestrictions = (ChangeClassRestrictions)baseMessage;
			this.ChangeClassRestriction(changeClassRestrictions.ClassToChangeRestriction, changeClassRestrictions.NewValue);
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00089D44 File Offset: 0x00087F44
		private bool HandleClientEventRequestCultureChange(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			RequestCultureChange requestCultureChange = (RequestCultureChange)baseMessage;
			MissionPeer component = peer.GetComponent<MissionPeer>();
			if (component != null && this._gameMode.CheckIfPlayerCanDespawn(component))
			{
				component.Culture = requestCultureChange.Culture;
				this.DespawnPlayer(component);
			}
			return true;
		}

		// Token: 0x060025EE RID: 9710 RVA: 0x00089D84 File Offset: 0x00087F84
		private bool HandleClientEventCreateBannerForPeer(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			NetworkMessages.FromClient.CreateBanner createBanner = (NetworkMessages.FromClient.CreateBanner)baseMessage;
			MissionMultiplayerGameModeBase missionBehavior = Mission.Current.GetMissionBehavior<MissionMultiplayerGameModeBase>();
			if (missionBehavior == null || !missionBehavior.AllowCustomPlayerBanners())
			{
				return false;
			}
			MissionPeer component = peer.GetComponent<MissionPeer>();
			if (component == null)
			{
				return false;
			}
			component.Peer.BannerCode = createBanner.BannerCode;
			MissionLobbyComponent.SyncBannersToAllClients(createBanner.BannerCode, component.GetNetworkPeer());
			return true;
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00089DE0 File Offset: 0x00087FE0
		private bool HandleClientEventRequestChangeCharacterMessage(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			MissionPeer component = ((RequestChangeCharacterMessage)baseMessage).NetworkPeer.GetComponent<MissionPeer>();
			if (component != null && this._gameMode.CheckIfPlayerCanDespawn(component))
			{
				this.DespawnPlayer(component);
			}
			return true;
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x00089E17 File Offset: 0x00088017
		private static void SyncBannersToAllClients(string bannerCode, NetworkCommunicator ownerPeer)
		{
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new NetworkMessages.FromServer.CreateBanner(ownerPeer, bannerCode));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeTargetPlayer, ownerPeer);
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x00089E31 File Offset: 0x00088031
		protected override void HandleNewClientConnect(PlayerConnectionInfo clientConnectionInfo)
		{
			base.HandleNewClientConnect(clientConnectionInfo);
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x00089E3A File Offset: 0x0008803A
		protected override void HandleLateNewClientAfterLoadingFinished(NetworkCommunicator networkPeer)
		{
			if (!networkPeer.IsServerPeer)
			{
				this.SendExistingObjectsToPeer(networkPeer);
			}
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x00089E4C File Offset: 0x0008804C
		private void SendExistingObjectsToPeer(NetworkCommunicator peer)
		{
			long stateStartTimeInTicks = 0L;
			if (this.CurrentMultiplayerState != MissionLobbyComponent.MultiplayerGameState.WaitingFirstPlayers)
			{
				stateStartTimeInTicks = this._timerComponent.GetCurrentTimerStartTime().NumberOfTicks;
			}
			GameNetwork.BeginModuleEventAsServer(peer);
			GameNetwork.WriteMessage(new MissionStateChange(this.CurrentMultiplayerState, stateStartTimeInTicks));
			GameNetwork.EndModuleEventAsServer();
			this.SendPeerInformationsToPeer(peer);
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x00089E9C File Offset: 0x0008809C
		private void SendPeerInformationsToPeer(NetworkCommunicator peer)
		{
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeersIncludingDisconnectedPeers)
			{
				bool flag = networkCommunicator.VirtualPlayer != GameNetwork.VirtualPlayers[networkCommunicator.VirtualPlayer.Index];
				if (flag || networkCommunicator.IsSynchronized || networkCommunicator.JustReconnecting)
				{
					MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
					if (component != null)
					{
						GameNetwork.BeginModuleEventAsServer(peer);
						GameNetwork.WriteMessage(new KillDeathCountChange(component.GetNetworkPeer(), null, component.KillCount, component.AssistCount, component.DeathCount, component.Score));
						GameNetwork.EndModuleEventAsServer();
						if (component.BotsUnderControlAlive != 0 || component.BotsUnderControlTotal != 0)
						{
							GameNetwork.BeginModuleEventAsServer(peer);
							GameNetwork.WriteMessage(new BotsControlledChange(component.GetNetworkPeer(), component.BotsUnderControlAlive, component.BotsUnderControlTotal));
							GameNetwork.EndModuleEventAsServer();
						}
					}
					else
					{
						Debug.Print(">#< SendPeerInformationsToPeer MissionPeer is null.", 0, Debug.DebugColor.BrightWhite, 17179869184UL);
					}
				}
				else
				{
					Debug.Print(string.Concat(new string[]
					{
						">#< Can't send the info of ",
						networkCommunicator.UserName,
						" to ",
						peer.UserName,
						"."
					}), 0, Debug.DebugColor.BrightWhite, 17179869184UL);
					Debug.Print(string.Format("isDisconnectedPeer: {0}", flag), 0, Debug.DebugColor.BrightWhite, 17179869184UL);
					Debug.Print(string.Format("networkPeer.IsSynchronized: {0}", networkCommunicator.IsSynchronized), 0, Debug.DebugColor.BrightWhite, 17179869184UL);
					Debug.Print(string.Format("peer == networkPeer: {0}", peer == networkCommunicator), 0, Debug.DebugColor.BrightWhite, 17179869184UL);
					Debug.Print(string.Format("networkPeer.JustReconnecting: {0}", networkCommunicator.JustReconnecting), 0, Debug.DebugColor.BrightWhite, 17179869184UL);
				}
			}
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0008A098 File Offset: 0x00088298
		public void DespawnPlayer(MissionPeer missionPeer)
		{
			if (missionPeer.ControlledAgent != null && missionPeer.ControlledAgent.IsActive())
			{
				Agent controlledAgent = missionPeer.ControlledAgent;
				if (controlledAgent == null)
				{
					return;
				}
				controlledAgent.FadeOut(true, true);
			}
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0008A0C1 File Offset: 0x000882C1
		public override void OnScoreHit(Agent affectedAgent, Agent affectorAgent, WeaponComponentData attackerWeapon, bool isBlocked, bool isSiegeEngineHit, in Blow blow, in AttackCollisionData collisionData, float damagedHp, float hitDistance, float shotDifficulty)
		{
			if (affectorAgent != null && GameNetwork.IsServer && !isBlocked && affectorAgent != affectedAgent && affectorAgent.MissionPeer != null && damagedHp > 0f)
			{
				affectedAgent.AddHitter(affectorAgent.MissionPeer, damagedHp, affectorAgent.IsFriendOf(affectedAgent));
			}
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x0008A0FC File Offset: 0x000882FC
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, killingBlow);
			if (GameNetwork.IsServer)
			{
				if (this.CurrentMultiplayerState == MissionLobbyComponent.MultiplayerGameState.Ending)
				{
					return;
				}
				if ((agentState == AgentState.Killed || agentState == AgentState.Unconscious || agentState == AgentState.Routed) && affectedAgent != null && affectedAgent.IsHuman)
				{
					MissionPeer affectorPeer = ((affectorAgent != null) ? affectorAgent.MissionPeer : null) ?? ((affectorAgent != null) ? affectorAgent.OwningAgentMissionPeer : null);
					MissionPeer assistorPeer = this.RemoveHittersAndGetAssistorPeer((affectorAgent != null) ? affectorAgent.MissionPeer : null, affectedAgent);
					if (affectedAgent.MissionPeer != null)
					{
						this.OnPlayerDies(affectedAgent.MissionPeer, affectorPeer, assistorPeer);
					}
					else
					{
						this.OnBotDies(affectedAgent, affectorPeer, assistorPeer);
					}
					if (affectorAgent != null && affectorAgent.IsHuman)
					{
						if (affectorAgent != affectedAgent)
						{
							if (affectorAgent.MissionPeer != null)
							{
								this.OnPlayerKills(affectorAgent.MissionPeer, affectedAgent, assistorPeer);
								return;
							}
							this.OnBotKills(affectorAgent, affectedAgent);
							return;
						}
						else if (affectorAgent.MissionPeer != null)
						{
							affectorAgent.MissionPeer.Score -= (int)((float)this._gameMode.GetScoreForKill(affectedAgent) * 1.5f);
							this._missionScoreboardComponent.PlayerPropertiesChanged(affectorAgent.MissionPeer.GetNetworkPeer());
							GameNetwork.BeginBroadcastModuleEvent();
							GameNetwork.WriteMessage(new KillDeathCountChange(affectorAgent.MissionPeer.GetNetworkPeer(), affectedAgent.MissionPeer.GetNetworkPeer(), affectorAgent.MissionPeer.KillCount, affectorAgent.MissionPeer.AssistCount, affectorAgent.MissionPeer.DeathCount, affectorAgent.MissionPeer.Score));
							GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
						}
					}
				}
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x0008A270 File Offset: 0x00088470
		public override void OnAgentBuild(Agent agent, Banner banner)
		{
			if (GameNetwork.IsServer)
			{
				if (agent.IsMount)
				{
					return;
				}
				if (agent.MissionPeer == null)
				{
					if (agent.OwningAgentMissionPeer != null)
					{
						MissionPeer owningAgentMissionPeer = agent.OwningAgentMissionPeer;
						int num = owningAgentMissionPeer.BotsUnderControlAlive;
						owningAgentMissionPeer.BotsUnderControlAlive = num + 1;
						MissionPeer owningAgentMissionPeer2 = agent.OwningAgentMissionPeer;
						num = owningAgentMissionPeer2.BotsUnderControlTotal;
						owningAgentMissionPeer2.BotsUnderControlTotal = num + 1;
						return;
					}
					this._missionScoreboardComponent.Sides[(int)agent.Team.Side].BotScores.AliveCount++;
				}
			}
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x0008A2F4 File Offset: 0x000884F4
		protected virtual void OnPlayerKills(MissionPeer killerPeer, Agent killedAgent, MissionPeer assistorPeer)
		{
			if (killedAgent.MissionPeer == null)
			{
				NetworkCommunicator networkCommunicator = GameNetwork.NetworkPeers.SingleOrDefault((NetworkCommunicator x) => x.GetComponent<MissionPeer>() != null && x.GetComponent<MissionPeer>().ControlledFormation != null && x.GetComponent<MissionPeer>().ControlledFormation == killedAgent.Formation);
				if (networkCommunicator != null)
				{
					MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
					killerPeer.OnKillAnotherPeer(component);
				}
			}
			else
			{
				killerPeer.OnKillAnotherPeer(killedAgent.MissionPeer);
			}
			if (killerPeer.Team.IsEnemyOf(killedAgent.Team))
			{
				killerPeer.Score += this._gameMode.GetScoreForKill(killedAgent);
				int killCount = killerPeer.KillCount;
				killerPeer.KillCount = killCount + 1;
			}
			else
			{
				killerPeer.Score -= (int)((float)this._gameMode.GetScoreForKill(killedAgent) * 1.5f);
				int killCount = killerPeer.KillCount;
				killerPeer.KillCount = killCount - 1;
			}
			this._missionScoreboardComponent.PlayerPropertiesChanged(killerPeer.GetNetworkPeer());
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new KillDeathCountChange(killerPeer.GetNetworkPeer(), null, killerPeer.KillCount, killerPeer.AssistCount, killerPeer.DeathCount, killerPeer.Score));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
		}

		// Token: 0x060025FA RID: 9722 RVA: 0x0008A41C File Offset: 0x0008861C
		protected virtual void OnPlayerDies(MissionPeer peer, MissionPeer affectorPeer, MissionPeer assistorPeer)
		{
			if (assistorPeer != null)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new KillDeathCountChange(assistorPeer.GetNetworkPeer(), null, assistorPeer.KillCount, assistorPeer.AssistCount, assistorPeer.DeathCount, assistorPeer.Score));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
			int deathCount = peer.DeathCount;
			peer.DeathCount = deathCount + 1;
			peer.SpawnTimer.Reset(Mission.Current.CurrentTime, (float)MissionLobbyComponent.GetSpawnPeriodDurationForPeer(peer));
			peer.WantsToSpawnAsBot = false;
			peer.HasSpawnTimerExpired = false;
			this._missionScoreboardComponent.PlayerPropertiesChanged(peer.GetNetworkPeer());
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new KillDeathCountChange(peer.GetNetworkPeer(), (affectorPeer != null) ? affectorPeer.GetNetworkPeer() : null, peer.KillCount, peer.AssistCount, peer.DeathCount, peer.Score));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
		}

		// Token: 0x060025FB RID: 9723 RVA: 0x0008A4EC File Offset: 0x000886EC
		protected virtual void OnBotKills(Agent botAgent, Agent killedAgent)
		{
			Agent botAgent2 = botAgent;
			if (((botAgent2 != null) ? botAgent2.Team : null) != null)
			{
				Formation formation = botAgent.Formation;
				if (((formation != null) ? formation.PlayerOwner : null) != null)
				{
					NetworkCommunicator networkCommunicator = GameNetwork.NetworkPeers.SingleOrDefault((NetworkCommunicator x) => x.GetComponent<MissionPeer>() != null && x.GetComponent<MissionPeer>().ControlledFormation == botAgent.Formation);
					if (networkCommunicator != null)
					{
						MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
						MissionPeer missionPeer = killedAgent.MissionPeer;
						NetworkCommunicator networkCommunicator2 = (missionPeer != null) ? missionPeer.GetNetworkPeer() : null;
						if (killedAgent.MissionPeer == null)
						{
							NetworkCommunicator networkCommunicator3 = GameNetwork.NetworkPeers.SingleOrDefault((NetworkCommunicator x) => x.GetComponent<MissionPeer>() != null && x.GetComponent<MissionPeer>().ControlledFormation == killedAgent.Formation);
							if (networkCommunicator3 != null)
							{
								NetworkCommunicator networkPeer = networkCommunicator3;
								component.OnKillAnotherPeer(networkPeer.GetComponent<MissionPeer>());
							}
						}
						else
						{
							component.OnKillAnotherPeer(killedAgent.MissionPeer);
						}
						if (botAgent.Team.IsEnemyOf(killedAgent.Team))
						{
							MissionPeer missionPeer2 = component;
							int killCount = missionPeer2.KillCount;
							missionPeer2.KillCount = killCount + 1;
							component.Score += this._gameMode.GetScoreForKill(killedAgent);
						}
						else
						{
							MissionPeer missionPeer3 = component;
							int killCount = missionPeer3.KillCount;
							missionPeer3.KillCount = killCount - 1;
							component.Score -= (int)((float)this._gameMode.GetScoreForKill(killedAgent) * 1.5f);
						}
						this._missionScoreboardComponent.PlayerPropertiesChanged(networkCommunicator);
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new KillDeathCountChange(networkCommunicator, null, component.KillCount, component.AssistCount, component.DeathCount, component.Score));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
				}
				else
				{
					MissionScoreboardComponent.MissionScoreboardSide sideSafe = this._missionScoreboardComponent.GetSideSafe(botAgent.Team.Side);
					BotData botScores = sideSafe.BotScores;
					if (botAgent.Team.IsEnemyOf(killedAgent.Team))
					{
						botScores.KillCount++;
					}
					else
					{
						botScores.KillCount--;
					}
					this._missionScoreboardComponent.BotPropertiesChanged(sideSafe.Side);
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new BotData(sideSafe.Side, botScores.KillCount, botScores.AssistCount, botScores.DeathCount, botScores.AliveCount));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				this._missionScoreboardComponent.BotPropertiesChanged(botAgent.Team.Side);
			}
		}

		// Token: 0x060025FC RID: 9724 RVA: 0x0008A758 File Offset: 0x00088958
		protected virtual void OnBotDies(Agent botAgent, MissionPeer affectorPeer, MissionPeer assistorPeer)
		{
			if (assistorPeer != null)
			{
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new KillDeathCountChange(assistorPeer.GetNetworkPeer(), (affectorPeer != null) ? affectorPeer.GetNetworkPeer() : null, assistorPeer.KillCount, assistorPeer.AssistCount, assistorPeer.DeathCount, assistorPeer.Score));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
			if (botAgent != null)
			{
				Formation formation = botAgent.Formation;
				if (((formation != null) ? formation.PlayerOwner : null) != null)
				{
					NetworkCommunicator networkCommunicator = GameNetwork.NetworkPeers.SingleOrDefault((NetworkCommunicator x) => x.GetComponent<MissionPeer>() != null && x.GetComponent<MissionPeer>().ControlledFormation == botAgent.Formation);
					if (networkCommunicator != null)
					{
						MissionPeer component = networkCommunicator.GetComponent<MissionPeer>();
						MissionPeer missionPeer = component;
						int num = missionPeer.DeathCount;
						missionPeer.DeathCount = num + 1;
						MissionPeer missionPeer2 = component;
						num = missionPeer2.BotsUnderControlAlive;
						missionPeer2.BotsUnderControlAlive = num - 1;
						this._missionScoreboardComponent.PlayerPropertiesChanged(networkCommunicator);
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new KillDeathCountChange(networkCommunicator, (affectorPeer != null) ? affectorPeer.GetNetworkPeer() : null, component.KillCount, component.AssistCount, component.DeathCount, component.Score));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new BotsControlledChange(networkCommunicator, component.BotsUnderControlAlive, component.BotsUnderControlTotal));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
					}
				}
				else
				{
					MissionScoreboardComponent.MissionScoreboardSide sideSafe = this._missionScoreboardComponent.GetSideSafe(botAgent.Team.Side);
					BotData botScores = sideSafe.BotScores;
					botScores.DeathCount++;
					botScores.AliveCount--;
					GameNetwork.BeginBroadcastModuleEvent();
					GameNetwork.WriteMessage(new BotData(sideSafe.Side, botScores.KillCount, botScores.AssistCount, botScores.DeathCount, botScores.AliveCount));
					GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
				}
				this._missionScoreboardComponent.BotPropertiesChanged(botAgent.Team.Side);
			}
		}

		// Token: 0x060025FD RID: 9725 RVA: 0x0008A920 File Offset: 0x00088B20
		public override void OnClearScene()
		{
			foreach (NetworkCommunicator networkPeer in GameNetwork.NetworkPeersIncludingDisconnectedPeers)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (component != null)
				{
					component.BotsUnderControlAlive = 0;
					component.BotsUnderControlTotal = 0;
					component.ControlledFormation = null;
				}
			}
		}

		// Token: 0x060025FE RID: 9726 RVA: 0x0008A984 File Offset: 0x00088B84
		public static int GetSpawnPeriodDurationForPeer(MissionPeer peer)
		{
			return Mission.Current.GetMissionBehavior<SpawnComponent>().GetMaximumReSpawnPeriodForPeer(peer);
		}

		// Token: 0x060025FF RID: 9727 RVA: 0x0008A998 File Offset: 0x00088B98
		public virtual void SetStateEndingAsServer()
		{
			this.CurrentMultiplayerState = MissionLobbyComponent.MultiplayerGameState.Ending;
			MBDebug.Print("Multiplayer game mission ending", 0, Debug.DebugColor.White, 17592186044416UL);
			this._timerComponent.StartTimerAsServer(MissionLobbyComponent.PostMatchWaitDuration);
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new MissionStateChange(this.CurrentMultiplayerState, this._timerComponent.GetCurrentTimerStartTime().NumberOfTicks));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			Debug.Print(string.Format("Current multiplayer state sent to clients: {0}", this.CurrentMultiplayerState), 0, Debug.DebugColor.White, 17592186044416UL);
			Action onPostMatchEnded = this.OnPostMatchEnded;
			if (onPostMatchEnded == null)
			{
				return;
			}
			onPostMatchEnded();
		}

		// Token: 0x06002600 RID: 9728 RVA: 0x0008AA38 File Offset: 0x00088C38
		private void SetStatePlayingAsServer()
		{
			this._warmupComponent = null;
			this.CurrentMultiplayerState = MissionLobbyComponent.MultiplayerGameState.Playing;
			this._timerComponent.StartTimerAsServer((float)(MultiplayerOptions.OptionType.MapTimeLimit.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) * 60));
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new MissionStateChange(this.CurrentMultiplayerState, this._timerComponent.GetCurrentTimerStartTime().NumberOfTicks));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
		}

		// Token: 0x06002601 RID: 9729 RVA: 0x0008AA99 File Offset: 0x00088C99
		protected virtual void EndGameAsServer()
		{
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x0008AA9C File Offset: 0x00088C9C
		private MissionPeer RemoveHittersAndGetAssistorPeer(MissionPeer killerPeer, Agent killedAgent)
		{
			Agent.Hitter assistingHitter = killedAgent.GetAssistingHitter(killerPeer);
			if (((assistingHitter != null) ? assistingHitter.HitterPeer : null) != null)
			{
				if (!assistingHitter.IsFriendlyHit)
				{
					MissionPeer hitterPeer = assistingHitter.HitterPeer;
					int assistCount = hitterPeer.AssistCount;
					hitterPeer.AssistCount = assistCount + 1;
				}
				else
				{
					MissionPeer hitterPeer2 = assistingHitter.HitterPeer;
					int assistCount = hitterPeer2.AssistCount;
					hitterPeer2.AssistCount = assistCount - 1;
				}
			}
			if (assistingHitter == null)
			{
				return null;
			}
			return assistingHitter.HitterPeer;
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0008AAFE File Offset: 0x00088CFE
		private void SetStateEndingAsClient()
		{
			Action onPostMatchEnded = this.OnPostMatchEnded;
			if (onPostMatchEnded == null)
			{
				return;
			}
			onPostMatchEnded();
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x0008AB10 File Offset: 0x00088D10
		public void RequestCultureSelection()
		{
			Action onCultureSelectionRequested = this.OnCultureSelectionRequested;
			if (onCultureSelectionRequested == null)
			{
				return;
			}
			onCultureSelectionRequested();
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x0008AB22 File Offset: 0x00088D22
		public void RequestAdminMessage(string message, bool isBroadcast)
		{
			Action<string, bool> onAdminMessageRequested = this.OnAdminMessageRequested;
			if (onAdminMessageRequested == null)
			{
				return;
			}
			onAdminMessageRequested(message, isBroadcast);
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x0008AB38 File Offset: 0x00088D38
		public void RequestTroopSelection()
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new RequestChangeCharacterMessage(GameNetwork.MyPeer));
				GameNetwork.EndModuleEventAsClient();
				return;
			}
			if (GameNetwork.IsServer)
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				if (component != null && this._gameMode.CheckIfPlayerCanDespawn(component))
				{
					this.DespawnPlayer(component);
				}
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x0008AB90 File Offset: 0x00088D90
		public void OnCultureSelected(BasicCultureObject culture)
		{
			if (GameNetwork.IsClient)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new RequestCultureChange(culture));
				GameNetwork.EndModuleEventAsClient();
				return;
			}
			if (GameNetwork.IsServer)
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				if (component != null && this._gameMode.CheckIfPlayerCanDespawn(component))
				{
					component.Culture = culture;
					this.DespawnPlayer(component);
				}
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x0008ABEB File Offset: 0x00088DEB
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x0008ABF3 File Offset: 0x00088DF3
		public MultiplayerGameType MissionType { get; set; }

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x0008ABFC File Offset: 0x00088DFC
		// (set) Token: 0x0600260B RID: 9739 RVA: 0x0008AC04 File Offset: 0x00088E04
		public MissionLobbyComponent.MultiplayerGameState CurrentMultiplayerState
		{
			get
			{
				return this._currentMultiplayerState;
			}
			private set
			{
				if (this._currentMultiplayerState != value)
				{
					this._currentMultiplayerState = value;
					Action<MissionLobbyComponent.MultiplayerGameState> currentMultiplayerStateChanged = this.CurrentMultiplayerStateChanged;
					if (currentMultiplayerStateChanged == null)
					{
						return;
					}
					currentMultiplayerStateChanged(value);
				}
			}
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x0600260C RID: 9740 RVA: 0x0008AC28 File Offset: 0x00088E28
		// (remove) Token: 0x0600260D RID: 9741 RVA: 0x0008AC60 File Offset: 0x00088E60
		public event Action<MissionLobbyComponent.MultiplayerGameState> CurrentMultiplayerStateChanged;

		// Token: 0x0600260E RID: 9742 RVA: 0x0008AC95 File Offset: 0x00088E95
		public int GetRandomFaceSeedForCharacter(BasicCharacterObject character, int addition = 0)
		{
			IRoundComponent roundComponent = this._roundComponent;
			return character.GetDefaultFaceSeed(addition + ((roundComponent != null) ? roundComponent.RoundCount : 0)) % 2000;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0008ACB8 File Offset: 0x00088EB8
		[CommandLineFunctionality.CommandLineArgumentFunction("kill_player", "mp_host")]
		public static string MPHostChangeParam(List<string> strings)
		{
			if (Mission.Current == null)
			{
				return "kill_player can only be called within a mission.";
			}
			if (!GameNetwork.IsServer)
			{
				return "kill_player can only be called by the server.";
			}
			if (strings == null || strings.Count == 0)
			{
				return "usage: kill_player {UserName}.";
			}
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
			{
				if (networkCommunicator.UserName == strings[0] && networkCommunicator.ControlledAgent != null)
				{
					Mission.Current.KillAgentCheat(networkCommunicator.ControlledAgent);
					return "Success.";
				}
			}
			return "Could not find the player " + strings[0] + " or the agent.";
		}

		// Token: 0x04000E95 RID: 3733
		private static readonly float InactivityThreshold = 2f;

		// Token: 0x04000E96 RID: 3734
		public static readonly float PostMatchWaitDuration = 15f;

		// Token: 0x04000E99 RID: 3737
		private bool[] _classRestrictions = new bool[8];

		// Token: 0x04000E9C RID: 3740
		private MissionScoreboardComponent _missionScoreboardComponent;

		// Token: 0x04000E9D RID: 3741
		private MissionMultiplayerGameModeBase _gameMode;

		// Token: 0x04000E9E RID: 3742
		private MultiplayerTimerComponent _timerComponent;

		// Token: 0x04000E9F RID: 3743
		private IRoundComponent _roundComponent;

		// Token: 0x04000EA0 RID: 3744
		private Timer _inactivityTimer;

		// Token: 0x04000EA1 RID: 3745
		private MultiplayerWarmupComponent _warmupComponent;

		// Token: 0x04000EA2 RID: 3746
		private static readonly Dictionary<Tuple<LobbyMissionType, bool>, Type> _lobbyComponentTypes = new Dictionary<Tuple<LobbyMissionType, bool>, Type>();

		// Token: 0x04000EA3 RID: 3747
		private bool _usingFixedBanners;

		// Token: 0x04000EA5 RID: 3749
		private MissionLobbyComponent.MultiplayerGameState _currentMultiplayerState;

		// Token: 0x0200057B RID: 1403
		public enum MultiplayerGameState
		{
			// Token: 0x04001E8C RID: 7820
			WaitingFirstPlayers,
			// Token: 0x04001E8D RID: 7821
			Playing,
			// Token: 0x04001E8E RID: 7822
			Ending
		}
	}
}

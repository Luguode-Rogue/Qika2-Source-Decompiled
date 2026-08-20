using System;
using System.Threading.Tasks;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.NetworkComponents
{
	// Token: 0x02000064 RID: 100
	public class BaseNetworkComponent : UdpNetworkComponent
	{
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000D9C6 File Offset: 0x0000BBC6
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0000D9CE File Offset: 0x0000BBCE
		public MultiplayerIntermissionState ClientIntermissionState { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000D9D7 File Offset: 0x0000BBD7
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0000D9DF File Offset: 0x0000BBDF
		public float CurrentIntermissionTimer { get; private set; }

		// Token: 0x060002FD RID: 765 RVA: 0x0000D9E8 File Offset: 0x0000BBE8
		private void EnsureBaseNetworkComponentData()
		{
			if (this._baseNetworkComponentData == null)
			{
				this._baseNetworkComponentData = GameNetwork.GetNetworkComponent<BaseNetworkComponentData>();
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000DA00 File Offset: 0x0000BC00
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			base.AddRemoveMessageHandlers(registerer);
			if (GameNetwork.IsClientOrReplay)
			{
				registerer.RegisterBaseHandler<AddPeerComponent>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventAddPeerComponent));
				registerer.RegisterBaseHandler<RemovePeerComponent>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventRemovePeerComponent));
				registerer.RegisterBaseHandler<SynchronizingDone>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventSynchronizingDone));
				registerer.RegisterBaseHandler<LoadMission>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventLoadMission));
				registerer.RegisterBaseHandler<UnloadMission>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventUnloadMission));
				registerer.RegisterBaseHandler<InitializeCustomGameMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventInitializeCustomGame));
				registerer.RegisterBaseHandler<MultiplayerOptionsInitial>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventMultiplayerOptionsInitial));
				registerer.RegisterBaseHandler<MultiplayerOptionsImmediate>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventMultiplayerOptionsImmediate));
				registerer.RegisterBaseHandler<MultiplayerIntermissionUpdate>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventMultiplayerIntermissionUpdate));
				registerer.RegisterBaseHandler<MultiplayerIntermissionMapItemAdded>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventIntermissionMapItemAdded));
				registerer.RegisterBaseHandler<MultiplayerIntermissionCultureItemAdded>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventIntermissionCultureItemAdded));
				registerer.RegisterBaseHandler<MultiplayerIntermissionMapItemVoteCountChanged>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventIntermissionMapItemVoteCountChanged));
				registerer.RegisterBaseHandler<MultiplayerIntermissionCultureItemVoteCountChanged>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventIntermissionCultureItemVoteCountChanged));
				registerer.RegisterBaseHandler<MultiplayerIntermissionUsableMapAdded>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventUsableMapAdded));
				registerer.RegisterBaseHandler<UpdateIntermissionVotingManagerValues>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventUpdateIntermissionVotingManagerValues));
				registerer.RegisterBaseHandler<SyncMutedPlayers>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventSyncMutedPlayers));
				registerer.RegisterBaseHandler<SyncPlayerMuteState>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventSyncPlayerMuteState));
				return;
			}
			if (GameNetwork.IsServer)
			{
				registerer.RegisterBaseHandler<FinishedLoading>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventFinishedLoading));
				registerer.RegisterBaseHandler<SyncRelevantGameOptionsToServer>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleSyncRelevantGameOptionsToServer));
				registerer.RegisterBaseHandler<IntermissionVote>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleIntermissionClientVote));
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000DB90 File Offset: 0x0000BD90
		public override void OnUdpNetworkHandlerTick(float dt)
		{
			base.OnUdpNetworkHandlerTick(dt);
			if (GameNetwork.IsClientOrReplay && (this.ClientIntermissionState == MultiplayerIntermissionState.CountingForMission || this.ClientIntermissionState == MultiplayerIntermissionState.CountingForEnd || this.ClientIntermissionState == MultiplayerIntermissionState.CountingForMapVote || this.ClientIntermissionState == MultiplayerIntermissionState.CountingForCultureVote))
			{
				this.CurrentIntermissionTimer -= dt;
				if (this.CurrentIntermissionTimer <= 0f)
				{
					this.CurrentIntermissionTimer = 0f;
				}
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000DBF8 File Offset: 0x0000BDF8
		public override void HandleNewClientConnect(PlayerConnectionInfo playerConnectionInfo)
		{
			this.EnsureBaseNetworkComponentData();
			NetworkCommunicator networkPeer = playerConnectionInfo.NetworkPeer;
			if (!networkPeer.IsServerPeer)
			{
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new MultiplayerOptionsInitial());
				GameNetwork.EndModuleEventAsServer();
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new MultiplayerOptionsImmediate());
				GameNetwork.EndModuleEventAsServer();
				foreach (IntermissionVoteItem intermissionVoteItem in MultiplayerIntermissionVotingManager.Instance.MapVoteItems)
				{
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new MultiplayerIntermissionMapItemAdded(intermissionVoteItem.Id));
					GameNetwork.EndModuleEventAsServer();
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new MultiplayerIntermissionMapItemVoteCountChanged(intermissionVoteItem.Index, intermissionVoteItem.VoteCount));
					GameNetwork.EndModuleEventAsServer();
				}
				foreach (IntermissionVoteItem intermissionVoteItem2 in MultiplayerIntermissionVotingManager.Instance.CultureVoteItems)
				{
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new MultiplayerIntermissionCultureItemAdded(intermissionVoteItem2.Id));
					GameNetwork.EndModuleEventAsServer();
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new MultiplayerIntermissionCultureItemVoteCountChanged(intermissionVoteItem2.Index, intermissionVoteItem2.VoteCount));
					GameNetwork.EndModuleEventAsServer();
				}
				if (networkPeer.IsAdmin)
				{
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new MultiplayerOptionsDefault());
					GameNetwork.EndModuleEventAsServer();
					foreach (CustomGameUsableMap customGameUsableMap in MultiplayerIntermissionVotingManager.Instance.UsableMaps)
					{
						GameNetwork.BeginModuleEventAsServer(networkPeer);
						GameNetwork.WriteMessage(new MultiplayerIntermissionUsableMapAdded(customGameUsableMap.Map, customGameUsableMap.IsCompatibleWithAllGameTypes, customGameUsableMap.IsCompatibleWithAllGameTypes ? 0 : customGameUsableMap.CompatibleGameTypes.Count, customGameUsableMap.CompatibleGameTypes));
						GameNetwork.EndModuleEventAsServer();
					}
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new UpdateIntermissionVotingManagerValues());
					GameNetwork.EndModuleEventAsServer();
				}
				GameNetwork.BeginModuleEventAsServer(networkPeer);
				GameNetwork.WriteMessage(new SyncMutedPlayers(MultiplayerGlobalMutedPlayersManager.MutedPlayers));
				GameNetwork.EndModuleEventAsServer();
				if (BannerlordNetwork.LobbyMissionType == LobbyMissionType.Custom || BannerlordNetwork.LobbyMissionType == LobbyMissionType.Community)
				{
					bool inMission = false;
					string map = "";
					string gameType = "";
					if ((GameNetwork.IsDedicatedServer && Mission.Current != null) || !GameNetwork.IsDedicatedServer)
					{
						inMission = true;
						MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.Map, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out map);
						MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.GameType, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out gameType);
					}
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new InitializeCustomGameMessage(inMission, gameType, map, this._baseNetworkComponentData.CurrentBattleIndex));
					GameNetwork.EndModuleEventAsServer();
				}
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000DE9C File Offset: 0x0000C09C
		public override void HandlePlayerDisconnect(NetworkCommunicator networkPeer)
		{
			MultiplayerIntermissionVotingManager.Instance.HandlePlayerDisconnect(networkPeer.VirtualPlayer.Id);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000DEB3 File Offset: 0x0000C0B3
		public void IntermissionCastVote(string itemID, int voteCount)
		{
			GameNetwork.BeginModuleEventAsClient();
			GameNetwork.WriteMessage(new IntermissionVote(itemID, voteCount));
			GameNetwork.EndModuleEventAsClient();
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000DECC File Offset: 0x0000C0CC
		public override void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			Mission mission = Mission.Current;
			MissionNetworkComponent missionNetworkComponent = (mission != null) ? mission.GetMissionBehavior<MissionNetworkComponent>() : null;
			if (missionNetworkComponent != null)
			{
				missionNetworkComponent.OnClientSynchronized(networkPeer);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000DEF5 File Offset: 0x0000C0F5
		public override void OnUdpNetworkHandlerClose()
		{
			base.OnUdpNetworkHandlerClose();
			MultiplayerGlobalMutedPlayersManager.ClearMutedPlayers();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000DF02 File Offset: 0x0000C102
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0000DF0A File Offset: 0x0000C10A
		public bool DisplayingWelcomeMessage { get; private set; }

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000307 RID: 775 RVA: 0x0000DF14 File Offset: 0x0000C114
		// (remove) Token: 0x06000308 RID: 776 RVA: 0x0000DF4C File Offset: 0x0000C14C
		public event BaseNetworkComponent.WelcomeMessageReceivedDelegate WelcomeMessageReceived = delegate(string messageText)
		{
			InformationManager.DisplayMessage(new InformationMessage(messageText));
		};

		// Token: 0x06000309 RID: 777 RVA: 0x0000DF81 File Offset: 0x0000C181
		public void SetDisplayingWelcomeMessage(bool displaying)
		{
			this.DisplayingWelcomeMessage = displaying;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000DF8C File Offset: 0x0000C18C
		private void HandleServerEventMultiplayerOptionsInitial(GameNetworkMessage baseMessage)
		{
			MultiplayerOptionsInitial multiplayerOptionsInitial = (MultiplayerOptionsInitial)baseMessage;
			for (MultiplayerOptions.OptionType optionType = MultiplayerOptions.OptionType.ServerName; optionType < MultiplayerOptions.OptionType.NumOfSlots; optionType++)
			{
				MultiplayerOptionsProperty optionProperty = optionType.GetOptionProperty();
				if (optionProperty.Replication == MultiplayerOptionsProperty.ReplicationOccurrence.AtMapLoad)
				{
					switch (optionProperty.OptionValueType)
					{
					case MultiplayerOptions.OptionValueType.Bool:
					{
						bool value;
						multiplayerOptionsInitial.GetOption(optionType).GetValue(out value);
						optionType.SetValue(value, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					case MultiplayerOptions.OptionValueType.Integer:
					case MultiplayerOptions.OptionValueType.Enum:
					{
						int value2;
						multiplayerOptionsInitial.GetOption(optionType).GetValue(out value2);
						optionType.SetValue(value2, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					case MultiplayerOptions.OptionValueType.String:
					{
						string value3;
						multiplayerOptionsInitial.GetOption(optionType).GetValue(out value3);
						optionType.SetValue(value3, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
			}
			string strValue = MultiplayerOptions.OptionType.WelcomeMessage.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			if (!string.IsNullOrEmpty(strValue))
			{
				BaseNetworkComponent.WelcomeMessageReceivedDelegate welcomeMessageReceived = this.WelcomeMessageReceived;
				if (welcomeMessageReceived == null)
				{
					return;
				}
				welcomeMessageReceived(strValue);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000E058 File Offset: 0x0000C258
		private void HandleServerEventMultiplayerOptionsImmediate(GameNetworkMessage baseMessage)
		{
			MultiplayerOptionsImmediate multiplayerOptionsImmediate = (MultiplayerOptionsImmediate)baseMessage;
			for (MultiplayerOptions.OptionType optionType = MultiplayerOptions.OptionType.ServerName; optionType < MultiplayerOptions.OptionType.NumOfSlots; optionType++)
			{
				MultiplayerOptionsProperty optionProperty = optionType.GetOptionProperty();
				if (optionProperty.Replication == MultiplayerOptionsProperty.ReplicationOccurrence.Immediately)
				{
					switch (optionProperty.OptionValueType)
					{
					case MultiplayerOptions.OptionValueType.Bool:
					{
						bool value;
						multiplayerOptionsImmediate.GetOption(optionType).GetValue(out value);
						optionType.SetValue(value, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					case MultiplayerOptions.OptionValueType.Integer:
					case MultiplayerOptions.OptionValueType.Enum:
					{
						int value2;
						multiplayerOptionsImmediate.GetOption(optionType).GetValue(out value2);
						optionType.SetValue(value2, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					case MultiplayerOptions.OptionValueType.String:
					{
						string value3;
						multiplayerOptionsImmediate.GetOption(optionType).GetValue(out value3);
						optionType.SetValue(value3, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
						break;
					}
					default:
						throw new ArgumentOutOfRangeException();
					}
				}
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000E100 File Offset: 0x0000C300
		private void HandleServerEventMultiplayerIntermissionUpdate(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionUpdate multiplayerIntermissionUpdate = (MultiplayerIntermissionUpdate)baseMessage;
			this.CurrentIntermissionTimer = multiplayerIntermissionUpdate.IntermissionTimer;
			this.ClientIntermissionState = multiplayerIntermissionUpdate.IntermissionState;
			Action onIntermissionStateUpdated = this.OnIntermissionStateUpdated;
			if (onIntermissionStateUpdated == null)
			{
				return;
			}
			onIntermissionStateUpdated();
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000E13C File Offset: 0x0000C33C
		private void HandleServerEventIntermissionMapItemAdded(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionMapItemAdded multiplayerIntermissionMapItemAdded = (MultiplayerIntermissionMapItemAdded)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.AddMapItem(multiplayerIntermissionMapItemAdded.MapId);
			Action onIntermissionStateUpdated = this.OnIntermissionStateUpdated;
			if (onIntermissionStateUpdated == null)
			{
				return;
			}
			onIntermissionStateUpdated();
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000E170 File Offset: 0x0000C370
		private void HandleServerEventUsableMapAdded(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionUsableMapAdded multiplayerIntermissionUsableMapAdded = (MultiplayerIntermissionUsableMapAdded)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.AddUsableMap(new CustomGameUsableMap(multiplayerIntermissionUsableMapAdded.MapId, multiplayerIntermissionUsableMapAdded.IsCompatibleWithAllGameTypes, multiplayerIntermissionUsableMapAdded.CompatibleGameTypes));
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000E1A8 File Offset: 0x0000C3A8
		private void HandleServerEventSyncPlayerMuteState(GameNetworkMessage baseMessage)
		{
			SyncPlayerMuteState syncPlayerMuteState = (SyncPlayerMuteState)baseMessage;
			if (syncPlayerMuteState.IsMuted)
			{
				MultiplayerGlobalMutedPlayersManager.MutePlayer(syncPlayerMuteState.PlayerId);
				return;
			}
			MultiplayerGlobalMutedPlayersManager.UnmutePlayer(syncPlayerMuteState.PlayerId);
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000E1DC File Offset: 0x0000C3DC
		private void HandleServerEventSyncMutedPlayers(GameNetworkMessage baseMessage)
		{
			SyncMutedPlayers syncMutedPlayers = (SyncMutedPlayers)baseMessage;
			MultiplayerGlobalMutedPlayersManager.ClearMutedPlayers();
			if (syncMutedPlayers.MutedPlayerCount > 0)
			{
				foreach (PlayerId playerId in syncMutedPlayers.MutedPlayerIds)
				{
					MultiplayerGlobalMutedPlayersManager.MutePlayer(playerId);
				}
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000E244 File Offset: 0x0000C444
		private void HandleServerEventUpdateIntermissionVotingManagerValues(GameNetworkMessage baseMessage)
		{
			UpdateIntermissionVotingManagerValues updateIntermissionVotingManagerValues = (UpdateIntermissionVotingManagerValues)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.IsAutomatedBattleSwitchingEnabled = updateIntermissionVotingManagerValues.IsAutomatedBattleSwitchingEnabled;
			MultiplayerIntermissionVotingManager.Instance.IsMapVoteEnabled = updateIntermissionVotingManagerValues.IsMapVoteEnabled;
			MultiplayerIntermissionVotingManager.Instance.IsCultureVoteEnabled = updateIntermissionVotingManagerValues.IsCultureVoteEnabled;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000E288 File Offset: 0x0000C488
		private void HandleServerEventIntermissionCultureItemAdded(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionCultureItemAdded multiplayerIntermissionCultureItemAdded = (MultiplayerIntermissionCultureItemAdded)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.AddCultureItem(multiplayerIntermissionCultureItemAdded.CultureId);
			Action onIntermissionStateUpdated = this.OnIntermissionStateUpdated;
			if (onIntermissionStateUpdated == null)
			{
				return;
			}
			onIntermissionStateUpdated();
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		private void HandleServerEventIntermissionMapItemVoteCountChanged(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionMapItemVoteCountChanged multiplayerIntermissionMapItemVoteCountChanged = (MultiplayerIntermissionMapItemVoteCountChanged)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.SetVotesOfMap(multiplayerIntermissionMapItemVoteCountChanged.MapItemIndex, multiplayerIntermissionMapItemVoteCountChanged.VoteCount);
			Action onIntermissionStateUpdated = this.OnIntermissionStateUpdated;
			if (onIntermissionStateUpdated == null)
			{
				return;
			}
			onIntermissionStateUpdated();
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000E2F8 File Offset: 0x0000C4F8
		private void HandleServerEventIntermissionCultureItemVoteCountChanged(GameNetworkMessage baseMessage)
		{
			MultiplayerIntermissionCultureItemVoteCountChanged multiplayerIntermissionCultureItemVoteCountChanged = (MultiplayerIntermissionCultureItemVoteCountChanged)baseMessage;
			MultiplayerIntermissionVotingManager.Instance.SetVotesOfCulture(multiplayerIntermissionCultureItemVoteCountChanged.CultureItemIndex, multiplayerIntermissionCultureItemVoteCountChanged.VoteCount);
			Action onIntermissionStateUpdated = this.OnIntermissionStateUpdated;
			if (onIntermissionStateUpdated == null)
			{
				return;
			}
			onIntermissionStateUpdated();
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000E334 File Offset: 0x0000C534
		private void HandleServerEventAddPeerComponent(GameNetworkMessage baseMessage)
		{
			AddPeerComponent addPeerComponent = (AddPeerComponent)baseMessage;
			NetworkCommunicator peer = addPeerComponent.Peer;
			uint componentId = addPeerComponent.ComponentId;
			if (peer.GetComponent(componentId) == null)
			{
				peer.AddComponent(componentId);
			}
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000E364 File Offset: 0x0000C564
		private void HandleServerEventRemovePeerComponent(GameNetworkMessage baseMessage)
		{
			RemovePeerComponent removePeerComponent = (RemovePeerComponent)baseMessage;
			NetworkCommunicator peer = removePeerComponent.Peer;
			uint componentId = removePeerComponent.ComponentId;
			PeerComponent component = peer.GetComponent(componentId);
			peer.RemoveComponent(component);
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000E394 File Offset: 0x0000C594
		private void HandleServerEventSynchronizingDone(GameNetworkMessage baseMessage)
		{
			SynchronizingDone synchronizingDone = (SynchronizingDone)baseMessage;
			NetworkCommunicator peer = synchronizingDone.Peer;
			Mission mission = Mission.Current;
			MissionNetworkComponent missionNetworkComponent = (mission != null) ? mission.GetMissionBehavior<MissionNetworkComponent>() : null;
			if (missionNetworkComponent != null && !peer.IsMine)
			{
				missionNetworkComponent.OnClientSynchronized(peer);
				return;
			}
			peer.IsSynchronized = synchronizingDone.Synchronized;
			if (missionNetworkComponent != null && synchronizingDone.Synchronized)
			{
				if (peer.GetComponent<MissionPeer>() == null)
				{
					LobbyClient gameClient = NetworkMain.GameClient;
					CommunityClient communityClient = NetworkMain.CommunityClient;
					if (communityClient.IsInGame)
					{
						communityClient.QuitFromGame();
						return;
					}
					if (gameClient.CurrentState == LobbyClient.State.InCustomGame)
					{
						gameClient.QuitFromCustomGame();
						return;
					}
					if (gameClient.CurrentState == LobbyClient.State.HostingCustomGame)
					{
						gameClient.EndCustomGame();
						return;
					}
					gameClient.QuitFromMatchmakerGame();
					return;
				}
				else
				{
					missionNetworkComponent.OnClientSynchronized(peer);
				}
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000E444 File Offset: 0x0000C644
		private async void HandleServerEventLoadMission(GameNetworkMessage baseMessage)
		{
			LoadMission message = (LoadMission)baseMessage;
			this.EnsureBaseNetworkComponentData();
			while (GameStateManager.Current.ActiveState is MissionState)
			{
				await Task.Delay(1);
			}
			if (GameNetwork.MyPeer != null)
			{
				GameNetwork.MyPeer.IsSynchronized = false;
			}
			this.CurrentIntermissionTimer = 0f;
			this.ClientIntermissionState = MultiplayerIntermissionState.Idle;
			this._baseNetworkComponentData.UpdateCurrentBattleIndex(message.BattleIndex);
			if (!Module.CurrentModule.StartMultiplayerGame(message.GameType, message.Map))
			{
				Debug.FailedAssert("[DEBUG]Invalid multiplayer game type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer\\NetworkComponents\\BaseNetworkComponent.cs", "HandleServerEventLoadMission", 470);
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E488 File Offset: 0x0000C688
		private void HandleServerEventUnloadMission(GameNetworkMessage baseMessage)
		{
			UnloadMission message = (UnloadMission)baseMessage;
			this.HandleServerEventUnloadMissionAux(message);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
		private void HandleServerEventInitializeCustomGame(GameNetworkMessage baseMessage)
		{
			InitializeCustomGameMessage message = (InitializeCustomGameMessage)baseMessage;
			this.InitializeCustomGameAux(message);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		private async void InitializeCustomGameAux(InitializeCustomGameMessage message)
		{
			this.EnsureBaseNetworkComponentData();
			await Task.Delay(200);
			while (!(GameStateManager.Current.ActiveState is LobbyGameStateCustomGameClient) && !(GameStateManager.Current.ActiveState is LobbyGameStateCommunityClient))
			{
				await Task.Delay(1);
			}
			if (message.InMission)
			{
				MBDebug.Print(string.Concat(new string[]
				{
					"Client: I have received InitializeCustomGameMessage with mission ",
					message.GameType,
					" ",
					message.Map,
					". Loading it..."
				}), 0, Debug.DebugColor.White, 17179869184UL);
				this._baseNetworkComponentData.UpdateCurrentBattleIndex(message.BattleIndex);
				if (!Module.CurrentModule.StartMultiplayerGame(message.GameType, message.Map))
				{
					Debug.FailedAssert("[DEBUG]Invalid multiplayer game type.", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.Multiplayer\\NetworkComponents\\BaseNetworkComponent.cs", "InitializeCustomGameAux", 507);
				}
			}
			else
			{
				LoadingWindow.DisableGlobalLoadingWindow();
				GameNetwork.SyncRelevantGameOptionsToServer();
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000E504 File Offset: 0x0000C704
		private async void HandleServerEventUnloadMissionAux(UnloadMission message)
		{
			GameNetwork.MyPeer.IsSynchronized = false;
			this.CurrentIntermissionTimer = 0f;
			this.ClientIntermissionState = MultiplayerIntermissionState.Idle;
			if (Mission.Current != null)
			{
				MissionCustomGameClientComponent missionBehavior = Mission.Current.GetMissionBehavior<MissionCustomGameClientComponent>();
				if (missionBehavior != null)
				{
					missionBehavior.SetServerEndingBeforeClientLoaded(message.UnloadingForBattleIndexMismatch);
				}
				MissionCommunityClientComponent missionBehavior2 = Mission.Current.GetMissionBehavior<MissionCommunityClientComponent>();
				if (missionBehavior2 != null)
				{
					missionBehavior2.SetServerEndingBeforeClientLoaded(message.UnloadingForBattleIndexMismatch);
				}
			}
			BannerlordNetwork.EndMultiplayerLobbyMission();
			Game.Current.GetGameHandler<ChatBox>().ResetMuteList();
			while (Mission.Current != null)
			{
				await Task.Delay(1);
			}
			LoadingWindow.DisableGlobalLoadingWindow();
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000E548 File Offset: 0x0000C748
		private bool HandleClientEventFinishedLoading(NetworkCommunicator networkPeer, GameNetworkMessage baseMessage)
		{
			FinishedLoading message = (FinishedLoading)baseMessage;
			this.HandleClientEventFinishedLoadingAux(networkPeer, message);
			return true;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000E568 File Offset: 0x0000C768
		private async void HandleClientEventFinishedLoadingAux(NetworkCommunicator networkPeer, FinishedLoading message)
		{
			this.EnsureBaseNetworkComponentData();
			while (Mission.Current != null && Mission.Current.CurrentState != Mission.State.Continuing)
			{
				await Task.Delay(1);
			}
			if (!networkPeer.IsServerPeer)
			{
				MBDebug.Print("Server: " + networkPeer.UserName + " has finished loading. From now on, I will include him in the broadcasted messages", 0, Debug.DebugColor.White, 17179869184UL);
				if (Mission.Current == null || this._baseNetworkComponentData.CurrentBattleIndex != message.BattleIndex)
				{
					GameNetwork.BeginModuleEventAsServer(networkPeer);
					GameNetwork.WriteMessage(new UnloadMission(true));
					GameNetwork.EndModuleEventAsServer();
				}
				else
				{
					GameNetwork.ClientFinishedLoading(networkPeer);
				}
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
		private bool HandleSyncRelevantGameOptionsToServer(NetworkCommunicator networkPeer, GameNetworkMessage baseMessage)
		{
			SyncRelevantGameOptionsToServer syncRelevantGameOptionsToServer = (SyncRelevantGameOptionsToServer)baseMessage;
			networkPeer.SetRelevantGameOptions(syncRelevantGameOptionsToServer.SendMeBloodEvents, syncRelevantGameOptionsToServer.SendMeSoundEvents);
			return true;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000E5DC File Offset: 0x0000C7DC
		private bool HandleIntermissionClientVote(NetworkCommunicator networkPeer, GameNetworkMessage baseMessage)
		{
			IntermissionVote intermissionVote = (IntermissionVote)baseMessage;
			int voteCount = intermissionVote.VoteCount;
			if (voteCount == -1 || voteCount == 1)
			{
				if ((MultiplayerIntermissionVotingManager.Instance.CurrentVoteState == MultiplayerIntermissionState.CountingForMapVote && MultiplayerIntermissionVotingManager.Instance.IsMapItem(intermissionVote.ItemID)) || (MultiplayerIntermissionVotingManager.Instance.CurrentVoteState == MultiplayerIntermissionState.CountingForCultureVote && MultiplayerIntermissionVotingManager.Instance.IsCultureItem(intermissionVote.ItemID)))
				{
					MultiplayerIntermissionVotingManager.Instance.AddVote(networkPeer.VirtualPlayer.Id, intermissionVote.ItemID, intermissionVote.VoteCount);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040000F1 RID: 241
		public Action OnIntermissionStateUpdated;

		// Token: 0x040000F2 RID: 242
		private BaseNetworkComponentData _baseNetworkComponentData;

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x060004CB RID: 1227
		public delegate void WelcomeMessageReceivedDelegate(string messageText);
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F9 RID: 761
	public class ChatBox : GameHandler
	{
		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06002BCD RID: 11213 RVA: 0x000A92FC File Offset: 0x000A74FC
		// (set) Token: 0x06002BCE RID: 11214 RVA: 0x000A9304 File Offset: 0x000A7504
		public bool IsContentRestricted { get; private set; }

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002BCF RID: 11215 RVA: 0x000A930D File Offset: 0x000A750D
		public bool NetworkReady
		{
			get
			{
				return GameNetwork.IsClient || GameNetwork.IsServer || (NetworkMain.GameClient != null && NetworkMain.GameClient.Connected);
			}
		}

		// Token: 0x06002BD0 RID: 11216 RVA: 0x000A9332 File Offset: 0x000A7532
		protected override void OnGameStart()
		{
			ChatBox._chatBox = this;
		}

		// Token: 0x06002BD1 RID: 11217 RVA: 0x000A933A File Offset: 0x000A753A
		public override void OnBeforeSave()
		{
		}

		// Token: 0x06002BD2 RID: 11218 RVA: 0x000A933C File Offset: 0x000A753C
		public override void OnAfterSave()
		{
		}

		// Token: 0x06002BD3 RID: 11219 RVA: 0x000A933E File Offset: 0x000A753E
		protected override void OnGameEnd()
		{
			ChatBox._chatBox = null;
		}

		// Token: 0x06002BD4 RID: 11220 RVA: 0x000A9346 File Offset: 0x000A7546
		public void SendMessageToAll(string message)
		{
			this.SendMessageToAll(message, null);
		}

		// Token: 0x06002BD5 RID: 11221 RVA: 0x000A9350 File Offset: 0x000A7550
		public void SendMessageToAll(string message, List<VirtualPlayer> receiverList)
		{
			if (GameNetwork.IsClient && !this.IsContentRestricted)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new NetworkMessages.FromClient.PlayerMessageAll(message));
				GameNetwork.EndModuleEventAsClient();
				return;
			}
			if (GameNetwork.IsServer)
			{
				this.ServerPrepareAndSendMessage(GameNetwork.MyPeer, false, message, receiverList);
			}
		}

		// Token: 0x06002BD6 RID: 11222 RVA: 0x000A938D File Offset: 0x000A758D
		public void SendMessageToTeam(string message)
		{
			this.SendMessageToTeam(message, null);
		}

		// Token: 0x06002BD7 RID: 11223 RVA: 0x000A9397 File Offset: 0x000A7597
		public void SendMessageToTeam(string message, List<VirtualPlayer> receiverList)
		{
			if (GameNetwork.IsClient && !this.IsContentRestricted)
			{
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new NetworkMessages.FromClient.PlayerMessageTeam(message));
				GameNetwork.EndModuleEventAsClient();
				return;
			}
			if (GameNetwork.IsServer)
			{
				this.ServerPrepareAndSendMessage(GameNetwork.MyPeer, true, message, receiverList);
			}
		}

		// Token: 0x06002BD8 RID: 11224 RVA: 0x000A93D4 File Offset: 0x000A75D4
		public void SendMessageToWhisperTarget(string message, string platformName, string whisperTarget)
		{
			if (NetworkMain.GameClient != null && NetworkMain.GameClient.Connected)
			{
				NetworkMain.GameClient.SendWhisper(whisperTarget, message);
				if (this.WhisperMessageSent != null)
				{
					this.WhisperMessageSent(message, whisperTarget);
				}
			}
		}

		// Token: 0x06002BD9 RID: 11225 RVA: 0x000A940A File Offset: 0x000A760A
		private void OnServerMessage(string message)
		{
			if (this.ServerMessage != null)
			{
				this.ServerMessage(message);
			}
		}

		// Token: 0x06002BDA RID: 11226 RVA: 0x000A9420 File Offset: 0x000A7620
		protected override void OnGameNetworkBegin()
		{
			ChatBox._queuedTeamMessages = new List<ChatBox.QueuedMessageInfo>();
			ChatBox._queuedEveryoneMessages = new List<ChatBox.QueuedMessageInfo>();
			this._isNetworkInitialized = true;
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x000A9444 File Offset: 0x000A7644
		private void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode mode)
		{
			GameNetwork.NetworkMessageHandlerRegisterer networkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegisterer(mode);
			if (GameNetwork.IsClient)
			{
				networkMessageHandlerRegisterer.Register<NetworkMessages.FromServer.PlayerMessageTeam>(new GameNetworkMessage.ServerMessageHandlerDelegate<NetworkMessages.FromServer.PlayerMessageTeam>(this.HandleServerEventPlayerMessageTeam));
				networkMessageHandlerRegisterer.Register<NetworkMessages.FromServer.PlayerMessageAll>(new GameNetworkMessage.ServerMessageHandlerDelegate<NetworkMessages.FromServer.PlayerMessageAll>(this.HandleServerEventPlayerMessageAll));
				networkMessageHandlerRegisterer.Register<ServerMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<ServerMessage>(this.HandleServerEventServerMessage));
				networkMessageHandlerRegisterer.Register<ServerAdminMessage>(new GameNetworkMessage.ServerMessageHandlerDelegate<ServerAdminMessage>(this.HandleServerEventServerAdminMessage));
				return;
			}
			if (GameNetwork.IsServer)
			{
				networkMessageHandlerRegisterer.Register<NetworkMessages.FromClient.PlayerMessageAll>(new GameNetworkMessage.ClientMessageHandlerDelegate<NetworkMessages.FromClient.PlayerMessageAll>(this.HandleClientEventPlayerMessageAll));
				networkMessageHandlerRegisterer.Register<NetworkMessages.FromClient.PlayerMessageTeam>(new GameNetworkMessage.ClientMessageHandlerDelegate<NetworkMessages.FromClient.PlayerMessageTeam>(this.HandleClientEventPlayerMessageTeam));
			}
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000A94D3 File Offset: 0x000A76D3
		protected override void OnGameNetworkEnd()
		{
			base.OnGameNetworkEnd();
			this.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000A94E4 File Offset: 0x000A76E4
		private void HandleServerEventPlayerMessageAll(NetworkMessages.FromServer.PlayerMessageAll message)
		{
			if (!this.IsContentRestricted)
			{
				this.ShouldShowPlayersMessage(message.Player.VirtualPlayer.Id, delegate(bool result)
				{
					if (result)
					{
						this.OnPlayerMessageReceived(message.Player, message.Message, false);
					}
				});
			}
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000A9534 File Offset: 0x000A7734
		private void HandleServerEventPlayerMessageTeam(NetworkMessages.FromServer.PlayerMessageTeam message)
		{
			if (!this.IsContentRestricted)
			{
				this.ShouldShowPlayersMessage(message.Player.VirtualPlayer.Id, delegate(bool result)
				{
					if (result)
					{
						this.OnPlayerMessageReceived(message.Player, message.Message, true);
					}
				});
			}
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000A9584 File Offset: 0x000A7784
		private void HandleServerEventServerMessage(ServerMessage message)
		{
			this.OnServerMessage(message.IsMessageTextId ? GameTexts.FindText(message.Message, null).ToString() : message.Message);
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000A95B0 File Offset: 0x000A77B0
		private void HandleServerEventServerAdminMessage(ServerAdminMessage message)
		{
			if (message.IsAdminBroadcast)
			{
				TextObject textObject = new TextObject("{=!}{ADMIN_TEXT}", null);
				textObject.SetTextVariable("ADMIN_TEXT", message.Message);
				MBInformationManager.AddQuickInformation(textObject, 5000, null, null, "");
				SoundEvent.PlaySound2D("event:/ui/notification/alert");
			}
			ServerAdminMessageDelegate serverAdminMessage = this.ServerAdminMessage;
			if (serverAdminMessage == null)
			{
				return;
			}
			serverAdminMessage(message.Message);
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000A9614 File Offset: 0x000A7814
		private bool HandleClientEventPlayerMessageAll(NetworkCommunicator networkPeer, NetworkMessages.FromClient.PlayerMessageAll message)
		{
			return this.ServerPrepareAndSendMessage(networkPeer, false, message.Message, message.ReceiverList);
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000A962A File Offset: 0x000A782A
		private bool HandleClientEventPlayerMessageTeam(NetworkCommunicator networkPeer, NetworkMessages.FromClient.PlayerMessageTeam message)
		{
			return this.ServerPrepareAndSendMessage(networkPeer, true, message.Message, message.ReceiverList);
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000A9640 File Offset: 0x000A7840
		public static void ServerSendServerMessageToEveryone(string message)
		{
			ChatBox._chatBox.OnServerMessage(message);
			GameNetwork.BeginBroadcastModuleEvent();
			GameNetwork.WriteMessage(new ServerMessage(message, false, false));
			GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000A9668 File Offset: 0x000A7868
		private bool ServerPrepareAndSendMessage(NetworkCommunicator fromPeer, bool toTeamOnly, string message, List<VirtualPlayer> receiverList)
		{
			if (GameNetwork.IsDedicatedServer)
			{
				Action<NetworkCommunicator, string> onMessageReceivedAtDedicatedServer = this.OnMessageReceivedAtDedicatedServer;
				if (onMessageReceivedAtDedicatedServer != null)
				{
					onMessageReceivedAtDedicatedServer(fromPeer, message);
				}
			}
			if (fromPeer.IsMuted || MultiplayerGlobalMutedPlayersManager.IsUserMuted(fromPeer.VirtualPlayer.Id))
			{
				GameNetwork.BeginModuleEventAsServer(fromPeer);
				GameNetwork.WriteMessage(new ServerMessage("str_multiplayer_muted_message", true, false));
				GameNetwork.EndModuleEventAsServer();
				return true;
			}
			if (this._profanityChecker != null)
			{
				message = this._profanityChecker.CensorText(message);
			}
			if (!GameNetwork.IsDedicatedServer && fromPeer != GameNetwork.MyPeer && !this._mutedPlayers.Contains(fromPeer.VirtualPlayer.Id) && !PermaMuteList.IsPlayerMuted(fromPeer.VirtualPlayer.Id))
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				if (component == null)
				{
					return false;
				}
				bool flag;
				if (toTeamOnly)
				{
					if (component == null)
					{
						return false;
					}
					MissionPeer component2 = fromPeer.GetComponent<MissionPeer>();
					if (component2 == null)
					{
						return false;
					}
					flag = (component.Team == component2.Team);
				}
				else
				{
					flag = true;
				}
				if (flag)
				{
					this.OnPlayerMessageReceived(fromPeer, message, toTeamOnly);
				}
			}
			if (toTeamOnly)
			{
				ChatBox.ServerSendMessageToTeam(fromPeer, message, receiverList);
			}
			else
			{
				ChatBox.ServerSendMessageToEveryone(fromPeer, message, receiverList);
			}
			return true;
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000A9774 File Offset: 0x000A7974
		private static void ServerSendMessageToTeam(NetworkCommunicator networkPeer, string message, List<VirtualPlayer> receiverList)
		{
			if (!networkPeer.IsSynchronized)
			{
				ChatBox._queuedTeamMessages.Add(new ChatBox.QueuedMessageInfo(networkPeer, message, receiverList));
				return;
			}
			MissionPeer missionPeer = networkPeer.GetComponent<MissionPeer>();
			MissionPeer missionPeer2 = missionPeer;
			if (((missionPeer2 != null) ? missionPeer2.Team : null) != null)
			{
				using (IEnumerator<NetworkCommunicator> enumerator = (from x in GameNetwork.NetworkPeers
				where !x.IsServerPeer && x.IsSynchronized && x.GetComponent<MissionPeer>().Team == missionPeer.Team
				select x).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						NetworkCommunicator networkCommunicator = enumerator.Current;
						if (receiverList == null || receiverList.Contains(networkCommunicator.VirtualPlayer))
						{
							GameNetwork.BeginModuleEventAsServer(networkCommunicator);
							GameNetwork.WriteMessage(new NetworkMessages.FromServer.PlayerMessageTeam(networkPeer, message));
							GameNetwork.EndModuleEventAsServer();
						}
					}
					return;
				}
			}
			ChatBox.ServerSendMessageToEveryone(networkPeer, message, receiverList);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000A983C File Offset: 0x000A7A3C
		private static void ServerSendMessageToEveryone(NetworkCommunicator networkPeer, string message, List<VirtualPlayer> receiverList)
		{
			if (!networkPeer.IsSynchronized)
			{
				ChatBox._queuedEveryoneMessages.Add(new ChatBox.QueuedMessageInfo(networkPeer, message, receiverList));
				return;
			}
			foreach (NetworkCommunicator networkCommunicator in from x in GameNetwork.NetworkPeers
			where !x.IsServerPeer && x.IsSynchronized
			select x)
			{
				if (receiverList == null || receiverList.Contains(networkCommunicator.VirtualPlayer))
				{
					GameNetwork.BeginModuleEventAsServer(networkCommunicator);
					GameNetwork.WriteMessage(new NetworkMessages.FromServer.PlayerMessageAll(networkPeer, message));
					GameNetwork.EndModuleEventAsServer();
				}
			}
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000A98E8 File Offset: 0x000A7AE8
		public void ResetMuteList()
		{
			this._mutedPlayers.Clear();
		}

		// Token: 0x06002BE8 RID: 11240 RVA: 0x000A98F5 File Offset: 0x000A7AF5
		public static void AddWhisperMessage(string fromUserName, string messageBody)
		{
			ChatBox._chatBox.OnWhisperMessageReceived(fromUserName, messageBody);
		}

		// Token: 0x06002BE9 RID: 11241 RVA: 0x000A9903 File Offset: 0x000A7B03
		public static void AddErrorWhisperMessage(string toUserName)
		{
			ChatBox._chatBox.OnErrorWhisperMessageReceived(toUserName);
		}

		// Token: 0x06002BEA RID: 11242 RVA: 0x000A9910 File Offset: 0x000A7B10
		private void OnWhisperMessageReceived(string fromUserName, string messageBody)
		{
			if (this.WhisperMessageReceived != null)
			{
				this.WhisperMessageReceived(fromUserName, messageBody);
			}
		}

		// Token: 0x06002BEB RID: 11243 RVA: 0x000A9927 File Offset: 0x000A7B27
		private void OnErrorWhisperMessageReceived(string toUserName)
		{
			if (this.ErrorWhisperMessageReceived != null)
			{
				this.ErrorWhisperMessageReceived(toUserName);
			}
		}

		// Token: 0x06002BEC RID: 11244 RVA: 0x000A993D File Offset: 0x000A7B3D
		private void OnPlayerMessageReceived(NetworkCommunicator networkPeer, string message, bool toTeamOnly)
		{
			if (this.PlayerMessageReceived != null)
			{
				this.PlayerMessageReceived(networkPeer, message, toTeamOnly);
			}
		}

		// Token: 0x06002BED RID: 11245 RVA: 0x000A9955 File Offset: 0x000A7B55
		public void SetPlayerMuted(PlayerId playerID, bool isMuted)
		{
			if (isMuted)
			{
				this.OnPlayerMuted(playerID);
				return;
			}
			this.OnPlayerUnmuted(playerID);
		}

		// Token: 0x06002BEE RID: 11246 RVA: 0x000A9969 File Offset: 0x000A7B69
		public void SetPlayerMutedFromPlatform(PlayerId playerID, bool isMuted)
		{
			if (isMuted && !this._platformMutedPlayers.Contains(playerID))
			{
				this._platformMutedPlayers.Add(playerID);
				return;
			}
			if (!isMuted && this._platformMutedPlayers.Contains(playerID))
			{
				this._platformMutedPlayers.Remove(playerID);
			}
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000A99A7 File Offset: 0x000A7BA7
		private void OnPlayerMuted(PlayerId mutedPlayer)
		{
			if (!this._mutedPlayers.Contains(mutedPlayer))
			{
				this._mutedPlayers.Add(mutedPlayer);
				PlayerMutedDelegate onPlayerMuteChanged = this.OnPlayerMuteChanged;
				if (onPlayerMuteChanged == null)
				{
					return;
				}
				onPlayerMuteChanged(mutedPlayer, true);
			}
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000A99D5 File Offset: 0x000A7BD5
		private void OnPlayerUnmuted(PlayerId unmutedPlayer)
		{
			if (this._mutedPlayers.Contains(unmutedPlayer))
			{
				this._mutedPlayers.Remove(unmutedPlayer);
				PlayerMutedDelegate onPlayerMuteChanged = this.OnPlayerMuteChanged;
				if (onPlayerMuteChanged == null)
				{
					return;
				}
				onPlayerMuteChanged(unmutedPlayer, false);
			}
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000A9A04 File Offset: 0x000A7C04
		public bool IsPlayerMuted(PlayerId player)
		{
			return this.IsPlayerMutedFromGame(player) || this.IsPlayerMutedFromPlatform(player);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000A9A18 File Offset: 0x000A7C18
		public bool IsPlayerMutedFromPlatform(PlayerId player)
		{
			return this._platformMutedPlayers.Contains(player);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000A9A28 File Offset: 0x000A7C28
		public bool IsPlayerMutedFromGame(PlayerId player)
		{
			if (GameNetwork.IsDedicatedServer)
			{
				return this._mutedPlayers.Contains(player);
			}
			PlatformServices.Instance.CheckPrivilege(Privilege.Chat, false, delegate(bool result)
			{
				this.IsContentRestricted = !result;
			});
			return this._mutedPlayers.Contains(player) || PermaMuteList.IsPlayerMuted(player);
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000A9A78 File Offset: 0x000A7C78
		private void ShouldShowPlayersMessage(PlayerId player, Action<bool> result)
		{
			if (this.IsPlayerMuted(player) || !NetworkMain.GameClient.SupportedFeatures.SupportsFeatures(Features.TextChat))
			{
				result(false);
				return;
			}
			PlayerIdProvidedTypes providedType = player.ProvidedType;
			LobbyClient gameClient = NetworkMain.GameClient;
			PlayerIdProvidedTypes? playerIdProvidedTypes = (gameClient != null) ? new PlayerIdProvidedTypes?(gameClient.PlayerID.ProvidedType) : null;
			if (!(providedType == playerIdProvidedTypes.GetValueOrDefault() & playerIdProvidedTypes != null))
			{
				result(true);
				return;
			}
			PlatformServices.Instance.CheckPermissionWithUser(Permission.CommunicateUsingText, player, delegate(bool res)
			{
				result(res);
			});
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000A9B21 File Offset: 0x000A7D21
		public void SetChatFilterLists(string[] profanityList, string[] allowList)
		{
			this._profanityChecker = new ProfanityChecker(profanityList, allowList);
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000A9B30 File Offset: 0x000A7D30
		public void InitializeForMultiplayer()
		{
			PlatformServices.Instance.CheckPrivilege(Privilege.Chat, true, delegate(bool result)
			{
				this.IsContentRestricted = !result;
			});
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000A9B4A File Offset: 0x000A7D4A
		public void InitializeForSinglePlayer()
		{
			this.IsContentRestricted = false;
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000A9B53 File Offset: 0x000A7D53
		public void OnLogin()
		{
			PlatformServices.Instance.CheckPrivilege(Privilege.Chat, false, delegate(bool chatPrivilegeResult)
			{
				this.IsContentRestricted = !chatPrivilegeResult;
			});
		}

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06002BF9 RID: 11257 RVA: 0x000A9B70 File Offset: 0x000A7D70
		// (remove) Token: 0x06002BFA RID: 11258 RVA: 0x000A9BA8 File Offset: 0x000A7DA8
		public event PlayerMessageReceivedDelegate PlayerMessageReceived;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06002BFB RID: 11259 RVA: 0x000A9BE0 File Offset: 0x000A7DE0
		// (remove) Token: 0x06002BFC RID: 11260 RVA: 0x000A9C18 File Offset: 0x000A7E18
		public event WhisperMessageSentDelegate WhisperMessageSent;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06002BFD RID: 11261 RVA: 0x000A9C50 File Offset: 0x000A7E50
		// (remove) Token: 0x06002BFE RID: 11262 RVA: 0x000A9C88 File Offset: 0x000A7E88
		public event WhisperMessageReceivedDelegate WhisperMessageReceived;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06002BFF RID: 11263 RVA: 0x000A9CC0 File Offset: 0x000A7EC0
		// (remove) Token: 0x06002C00 RID: 11264 RVA: 0x000A9CF8 File Offset: 0x000A7EF8
		public event ErrorWhisperMessageReceivedDelegate ErrorWhisperMessageReceived;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06002C01 RID: 11265 RVA: 0x000A9D30 File Offset: 0x000A7F30
		// (remove) Token: 0x06002C02 RID: 11266 RVA: 0x000A9D68 File Offset: 0x000A7F68
		public event ServerMessageDelegate ServerMessage;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x06002C03 RID: 11267 RVA: 0x000A9DA0 File Offset: 0x000A7FA0
		// (remove) Token: 0x06002C04 RID: 11268 RVA: 0x000A9DD8 File Offset: 0x000A7FD8
		public event ServerAdminMessageDelegate ServerAdminMessage;

		// Token: 0x1400008C RID: 140
		// (add) Token: 0x06002C05 RID: 11269 RVA: 0x000A9E10 File Offset: 0x000A8010
		// (remove) Token: 0x06002C06 RID: 11270 RVA: 0x000A9E48 File Offset: 0x000A8048
		public event PlayerMutedDelegate OnPlayerMuteChanged;

		// Token: 0x06002C07 RID: 11271 RVA: 0x000A9E80 File Offset: 0x000A8080
		protected override void OnTick(float dt)
		{
			if (GameNetwork.IsServer && this._isNetworkInitialized)
			{
				for (int i = ChatBox._queuedTeamMessages.Count - 1; i >= 0; i--)
				{
					ChatBox.QueuedMessageInfo queuedMessageInfo = ChatBox._queuedTeamMessages[i];
					if (queuedMessageInfo.SourcePeer.IsSynchronized)
					{
						ChatBox.ServerSendMessageToTeam(queuedMessageInfo.SourcePeer, queuedMessageInfo.Message, queuedMessageInfo.ReceiverList);
						ChatBox._queuedTeamMessages.RemoveAt(i);
					}
					else if (queuedMessageInfo.IsExpired)
					{
						ChatBox._queuedTeamMessages.RemoveAt(i);
					}
				}
				for (int j = ChatBox._queuedEveryoneMessages.Count - 1; j >= 0; j--)
				{
					ChatBox.QueuedMessageInfo queuedMessageInfo2 = ChatBox._queuedEveryoneMessages[j];
					if (queuedMessageInfo2.SourcePeer.IsSynchronized)
					{
						ChatBox.ServerSendMessageToEveryone(queuedMessageInfo2.SourcePeer, queuedMessageInfo2.Message, queuedMessageInfo2.ReceiverList);
						ChatBox._queuedEveryoneMessages.RemoveAt(j);
					}
					else if (queuedMessageInfo2.IsExpired)
					{
						ChatBox._queuedEveryoneMessages.RemoveAt(j);
					}
				}
			}
		}

		// Token: 0x0400110D RID: 4365
		private static ChatBox _chatBox;

		// Token: 0x0400110F RID: 4367
		private bool _isNetworkInitialized;

		// Token: 0x04001110 RID: 4368
		public const string AdminMessageSoundEvent = "event:/ui/notification/alert";

		// Token: 0x04001111 RID: 4369
		private List<PlayerId> _mutedPlayers = new List<PlayerId>();

		// Token: 0x04001112 RID: 4370
		private List<PlayerId> _platformMutedPlayers = new List<PlayerId>();

		// Token: 0x04001113 RID: 4371
		private ProfanityChecker _profanityChecker;

		// Token: 0x04001114 RID: 4372
		private static List<ChatBox.QueuedMessageInfo> _queuedTeamMessages;

		// Token: 0x04001115 RID: 4373
		private static List<ChatBox.QueuedMessageInfo> _queuedEveryoneMessages;

		// Token: 0x04001116 RID: 4374
		public Action<NetworkCommunicator, string> OnMessageReceivedAtDedicatedServer;

		// Token: 0x020005DB RID: 1499
		private class QueuedMessageInfo
		{
			// Token: 0x17000A9C RID: 2716
			// (get) Token: 0x06003F1C RID: 16156 RVA: 0x000F8428 File Offset: 0x000F6628
			public bool IsExpired
			{
				get
				{
					return (DateTime.Now - this._creationTime).TotalSeconds >= 3.0;
				}
			}

			// Token: 0x06003F1D RID: 16157 RVA: 0x000F845B File Offset: 0x000F665B
			public QueuedMessageInfo(NetworkCommunicator sourcePeer, string message, List<VirtualPlayer> receiverList)
			{
				this.SourcePeer = sourcePeer;
				this.Message = message;
				this._creationTime = DateTime.Now;
				this.ReceiverList = receiverList;
			}

			// Token: 0x04001FC5 RID: 8133
			public readonly NetworkCommunicator SourcePeer;

			// Token: 0x04001FC6 RID: 8134
			public readonly string Message;

			// Token: 0x04001FC7 RID: 8135
			public readonly List<VirtualPlayer> ReceiverList;

			// Token: 0x04001FC8 RID: 8136
			private const float _timeOutDuration = 3f;

			// Token: 0x04001FC9 RID: 8137
			private DateTime _creationTime;
		}
	}
}

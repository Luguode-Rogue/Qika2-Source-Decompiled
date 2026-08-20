using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NetworkMessages.FromClient;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002F4 RID: 756
	public static class GameNetwork
	{
		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x000A72C9 File Offset: 0x000A54C9
		public static bool IsServer
		{
			get
			{
				return MBCommon.CurrentGameType == MBCommon.GameType.MultiServer || MBCommon.CurrentGameType == MBCommon.GameType.MultiClientServer;
			}
		}

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x06002B4E RID: 11086 RVA: 0x000A72DD File Offset: 0x000A54DD
		public static bool IsServerOrRecorder
		{
			get
			{
				return GameNetwork.IsServer || MBCommon.CurrentGameType == MBCommon.GameType.SingleRecord;
			}
		}

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x06002B4F RID: 11087 RVA: 0x000A72F0 File Offset: 0x000A54F0
		public static bool IsClient
		{
			get
			{
				return MBCommon.CurrentGameType == MBCommon.GameType.MultiClient;
			}
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06002B50 RID: 11088 RVA: 0x000A72FA File Offset: 0x000A54FA
		public static bool IsReplay
		{
			get
			{
				return MBCommon.CurrentGameType == MBCommon.GameType.SingleReplay;
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06002B51 RID: 11089 RVA: 0x000A7304 File Offset: 0x000A5504
		public static bool IsClientOrReplay
		{
			get
			{
				return GameNetwork.IsClient || GameNetwork.IsReplay;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002B52 RID: 11090 RVA: 0x000A7314 File Offset: 0x000A5514
		public static bool IsDedicatedServer
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002B53 RID: 11091 RVA: 0x000A7317 File Offset: 0x000A5517
		public static bool MultiplayerDisabled
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002B54 RID: 11092 RVA: 0x000A731A File Offset: 0x000A551A
		public static bool IsMultiplayer
		{
			get
			{
				return GameNetwork.IsServer || GameNetwork.IsClient;
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002B55 RID: 11093 RVA: 0x000A732A File Offset: 0x000A552A
		public static bool IsMultiplayerOrReplay
		{
			get
			{
				return GameNetwork.IsMultiplayer || GameNetwork.IsReplay;
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06002B56 RID: 11094 RVA: 0x000A733A File Offset: 0x000A553A
		public static bool IsSessionActive
		{
			get
			{
				return GameNetwork.IsServerOrRecorder || GameNetwork.IsClientOrReplay;
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x000A734A File Offset: 0x000A554A
		public static IEnumerable<NetworkCommunicator> NetworkPeersIncludingDisconnectedPeers
		{
			get
			{
				foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
				{
					yield return networkCommunicator;
				}
				List<NetworkCommunicator>.Enumerator enumerator = default(List<NetworkCommunicator>.Enumerator);
				int num;
				for (int i = 0; i < GameNetwork.DisconnectedNetworkPeers.Count; i = num + 1)
				{
					yield return GameNetwork.DisconnectedNetworkPeers[i];
					num = i;
				}
				yield break;
				yield break;
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06002B58 RID: 11096 RVA: 0x000A7353 File Offset: 0x000A5553
		// (set) Token: 0x06002B59 RID: 11097 RVA: 0x000A735A File Offset: 0x000A555A
		public static VirtualPlayer[] VirtualPlayers { get; private set; }

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x000A7362 File Offset: 0x000A5562
		// (set) Token: 0x06002B5B RID: 11099 RVA: 0x000A7369 File Offset: 0x000A5569
		public static List<NetworkCommunicator> NetworkPeers { get; private set; }

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x000A7371 File Offset: 0x000A5571
		// (set) Token: 0x06002B5D RID: 11101 RVA: 0x000A7378 File Offset: 0x000A5578
		public static List<NetworkCommunicator> DisconnectedNetworkPeers { get; private set; }

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06002B5E RID: 11102 RVA: 0x000A7380 File Offset: 0x000A5580
		public static int NetworkPeerCount
		{
			get
			{
				return GameNetwork.NetworkPeers.Count;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06002B5F RID: 11103 RVA: 0x000A738C File Offset: 0x000A558C
		public static bool NetworkPeersValid
		{
			get
			{
				return GameNetwork.NetworkPeers != null;
			}
		}

		// Token: 0x06002B60 RID: 11104 RVA: 0x000A7396 File Offset: 0x000A5596
		private static void AddNetworkPeer(NetworkCommunicator networkPeer)
		{
			GameNetwork.NetworkPeers.Add(networkPeer);
			Debug.Print("AddNetworkPeer: " + networkPeer.UserName, 0, Debug.DebugColor.White, 17179869184UL);
		}

		// Token: 0x06002B61 RID: 11105 RVA: 0x000A73C4 File Offset: 0x000A55C4
		private static void RemoveNetworkPeer(NetworkCommunicator networkPeer)
		{
			Debug.Print("RemoveNetworkPeer: " + networkPeer.UserName, 0, Debug.DebugColor.White, 17179869184UL);
			GameNetwork.NetworkPeers.Remove(networkPeer);
		}

		// Token: 0x06002B62 RID: 11106 RVA: 0x000A73F3 File Offset: 0x000A55F3
		private static void AddToDisconnectedPeers(NetworkCommunicator networkPeer)
		{
			Debug.Print("AddToDisconnectedPeers: " + networkPeer.UserName, 0, Debug.DebugColor.White, 17179869184UL);
			GameNetwork.DisconnectedNetworkPeers.Add(networkPeer);
		}

		// Token: 0x06002B63 RID: 11107 RVA: 0x000A7424 File Offset: 0x000A5624
		public static void ClearAllPeers()
		{
			if (GameNetwork.VirtualPlayers != null)
			{
				for (int i = 0; i < GameNetwork.VirtualPlayers.Length; i++)
				{
					GameNetwork.VirtualPlayers[i] = null;
				}
				GameNetwork.NetworkPeers.Clear();
				GameNetwork.DisconnectedNetworkPeers.Clear();
			}
		}

		// Token: 0x06002B64 RID: 11108 RVA: 0x000A7468 File Offset: 0x000A5668
		public static NetworkCommunicator FindNetworkPeer(int index)
		{
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
			{
				if (networkCommunicator.Index == index)
				{
					return networkCommunicator;
				}
			}
			return null;
		}

		// Token: 0x06002B65 RID: 11109 RVA: 0x000A74C4 File Offset: 0x000A56C4
		public static void Initialize(IGameNetworkHandler handler)
		{
			GameNetwork._handler = handler;
			GameNetwork.VirtualPlayers = new VirtualPlayer[1023];
			GameNetwork.NetworkPeers = new List<NetworkCommunicator>();
			GameNetwork.DisconnectedNetworkPeers = new List<NetworkCommunicator>();
			MBNetwork.Initialize(new NetworkCommunication());
			GameNetwork.NetworkComponents = new List<UdpNetworkComponent>();
			GameNetwork.NetworkHandlers = new List<IUdpNetworkHandler>();
			GameNetwork._handler.OnInitialize();
		}

		// Token: 0x06002B66 RID: 11110 RVA: 0x000A7524 File Offset: 0x000A5724
		internal static void Tick(float dt)
		{
			int i = 0;
			try
			{
				for (i = 0; i < GameNetwork.NetworkHandlers.Count; i++)
				{
					GameNetwork.NetworkHandlers[i].OnUdpNetworkHandlerTick(dt);
				}
			}
			catch (Exception ex)
			{
				if (GameNetwork.NetworkHandlers.Count > 0 && i < GameNetwork.NetworkHandlers.Count && GameNetwork.NetworkHandlers[i] != null)
				{
					string str = GameNetwork.NetworkHandlers[i].ToString();
					Debug.Print("Exception On Network Component: " + str, 0, Debug.DebugColor.White, 17592186044416UL);
				}
				Debug.Print(ex.StackTrace, 0, Debug.DebugColor.White, 17592186044416UL);
				Debug.Print(ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
			}
		}

		// Token: 0x06002B67 RID: 11111 RVA: 0x000A75F4 File Offset: 0x000A57F4
		private static void StartMultiplayer()
		{
			VirtualPlayer.Reset();
			GameNetwork._handler.OnStartMultiplayer();
		}

		// Token: 0x06002B68 RID: 11112 RVA: 0x000A7608 File Offset: 0x000A5808
		public static void EndMultiplayer()
		{
			GameNetwork._handler.OnEndMultiplayer();
			for (int i = GameNetwork.NetworkComponents.Count - 1; i >= 0; i--)
			{
				GameNetwork.DestroyComponent(GameNetwork.NetworkComponents[i]);
			}
			for (int j = GameNetwork.NetworkHandlers.Count - 1; j >= 0; j--)
			{
				GameNetwork.RemoveNetworkHandler(GameNetwork.NetworkHandlers[j]);
			}
			if (GameNetwork.IsServer)
			{
				GameNetwork.TerminateServerSide();
			}
			if (GameNetwork.IsClientOrReplay)
			{
				GameNetwork.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
			}
			if (GameNetwork.IsClient)
			{
				GameNetwork.TerminateClientSide();
			}
			Debug.Print("Clearing peers list with count " + GameNetwork.NetworkPeerCount, 0, Debug.DebugColor.White, 17592186044416UL);
			GameNetwork.ClearAllPeers();
			VirtualPlayer.Reset();
			GameNetwork.MyPeer = null;
			Debug.Print("NetworkManager::HandleMultiplayerEnd", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x000A76E0 File Offset: 0x000A58E0
		[MBCallback(null, false)]
		internal static void HandleRemovePlayer(MBNetworkPeer peer, bool isTimedOut)
		{
			DisconnectInfo disconnectInfo;
			if ((disconnectInfo = peer.NetworkPeer.PlayerConnectionInfo.GetParameter<DisconnectInfo>("DisconnectInfo")) == null)
			{
				(disconnectInfo = new DisconnectInfo()).Type = DisconnectType.QuitFromGame;
			}
			DisconnectInfo disconnectInfo2 = disconnectInfo;
			disconnectInfo2.Type = (isTimedOut ? DisconnectType.TimedOut : disconnectInfo2.Type);
			peer.NetworkPeer.PlayerConnectionInfo.AddParameter("DisconnectInfo", disconnectInfo2);
			GameNetwork.HandleRemovePlayerInternal(peer.NetworkPeer, peer.NetworkPeer.IsSynchronized && MultiplayerIntermissionVotingManager.Instance.CurrentVoteState == MultiplayerIntermissionState.Idle);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x000A7764 File Offset: 0x000A5964
		internal static void HandleRemovePlayerInternal(NetworkCommunicator networkPeer, bool isDisconnected)
		{
			if (GameNetwork.IsClient && networkPeer.IsMine)
			{
				GameNetwork.HandleDisconnect();
				return;
			}
			GameNetwork._handler.OnPlayerDisconnectedFromServer(networkPeer);
			if (GameNetwork.IsServer)
			{
				foreach (IUdpNetworkHandler udpNetworkHandler in GameNetwork.NetworkHandlers)
				{
					udpNetworkHandler.HandleEarlyPlayerDisconnect(networkPeer);
				}
				foreach (IUdpNetworkHandler udpNetworkHandler2 in GameNetwork.NetworkHandlers)
				{
					udpNetworkHandler2.HandlePlayerDisconnect(networkPeer);
				}
			}
			foreach (IUdpNetworkHandler udpNetworkHandler3 in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler3.OnPlayerDisconnectedFromServer(networkPeer);
			}
			GameNetwork.RemoveNetworkPeer(networkPeer);
			if (isDisconnected)
			{
				GameNetwork.AddToDisconnectedPeers(networkPeer);
			}
			GameNetwork.VirtualPlayers[networkPeer.VirtualPlayer.Index] = null;
			if (GameNetwork.IsServer)
			{
				foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
				{
					if (!networkCommunicator.IsServerPeer)
					{
						GameNetwork.BeginModuleEventAsServer(networkCommunicator);
						GameNetwork.WriteMessage(new DeletePlayer(networkPeer.Index, isDisconnected));
						GameNetwork.EndModuleEventAsServer();
					}
				}
			}
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x000A78E0 File Offset: 0x000A5AE0
		[MBCallback(null, false)]
		internal static void HandleDisconnect()
		{
			GameNetwork._handler.OnDisconnectedFromServer();
			foreach (IUdpNetworkHandler udpNetworkHandler in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler.OnDisconnectedFromServer();
			}
			GameNetwork.MyPeer = null;
		}

		// Token: 0x06002B6C RID: 11116 RVA: 0x000A7940 File Offset: 0x000A5B40
		public static void StartReplay()
		{
			GameNetwork._handler.OnStartReplay();
		}

		// Token: 0x06002B6D RID: 11117 RVA: 0x000A794C File Offset: 0x000A5B4C
		public static void EndReplay()
		{
			GameNetwork._handler.OnEndReplay();
		}

		// Token: 0x06002B6E RID: 11118 RVA: 0x000A7958 File Offset: 0x000A5B58
		public static void PreStartMultiplayerOnServer()
		{
			MBCommon.CurrentGameType = (GameNetwork.IsDedicatedServer ? MBCommon.GameType.MultiServer : MBCommon.GameType.MultiClientServer);
			GameNetwork.ClientPeerIndex = -1;
		}

		// Token: 0x06002B6F RID: 11119 RVA: 0x000A7970 File Offset: 0x000A5B70
		public static void StartMultiplayerOnServer(int port)
		{
			Debug.Print("StartMultiplayerOnServer", 0, Debug.DebugColor.White, 17592186044416UL);
			GameNetwork.PreStartMultiplayerOnServer();
			GameNetwork.InitializeServerSide(port);
			GameNetwork.StartMultiplayer();
		}

		// Token: 0x06002B70 RID: 11120 RVA: 0x000A7998 File Offset: 0x000A5B98
		[MBCallback(null, false)]
		internal static bool HandleNetworkPacketAsServer(MBNetworkPeer networkPeer)
		{
			return GameNetwork.HandleNetworkPacketAsServer(networkPeer.NetworkPeer);
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000A79A8 File Offset: 0x000A5BA8
		internal static bool HandleNetworkPacketAsServer(NetworkCommunicator networkPeer)
		{
			if (networkPeer == null)
			{
				Debug.Print("networkPeer == null", 0, Debug.DebugColor.White, 17592186044416UL);
				return false;
			}
			bool flag = true;
			try
			{
				int num = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.NetworkComponentEventTypeFromClientCompressionInfo, ref flag);
				if (flag)
				{
					if (num >= 0 && num < GameNetwork._gameNetworkMessageIdsFromClient.Count)
					{
						GameNetworkMessage gameNetworkMessage = Activator.CreateInstance(GameNetwork._gameNetworkMessageIdsFromClient[num]) as GameNetworkMessage;
						gameNetworkMessage.MessageId = num;
						flag = gameNetworkMessage.Read();
						if (flag)
						{
							bool flag2 = false;
							bool flag3 = true;
							List<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>> list;
							if (GameNetwork._fromClientBaseMessageHandlers.TryGetValue(num, out list))
							{
								foreach (GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage> clientMessageHandlerDelegate in list)
								{
									flag = (flag && clientMessageHandlerDelegate(networkPeer, gameNetworkMessage));
									if (!flag)
									{
										break;
									}
								}
								flag3 = false;
								flag2 = (list.Count != 0);
							}
							List<object> list2;
							if (GameNetwork._fromClientMessageHandlers.TryGetValue(num, out list2))
							{
								foreach (object obj in list2)
								{
									Delegate method = obj as Delegate;
									flag = (flag && (bool)method.DynamicInvokeWithLog(new object[]
									{
										networkPeer,
										gameNetworkMessage
									}));
									if (!flag)
									{
										break;
									}
								}
								flag3 = false;
								flag2 = (flag2 || list2.Count != 0);
							}
							if (flag3)
							{
								Debug.FailedAssert("Unknown network messageId " + gameNetworkMessage, "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\GameNetwork.cs", "HandleNetworkPacketAsServer", 760);
								flag = false;
							}
							else if (!flag2)
							{
								Debug.Print("Handler not found for network message " + gameNetworkMessage, 0, Debug.DebugColor.White, 17179869184UL);
							}
						}
					}
					else
					{
						Debug.Print("Handler not found for network message " + num.ToString(), 0, Debug.DebugColor.White, 17179869184UL);
					}
				}
			}
			catch (Exception ex)
			{
				Debug.Print("error " + ex.Message, 0, Debug.DebugColor.White, 17592186044416UL);
				return false;
			}
			return flag;
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000A7BE8 File Offset: 0x000A5DE8
		[MBCallback(null, false)]
		public static void HandleConsoleCommand(string command)
		{
			if (GameNetwork._handler != null)
			{
				GameNetwork._handler.OnHandleConsoleCommand(command);
			}
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000A7BFC File Offset: 0x000A5DFC
		private static void InitializeServerSide(int port)
		{
			MBAPI.IMBNetwork.InitializeServerSide(port);
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000A7C09 File Offset: 0x000A5E09
		private static void TerminateServerSide()
		{
			MBAPI.IMBNetwork.TerminateServerSide();
			if (!GameNetwork.IsDedicatedServer)
			{
				MBCommon.CurrentGameType = MBCommon.GameType.Single;
			}
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000A7C22 File Offset: 0x000A5E22
		private static void PrepareNewUdpSession(int peerIndex, int sessionKey)
		{
			MBAPI.IMBNetwork.PrepareNewUdpSession(peerIndex, sessionKey);
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000A7C30 File Offset: 0x000A5E30
		public static string GetActiveUdpSessionsIpAddress()
		{
			return MBAPI.IMBNetwork.GetActiveUdpSessionsIpAddress();
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000A7C3C File Offset: 0x000A5E3C
		public static ICommunicator AddNewPlayerOnServer(PlayerConnectionInfo playerConnectionInfo, bool serverPeer, bool isAdmin)
		{
			bool flag = playerConnectionInfo == null;
			int num = flag ? MBAPI.IMBNetwork.AddNewBotOnServer() : MBAPI.IMBNetwork.AddNewPlayerOnServer(serverPeer);
			Debug.Print(string.Concat(new object[]
			{
				"AddNewPlayerOnServer: ",
				playerConnectionInfo.Name,
				" index: ",
				num
			}), 0, Debug.DebugColor.White, 17179869184UL);
			if (num >= 0)
			{
				int sessionKey = 0;
				if (!serverPeer)
				{
					sessionKey = GameNetwork.GetSessionKeyForPlayer();
				}
				int num2 = -1;
				ICommunicator communicator = null;
				if (flag)
				{
					communicator = DummyCommunicator.CreateAsServer(num, "");
				}
				else
				{
					for (int i = 0; i < GameNetwork.DisconnectedNetworkPeers.Count; i++)
					{
						PlayerData parameter = playerConnectionInfo.GetParameter<PlayerData>("PlayerData");
						if (parameter != null && GameNetwork.DisconnectedNetworkPeers[i].VirtualPlayer.Id == parameter.PlayerId)
						{
							num2 = i;
							communicator = GameNetwork.DisconnectedNetworkPeers[i];
							NetworkCommunicator networkCommunicator = communicator as NetworkCommunicator;
							networkCommunicator.UpdateIndexForReconnectingPlayer(num);
							networkCommunicator.UpdateConnectionInfoForReconnect(playerConnectionInfo, isAdmin);
							MBAPI.IMBPeer.SetUserData(num, new MBNetworkPeer(networkCommunicator));
							Debug.Print("RemoveFromDisconnectedPeers: " + networkCommunicator.UserName, 0, Debug.DebugColor.White, 17179869184UL);
							GameNetwork.DisconnectedNetworkPeers.RemoveAt(i);
							break;
						}
					}
					if (communicator == null)
					{
						communicator = NetworkCommunicator.CreateAsServer(playerConnectionInfo, num, isAdmin);
					}
				}
				GameNetwork.VirtualPlayers[communicator.VirtualPlayer.Index] = communicator.VirtualPlayer;
				if (!flag)
				{
					NetworkCommunicator networkCommunicator2 = communicator as NetworkCommunicator;
					if (serverPeer && GameNetwork.IsServer)
					{
						GameNetwork.ClientPeerIndex = num;
						GameNetwork.MyPeer = networkCommunicator2;
					}
					networkCommunicator2.SessionKey = sessionKey;
					networkCommunicator2.SetServerPeer(serverPeer);
					GameNetwork.AddNetworkPeer(networkCommunicator2);
					playerConnectionInfo.NetworkPeer = networkCommunicator2;
					if (!serverPeer)
					{
						GameNetwork.PrepareNewUdpSession(num, sessionKey);
					}
					if (num2 < 0)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new CreatePlayer(networkCommunicator2.Index, playerConnectionInfo.Name, num2, false, false));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.AddToMissionRecord | GameNetwork.EventBroadcastFlags.DontSendToPeers, null);
					}
					foreach (NetworkCommunicator networkCommunicator3 in GameNetwork.NetworkPeers)
					{
						if (networkCommunicator3 != networkCommunicator2 && networkCommunicator3 != GameNetwork.MyPeer)
						{
							GameNetwork.BeginModuleEventAsServer(networkCommunicator3);
							GameNetwork.WriteMessage(new CreatePlayer(networkCommunicator2.Index, playerConnectionInfo.Name, num2, false, false));
							GameNetwork.EndModuleEventAsServer();
						}
						if (!serverPeer)
						{
							bool isReceiverPeer = networkCommunicator3 == networkCommunicator2;
							GameNetwork.BeginModuleEventAsServer(networkCommunicator2);
							GameNetwork.WriteMessage(new CreatePlayer(networkCommunicator3.Index, networkCommunicator3.UserName, -1, false, isReceiverPeer));
							GameNetwork.EndModuleEventAsServer();
						}
					}
					for (int j = 0; j < GameNetwork.DisconnectedNetworkPeers.Count; j++)
					{
						NetworkCommunicator networkCommunicator4 = GameNetwork.DisconnectedNetworkPeers[j];
						GameNetwork.BeginModuleEventAsServer(networkCommunicator2);
						GameNetwork.WriteMessage(new CreatePlayer(networkCommunicator4.Index, networkCommunicator4.UserName, j, true, false));
						GameNetwork.EndModuleEventAsServer();
					}
					foreach (IUdpNetworkHandler udpNetworkHandler in GameNetwork.NetworkHandlers)
					{
						udpNetworkHandler.HandleNewClientConnect(playerConnectionInfo);
					}
					GameNetwork._handler.OnPlayerConnectedToServer(networkCommunicator2);
				}
				return communicator;
			}
			return null;
		}

		// Token: 0x06002B78 RID: 11128 RVA: 0x000A7F84 File Offset: 0x000A6184
		public static GameNetwork.AddPlayersResult AddNewPlayersOnServer(PlayerConnectionInfo[] playerConnectionInfos, bool serverPeer)
		{
			bool flag = MBAPI.IMBNetwork.CanAddNewPlayersOnServer(playerConnectionInfos.Length);
			NetworkCommunicator[] array = new NetworkCommunicator[playerConnectionInfos.Length];
			if (flag)
			{
				for (int i = 0; i < array.Length; i++)
				{
					object parameter = playerConnectionInfos[i].GetParameter<object>("IsAdmin");
					bool isAdmin = parameter != null && (bool)parameter;
					ICommunicator communicator = GameNetwork.AddNewPlayerOnServer(playerConnectionInfos[i], serverPeer, isAdmin);
					array[i] = (communicator as NetworkCommunicator);
				}
			}
			return new GameNetwork.AddPlayersResult
			{
				NetworkPeers = array,
				Success = flag
			};
		}

		// Token: 0x06002B79 RID: 11129 RVA: 0x000A8008 File Offset: 0x000A6208
		public static void ClientFinishedLoading(NetworkCommunicator networkPeer)
		{
			foreach (IUdpNetworkHandler udpNetworkHandler in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler.HandleEarlyNewClientAfterLoadingFinished(networkPeer);
			}
			foreach (IUdpNetworkHandler udpNetworkHandler2 in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler2.HandleNewClientAfterLoadingFinished(networkPeer);
			}
			foreach (IUdpNetworkHandler udpNetworkHandler3 in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler3.HandleLateNewClientAfterLoadingFinished(networkPeer);
			}
			networkPeer.IsSynchronized = true;
			foreach (IUdpNetworkHandler udpNetworkHandler4 in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler4.HandleNewClientAfterSynchronized(networkPeer);
			}
			foreach (IUdpNetworkHandler udpNetworkHandler5 in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler5.HandleLateNewClientAfterSynchronized(networkPeer);
			}
		}

		// Token: 0x06002B7A RID: 11130 RVA: 0x000A815C File Offset: 0x000A635C
		public static void BeginModuleEventAsClient()
		{
			MBAPI.IMBNetwork.BeginModuleEventAsClient(true);
		}

		// Token: 0x06002B7B RID: 11131 RVA: 0x000A8169 File Offset: 0x000A6369
		public static void EndModuleEventAsClient()
		{
			MBAPI.IMBNetwork.EndModuleEventAsClient(true);
		}

		// Token: 0x06002B7C RID: 11132 RVA: 0x000A8176 File Offset: 0x000A6376
		public static void BeginModuleEventAsClientUnreliable()
		{
			MBAPI.IMBNetwork.BeginModuleEventAsClient(false);
		}

		// Token: 0x06002B7D RID: 11133 RVA: 0x000A8183 File Offset: 0x000A6383
		public static void EndModuleEventAsClientUnreliable()
		{
			MBAPI.IMBNetwork.EndModuleEventAsClient(false);
		}

		// Token: 0x06002B7E RID: 11134 RVA: 0x000A8190 File Offset: 0x000A6390
		public static void BeginModuleEventAsServer(NetworkCommunicator communicator)
		{
			GameNetwork.BeginModuleEventAsServer(communicator.VirtualPlayer);
		}

		// Token: 0x06002B7F RID: 11135 RVA: 0x000A819D File Offset: 0x000A639D
		public static void BeginModuleEventAsServerUnreliable(NetworkCommunicator communicator)
		{
			GameNetwork.BeginModuleEventAsServerUnreliable(communicator.VirtualPlayer);
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x000A81AA File Offset: 0x000A63AA
		public static void BeginModuleEventAsServer(VirtualPlayer peer)
		{
			MBAPI.IMBPeer.BeginModuleEvent(peer.Index, true);
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x000A81BD File Offset: 0x000A63BD
		public static void EndModuleEventAsServer()
		{
			MBAPI.IMBPeer.EndModuleEvent(true);
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x000A81CA File Offset: 0x000A63CA
		public static void BeginModuleEventAsServerUnreliable(VirtualPlayer peer)
		{
			MBAPI.IMBPeer.BeginModuleEvent(peer.Index, false);
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000A81DD File Offset: 0x000A63DD
		public static void EndModuleEventAsServerUnreliable()
		{
			MBAPI.IMBPeer.EndModuleEvent(false);
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000A81EA File Offset: 0x000A63EA
		public static void BeginBroadcastModuleEvent()
		{
			MBAPI.IMBNetwork.BeginBroadcastModuleEvent();
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000A81F8 File Offset: 0x000A63F8
		public static void EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags broadcastFlags, NetworkCommunicator targetPlayer = null)
		{
			int targetPlayer2 = (targetPlayer != null) ? targetPlayer.Index : -1;
			MBAPI.IMBNetwork.EndBroadcastModuleEvent((int)broadcastFlags, targetPlayer2, true);
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000A821F File Offset: 0x000A641F
		public static double ElapsedTimeSinceLastUdpPacketArrived()
		{
			return MBAPI.IMBNetwork.ElapsedTimeSinceLastUdpPacketArrived();
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000A822C File Offset: 0x000A642C
		public static void EndBroadcastModuleEventUnreliable(GameNetwork.EventBroadcastFlags broadcastFlags, NetworkCommunicator targetPlayer = null)
		{
			int targetPlayer2 = (targetPlayer != null) ? targetPlayer.Index : -1;
			MBAPI.IMBNetwork.EndBroadcastModuleEvent((int)broadcastFlags, targetPlayer2, false);
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000A8254 File Offset: 0x000A6454
		public static void UnSynchronizeEveryone()
		{
			Debug.Print("UnSynchronizeEveryone is called!", 0, Debug.DebugColor.White, 17179869184UL);
			foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
			{
				networkCommunicator.IsSynchronized = false;
			}
			foreach (IUdpNetworkHandler udpNetworkHandler in GameNetwork.NetworkHandlers)
			{
				udpNetworkHandler.OnEveryoneUnSynchronized();
			}
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000A82F8 File Offset: 0x000A64F8
		public static void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode mode)
		{
			GameNetwork.NetworkMessageHandlerRegisterer networkMessageHandlerRegisterer = new GameNetwork.NetworkMessageHandlerRegisterer(mode);
			networkMessageHandlerRegisterer.Register<CreatePlayer>(new GameNetworkMessage.ServerMessageHandlerDelegate<CreatePlayer>(GameNetwork.HandleServerEventCreatePlayer));
			networkMessageHandlerRegisterer.Register<DeletePlayer>(new GameNetworkMessage.ServerMessageHandlerDelegate<DeletePlayer>(GameNetwork.HandleServerEventDeletePlayer));
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x000A8323 File Offset: 0x000A6523
		public static void StartMultiplayerOnClient(string serverAddress, int port, int sessionKey, int playerIndex)
		{
			Debug.Print("StartMultiplayerOnClient", 0, Debug.DebugColor.White, 17592186044416UL);
			MBCommon.CurrentGameType = MBCommon.GameType.MultiClient;
			GameNetwork.ClientPeerIndex = playerIndex;
			GameNetwork.InitializeClientSide(serverAddress, port, sessionKey, playerIndex);
			GameNetwork.StartMultiplayer();
			GameNetwork.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x000A835C File Offset: 0x000A655C
		[MBCallback(null, false)]
		internal static bool HandleNetworkPacketAsClient()
		{
			if (!TWParallel.IsMainThread())
			{
				Debug.FailedAssert("Network messages should be handled from main thread", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Network\\GameNetwork.cs", "HandleNetworkPacketAsClient", 1204);
			}
			bool flag = true;
			int num = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.NetworkComponentEventTypeFromServerCompressionInfo, ref flag);
			if (flag && num >= 0 && num < GameNetwork._gameNetworkMessageIdsFromServer.Count)
			{
				GameNetworkMessage gameNetworkMessage = Activator.CreateInstance(GameNetwork._gameNetworkMessageIdsFromServer[num]) as GameNetworkMessage;
				gameNetworkMessage.MessageId = num;
				Debug.Print("Reading message: " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.White, 17179869184UL);
				flag = gameNetworkMessage.Read();
				if (flag)
				{
					if (!NetworkMain.GameClient.IsInGame && !GameNetwork.IsReplay && !NetworkMain.CommunityClient.IsInGame)
					{
						Debug.Print("ignoring post mission message: " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.White, 17179869184UL);
					}
					else
					{
						bool flag2 = false;
						bool flag3 = true;
						if ((gameNetworkMessage.GetLogFilter() & GameNetwork.MultiplayerLogging) != MultiplayerMessageFilter.None)
						{
							if (GameNetworkMessage.IsClientMissionOver)
							{
								Debug.Print("WARNING: Entering message processing while client mission is over", 0, Debug.DebugColor.White, 17592186044416UL);
							}
							Debug.Print("Processing message: " + gameNetworkMessage.GetType().Name + ": " + gameNetworkMessage.GetLogFormat(), 0, Debug.DebugColor.White, 17179869184UL);
						}
						List<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>> list;
						if (GameNetwork._fromServerBaseMessageHandlers.TryGetValue(num, out list))
						{
							foreach (GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage> serverMessageHandlerDelegate in list)
							{
								try
								{
									serverMessageHandlerDelegate(gameNetworkMessage);
								}
								catch
								{
									Debug.Print("Exception in handler of " + num.ToString(), 0, Debug.DebugColor.White, 17179869184UL);
									Debug.Print("Exception in handler of " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.Red, 17179869184UL);
								}
							}
							flag3 = false;
							flag2 = (list.Count != 0);
						}
						List<object> list2;
						if (GameNetwork._fromServerMessageHandlers.TryGetValue(num, out list2))
						{
							foreach (object obj in list2)
							{
								(obj as Delegate).DynamicInvokeWithLog(new object[]
								{
									gameNetworkMessage
								});
							}
							flag3 = false;
							flag2 = (flag2 || list2.Count != 0);
						}
						if (flag3)
						{
							Debug.Print("Invalid messageId " + num.ToString(), 0, Debug.DebugColor.White, 17179869184UL);
							Debug.Print("Invalid messageId " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.White, 17179869184UL);
						}
						else if (!flag2)
						{
							Debug.Print("No message handler found for " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.Red, 17179869184UL);
						}
					}
				}
				else
				{
					Debug.Print("Invalid message read for: " + gameNetworkMessage.GetType().Name, 0, Debug.DebugColor.White, 17179869184UL);
				}
			}
			else
			{
				Debug.Print("Invalid message id read: " + num, 0, Debug.DebugColor.White, 17179869184UL);
			}
			return flag;
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000A86A0 File Offset: 0x000A68A0
		private static int GetSessionKeyForPlayer()
		{
			return new Random(DateTime.Now.Millisecond).Next(1, 4001);
		}

		// Token: 0x06002B8D RID: 11149 RVA: 0x000A86CC File Offset: 0x000A68CC
		public static NetworkCommunicator HandleNewClientConnect(PlayerConnectionInfo playerConnectionInfo, bool isAdmin)
		{
			NetworkCommunicator networkCommunicator = GameNetwork.AddNewPlayerOnServer(playerConnectionInfo, false, isAdmin) as NetworkCommunicator;
			GameNetwork._handler.OnNewPlayerConnect(playerConnectionInfo, networkCommunicator);
			return networkCommunicator;
		}

		// Token: 0x06002B8E RID: 11150 RVA: 0x000A86F4 File Offset: 0x000A68F4
		public static GameNetwork.AddPlayersResult HandleNewClientsConnect(PlayerConnectionInfo[] playerConnectionInfos, bool isAdmin)
		{
			GameNetwork.AddPlayersResult addPlayersResult = GameNetwork.AddNewPlayersOnServer(playerConnectionInfos, isAdmin);
			if (addPlayersResult.Success)
			{
				for (int i = 0; i < playerConnectionInfos.Length; i++)
				{
					GameNetwork._handler.OnNewPlayerConnect(playerConnectionInfos[i], addPlayersResult.NetworkPeers[i]);
				}
			}
			return addPlayersResult;
		}

		// Token: 0x06002B8F RID: 11151 RVA: 0x000A8738 File Offset: 0x000A6938
		public static void AddNetworkPeerToDisconnectAsServer(NetworkCommunicator networkPeer)
		{
			Debug.Print("adding peer to disconnect index:" + networkPeer.Index, 0, Debug.DebugColor.White, 17179869184UL);
			GameNetwork.AddPeerToDisconnect(networkPeer);
			GameNetwork.BeginModuleEventAsServer(networkPeer);
			GameNetwork.WriteMessage(new DeletePlayer(networkPeer.Index, false));
			GameNetwork.EndModuleEventAsServer();
		}

		// Token: 0x06002B90 RID: 11152 RVA: 0x000A8790 File Offset: 0x000A6990
		private static void HandleServerEventCreatePlayer(CreatePlayer message)
		{
			int playerIndex = message.PlayerIndex;
			string playerName = message.PlayerName;
			bool isReceiverPeer = message.IsReceiverPeer;
			NetworkCommunicator networkCommunicator;
			if (isReceiverPeer || message.IsNonExistingDisconnectedPeer || message.DisconnectedPeerIndex < 0)
			{
				networkCommunicator = NetworkCommunicator.CreateAsClient(playerName, playerIndex);
			}
			else
			{
				networkCommunicator = GameNetwork.DisconnectedNetworkPeers[message.DisconnectedPeerIndex];
				networkCommunicator.UpdateIndexForReconnectingPlayer(message.PlayerIndex);
				Debug.Print("RemoveFromDisconnectedPeers: " + networkCommunicator.UserName, 0, Debug.DebugColor.White, 17179869184UL);
				GameNetwork.DisconnectedNetworkPeers.RemoveAt(message.DisconnectedPeerIndex);
			}
			if (isReceiverPeer)
			{
				GameNetwork.MyPeer = networkCommunicator;
			}
			if (message.IsNonExistingDisconnectedPeer)
			{
				GameNetwork.AddToDisconnectedPeers(networkCommunicator);
			}
			else
			{
				GameNetwork.VirtualPlayers[networkCommunicator.VirtualPlayer.Index] = networkCommunicator.VirtualPlayer;
				GameNetwork.AddNetworkPeer(networkCommunicator);
			}
			GameNetwork._handler.OnPlayerConnectedToServer(networkCommunicator);
		}

		// Token: 0x06002B91 RID: 11153 RVA: 0x000A8860 File Offset: 0x000A6A60
		private static void HandleServerEventDeletePlayer(DeletePlayer message)
		{
			NetworkCommunicator networkCommunicator = GameNetwork.NetworkPeers.FirstOrDefault((NetworkCommunicator networkPeer) => networkPeer.Index == message.PlayerIndex);
			if (networkCommunicator != null)
			{
				GameNetwork.HandleRemovePlayerInternal(networkCommunicator, message.AddToDisconnectList);
			}
		}

		// Token: 0x06002B92 RID: 11154 RVA: 0x000A88A5 File Offset: 0x000A6AA5
		public static void InitializeClientSide(string serverAddress, int port, int sessionKey, int playerIndex)
		{
			MBAPI.IMBNetwork.InitializeClientSide(serverAddress, port, sessionKey, playerIndex);
		}

		// Token: 0x06002B93 RID: 11155 RVA: 0x000A88B5 File Offset: 0x000A6AB5
		public static void TerminateClientSide()
		{
			MBAPI.IMBNetwork.TerminateClientSide();
			MBCommon.CurrentGameType = MBCommon.GameType.Single;
		}

		// Token: 0x06002B94 RID: 11156 RVA: 0x000A88C7 File Offset: 0x000A6AC7
		public static Type GetSynchedMissionObjectReadableRecordTypeFromIndex(int typeIndex)
		{
			return GameNetwork._synchedMissionObjectClassTypes[typeIndex];
		}

		// Token: 0x06002B95 RID: 11157 RVA: 0x000A88D4 File Offset: 0x000A6AD4
		public static int GetSynchedMissionObjectReadableRecordIndexFromType(Type type)
		{
			for (int i = 0; i < GameNetwork._synchedMissionObjectClassTypes.Count; i++)
			{
				Type element = GameNetwork._synchedMissionObjectClassTypes[i];
				DefineSynchedMissionObjectType customAttribute = element.GetCustomAttribute<DefineSynchedMissionObjectType>();
				DefineSynchedMissionObjectTypeForMod customAttribute2 = element.GetCustomAttribute<DefineSynchedMissionObjectTypeForMod>();
				Type right = ((customAttribute != null) ? customAttribute.Type : null) ?? ((customAttribute2 != null) ? customAttribute2.Type : null);
				Type type2 = type;
				while (type2 != null)
				{
					if (type2 == right)
					{
						return i;
					}
					type2 = type2.BaseType;
				}
			}
			return -1;
		}

		// Token: 0x06002B96 RID: 11158 RVA: 0x000A8950 File Offset: 0x000A6B50
		public static void DestroyComponent(UdpNetworkComponent udpNetworkComponent)
		{
			GameNetwork.RemoveNetworkHandler(udpNetworkComponent);
			GameNetwork.NetworkComponents.Remove(udpNetworkComponent);
		}

		// Token: 0x06002B97 RID: 11159 RVA: 0x000A8964 File Offset: 0x000A6B64
		public static T AddNetworkComponent<T>() where T : UdpNetworkComponent
		{
			T t = (T)((object)Activator.CreateInstance(typeof(T), new object[0]));
			GameNetwork.NetworkComponents.Add(t);
			GameNetwork.NetworkHandlers.Add(t);
			return t;
		}

		// Token: 0x06002B98 RID: 11160 RVA: 0x000A89AD File Offset: 0x000A6BAD
		public static void AddNetworkHandler(IUdpNetworkHandler handler)
		{
			GameNetwork.NetworkHandlers.Add(handler);
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x000A89BA File Offset: 0x000A6BBA
		public static void RemoveNetworkHandler(IUdpNetworkHandler handler)
		{
			handler.OnUdpNetworkHandlerClose();
			GameNetwork.NetworkHandlers.Remove(handler);
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x000A89D0 File Offset: 0x000A6BD0
		public static T GetNetworkComponent<T>() where T : UdpNetworkComponent
		{
			using (List<UdpNetworkComponent>.Enumerator enumerator = GameNetwork.NetworkComponents.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					T result;
					if ((result = (enumerator.Current as T)) != null)
					{
						return result;
					}
				}
			}
			return default(T);
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06002B9B RID: 11163 RVA: 0x000A8A3C File Offset: 0x000A6C3C
		// (set) Token: 0x06002B9C RID: 11164 RVA: 0x000A8A43 File Offset: 0x000A6C43
		public static List<UdpNetworkComponent> NetworkComponents { get; private set; }

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x000A8A4B File Offset: 0x000A6C4B
		// (set) Token: 0x06002B9E RID: 11166 RVA: 0x000A8A52 File Offset: 0x000A6C52
		public static List<IUdpNetworkHandler> NetworkHandlers { get; private set; }

		// Token: 0x06002B9F RID: 11167 RVA: 0x000A8A5C File Offset: 0x000A6C5C
		public static void WriteMessage(GameNetworkMessage message)
		{
			if ((message.GetLogFilter() & GameNetwork.MultiplayerLogging) != MultiplayerMessageFilter.None)
			{
				Debug.Print("Writing message: " + message.GetLogFormat(), 0, Debug.DebugColor.White, 17179869184UL);
			}
			Type type = message.GetType();
			message.MessageId = GameNetwork._gameNetworkMessageTypesAll[type];
			message.Write();
		}

		// Token: 0x06002BA0 RID: 11168 RVA: 0x000A8AB8 File Offset: 0x000A6CB8
		private static void AddServerMessageHandler<T>(GameNetworkMessage.ServerMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
		{
			int key = GameNetwork._gameNetworkMessageTypesFromServer[typeof(T)];
			GameNetwork._fromServerMessageHandlers[key].Add(handler);
		}

		// Token: 0x06002BA1 RID: 11169 RVA: 0x000A8AEC File Offset: 0x000A6CEC
		private static void AddServerBaseMessageHandler(GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage> handler, Type messageType)
		{
			int key = GameNetwork._gameNetworkMessageTypesFromServer[messageType];
			GameNetwork._fromServerBaseMessageHandlers[key].Add(handler);
		}

		// Token: 0x06002BA2 RID: 11170 RVA: 0x000A8B18 File Offset: 0x000A6D18
		private static void AddClientMessageHandler<T>(GameNetworkMessage.ClientMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
		{
			int key = GameNetwork._gameNetworkMessageTypesFromClient[typeof(T)];
			GameNetwork._fromClientMessageHandlers[key].Add(handler);
		}

		// Token: 0x06002BA3 RID: 11171 RVA: 0x000A8B4C File Offset: 0x000A6D4C
		private static void AddClientBaseMessageHandler(GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage> handler, Type messageType)
		{
			int key = GameNetwork._gameNetworkMessageTypesFromClient[messageType];
			GameNetwork._fromClientBaseMessageHandlers[key].Add(handler);
		}

		// Token: 0x06002BA4 RID: 11172 RVA: 0x000A8B78 File Offset: 0x000A6D78
		private static void RemoveServerMessageHandler<T>(GameNetworkMessage.ServerMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
		{
			int key = GameNetwork._gameNetworkMessageTypesFromServer[typeof(T)];
			GameNetwork._fromServerMessageHandlers[key].Remove(handler);
		}

		// Token: 0x06002BA5 RID: 11173 RVA: 0x000A8BAC File Offset: 0x000A6DAC
		private static void RemoveServerBaseMessageHandler(GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage> handler, Type messageType)
		{
			int key = GameNetwork._gameNetworkMessageTypesFromServer[messageType];
			GameNetwork._fromServerBaseMessageHandlers[key].Remove(handler);
		}

		// Token: 0x06002BA6 RID: 11174 RVA: 0x000A8BD8 File Offset: 0x000A6DD8
		private static void RemoveClientMessageHandler<T>(GameNetworkMessage.ClientMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
		{
			int key = GameNetwork._gameNetworkMessageTypesFromClient[typeof(T)];
			GameNetwork._fromClientMessageHandlers[key].Remove(handler);
		}

		// Token: 0x06002BA7 RID: 11175 RVA: 0x000A8C0C File Offset: 0x000A6E0C
		internal static void FindGameNetworkMessages()
		{
			Debug.Print("Searching Game NetworkMessages Methods", 0, Debug.DebugColor.White, 17179869184UL);
			GameNetwork._fromClientMessageHandlers = new Dictionary<int, List<object>>();
			GameNetwork._fromServerMessageHandlers = new Dictionary<int, List<object>>();
			GameNetwork._fromClientBaseMessageHandlers = new Dictionary<int, List<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>>>();
			GameNetwork._fromServerBaseMessageHandlers = new Dictionary<int, List<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>>>();
			GameNetwork._gameNetworkMessageTypesAll = new Dictionary<Type, int>();
			GameNetwork._gameNetworkMessageTypesFromClient = new Dictionary<Type, int>();
			GameNetwork._gameNetworkMessageTypesFromServer = new Dictionary<Type, int>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			List<Type> list = new List<Type>();
			List<Type> list2 = new List<Type>();
			foreach (Assembly assembly in assemblies)
			{
				if (GameNetwork.CheckAssemblyForNetworkMessage(assembly))
				{
					GameNetwork.CollectGameNetworkMessagesFromAssembly(assembly, list, list2);
				}
			}
			list.Sort((Type s1, Type s2) => s1.FullName.CompareTo(s2.FullName));
			list2.Sort((Type s1, Type s2) => s1.FullName.CompareTo(s2.FullName));
			GameNetwork._gameNetworkMessageIdsFromClient = new List<Type>(list.Count);
			for (int j = 0; j < list.Count; j++)
			{
				Type type = list[j];
				GameNetwork._gameNetworkMessageIdsFromClient.Add(type);
				GameNetwork._gameNetworkMessageTypesFromClient.Add(type, j);
				GameNetwork._gameNetworkMessageTypesAll.Add(type, j);
				GameNetwork._fromClientMessageHandlers.Add(j, new List<object>());
				GameNetwork._fromClientBaseMessageHandlers.Add(j, new List<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>>());
			}
			GameNetwork._gameNetworkMessageIdsFromServer = new List<Type>(list2.Count);
			for (int k = 0; k < list2.Count; k++)
			{
				Type type2 = list2[k];
				GameNetwork._gameNetworkMessageIdsFromServer.Add(type2);
				GameNetwork._gameNetworkMessageTypesFromServer.Add(type2, k);
				GameNetwork._gameNetworkMessageTypesAll.Add(type2, k);
				GameNetwork._fromServerMessageHandlers.Add(k, new List<object>());
				GameNetwork._fromServerBaseMessageHandlers.Add(k, new List<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>>());
			}
			CompressionBasic.NetworkComponentEventTypeFromClientCompressionInfo = new CompressionInfo.Integer(0, list.Count - 1, true);
			CompressionBasic.NetworkComponentEventTypeFromServerCompressionInfo = new CompressionInfo.Integer(0, list2.Count - 1, true);
			Debug.Print("Found " + list.Count + " Client Game Network Messages", 0, Debug.DebugColor.White, 17179869184UL);
			Debug.Print("Found " + list2.Count + " Server Game Network Messages", 0, Debug.DebugColor.White, 17179869184UL);
		}

		// Token: 0x06002BA8 RID: 11176 RVA: 0x000A8E6C File Offset: 0x000A706C
		internal static void FindSynchedMissionObjectTypes()
		{
			Debug.Print("Searching Game SynchedMissionObjects", 0, Debug.DebugColor.White, 17179869184UL);
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			GameNetwork._synchedMissionObjectClassTypes = new List<Type>();
			foreach (Assembly assembly in assemblies)
			{
				if (GameNetwork.CheckAssemblyForNetworkMessage(assembly))
				{
					GameNetwork.CollectSynchedMissionObjectTypesFromAssembly(assembly, GameNetwork._synchedMissionObjectClassTypes);
				}
			}
			GameNetwork._synchedMissionObjectClassTypes.Sort((Type s1, Type s2) => s1.FullName.CompareTo(s2.FullName));
		}

		// Token: 0x06002BA9 RID: 11177 RVA: 0x000A8EF4 File Offset: 0x000A70F4
		private static void RemoveClientBaseMessageHandler(GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage> handler, Type messageType)
		{
			int key = GameNetwork._gameNetworkMessageTypesFromClient[messageType];
			GameNetwork._fromClientBaseMessageHandlers[key].Remove(handler);
		}

		// Token: 0x06002BAA RID: 11178 RVA: 0x000A8F20 File Offset: 0x000A7120
		private static bool CheckAssemblyForNetworkMessage(Assembly assembly)
		{
			Assembly assembly2 = Assembly.GetAssembly(typeof(GameNetworkMessage));
			if (assembly == assembly2)
			{
				return true;
			}
			AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();
			for (int i = 0; i < referencedAssemblies.Length; i++)
			{
				if (referencedAssemblies[i].FullName == assembly2.FullName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002BAB RID: 11179 RVA: 0x000A8F75 File Offset: 0x000A7175
		public static void SetServerBandwidthLimitInMbps(double value)
		{
			MBAPI.IMBNetwork.SetServerBandwidthLimitInMbps(value);
		}

		// Token: 0x06002BAC RID: 11180 RVA: 0x000A8F82 File Offset: 0x000A7182
		public static void SetServerTickRate(double value)
		{
			MBAPI.IMBNetwork.SetServerTickRate(value);
		}

		// Token: 0x06002BAD RID: 11181 RVA: 0x000A8F8F File Offset: 0x000A718F
		public static void SetServerFrameRate(double value)
		{
			MBAPI.IMBNetwork.SetServerFrameRate(value);
		}

		// Token: 0x06002BAE RID: 11182 RVA: 0x000A8F9C File Offset: 0x000A719C
		public static void ResetDebugVariables()
		{
			MBAPI.IMBNetwork.ResetDebugVariables();
		}

		// Token: 0x06002BAF RID: 11183 RVA: 0x000A8FA8 File Offset: 0x000A71A8
		public static void PrintDebugStats()
		{
			MBAPI.IMBNetwork.PrintDebugStats();
		}

		// Token: 0x06002BB0 RID: 11184 RVA: 0x000A8FB4 File Offset: 0x000A71B4
		public static float GetAveragePacketLossRatio()
		{
			return MBAPI.IMBNetwork.GetAveragePacketLossRatio();
		}

		// Token: 0x06002BB1 RID: 11185 RVA: 0x000A8FC0 File Offset: 0x000A71C0
		public static void GetDebugUploadsInBits(ref GameNetwork.DebugNetworkPacketStatisticsStruct networkStatisticsStruct, ref GameNetwork.DebugNetworkPositionCompressionStatisticsStruct posStatisticsStruct)
		{
			MBAPI.IMBNetwork.GetDebugUploadsInBits(ref networkStatisticsStruct, ref posStatisticsStruct);
		}

		// Token: 0x06002BB2 RID: 11186 RVA: 0x000A8FCE File Offset: 0x000A71CE
		public static void PrintReplicationTableStatistics()
		{
			MBAPI.IMBNetwork.PrintReplicationTableStatistics();
		}

		// Token: 0x06002BB3 RID: 11187 RVA: 0x000A8FDA File Offset: 0x000A71DA
		public static void ClearReplicationTableStatistics()
		{
			MBAPI.IMBNetwork.ClearReplicationTableStatistics();
		}

		// Token: 0x06002BB4 RID: 11188 RVA: 0x000A8FE6 File Offset: 0x000A71E6
		public static void ResetDebugUploads()
		{
			MBAPI.IMBNetwork.ResetDebugUploads();
		}

		// Token: 0x06002BB5 RID: 11189 RVA: 0x000A8FF2 File Offset: 0x000A71F2
		public static void ResetMissionData()
		{
			MBAPI.IMBNetwork.ResetMissionData();
		}

		// Token: 0x06002BB6 RID: 11190 RVA: 0x000A8FFE File Offset: 0x000A71FE
		private static void AddPeerToDisconnect(NetworkCommunicator networkPeer)
		{
			MBAPI.IMBNetwork.AddPeerToDisconnect(networkPeer.Index);
		}

		// Token: 0x06002BB7 RID: 11191 RVA: 0x000A9010 File Offset: 0x000A7210
		public static void InitializeCompressionInfos()
		{
			CompressionBasic.ActionCodeCompressionInfo = new CompressionInfo.Integer(ActionIndexCache.act_none.Index, MBAnimation.GetNumActionCodes() - 1, true);
			CompressionBasic.AnimationIndexCompressionInfo = new CompressionInfo.Integer(0, MBAnimation.GetNumAnimations() - 1, true);
			CompressionBasic.CultureIndexCompressionInfo = new CompressionInfo.Integer(-1, MBObjectManager.Instance.GetObjectTypeList<BasicCultureObject>().Count - 1, true);
			CompressionBasic.SoundEventsCompressionInfo = new CompressionInfo.Integer(0, SoundEvent.GetTotalEventCount() - 1, true);
			CompressionMission.ActionSetCompressionInfo = new CompressionInfo.Integer(0, MBActionSet.GetNumberOfActionSets() - 1, true);
			CompressionMission.MonsterUsageSetCompressionInfo = new CompressionInfo.Integer(0, MBActionSet.GetNumberOfMonsterUsageSets() - 1, true);
		}

		// Token: 0x06002BB8 RID: 11192 RVA: 0x000A90A2 File Offset: 0x000A72A2
		[MBCallback(null, false)]
		internal static void SyncRelevantGameOptionsToServer()
		{
			SyncRelevantGameOptionsToServer syncRelevantGameOptionsToServer = new SyncRelevantGameOptionsToServer();
			syncRelevantGameOptionsToServer.InitializeOptions();
			GameNetwork.BeginModuleEventAsClient();
			GameNetwork.WriteMessage(syncRelevantGameOptionsToServer);
			GameNetwork.EndModuleEventAsClient();
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x000A90C0 File Offset: 0x000A72C0
		private static void CollectGameNetworkMessagesFromAssembly(Assembly assembly, List<Type> gameNetworkMessagesFromClient, List<Type> gameNetworkMessagesFromServer)
		{
			Type typeFromHandle = typeof(GameNetworkMessage);
			bool? flag = null;
			List<Type> typesSafe = assembly.GetTypesSafe(null);
			for (int i = 0; i < typesSafe.Count; i++)
			{
				Type type = typesSafe[i];
				if (typeFromHandle.IsAssignableFrom(type) && type != typeFromHandle && type.IsSealed && !(type.GetConstructor(Type.EmptyTypes) == null))
				{
					DefineGameNetworkMessageType customAttribute = type.GetCustomAttribute<DefineGameNetworkMessageType>();
					if (customAttribute != null)
					{
						if (flag == null || !flag.Value)
						{
							flag = new bool?(false);
							GameNetworkMessageSendType sendType = customAttribute.SendType;
							if (sendType != GameNetworkMessageSendType.FromClient)
							{
								if (sendType - GameNetworkMessageSendType.FromServer <= 1)
								{
									gameNetworkMessagesFromServer.Add(type);
								}
							}
							else
							{
								gameNetworkMessagesFromClient.Add(type);
							}
						}
					}
					else
					{
						DefineGameNetworkMessageTypeForMod customAttribute2 = type.GetCustomAttribute<DefineGameNetworkMessageTypeForMod>();
						if (customAttribute2 != null && (flag == null || flag.Value))
						{
							flag = new bool?(true);
							GameNetworkMessageSendType sendType2 = customAttribute2.SendType;
							if (sendType2 != GameNetworkMessageSendType.FromClient)
							{
								if (sendType2 - GameNetworkMessageSendType.FromServer <= 1)
								{
									gameNetworkMessagesFromServer.Add(type);
								}
							}
							else
							{
								gameNetworkMessagesFromClient.Add(type);
							}
						}
					}
				}
			}
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000A91F0 File Offset: 0x000A73F0
		private static void CollectSynchedMissionObjectTypesFromAssembly(Assembly assembly, List<Type> synchedMissionObjectClassTypes)
		{
			Type typeFromHandle = typeof(ISynchedMissionObjectReadableRecord);
			bool? flag = null;
			List<Type> typesSafe = assembly.GetTypesSafe(null);
			for (int i = 0; i < typesSafe.Count; i++)
			{
				Type type = typesSafe[i];
				if (typeFromHandle.IsAssignableFrom(type) && type != typeFromHandle)
				{
					if (type.GetCustomAttribute<DefineSynchedMissionObjectType>() != null)
					{
						if (flag == null || !flag.Value)
						{
							flag = new bool?(false);
							synchedMissionObjectClassTypes.Add(type);
						}
					}
					else if (type.GetCustomAttribute<DefineSynchedMissionObjectTypeForMod>() != null && (flag == null || flag.Value))
					{
						flag = new bool?(true);
						synchedMissionObjectClassTypes.Add(type);
					}
				}
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06002BBB RID: 11195 RVA: 0x000A92AD File Offset: 0x000A74AD
		// (set) Token: 0x06002BBC RID: 11196 RVA: 0x000A92B4 File Offset: 0x000A74B4
		public static NetworkCommunicator MyPeer { get; private set; }

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000A92BC File Offset: 0x000A74BC
		public static bool IsMyPeerReady
		{
			get
			{
				return GameNetwork.MyPeer != null && GameNetwork.MyPeer.IsSynchronized;
			}
		}

		// Token: 0x040010EA RID: 4330
		public const int MaxAutomatedBattleIndex = 10;

		// Token: 0x040010EB RID: 4331
		public const int MaxPlayerCount = 1023;

		// Token: 0x040010EC RID: 4332
		private static IGameNetworkHandler _handler;

		// Token: 0x040010F0 RID: 4336
		public static int ClientPeerIndex;

		// Token: 0x040010F1 RID: 4337
		private static MultiplayerMessageFilter MultiplayerLogging = (MultiplayerMessageFilter)(-1);

		// Token: 0x040010F4 RID: 4340
		private static Dictionary<Type, int> _gameNetworkMessageTypesAll;

		// Token: 0x040010F5 RID: 4341
		private static Dictionary<Type, int> _gameNetworkMessageTypesFromClient;

		// Token: 0x040010F6 RID: 4342
		private static List<Type> _gameNetworkMessageIdsFromClient;

		// Token: 0x040010F7 RID: 4343
		private static Dictionary<Type, int> _gameNetworkMessageTypesFromServer;

		// Token: 0x040010F8 RID: 4344
		private static List<Type> _gameNetworkMessageIdsFromServer;

		// Token: 0x040010F9 RID: 4345
		private static Dictionary<int, List<object>> _fromClientMessageHandlers;

		// Token: 0x040010FA RID: 4346
		private static Dictionary<int, List<object>> _fromServerMessageHandlers;

		// Token: 0x040010FB RID: 4347
		private static Dictionary<int, List<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>>> _fromClientBaseMessageHandlers;

		// Token: 0x040010FC RID: 4348
		private static Dictionary<int, List<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>>> _fromServerBaseMessageHandlers;

		// Token: 0x040010FD RID: 4349
		private static List<Type> _synchedMissionObjectClassTypes;

		// Token: 0x020005D2 RID: 1490
		public class NetworkMessageHandlerRegisterer
		{
			// Token: 0x06003F00 RID: 16128 RVA: 0x000F7D1A File Offset: 0x000F5F1A
			public NetworkMessageHandlerRegisterer(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode definitionMode)
			{
				this._registerMode = definitionMode;
			}

			// Token: 0x06003F01 RID: 16129 RVA: 0x000F7D29 File Offset: 0x000F5F29
			public void Register<T>(GameNetworkMessage.ServerMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
			{
				if (this._registerMode == GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add)
				{
					GameNetwork.AddServerMessageHandler<T>(handler);
					return;
				}
				GameNetwork.RemoveServerMessageHandler<T>(handler);
			}

			// Token: 0x06003F02 RID: 16130 RVA: 0x000F7D40 File Offset: 0x000F5F40
			public void RegisterBaseHandler<T>(GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage> handler) where T : GameNetworkMessage
			{
				if (this._registerMode == GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add)
				{
					GameNetwork.AddServerBaseMessageHandler(handler, typeof(T));
					return;
				}
				GameNetwork.RemoveServerBaseMessageHandler(handler, typeof(T));
			}

			// Token: 0x06003F03 RID: 16131 RVA: 0x000F7D6B File Offset: 0x000F5F6B
			public void Register<T>(GameNetworkMessage.ClientMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
			{
				if (this._registerMode == GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add)
				{
					GameNetwork.AddClientMessageHandler<T>(handler);
					return;
				}
				GameNetwork.RemoveClientMessageHandler<T>(handler);
			}

			// Token: 0x06003F04 RID: 16132 RVA: 0x000F7D82 File Offset: 0x000F5F82
			public void RegisterBaseHandler<T>(GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage> handler) where T : GameNetworkMessage
			{
				if (this._registerMode == GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add)
				{
					GameNetwork.AddClientBaseMessageHandler(handler, typeof(T));
					return;
				}
				GameNetwork.RemoveClientBaseMessageHandler(handler, typeof(T));
			}

			// Token: 0x04001F87 RID: 8071
			private readonly GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode _registerMode;

			// Token: 0x020006CA RID: 1738
			public enum RegisterMode
			{
				// Token: 0x0400238B RID: 9099
				Add,
				// Token: 0x0400238C RID: 9100
				Remove
			}
		}

		// Token: 0x020005D3 RID: 1491
		public class NetworkMessageHandlerRegistererContainer
		{
			// Token: 0x06003F05 RID: 16133 RVA: 0x000F7DAD File Offset: 0x000F5FAD
			public NetworkMessageHandlerRegistererContainer()
			{
				this._fromClientHandlers = new List<Delegate>();
				this._fromServerHandlers = new List<Delegate>();
				this._fromServerBaseHandlers = new List<Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type>>();
				this._fromClientBaseHandlers = new List<Tuple<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>, Type>>();
			}

			// Token: 0x06003F06 RID: 16134 RVA: 0x000F7DE1 File Offset: 0x000F5FE1
			public void RegisterBaseHandler<T>(GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage> handler) where T : GameNetworkMessage
			{
				this._fromServerBaseHandlers.Add(new Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type>(handler, typeof(T)));
			}

			// Token: 0x06003F07 RID: 16135 RVA: 0x000F7DFE File Offset: 0x000F5FFE
			public void Register<T>(GameNetworkMessage.ServerMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
			{
				this._fromServerHandlers.Add(handler);
			}

			// Token: 0x06003F08 RID: 16136 RVA: 0x000F7E0C File Offset: 0x000F600C
			public void RegisterBaseHandler<T>(GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage> handler)
			{
				this._fromClientBaseHandlers.Add(new Tuple<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>, Type>(handler, typeof(T)));
			}

			// Token: 0x06003F09 RID: 16137 RVA: 0x000F7E29 File Offset: 0x000F6029
			public void Register<T>(GameNetworkMessage.ClientMessageHandlerDelegate<T> handler) where T : GameNetworkMessage
			{
				this._fromClientHandlers.Add(handler);
			}

			// Token: 0x06003F0A RID: 16138 RVA: 0x000F7E38 File Offset: 0x000F6038
			public void RegisterMessages()
			{
				if (this._fromServerHandlers.Count > 0 || this._fromServerBaseHandlers.Count > 0)
				{
					foreach (Delegate @delegate in this._fromServerHandlers)
					{
						Type key = @delegate.GetType().GenericTypeArguments[0];
						int key2 = GameNetwork._gameNetworkMessageTypesFromServer[key];
						GameNetwork._fromServerMessageHandlers[key2].Add(@delegate);
					}
					using (List<Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type>>.Enumerator enumerator2 = this._fromServerBaseHandlers.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type> tuple = enumerator2.Current;
							int key3 = GameNetwork._gameNetworkMessageTypesFromServer[tuple.Item2];
							GameNetwork._fromServerBaseMessageHandlers[key3].Add(tuple.Item1);
						}
						return;
					}
				}
				foreach (Delegate delegate2 in this._fromClientHandlers)
				{
					Type key4 = delegate2.GetType().GenericTypeArguments[0];
					int key5 = GameNetwork._gameNetworkMessageTypesFromClient[key4];
					GameNetwork._fromClientMessageHandlers[key5].Add(delegate2);
				}
				foreach (Tuple<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>, Type> tuple2 in this._fromClientBaseHandlers)
				{
					int key6 = GameNetwork._gameNetworkMessageTypesFromClient[tuple2.Item2];
					GameNetwork._fromClientBaseMessageHandlers[key6].Add(tuple2.Item1);
				}
			}

			// Token: 0x06003F0B RID: 16139 RVA: 0x000F8010 File Offset: 0x000F6210
			public void UnregisterMessages()
			{
				if (this._fromServerHandlers.Count > 0 || this._fromServerBaseHandlers.Count > 0)
				{
					foreach (Delegate @delegate in this._fromServerHandlers)
					{
						Type key = @delegate.GetType().GenericTypeArguments[0];
						int key2 = GameNetwork._gameNetworkMessageTypesFromServer[key];
						GameNetwork._fromServerMessageHandlers[key2].Remove(@delegate);
					}
					using (List<Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type>>.Enumerator enumerator2 = this._fromServerBaseHandlers.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type> tuple = enumerator2.Current;
							int key3 = GameNetwork._gameNetworkMessageTypesFromServer[tuple.Item2];
							GameNetwork._fromServerBaseMessageHandlers[key3].Remove(tuple.Item1);
						}
						return;
					}
				}
				foreach (Delegate delegate2 in this._fromClientHandlers)
				{
					Type key4 = delegate2.GetType().GenericTypeArguments[0];
					int key5 = GameNetwork._gameNetworkMessageTypesFromClient[key4];
					GameNetwork._fromClientMessageHandlers[key5].Remove(delegate2);
				}
				foreach (Tuple<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>, Type> tuple2 in this._fromClientBaseHandlers)
				{
					int key6 = GameNetwork._gameNetworkMessageTypesFromClient[tuple2.Item2];
					GameNetwork._fromClientBaseMessageHandlers[key6].Remove(tuple2.Item1);
				}
			}

			// Token: 0x04001F88 RID: 8072
			private List<Delegate> _fromClientHandlers;

			// Token: 0x04001F89 RID: 8073
			private List<Delegate> _fromServerHandlers;

			// Token: 0x04001F8A RID: 8074
			private List<Tuple<GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>, Type>> _fromServerBaseHandlers;

			// Token: 0x04001F8B RID: 8075
			private List<Tuple<GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>, Type>> _fromClientBaseHandlers;
		}

		// Token: 0x020005D4 RID: 1492
		[Flags]
		public enum EventBroadcastFlags
		{
			// Token: 0x04001F8D RID: 8077
			None = 0,
			// Token: 0x04001F8E RID: 8078
			ExcludeTargetPlayer = 1,
			// Token: 0x04001F8F RID: 8079
			ExcludeNoBloodStainsOption = 2,
			// Token: 0x04001F90 RID: 8080
			ExcludeNoParticlesOption = 4,
			// Token: 0x04001F91 RID: 8081
			ExcludeNoSoundOption = 8,
			// Token: 0x04001F92 RID: 8082
			AddToMissionRecord = 16,
			// Token: 0x04001F93 RID: 8083
			IncludeUnsynchronizedClients = 32,
			// Token: 0x04001F94 RID: 8084
			ExcludeOtherTeamPlayers = 64,
			// Token: 0x04001F95 RID: 8085
			ExcludePeerTeamPlayers = 128,
			// Token: 0x04001F96 RID: 8086
			DontSendToPeers = 256
		}

		// Token: 0x020005D5 RID: 1493
		[EngineStruct("Debug_network_position_compression_statistics_struct", false, null)]
		public struct DebugNetworkPositionCompressionStatisticsStruct
		{
			// Token: 0x04001F97 RID: 8087
			public int totalPositionUpload;

			// Token: 0x04001F98 RID: 8088
			public int totalPositionPrecisionBitCount;

			// Token: 0x04001F99 RID: 8089
			public int totalPositionCoarseBitCountX;

			// Token: 0x04001F9A RID: 8090
			public int totalPositionCoarseBitCountY;

			// Token: 0x04001F9B RID: 8091
			public int totalPositionCoarseBitCountZ;
		}

		// Token: 0x020005D6 RID: 1494
		[EngineStruct("Debug_network_packet_statistics_struct", false, null)]
		public struct DebugNetworkPacketStatisticsStruct
		{
			// Token: 0x04001F9C RID: 8092
			public int TotalPackets;

			// Token: 0x04001F9D RID: 8093
			public int TotalUpload;

			// Token: 0x04001F9E RID: 8094
			public int TotalConstantsUpload;

			// Token: 0x04001F9F RID: 8095
			public int TotalReliableEventUpload;

			// Token: 0x04001FA0 RID: 8096
			public int TotalReplicationUpload;

			// Token: 0x04001FA1 RID: 8097
			public int TotalUnreliableEventUpload;

			// Token: 0x04001FA2 RID: 8098
			public int TotalReplicationTableAdderCount;

			// Token: 0x04001FA3 RID: 8099
			public int TotalReplicationTableAdderBitCount;

			// Token: 0x04001FA4 RID: 8100
			public int TotalReplicationTableAdder;

			// Token: 0x04001FA5 RID: 8101
			public double TotalCellPriority;

			// Token: 0x04001FA6 RID: 8102
			public double TotalCellAgentPriority;

			// Token: 0x04001FA7 RID: 8103
			public double TotalCellCellPriority;

			// Token: 0x04001FA8 RID: 8104
			public int TotalCellPriorityChecks;

			// Token: 0x04001FA9 RID: 8105
			public int TotalSentCellCount;

			// Token: 0x04001FAA RID: 8106
			public int TotalNotSentCellCount;

			// Token: 0x04001FAB RID: 8107
			public int TotalReplicationWriteCount;

			// Token: 0x04001FAC RID: 8108
			public int CurMaxPacketSizeInBytes;

			// Token: 0x04001FAD RID: 8109
			public double AveragePingTime;

			// Token: 0x04001FAE RID: 8110
			public double AverageDtToSendPacket;

			// Token: 0x04001FAF RID: 8111
			public double TimeOutPeriod;

			// Token: 0x04001FB0 RID: 8112
			public double PacingRate;

			// Token: 0x04001FB1 RID: 8113
			public double DeliveryRate;

			// Token: 0x04001FB2 RID: 8114
			public double RoundTripTime;

			// Token: 0x04001FB3 RID: 8115
			public int InflightBitCount;

			// Token: 0x04001FB4 RID: 8116
			public int IsCongested;

			// Token: 0x04001FB5 RID: 8117
			public int ProbeBwPhaseIndex;

			// Token: 0x04001FB6 RID: 8118
			public double LostPercent;

			// Token: 0x04001FB7 RID: 8119
			public int LostCount;

			// Token: 0x04001FB8 RID: 8120
			public int TotalCountOnLostCheck;
		}

		// Token: 0x020005D7 RID: 1495
		public struct AddPlayersResult
		{
			// Token: 0x04001FB9 RID: 8121
			public bool Success;

			// Token: 0x04001FBA RID: 8122
			public NetworkCommunicator[] NetworkPeers;
		}
	}
}

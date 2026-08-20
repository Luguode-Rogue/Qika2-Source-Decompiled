using System;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000320 RID: 800
	public sealed class NetworkCommunicator : ICommunicator
	{
		// Token: 0x14000097 RID: 151
		// (add) Token: 0x06002DA9 RID: 11689 RVA: 0x000B1A88 File Offset: 0x000AFC88
		// (remove) Token: 0x06002DAA RID: 11690 RVA: 0x000B1ABC File Offset: 0x000AFCBC
		public static event Action<PeerComponent> OnPeerComponentAdded;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x06002DAB RID: 11691 RVA: 0x000B1AF0 File Offset: 0x000AFCF0
		// (remove) Token: 0x06002DAC RID: 11692 RVA: 0x000B1B24 File Offset: 0x000AFD24
		public static event Action<NetworkCommunicator> OnPeerSynchronized;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x06002DAD RID: 11693 RVA: 0x000B1B58 File Offset: 0x000AFD58
		// (remove) Token: 0x06002DAE RID: 11694 RVA: 0x000B1B8C File Offset: 0x000AFD8C
		public static event Action<NetworkCommunicator> OnPeerAveragePingUpdated;

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06002DAF RID: 11695 RVA: 0x000B1BBF File Offset: 0x000AFDBF
		public VirtualPlayer VirtualPlayer { get; }

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06002DB0 RID: 11696 RVA: 0x000B1BC7 File Offset: 0x000AFDC7
		// (set) Token: 0x06002DB1 RID: 11697 RVA: 0x000B1BCF File Offset: 0x000AFDCF
		public PlayerConnectionInfo PlayerConnectionInfo { get; private set; }

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002DB2 RID: 11698 RVA: 0x000B1BD8 File Offset: 0x000AFDD8
		// (set) Token: 0x06002DB3 RID: 11699 RVA: 0x000B1BE0 File Offset: 0x000AFDE0
		public bool QuitFromMission { get; set; }

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002DB4 RID: 11700 RVA: 0x000B1BE9 File Offset: 0x000AFDE9
		// (set) Token: 0x06002DB5 RID: 11701 RVA: 0x000B1BF1 File Offset: 0x000AFDF1
		public int SessionKey { get; internal set; }

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002DB6 RID: 11702 RVA: 0x000B1BFA File Offset: 0x000AFDFA
		// (set) Token: 0x06002DB7 RID: 11703 RVA: 0x000B1C02 File Offset: 0x000AFE02
		public bool JustReconnecting { get; private set; }

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002DB8 RID: 11704 RVA: 0x000B1C0B File Offset: 0x000AFE0B
		// (set) Token: 0x06002DB9 RID: 11705 RVA: 0x000B1C13 File Offset: 0x000AFE13
		public double AveragePingInMilliseconds
		{
			get
			{
				return this._averagePingInMilliseconds;
			}
			private set
			{
				if (value != this._averagePingInMilliseconds)
				{
					this._averagePingInMilliseconds = value;
					Action<NetworkCommunicator> onPeerAveragePingUpdated = NetworkCommunicator.OnPeerAveragePingUpdated;
					if (onPeerAveragePingUpdated == null)
					{
						return;
					}
					onPeerAveragePingUpdated(this);
				}
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002DBA RID: 11706 RVA: 0x000B1C35 File Offset: 0x000AFE35
		// (set) Token: 0x06002DBB RID: 11707 RVA: 0x000B1C3D File Offset: 0x000AFE3D
		public double AverageLossPercent
		{
			get
			{
				return this._averageLossPercent;
			}
			private set
			{
				if (value != this._averageLossPercent)
				{
					this._averageLossPercent = value;
				}
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002DBC RID: 11708 RVA: 0x000B1C4F File Offset: 0x000AFE4F
		public bool IsMine
		{
			get
			{
				return GameNetwork.MyPeer == this;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002DBD RID: 11709 RVA: 0x000B1C59 File Offset: 0x000AFE59
		// (set) Token: 0x06002DBE RID: 11710 RVA: 0x000B1C61 File Offset: 0x000AFE61
		public bool IsAdmin { get; private set; }

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002DBF RID: 11711 RVA: 0x000B1C6A File Offset: 0x000AFE6A
		public int Index
		{
			get
			{
				return this.VirtualPlayer.Index;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06002DC0 RID: 11712 RVA: 0x000B1C77 File Offset: 0x000AFE77
		public string UserName
		{
			get
			{
				return this.VirtualPlayer.UserName;
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06002DC1 RID: 11713 RVA: 0x000B1C84 File Offset: 0x000AFE84
		// (set) Token: 0x06002DC2 RID: 11714 RVA: 0x000B1C8C File Offset: 0x000AFE8C
		public Agent ControlledAgent
		{
			get
			{
				return this._controlledAgent;
			}
			set
			{
				this._controlledAgent = value;
				if (GameNetwork.IsServer)
				{
					Mission mission = (value != null) ? value.Mission : null;
					UIntPtr missionPointer = (mission != null) ? mission.Pointer : UIntPtr.Zero;
					int agentIndex = (value == null) ? -1 : value.Index;
					MBAPI.IMBPeer.SetControlledAgent(this.Index, missionPointer, agentIndex);
				}
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x06002DC3 RID: 11715 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
		// (set) Token: 0x06002DC4 RID: 11716 RVA: 0x000B1CEC File Offset: 0x000AFEEC
		public bool IsMuted { get; set; }

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06002DC5 RID: 11717 RVA: 0x000B1CF5 File Offset: 0x000AFEF5
		// (set) Token: 0x06002DC6 RID: 11718 RVA: 0x000B1CFD File Offset: 0x000AFEFD
		public int ForcedAvatarIndex { get; set; } = -1;

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06002DC7 RID: 11719 RVA: 0x000B1D06 File Offset: 0x000AFF06
		public bool IsNetworkActive
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06002DC8 RID: 11720 RVA: 0x000B1D09 File Offset: 0x000AFF09
		public bool IsConnectionActive
		{
			get
			{
				return GameNetwork.VirtualPlayers[this.Index] == this.VirtualPlayer && MBAPI.IMBPeer.IsActive(this.Index);
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06002DC9 RID: 11721 RVA: 0x000B1D31 File Offset: 0x000AFF31
		// (set) Token: 0x06002DCA RID: 11722 RVA: 0x000B1D68 File Offset: 0x000AFF68
		public bool IsSynchronized
		{
			get
			{
				if (GameNetwork.IsServer)
				{
					return GameNetwork.VirtualPlayers[this.Index] == this.VirtualPlayer && MBAPI.IMBPeer.GetIsSynchronized(this.Index);
				}
				return this._isSynchronized;
			}
			set
			{
				if (value != this._isSynchronized || this.JustReconnecting)
				{
					if (GameNetwork.IsServer)
					{
						MBAPI.IMBPeer.SetIsSynchronized(this.Index, value);
					}
					this._isSynchronized = value;
					if (this._isSynchronized)
					{
						this.JustReconnecting = false;
						Action<NetworkCommunicator> onPeerSynchronized = NetworkCommunicator.OnPeerSynchronized;
						if (onPeerSynchronized != null)
						{
							onPeerSynchronized(this);
						}
					}
					if (GameNetwork.IsServer && !this.IsServerPeer)
					{
						GameNetwork.BeginBroadcastModuleEvent();
						GameNetwork.WriteMessage(new SynchronizingDone(this, value));
						GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeTargetPlayer, this);
						GameNetwork.BeginModuleEventAsServer(this);
						GameNetwork.WriteMessage(new SynchronizingDone(this, value));
						GameNetwork.EndModuleEventAsServer();
						if (value)
						{
							MBDebug.Print("Server: " + this.UserName + " is now synchronized.", 0, Debug.DebugColor.White, 17179869184UL);
							return;
						}
						MBDebug.Print("Server: " + this.UserName + " is not synchronized.", 0, Debug.DebugColor.White, 17179869184UL);
					}
				}
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06002DCB RID: 11723 RVA: 0x000B1E59 File Offset: 0x000B0059
		public bool IsServerPeer
		{
			get
			{
				return this._isServerPeer;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06002DCC RID: 11724 RVA: 0x000B1E61 File Offset: 0x000B0061
		// (set) Token: 0x06002DCD RID: 11725 RVA: 0x000B1E69 File Offset: 0x000B0069
		public ServerPerformanceState ServerPerformanceProblemState
		{
			get
			{
				return this._serverPerformanceProblemState;
			}
			private set
			{
				if (value != this._serverPerformanceProblemState)
				{
					this._serverPerformanceProblemState = value;
				}
			}
		}

		// Token: 0x06002DCE RID: 11726 RVA: 0x000B1E7B File Offset: 0x000B007B
		private NetworkCommunicator(int index, string name, PlayerId playerID)
		{
			this.VirtualPlayer = new VirtualPlayer(index, name, playerID, this);
		}

		// Token: 0x06002DCF RID: 11727 RVA: 0x000B1E9C File Offset: 0x000B009C
		internal static NetworkCommunicator CreateAsServer(PlayerConnectionInfo playerConnectionInfo, int index, bool isAdmin)
		{
			NetworkCommunicator networkCommunicator = new NetworkCommunicator(index, playerConnectionInfo.Name, playerConnectionInfo.PlayerID);
			networkCommunicator.PlayerConnectionInfo = playerConnectionInfo;
			networkCommunicator.IsAdmin = isAdmin;
			MBNetworkPeer data = new MBNetworkPeer(networkCommunicator);
			MBAPI.IMBPeer.SetUserData(index, data);
			return networkCommunicator;
		}

		// Token: 0x06002DD0 RID: 11728 RVA: 0x000B1EDC File Offset: 0x000B00DC
		internal static NetworkCommunicator CreateAsClient(string name, int index)
		{
			return new NetworkCommunicator(index, name, PlayerId.Empty);
		}

		// Token: 0x06002DD1 RID: 11729 RVA: 0x000B1EEC File Offset: 0x000B00EC
		void ICommunicator.OnAddComponent(PeerComponent component)
		{
			if (GameNetwork.IsServer)
			{
				if (!this.IsServerPeer)
				{
					GameNetwork.BeginModuleEventAsServer(this);
					GameNetwork.WriteMessage(new AddPeerComponent(this, component.TypeId));
					GameNetwork.EndModuleEventAsServer();
				}
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new AddPeerComponent(this, component.TypeId));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeTargetPlayer | GameNetwork.EventBroadcastFlags.AddToMissionRecord, this);
			}
			Action<PeerComponent> onPeerComponentAdded = NetworkCommunicator.OnPeerComponentAdded;
			if (onPeerComponentAdded == null)
			{
				return;
			}
			onPeerComponentAdded(component);
		}

		// Token: 0x06002DD2 RID: 11730 RVA: 0x000B1F54 File Offset: 0x000B0154
		void ICommunicator.OnRemoveComponent(PeerComponent component)
		{
			if (GameNetwork.IsServer)
			{
				if (!this.IsServerPeer && (this.IsSynchronized || !this.JustReconnecting))
				{
					GameNetwork.BeginModuleEventAsServer(this);
					GameNetwork.WriteMessage(new RemovePeerComponent(this, component.TypeId));
					GameNetwork.EndModuleEventAsServer();
				}
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new RemovePeerComponent(this, component.TypeId));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.ExcludeTargetPlayer | GameNetwork.EventBroadcastFlags.AddToMissionRecord, this);
			}
		}

		// Token: 0x06002DD3 RID: 11731 RVA: 0x000B1FBA File Offset: 0x000B01BA
		void ICommunicator.OnSynchronizeComponentTo(VirtualPlayer peer, PeerComponent component)
		{
			GameNetwork.BeginModuleEventAsServer(peer);
			GameNetwork.WriteMessage(new AddPeerComponent(this, component.TypeId));
			GameNetwork.EndModuleEventAsServer();
		}

		// Token: 0x06002DD4 RID: 11732 RVA: 0x000B1FD8 File Offset: 0x000B01D8
		internal void SetServerPeer(bool serverPeer)
		{
			this._isServerPeer = serverPeer;
		}

		// Token: 0x06002DD5 RID: 11733 RVA: 0x000B1FE1 File Offset: 0x000B01E1
		internal double RefreshAndGetAveragePingInMilliseconds()
		{
			this.AveragePingInMilliseconds = MBAPI.IMBPeer.GetAveragePingInMilliseconds(this.Index);
			return this.AveragePingInMilliseconds;
		}

		// Token: 0x06002DD6 RID: 11734 RVA: 0x000B1FFF File Offset: 0x000B01FF
		internal void SetAveragePingInMillisecondsAsClient(double pingValue)
		{
			this.AveragePingInMilliseconds = pingValue;
			Agent controlledAgent = this.ControlledAgent;
			if (controlledAgent == null)
			{
				return;
			}
			controlledAgent.SetAveragePingInMilliseconds(this.AveragePingInMilliseconds);
		}

		// Token: 0x06002DD7 RID: 11735 RVA: 0x000B201E File Offset: 0x000B021E
		internal double RefreshAndGetAverageLossPercent()
		{
			this.AverageLossPercent = MBAPI.IMBPeer.GetAverageLossPercent(this.Index);
			return this.AverageLossPercent;
		}

		// Token: 0x06002DD8 RID: 11736 RVA: 0x000B203C File Offset: 0x000B023C
		internal void SetAverageLossPercentAsClient(double lossValue)
		{
			this.AverageLossPercent = lossValue;
		}

		// Token: 0x06002DD9 RID: 11737 RVA: 0x000B2045 File Offset: 0x000B0245
		internal void SetServerPerformanceProblemStateAsClient(ServerPerformanceState serverPerformanceProblemState)
		{
			this.ServerPerformanceProblemState = serverPerformanceProblemState;
		}

		// Token: 0x06002DDA RID: 11738 RVA: 0x000B204E File Offset: 0x000B024E
		public void SetRelevantGameOptions(bool sendMeBloodEvents, bool sendMeSoundEvents)
		{
			MBAPI.IMBPeer.SetRelevantGameOptions(this.Index, sendMeBloodEvents, sendMeSoundEvents);
		}

		// Token: 0x06002DDB RID: 11739 RVA: 0x000B2062 File Offset: 0x000B0262
		public uint GetHost()
		{
			return MBAPI.IMBPeer.GetHost(this.Index);
		}

		// Token: 0x06002DDC RID: 11740 RVA: 0x000B2074 File Offset: 0x000B0274
		public uint GetReversedHost()
		{
			return MBAPI.IMBPeer.GetReversedHost(this.Index);
		}

		// Token: 0x06002DDD RID: 11741 RVA: 0x000B2086 File Offset: 0x000B0286
		public ushort GetPort()
		{
			return MBAPI.IMBPeer.GetPort(this.Index);
		}

		// Token: 0x06002DDE RID: 11742 RVA: 0x000B2098 File Offset: 0x000B0298
		public void UpdateConnectionInfoForReconnect(PlayerConnectionInfo playerConnectionInfo, bool isAdmin)
		{
			this.PlayerConnectionInfo = playerConnectionInfo;
			this.IsAdmin = isAdmin;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000B20A8 File Offset: 0x000B02A8
		public void UpdateIndexForReconnectingPlayer(int newIndex)
		{
			this.JustReconnecting = true;
			this.VirtualPlayer.UpdateIndexForReconnectingPlayer(newIndex);
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000B20BD File Offset: 0x000B02BD
		public void UpdateForJoiningCustomGame(bool isAdmin)
		{
			this.IsAdmin = isAdmin;
		}

		// Token: 0x04001208 RID: 4616
		private double _averagePingInMilliseconds;

		// Token: 0x04001209 RID: 4617
		private double _averageLossPercent;

		// Token: 0x0400120B RID: 4619
		private Agent _controlledAgent;

		// Token: 0x0400120C RID: 4620
		private bool _isServerPeer;

		// Token: 0x0400120D RID: 4621
		private bool _isSynchronized;

		// Token: 0x04001210 RID: 4624
		private ServerPerformanceState _serverPerformanceProblemState;
	}
}

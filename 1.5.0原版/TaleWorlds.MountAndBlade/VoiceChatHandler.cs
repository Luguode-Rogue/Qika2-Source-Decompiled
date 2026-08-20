using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using NetworkMessages.FromServer;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Network.Messages;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CE RID: 718
	public class VoiceChatHandler : MissionNetwork
	{
		// Token: 0x14000079 RID: 121
		// (add) Token: 0x060029AE RID: 10670 RVA: 0x0009CE98 File Offset: 0x0009B098
		// (remove) Token: 0x060029AF RID: 10671 RVA: 0x0009CED0 File Offset: 0x0009B0D0
		public event Action OnVoiceRecordStarted;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x060029B0 RID: 10672 RVA: 0x0009CF08 File Offset: 0x0009B108
		// (remove) Token: 0x060029B1 RID: 10673 RVA: 0x0009CF40 File Offset: 0x0009B140
		public event Action OnVoiceRecordStopped;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x060029B2 RID: 10674 RVA: 0x0009CF78 File Offset: 0x0009B178
		// (remove) Token: 0x060029B3 RID: 10675 RVA: 0x0009CFB0 File Offset: 0x0009B1B0
		public event Action<MissionPeer, bool> OnPeerVoiceStatusUpdated;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x060029B4 RID: 10676 RVA: 0x0009CFE8 File Offset: 0x0009B1E8
		// (remove) Token: 0x060029B5 RID: 10677 RVA: 0x0009D020 File Offset: 0x0009B220
		public event Action<MissionPeer> OnPeerMuteStatusUpdated;

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x060029B6 RID: 10678 RVA: 0x0009D055 File Offset: 0x0009B255
		// (set) Token: 0x060029B7 RID: 10679 RVA: 0x0009D060 File Offset: 0x0009B260
		private bool IsVoiceRecordActive
		{
			get
			{
				return this._isVoiceRecordActive;
			}
			set
			{
				if (!this._isVoiceChatDisabled)
				{
					this._isVoiceRecordActive = value;
					if (this._isVoiceRecordActive)
					{
						SoundManager.StartVoiceRecording();
						Action onVoiceRecordStarted = this.OnVoiceRecordStarted;
						if (onVoiceRecordStarted == null)
						{
							return;
						}
						onVoiceRecordStarted();
						return;
					}
					else
					{
						SoundManager.StopVoiceRecording();
						Action onVoiceRecordStopped = this.OnVoiceRecordStopped;
						if (onVoiceRecordStopped == null)
						{
							return;
						}
						onVoiceRecordStopped();
					}
				}
			}
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x0009D0AF File Offset: 0x0009B2AF
		protected override void AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegistererContainer registerer)
		{
			if (GameNetwork.IsClient)
			{
				registerer.RegisterBaseHandler<SendVoiceToPlay>(new GameNetworkMessage.ServerMessageHandlerDelegate<GameNetworkMessage>(this.HandleServerEventSendVoiceToPlay));
				return;
			}
			if (GameNetwork.IsServer)
			{
				registerer.RegisterBaseHandler<SendVoiceRecord>(new GameNetworkMessage.ClientMessageHandlerDelegate<GameNetworkMessage>(this.HandleClientEventSendVoiceRecord));
			}
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x0009D0E4 File Offset: 0x0009B2E4
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			if (!GameNetwork.IsDedicatedServer)
			{
				this._playerVoiceDataList = new List<VoiceChatHandler.PeerVoiceData>();
				SoundManager.InitializeVoicePlayEvent();
				this._voiceToSend = new Queue<byte>();
			}
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x0009D110 File Offset: 0x0009B310
		public override void AfterStart()
		{
			this.UpdateVoiceChatEnabled();
			if (!this._isVoiceChatDisabled)
			{
				MissionPeer.OnTeamChanged += this.MissionPeerOnTeamChanged;
				Mission.Current.GetMissionBehavior<MissionNetworkComponent>().OnClientSynchronizedEvent += this.OnPlayerSynchronized;
			}
			NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Combine(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(this.OnNativeOptionChanged));
			ManagedOptions.OnManagedOptionChanged = (ManagedOptions.OnManagedOptionChangedDelegate)Delegate.Combine(ManagedOptions.OnManagedOptionChanged, new ManagedOptions.OnManagedOptionChangedDelegate(this.OnManagedOptionChanged));
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x0009D198 File Offset: 0x0009B398
		public override void OnRemoveBehavior()
		{
			if (!this._isVoiceChatDisabled)
			{
				MissionPeer.OnTeamChanged -= this.MissionPeerOnTeamChanged;
			}
			if (!GameNetwork.IsDedicatedServer)
			{
				if (this.IsVoiceRecordActive)
				{
					this.IsVoiceRecordActive = false;
				}
				SoundManager.FinalizeVoicePlayEvent();
			}
			NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Remove(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(this.OnNativeOptionChanged));
			ManagedOptions.OnManagedOptionChanged = (ManagedOptions.OnManagedOptionChangedDelegate)Delegate.Remove(ManagedOptions.OnManagedOptionChanged, new ManagedOptions.OnManagedOptionChangedDelegate(this.OnManagedOptionChanged));
			base.OnRemoveBehavior();
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x0009D21F File Offset: 0x0009B41F
		public override void OnPreDisplayMissionTick(float dt)
		{
			if (!GameNetwork.IsDedicatedServer && !this._isVoiceChatDisabled)
			{
				this.VoiceTick(dt);
			}
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x0009D238 File Offset: 0x0009B438
		private bool HandleClientEventSendVoiceRecord(NetworkCommunicator peer, GameNetworkMessage baseMessage)
		{
			SendVoiceRecord sendVoiceRecord = (SendVoiceRecord)baseMessage;
			MissionPeer component = peer.GetComponent<MissionPeer>();
			if (sendVoiceRecord.BufferLength > 0 && component.Team != null)
			{
				foreach (NetworkCommunicator networkCommunicator in GameNetwork.NetworkPeers)
				{
					MissionPeer component2 = networkCommunicator.GetComponent<MissionPeer>();
					if (networkCommunicator.IsSynchronized && component2 != null && component2.Team == component.Team && (sendVoiceRecord.ReceiverList == null || sendVoiceRecord.ReceiverList.Contains(networkCommunicator.VirtualPlayer)) && component2 != component)
					{
						GameNetwork.BeginModuleEventAsServerUnreliable(component2.Peer);
						GameNetwork.WriteMessage(new SendVoiceToPlay(peer, sendVoiceRecord.Buffer, sendVoiceRecord.BufferLength));
						GameNetwork.EndModuleEventAsServerUnreliable();
					}
				}
			}
			return true;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x0009D314 File Offset: 0x0009B514
		private void HandleServerEventSendVoiceToPlay(GameNetworkMessage baseMessage)
		{
			SendVoiceToPlay sendVoiceToPlay = (SendVoiceToPlay)baseMessage;
			if (!this._isVoiceChatDisabled)
			{
				MissionPeer component = sendVoiceToPlay.Peer.GetComponent<MissionPeer>();
				if (component != null && sendVoiceToPlay.BufferLength > 0 && !component.IsMutedFromGameOrPlatform && !MultiplayerGlobalMutedPlayersManager.IsUserMuted(component.Peer.Id))
				{
					for (int i = 0; i < this._playerVoiceDataList.Count; i++)
					{
						if (this._playerVoiceDataList[i].Peer == component)
						{
							byte[] dataBuffer = new byte[8640];
							int bufferSize;
							this.DecompressVoiceChunk(sendVoiceToPlay.Peer.Index, sendVoiceToPlay.Buffer, sendVoiceToPlay.BufferLength, ref dataBuffer, out bufferSize);
							this._playerVoiceDataList[i].WriteVoiceData(dataBuffer, bufferSize);
							return;
						}
					}
				}
			}
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x0009D3D6 File Offset: 0x0009B5D6
		private void CheckStopVoiceRecord()
		{
			if (this._stopRecordingOnNextTick)
			{
				this.IsVoiceRecordActive = false;
				this._stopRecordingOnNextTick = false;
			}
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x0009D3F0 File Offset: 0x0009B5F0
		private void VoiceTick(float dt)
		{
			int num = 120;
			if (this._playedAnyVoicePreviousTick)
			{
				int b = MathF.Ceiling(dt * 1000f);
				num = MathF.Min(num, b);
				this._playedAnyVoicePreviousTick = false;
			}
			foreach (VoiceChatHandler.PeerVoiceData peerVoiceData in this._playerVoiceDataList)
			{
				Action<MissionPeer, bool> onPeerVoiceStatusUpdated = this.OnPeerVoiceStatusUpdated;
				if (onPeerVoiceStatusUpdated != null)
				{
					onPeerVoiceStatusUpdated(peerVoiceData.Peer, peerVoiceData.HasAnyVoiceData());
				}
			}
			int num2 = num * 12;
			for (int i = 0; i < num2; i++)
			{
				for (int j = 0; j < this._playerVoiceDataList.Count; j++)
				{
					this._playerVoiceDataList[j].ProcessVoiceData();
				}
			}
			for (int k = 0; k < this._playerVoiceDataList.Count; k++)
			{
				Queue<short> voiceToPlayForTick = this._playerVoiceDataList[k].GetVoiceToPlayForTick();
				if (voiceToPlayForTick.Count > 0)
				{
					int count = voiceToPlayForTick.Count;
					byte[] array = new byte[count * 2];
					for (int l = 0; l < count; l++)
					{
						byte[] bytes = BitConverter.GetBytes(voiceToPlayForTick.Dequeue());
						array[l * 2] = bytes[0];
						array[l * 2 + 1] = bytes[1];
					}
					SoundManager.UpdateVoiceToPlay(array, array.Length, k);
					this._playedAnyVoicePreviousTick = true;
				}
			}
			if (this.IsVoiceRecordActive)
			{
				byte[] array2 = new byte[72000];
				int num3;
				SoundManager.GetVoiceData(array2, 72000, out num3);
				for (int m = 0; m < num3; m++)
				{
					this._voiceToSend.Enqueue(array2[m]);
				}
				this.CheckStopVoiceRecord();
			}
			while (this._voiceToSend.Count > 0 && (this._voiceToSend.Count >= 1440 || !this.IsVoiceRecordActive))
			{
				int num4 = MathF.Min(this._voiceToSend.Count, 1440);
				byte[] array3 = new byte[1440];
				for (int n = 0; n < num4; n++)
				{
					array3[n] = this._voiceToSend.Dequeue();
				}
				if (GameNetwork.IsClient)
				{
					byte[] buffer = new byte[8640];
					int bufferLength;
					this.CompressVoiceChunk(0, array3, ref buffer, out bufferLength);
					GameNetwork.BeginModuleEventAsClientUnreliable();
					GameNetwork.WriteMessage(new SendVoiceRecord(buffer, bufferLength));
					GameNetwork.EndModuleEventAsClientUnreliable();
				}
				else if (GameNetwork.IsServer)
				{
					VoiceChatHandler.<>c__DisplayClass38_0 CS$<>8__locals1 = new VoiceChatHandler.<>c__DisplayClass38_0();
					VoiceChatHandler.<>c__DisplayClass38_0 CS$<>8__locals2 = CS$<>8__locals1;
					NetworkCommunicator myPeer = GameNetwork.MyPeer;
					CS$<>8__locals2.myMissionPeer = ((myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null);
					if (CS$<>8__locals1.myMissionPeer != null)
					{
						this._playerVoiceDataList.Single((VoiceChatHandler.PeerVoiceData x) => x.Peer == CS$<>8__locals1.myMissionPeer).WriteVoiceData(array3, num4);
					}
				}
			}
			if (!this.IsVoiceRecordActive && base.Mission.InputManager.IsGameKeyPressed(33))
			{
				NetworkCommunicator myPeer2 = GameNetwork.MyPeer;
				MissionPeer missionPeer = (myPeer2 != null) ? myPeer2.GetComponent<MissionPeer>() : null;
				if (missionPeer != null && missionPeer.Team != null && missionPeer.Team != Mission.Current.SpectatorTeam)
				{
					this.IsVoiceRecordActive = true;
				}
			}
			if (this.IsVoiceRecordActive && base.Mission.InputManager.IsGameKeyReleased(33))
			{
				this._stopRecordingOnNextTick = true;
			}
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x0009D728 File Offset: 0x0009B928
		private void DecompressVoiceChunk(int clientID, byte[] compressedVoiceBuffer, int compressedBufferLength, ref byte[] voiceBuffer, out int bufferLength)
		{
			SoundManager.DecompressData(clientID, compressedVoiceBuffer, compressedBufferLength, voiceBuffer, out bufferLength);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x0009D737 File Offset: 0x0009B937
		private void CompressVoiceChunk(int clientIndex, byte[] voiceBuffer, ref byte[] compressedBuffer, out int compressedBufferLength)
		{
			SoundManager.CompressData(clientIndex, voiceBuffer, 1440, compressedBuffer, out compressedBufferLength);
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x0009D74C File Offset: 0x0009B94C
		private VoiceChatHandler.PeerVoiceData GetPlayerVoiceData(MissionPeer missionPeer)
		{
			for (int i = 0; i < this._playerVoiceDataList.Count; i++)
			{
				if (this._playerVoiceDataList[i].Peer == missionPeer)
				{
					return this._playerVoiceDataList[i];
				}
			}
			return null;
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x0009D794 File Offset: 0x0009B994
		private void AddPlayerToVoiceChat(MissionPeer missionPeer)
		{
			VirtualPlayer peer = missionPeer.Peer;
			this._playerVoiceDataList.Add(new VoiceChatHandler.PeerVoiceData(missionPeer));
			SoundManager.CreateVoiceEvent();
			PlatformServices.Instance.CheckPermissionWithUser(Permission.CommunicateUsingVoice, missionPeer.Peer.Id, delegate(bool hasPermission)
			{
				if (Mission.Current != null && Mission.Current.CurrentState == Mission.State.Continuing)
				{
					VoiceChatHandler.PeerVoiceData playerVoiceData = this.GetPlayerVoiceData(missionPeer);
					if (playerVoiceData != null)
					{
						if (!hasPermission)
						{
							PlayerIdProvidedTypes providedType = missionPeer.Peer.Id.ProvidedType;
							LobbyClient gameClient = NetworkMain.GameClient;
							PlayerIdProvidedTypes? playerIdProvidedTypes = (gameClient != null) ? new PlayerIdProvidedTypes?(gameClient.PlayerID.ProvidedType) : null;
							if (providedType == playerIdProvidedTypes.GetValueOrDefault() & playerIdProvidedTypes != null)
							{
								missionPeer.SetMutedFromPlatform(true);
							}
						}
						playerVoiceData.SetReadyOnPlatform();
					}
				}
			});
			missionPeer.SetMuted(PermaMuteList.IsPlayerMuted(missionPeer.Peer.Id) || MultiplayerGlobalMutedPlayersManager.IsUserMuted(missionPeer.Peer.Id));
			SoundManager.AddSoundClientWithId((ulong)((long)peer.Index));
			Action<MissionPeer> onPeerMuteStatusUpdated = this.OnPeerMuteStatusUpdated;
			if (onPeerMuteStatusUpdated == null)
			{
				return;
			}
			onPeerMuteStatusUpdated(missionPeer);
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x0009D860 File Offset: 0x0009BA60
		private void RemovePlayerFromVoiceChat(int indexInVoiceDataList)
		{
			VirtualPlayer peer = this._playerVoiceDataList[indexInVoiceDataList].Peer.Peer;
			SoundManager.DeleteSoundClientWithId((ulong)((long)this._playerVoiceDataList[indexInVoiceDataList].Peer.Peer.Index));
			SoundManager.DestroyVoiceEvent(indexInVoiceDataList);
			this._playerVoiceDataList.RemoveAt(indexInVoiceDataList);
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x0009D8B7 File Offset: 0x0009BAB7
		private void MissionPeerOnTeamChanged(NetworkCommunicator peer, Team previousTeam, Team newTeam)
		{
			if (this._localUserInitialized && peer.VirtualPlayer.Id != PlayerId.Empty)
			{
				this.CheckPlayerForVoiceChatOnTeamChange(peer, previousTeam, newTeam);
			}
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x0009D8E4 File Offset: 0x0009BAE4
		private void OnPlayerSynchronized(NetworkCommunicator networkPeer)
		{
			if (this._localUserInitialized)
			{
				MissionPeer component = networkPeer.GetComponent<MissionPeer>();
				if (!component.IsMine && component.Team != null)
				{
					this.CheckPlayerForVoiceChatOnTeamChange(networkPeer, null, component.Team);
					return;
				}
			}
			else if (networkPeer.IsMine)
			{
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
				this.CheckPlayerForVoiceChatOnTeamChange(GameNetwork.MyPeer, null, missionPeer.Team);
			}
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x0009D94C File Offset: 0x0009BB4C
		private void CheckPlayerForVoiceChatOnTeamChange(NetworkCommunicator peer, Team previousTeam, Team newTeam)
		{
			if (GameNetwork.VirtualPlayers[peer.Index] == peer.VirtualPlayer)
			{
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
				if (missionPeer != null)
				{
					MissionPeer component = peer.GetComponent<MissionPeer>();
					if (missionPeer == component)
					{
						this._localUserInitialized = true;
						for (int i = this._playerVoiceDataList.Count - 1; i >= 0; i--)
						{
							this.RemovePlayerFromVoiceChat(i);
						}
						if (newTeam == null || newTeam == Mission.Current.SpectatorTeam)
						{
							return;
						}
						using (List<NetworkCommunicator>.Enumerator enumerator = GameNetwork.NetworkPeers.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								NetworkCommunicator networkCommunicator = enumerator.Current;
								MissionPeer component2 = networkCommunicator.GetComponent<MissionPeer>();
								if (missionPeer != component2 && ((component2 != null) ? component2.Team : null) != null && component2.Team == newTeam && networkCommunicator.VirtualPlayer.Id != PlayerId.Empty)
								{
									this.AddPlayerToVoiceChat(component2);
								}
							}
							return;
						}
					}
					if (this._localUserInitialized && missionPeer.Team != null)
					{
						if (missionPeer.Team == previousTeam)
						{
							for (int j = 0; j < this._playerVoiceDataList.Count; j++)
							{
								if (this._playerVoiceDataList[j].Peer == component)
								{
									this.RemovePlayerFromVoiceChat(j);
									return;
								}
							}
							return;
						}
						if (missionPeer.Team != Mission.Current.SpectatorTeam && missionPeer.Team == newTeam)
						{
							this.AddPlayerToVoiceChat(component);
						}
					}
				}
			}
		}

		// Token: 0x060029C9 RID: 10697 RVA: 0x0009DAD0 File Offset: 0x0009BCD0
		private void UpdateVoiceChatEnabled()
		{
			float num = 1f;
			this._isVoiceChatDisabled = (!BannerlordConfig.EnableVoiceChat || num <= 1E-05f || Game.Current.GetGameHandler<ChatBox>().IsContentRestricted);
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x0009DB0A File Offset: 0x0009BD0A
		private void OnNativeOptionChanged(NativeOptions.NativeOptionsType changedNativeOptionsType)
		{
			if (changedNativeOptionsType == NativeOptions.NativeOptionsType.VoiceChatVolume)
			{
				this.UpdateVoiceChatEnabled();
			}
		}

		// Token: 0x060029CB RID: 10699 RVA: 0x0009DB16 File Offset: 0x0009BD16
		private void OnManagedOptionChanged(ManagedOptions.ManagedOptionsType changedManagedOptionType)
		{
			if (changedManagedOptionType == ManagedOptions.ManagedOptionsType.EnableVoiceChat)
			{
				this.UpdateVoiceChatEnabled();
			}
		}

		// Token: 0x060029CC RID: 10700 RVA: 0x0009DB24 File Offset: 0x0009BD24
		public override void OnPlayerDisconnectedFromServer(NetworkCommunicator networkPeer)
		{
			base.OnPlayerDisconnectedFromServer(networkPeer);
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			MissionPeer component = networkPeer.GetComponent<MissionPeer>();
			if (((component != null) ? component.Team : null) != null && ((missionPeer != null) ? missionPeer.Team : null) != null && component.Team == missionPeer.Team)
			{
				for (int i = 0; i < this._playerVoiceDataList.Count; i++)
				{
					if (this._playerVoiceDataList[i].Peer == component)
					{
						this.RemovePlayerFromVoiceChat(i);
						return;
					}
				}
			}
		}

		// Token: 0x060029CD RID: 10701 RVA: 0x0009DBB0 File Offset: 0x0009BDB0
		protected override void HandleNewClientAfterSynchronized(NetworkCommunicator networkPeer)
		{
			if (networkPeer.IsMuted)
			{
				MultiplayerGlobalMutedPlayersManager.MutePlayer(networkPeer.VirtualPlayer.Id);
				GameNetwork.BeginBroadcastModuleEvent();
				GameNetwork.WriteMessage(new SyncPlayerMuteState(networkPeer.VirtualPlayer.Id, networkPeer.IsMuted));
				GameNetwork.EndBroadcastModuleEvent(GameNetwork.EventBroadcastFlags.None, null);
			}
			GameNetwork.BeginModuleEventAsServer(networkPeer);
			GameNetwork.WriteMessage(new SyncMutedPlayers(MultiplayerGlobalMutedPlayersManager.MutedPlayers));
			GameNetwork.EndModuleEventAsServer();
		}

		// Token: 0x04000FF9 RID: 4089
		private const int MillisecondsToShorts = 12;

		// Token: 0x04000FFA RID: 4090
		private const int MillisecondsToBytes = 24;

		// Token: 0x04000FFB RID: 4091
		private const int OpusFrameSizeCoefficient = 6;

		// Token: 0x04000FFC RID: 4092
		private const int VoiceFrameRawSizeInMilliseconds = 60;

		// Token: 0x04000FFD RID: 4093
		public const int VoiceFrameRawSizeInBytes = 1440;

		// Token: 0x04000FFE RID: 4094
		private const int CompressionMaxChunkSizeInBytes = 8640;

		// Token: 0x04000FFF RID: 4095
		private const int VoiceRecordMaxChunkSizeInBytes = 72000;

		// Token: 0x04001004 RID: 4100
		private List<VoiceChatHandler.PeerVoiceData> _playerVoiceDataList;

		// Token: 0x04001005 RID: 4101
		private bool _isVoiceChatDisabled = true;

		// Token: 0x04001006 RID: 4102
		private bool _isVoiceRecordActive;

		// Token: 0x04001007 RID: 4103
		private bool _stopRecordingOnNextTick;

		// Token: 0x04001008 RID: 4104
		private Queue<byte> _voiceToSend;

		// Token: 0x04001009 RID: 4105
		private bool _playedAnyVoicePreviousTick;

		// Token: 0x0400100A RID: 4106
		private bool _localUserInitialized;

		// Token: 0x020005B4 RID: 1460
		private class PeerVoiceData
		{
			// Token: 0x17000A94 RID: 2708
			// (get) Token: 0x06003E8E RID: 16014 RVA: 0x000F72C3 File Offset: 0x000F54C3
			// (set) Token: 0x06003E8F RID: 16015 RVA: 0x000F72CB File Offset: 0x000F54CB
			public bool IsReadyOnPlatform { get; private set; }

			// Token: 0x06003E90 RID: 16016 RVA: 0x000F72D4 File Offset: 0x000F54D4
			public PeerVoiceData(MissionPeer peer)
			{
				this.Peer = peer;
				this._voiceData = new Queue<short>();
				this._voiceToPlayInTick = new Queue<short>();
				this._nextPlayDelayResetTime = MissionTime.Now;
			}

			// Token: 0x06003E91 RID: 16017 RVA: 0x000F7304 File Offset: 0x000F5504
			public void WriteVoiceData(byte[] dataBuffer, int bufferSize)
			{
				if (this._voiceData.Count == 0 && this._nextPlayDelayResetTime.IsPast)
				{
					this._playDelayRemainingSizeInBytes = 3600;
				}
				for (int i = 0; i < bufferSize; i += 2)
				{
					short item = (short)((int)dataBuffer[i] | (int)dataBuffer[i + 1] << 8);
					this._voiceData.Enqueue(item);
				}
			}

			// Token: 0x06003E92 RID: 16018 RVA: 0x000F735B File Offset: 0x000F555B
			public void SetReadyOnPlatform()
			{
				this.IsReadyOnPlatform = true;
			}

			// Token: 0x06003E93 RID: 16019 RVA: 0x000F7364 File Offset: 0x000F5564
			public bool ProcessVoiceData()
			{
				if (this.IsReadyOnPlatform && this._voiceData.Count > 0)
				{
					bool flag = this.Peer.IsMutedFromGameOrPlatform || MultiplayerGlobalMutedPlayersManager.IsUserMuted(this.Peer.Peer.Id);
					if (this._playDelayRemainingSizeInBytes > 0)
					{
						this._playDelayRemainingSizeInBytes -= 2;
					}
					else
					{
						short item = this._voiceData.Dequeue();
						this._nextPlayDelayResetTime = MissionTime.Now + MissionTime.Milliseconds(300f);
						if (!flag)
						{
							this._voiceToPlayInTick.Enqueue(item);
						}
					}
					return !flag;
				}
				return false;
			}

			// Token: 0x06003E94 RID: 16020 RVA: 0x000F7404 File Offset: 0x000F5604
			public Queue<short> GetVoiceToPlayForTick()
			{
				return this._voiceToPlayInTick;
			}

			// Token: 0x06003E95 RID: 16021 RVA: 0x000F740C File Offset: 0x000F560C
			public bool HasAnyVoiceData()
			{
				return this.IsReadyOnPlatform && this._voiceData.Count > 0;
			}

			// Token: 0x04001F1F RID: 7967
			private const int PlayDelaySizeInMilliseconds = 150;

			// Token: 0x04001F20 RID: 7968
			private const int PlayDelaySizeInBytes = 3600;

			// Token: 0x04001F21 RID: 7969
			private const float PlayDelayResetTimeInMilliseconds = 300f;

			// Token: 0x04001F22 RID: 7970
			public readonly MissionPeer Peer;

			// Token: 0x04001F24 RID: 7972
			private readonly Queue<short> _voiceData;

			// Token: 0x04001F25 RID: 7973
			private readonly Queue<short> _voiceToPlayInTick;

			// Token: 0x04001F26 RID: 7974
			private int _playDelayRemainingSizeInBytes;

			// Token: 0x04001F27 RID: 7975
			private MissionTime _nextPlayDelayResetTime;
		}
	}
}

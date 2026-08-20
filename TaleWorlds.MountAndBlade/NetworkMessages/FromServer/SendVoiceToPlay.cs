using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000DB RID: 219
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SendVoiceToPlay : GameNetworkMessage
	{
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x0000F117 File Offset: 0x0000D317
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x0000F11F File Offset: 0x0000D31F
		public NetworkCommunicator Peer { get; private set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x0000F128 File Offset: 0x0000D328
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x0000F130 File Offset: 0x0000D330
		public byte[] Buffer { get; private set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x0000F139 File Offset: 0x0000D339
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x0000F141 File Offset: 0x0000D341
		public int BufferLength { get; private set; }

		// Token: 0x060008F7 RID: 2295 RVA: 0x0000F14A File Offset: 0x0000D34A
		public SendVoiceToPlay()
		{
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0000F152 File Offset: 0x0000D352
		public SendVoiceToPlay(NetworkCommunicator peer, byte[] buffer, int bufferLength)
		{
			this.Peer = peer;
			this.Buffer = buffer;
			this.BufferLength = bufferLength;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0000F16F File Offset: 0x0000D36F
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteNetworkPeerReferenceToPacket(this.Peer);
			GameNetworkMessage.WriteByteArrayToPacket(this.Buffer, 0, this.BufferLength);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0000F190 File Offset: 0x0000D390
		protected override bool OnRead()
		{
			bool result = true;
			this.Peer = GameNetworkMessage.ReadNetworkPeerReferenceFromPacket(ref result, false);
			this.Buffer = new byte[1440];
			this.BufferLength = GameNetworkMessage.ReadByteArrayFromPacket(this.Buffer, 0, 1440, ref result);
			return result;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0000F1D7 File Offset: 0x0000D3D7
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.None;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0000F1DB File Offset: 0x0000D3DB
		protected override string OnGetLogFormat()
		{
			return string.Empty;
		}
	}
}

using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D4 RID: 212
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class LossReplicationMessage : GameNetworkMessage
	{
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x0000EBDB File Offset: 0x0000CDDB
		// (set) Token: 0x060008B6 RID: 2230 RVA: 0x0000EBE3 File Offset: 0x0000CDE3
		internal int LossValue { get; private set; }

		// Token: 0x060008B7 RID: 2231 RVA: 0x0000EBEC File Offset: 0x0000CDEC
		public LossReplicationMessage()
		{
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x0000EBF4 File Offset: 0x0000CDF4
		internal LossReplicationMessage(int lossValue)
		{
			this.LossValue = lossValue;
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x0000EC04 File Offset: 0x0000CE04
		protected override bool OnRead()
		{
			bool result = true;
			this.LossValue = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.LossValueCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x0000EC26 File Offset: 0x0000CE26
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket(this.LossValue, CompressionBasic.LossValueCompressionInfo);
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x0000EC38 File Offset: 0x0000CE38
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionDetailed;
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0000EC40 File Offset: 0x0000CE40
		protected override string OnGetLogFormat()
		{
			return "LossReplicationMessage";
		}
	}
}

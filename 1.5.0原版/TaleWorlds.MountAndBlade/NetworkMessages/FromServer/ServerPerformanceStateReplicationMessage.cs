using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000D7 RID: 215
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class ServerPerformanceStateReplicationMessage : GameNetworkMessage
	{
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x0000ECFC File Offset: 0x0000CEFC
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x0000ED04 File Offset: 0x0000CF04
		internal ServerPerformanceState ServerPerformanceProblemState { get; private set; }

		// Token: 0x060008C9 RID: 2249 RVA: 0x0000ED0D File Offset: 0x0000CF0D
		public ServerPerformanceStateReplicationMessage()
		{
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x0000ED15 File Offset: 0x0000CF15
		internal ServerPerformanceStateReplicationMessage(ServerPerformanceState serverPerformanceProblemState)
		{
			this.ServerPerformanceProblemState = serverPerformanceProblemState;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x0000ED24 File Offset: 0x0000CF24
		protected override bool OnRead()
		{
			bool result = true;
			this.ServerPerformanceProblemState = (ServerPerformanceState)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.ServerPerformanceStateCompressionInfo, ref result);
			return result;
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0000ED46 File Offset: 0x0000CF46
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteIntToPacket((int)this.ServerPerformanceProblemState, CompressionBasic.ServerPerformanceStateCompressionInfo);
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x0000ED58 File Offset: 0x0000CF58
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.MissionDetailed;
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x0000ED60 File Offset: 0x0000CF60
		protected override string OnGetLogFormat()
		{
			return "ServerPerformanceStateReplicationMessage";
		}
	}
}

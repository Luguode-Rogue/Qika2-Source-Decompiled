using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000B9 RID: 185
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SetSiegeTowerHasArrivedAtTarget : GameNetworkMessage
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0000CE21 File Offset: 0x0000B021
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x0000CE29 File Offset: 0x0000B029
		public MissionObjectId SiegeTowerId { get; private set; }

		// Token: 0x06000771 RID: 1905 RVA: 0x0000CE32 File Offset: 0x0000B032
		public SetSiegeTowerHasArrivedAtTarget(MissionObjectId siegeTowerId)
		{
			this.SiegeTowerId = siegeTowerId;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0000CE41 File Offset: 0x0000B041
		public SetSiegeTowerHasArrivedAtTarget()
		{
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x0000CE4C File Offset: 0x0000B04C
		protected override bool OnRead()
		{
			bool result = true;
			this.SiegeTowerId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			return result;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x0000CE69 File Offset: 0x0000B069
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.SiegeTowerId);
		}

		// Token: 0x06000775 RID: 1909 RVA: 0x0000CE76 File Offset: 0x0000B076
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.SiegeWeapons;
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0000CE7E File Offset: 0x0000B07E
		protected override string OnGetLogFormat()
		{
			return "SiegeTower with ID: " + this.SiegeTowerId + " has arrived at its target.";
		}
	}
}

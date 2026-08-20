using System;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace NetworkMessages.FromServer
{
	// Token: 0x020000CA RID: 202
	[DefineGameNetworkMessageType(GameNetworkMessageSendType.FromServer)]
	public sealed class SynchronizeMissionObject : GameNetworkMessage
	{
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0000E1F1 File Offset: 0x0000C3F1
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x0000E1F9 File Offset: 0x0000C3F9
		public MissionObjectId MissionObjectId { get; private set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0000E202 File Offset: 0x0000C402
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x0000E20A File Offset: 0x0000C40A
		public int RecordTypeIndex { get; private set; }

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0000E213 File Offset: 0x0000C413
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x0000E21B File Offset: 0x0000C41B
		public ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> RecordPair { get; private set; }

		// Token: 0x0600084B RID: 2123 RVA: 0x0000E224 File Offset: 0x0000C424
		public SynchronizeMissionObject(SynchedMissionObject synchedMissionObject)
		{
			this._synchedMissionObject = synchedMissionObject;
			this.MissionObjectId = synchedMissionObject.Id;
			this.RecordTypeIndex = GameNetwork.GetSynchedMissionObjectReadableRecordIndexFromType(synchedMissionObject.GetType());
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x0000E250 File Offset: 0x0000C450
		public SynchronizeMissionObject()
		{
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x0000E258 File Offset: 0x0000C458
		protected override void OnWrite()
		{
			GameNetworkMessage.WriteMissionObjectIdToPacket(this.MissionObjectId);
			GameNetworkMessage.WriteIntToPacket(this.RecordTypeIndex, CompressionMission.SynchedMissionObjectReadableRecordTypeIndex);
			this._synchedMissionObject.WriteToNetwork();
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x0000E280 File Offset: 0x0000C480
		protected override bool OnRead()
		{
			bool result = true;
			this.MissionObjectId = GameNetworkMessage.ReadMissionObjectIdFromPacket(ref result);
			this.RecordTypeIndex = GameNetworkMessage.ReadIntFromPacket(CompressionMission.SynchedMissionObjectReadableRecordTypeIndex, ref result);
			this.RecordPair = BaseSynchedMissionObjectReadableRecord.CreateFromNetworkWithTypeIndex(this.RecordTypeIndex);
			return result;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x0000E2C0 File Offset: 0x0000C4C0
		protected override MultiplayerMessageFilter OnGetLogFilter()
		{
			return MultiplayerMessageFilter.Mission;
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
		protected override string OnGetLogFormat()
		{
			return "Synchronize MissionObject with Id: " + this.MissionObjectId;
		}

		// Token: 0x040001E2 RID: 482
		private SynchedMissionObject _synchedMissionObject;
	}
}

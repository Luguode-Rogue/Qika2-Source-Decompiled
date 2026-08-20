using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Network.Messages;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000367 RID: 871
	[DefineSynchedMissionObjectType(typeof(SynchedMissionObject))]
	public struct BaseSynchedMissionObjectReadableRecord
	{
		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x0600322A RID: 12842 RVA: 0x000CD9CD File Offset: 0x000CBBCD
		// (set) Token: 0x0600322B RID: 12843 RVA: 0x000CD9D5 File Offset: 0x000CBBD5
		public bool SetVisibilityExcludeParents { get; private set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x0600322C RID: 12844 RVA: 0x000CD9DE File Offset: 0x000CBBDE
		// (set) Token: 0x0600322D RID: 12845 RVA: 0x000CD9E6 File Offset: 0x000CBBE6
		public bool SynchTransform { get; private set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x0600322E RID: 12846 RVA: 0x000CD9EF File Offset: 0x000CBBEF
		// (set) Token: 0x0600322F RID: 12847 RVA: 0x000CD9F7 File Offset: 0x000CBBF7
		public MatrixFrame GameObjectFrame { get; private set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06003230 RID: 12848 RVA: 0x000CDA00 File Offset: 0x000CBC00
		// (set) Token: 0x06003231 RID: 12849 RVA: 0x000CDA08 File Offset: 0x000CBC08
		public bool SynchronizeFrameOverTime { get; private set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06003232 RID: 12850 RVA: 0x000CDA11 File Offset: 0x000CBC11
		// (set) Token: 0x06003233 RID: 12851 RVA: 0x000CDA19 File Offset: 0x000CBC19
		public MatrixFrame LastSynchedFrame { get; private set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x000CDA22 File Offset: 0x000CBC22
		// (set) Token: 0x06003235 RID: 12853 RVA: 0x000CDA2A File Offset: 0x000CBC2A
		public float Duration { get; private set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x000CDA33 File Offset: 0x000CBC33
		// (set) Token: 0x06003237 RID: 12855 RVA: 0x000CDA3B File Offset: 0x000CBC3B
		public bool HasSkeleton { get; private set; }

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x000CDA44 File Offset: 0x000CBC44
		// (set) Token: 0x06003239 RID: 12857 RVA: 0x000CDA4C File Offset: 0x000CBC4C
		public bool SynchAnimation { get; private set; }

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x000CDA55 File Offset: 0x000CBC55
		// (set) Token: 0x0600323B RID: 12859 RVA: 0x000CDA5D File Offset: 0x000CBC5D
		public int AnimationIndex { get; private set; }

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x000CDA66 File Offset: 0x000CBC66
		// (set) Token: 0x0600323D RID: 12861 RVA: 0x000CDA6E File Offset: 0x000CBC6E
		public float AnimationSpeed { get; private set; }

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x000CDA77 File Offset: 0x000CBC77
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x000CDA7F File Offset: 0x000CBC7F
		public float AnimationParameter { get; private set; }

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x000CDA88 File Offset: 0x000CBC88
		// (set) Token: 0x06003241 RID: 12865 RVA: 0x000CDA90 File Offset: 0x000CBC90
		public bool IsSkeletonAnimationPaused { get; private set; }

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x000CDA99 File Offset: 0x000CBC99
		// (set) Token: 0x06003243 RID: 12867 RVA: 0x000CDAA1 File Offset: 0x000CBCA1
		public bool SynchColors { get; private set; }

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x000CDAAA File Offset: 0x000CBCAA
		// (set) Token: 0x06003245 RID: 12869 RVA: 0x000CDAB2 File Offset: 0x000CBCB2
		public uint Color { get; private set; }

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x000CDABB File Offset: 0x000CBCBB
		// (set) Token: 0x06003247 RID: 12871 RVA: 0x000CDAC3 File Offset: 0x000CBCC3
		public uint Color2 { get; private set; }

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x000CDACC File Offset: 0x000CBCCC
		// (set) Token: 0x06003249 RID: 12873 RVA: 0x000CDAD4 File Offset: 0x000CBCD4
		public bool IsDisabled { get; private set; }

		// Token: 0x0600324A RID: 12874 RVA: 0x000CDAE0 File Offset: 0x000CBCE0
		public bool ReadFromNetwork(ref bool bufferReadValid)
		{
			this.SetVisibilityExcludeParents = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			this.SynchTransform = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			if (this.SynchTransform)
			{
				this.GameObjectFrame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref bufferReadValid);
				this.SynchronizeFrameOverTime = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				if (this.SynchronizeFrameOverTime)
				{
					this.LastSynchedFrame = GameNetworkMessage.ReadMatrixFrameFromPacket(ref bufferReadValid);
					this.Duration = GameNetworkMessage.ReadFloatFromPacket(CompressionMission.FlagCapturePointDurationCompressionInfo, ref bufferReadValid);
				}
			}
			this.HasSkeleton = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			if (this.HasSkeleton)
			{
				this.SynchAnimation = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				if (this.SynchAnimation)
				{
					this.AnimationIndex = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.AnimationIndexCompressionInfo, ref bufferReadValid);
					this.AnimationSpeed = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationSpeedCompressionInfo, ref bufferReadValid);
					this.AnimationParameter = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AnimationProgressCompressionInfo, ref bufferReadValid);
					this.IsSkeletonAnimationPaused = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
				}
			}
			this.SynchColors = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			if (this.SynchColors)
			{
				this.Color = GameNetworkMessage.ReadUintFromPacket(CompressionBasic.ColorCompressionInfo, ref bufferReadValid);
				this.Color2 = GameNetworkMessage.ReadUintFromPacket(CompressionBasic.ColorCompressionInfo, ref bufferReadValid);
			}
			this.IsDisabled = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			return bufferReadValid;
		}

		// Token: 0x0600324B RID: 12875 RVA: 0x000CDBF5 File Offset: 0x000CBDF5
		public void SetSetVisibilityExcludeParents(bool visible)
		{
			this.SetVisibilityExcludeParents = visible;
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000CDC00 File Offset: 0x000CBE00
		public static ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord> CreateFromNetworkWithTypeIndex(int typeIndex)
		{
			bool flag = true;
			BaseSynchedMissionObjectReadableRecord item = default(BaseSynchedMissionObjectReadableRecord);
			item.ReadFromNetwork(ref flag);
			ISynchedMissionObjectReadableRecord synchedMissionObjectReadableRecord = null;
			if (typeIndex >= 0)
			{
				synchedMissionObjectReadableRecord = (Activator.CreateInstance(GameNetwork.GetSynchedMissionObjectReadableRecordTypeFromIndex(typeIndex)) as ISynchedMissionObjectReadableRecord);
				synchedMissionObjectReadableRecord.ReadFromNetwork(ref flag);
			}
			return new ValueTuple<BaseSynchedMissionObjectReadableRecord, ISynchedMissionObjectReadableRecord>(item, synchedMissionObjectReadableRecord);
		}
	}
}

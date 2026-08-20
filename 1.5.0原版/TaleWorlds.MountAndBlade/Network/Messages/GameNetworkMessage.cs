using System;
using System.Collections.Generic;
using System.Text;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.MountAndBlade.Network.Messages
{
	// Token: 0x020003C3 RID: 963
	public abstract class GameNetworkMessage
	{
		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x0600362A RID: 13866 RVA: 0x000DFBE6 File Offset: 0x000DDDE6
		// (set) Token: 0x0600362B RID: 13867 RVA: 0x000DFBEE File Offset: 0x000DDDEE
		public int MessageId { get; set; }

		// Token: 0x0600362C RID: 13868 RVA: 0x000DFBF8 File Offset: 0x000DDDF8
		internal void Write()
		{
			DebugNetworkEventStatistics.StartEvent(base.GetType().Name, this.MessageId);
			GameNetworkMessage.WriteIntToPacket(this.MessageId, GameNetwork.IsClientOrReplay ? CompressionBasic.NetworkComponentEventTypeFromClientCompressionInfo : CompressionBasic.NetworkComponentEventTypeFromServerCompressionInfo);
			this.OnWrite();
			GameNetworkMessage.WriteIntToPacket(5, GameNetworkMessage.TestValueCompressionInfo);
			DebugNetworkEventStatistics.EndEvent();
		}

		// Token: 0x0600362D RID: 13869
		protected abstract void OnWrite();

		// Token: 0x0600362E RID: 13870 RVA: 0x000DFC50 File Offset: 0x000DDE50
		internal bool Read()
		{
			bool result = this.OnRead();
			bool flag = true;
			if (GameNetworkMessage.ReadIntFromPacket(GameNetworkMessage.TestValueCompressionInfo, ref flag) != 5)
			{
				throw new MBNetworkBitException(base.GetType().Name);
			}
			return result;
		}

		// Token: 0x0600362F RID: 13871
		protected abstract bool OnRead();

		// Token: 0x06003630 RID: 13872 RVA: 0x000DFC85 File Offset: 0x000DDE85
		internal MultiplayerMessageFilter GetLogFilter()
		{
			return this.OnGetLogFilter();
		}

		// Token: 0x06003631 RID: 13873
		protected abstract MultiplayerMessageFilter OnGetLogFilter();

		// Token: 0x06003632 RID: 13874 RVA: 0x000DFC8D File Offset: 0x000DDE8D
		internal string GetLogFormat()
		{
			return this.OnGetLogFormat();
		}

		// Token: 0x06003633 RID: 13875
		protected abstract string OnGetLogFormat();

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06003634 RID: 13876 RVA: 0x000DFC95 File Offset: 0x000DDE95
		public static bool IsClientMissionOver
		{
			get
			{
				return GameNetwork.IsClient && !NetworkMain.GameClient.IsInGame && !NetworkMain.CommunityClient.IsInGame;
			}
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000DFCBC File Offset: 0x000DDEBC
		public static bool ReadBoolFromPacket(ref bool bufferReadValid)
		{
			CompressionInfo.Integer integer = new CompressionInfo.Integer(0, 1);
			int num = 0;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadIntFromPacket(ref integer, out num));
			return num != 0;
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000DFCF0 File Offset: 0x000DDEF0
		public static void WriteBoolToPacket(bool value)
		{
			CompressionInfo.Integer integer = new CompressionInfo.Integer(0, 1);
			MBAPI.IMBNetwork.WriteIntToPacket(value ? 1 : 0, ref integer);
			DebugNetworkEventStatistics.AddDataToStatistic(integer.GetNumBits());
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000DFD28 File Offset: 0x000DDF28
		public static int ReadIntFromPacket(CompressionInfo.Integer compressionInfo, ref bool bufferReadValid)
		{
			int result = 0;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadIntFromPacket(ref compressionInfo, out result));
			return result;
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000DFD4F File Offset: 0x000DDF4F
		public static void WriteIntToPacket(int value, CompressionInfo.Integer compressionInfo)
		{
			MBAPI.IMBNetwork.WriteIntToPacket(value, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x000DFD6C File Offset: 0x000DDF6C
		public static uint ReadUintFromPacket(CompressionInfo.UnsignedInteger compressionInfo, ref bool bufferReadValid)
		{
			uint result = 0U;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadUintFromPacket(ref compressionInfo, out result));
			return result;
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x000DFD93 File Offset: 0x000DDF93
		public static void WriteUintToPacket(uint value, CompressionInfo.UnsignedInteger compressionInfo)
		{
			MBAPI.IMBNetwork.WriteUintToPacket(value, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000DFDB0 File Offset: 0x000DDFB0
		public static long ReadLongFromPacket(CompressionInfo.LongInteger compressionInfo, ref bool bufferReadValid)
		{
			long result = 0L;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadLongFromPacket(ref compressionInfo, out result));
			return result;
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000DFDD8 File Offset: 0x000DDFD8
		public static void WriteLongToPacket(long value, CompressionInfo.LongInteger compressionInfo)
		{
			MBAPI.IMBNetwork.WriteLongToPacket(value, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000DFDF4 File Offset: 0x000DDFF4
		public static ulong ReadUlongFromPacket(CompressionInfo.UnsignedLongInteger compressionInfo, ref bool bufferReadValid)
		{
			ulong result = 0UL;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadUlongFromPacket(ref compressionInfo, out result));
			return result;
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000DFE1C File Offset: 0x000DE01C
		public static void WriteUlongToPacket(ulong value, CompressionInfo.UnsignedLongInteger compressionInfo)
		{
			MBAPI.IMBNetwork.WriteUlongToPacket(value, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000DFE38 File Offset: 0x000DE038
		public static float ReadFloatFromPacket(CompressionInfo.Float compressionInfo, ref bool bufferReadValid)
		{
			float result = 0f;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadFloatFromPacket(ref compressionInfo, out result));
			return result;
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000DFE63 File Offset: 0x000DE063
		public static void WriteFloatToPacket(float value, CompressionInfo.Float compressionInfo)
		{
			MBAPI.IMBNetwork.WriteFloatToPacket(value, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000DFE80 File Offset: 0x000DE080
		public static string ReadStringFromPacket(ref bool bufferReadValid)
		{
			byte[] array = new byte[1024];
			int count = GameNetworkMessage.ReadByteArrayFromPacket(array, 0, 1024, ref bufferReadValid);
			return GameNetworkMessage.StringEncoding.GetString(array, 0, count);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000DFEB4 File Offset: 0x000DE0B4
		public static void WriteStringToPacket(string value)
		{
			byte[] array = string.IsNullOrEmpty(value) ? new byte[0] : GameNetworkMessage.StringEncoding.GetBytes(value);
			GameNetworkMessage.WriteByteArrayToPacket(array, 0, array.Length);
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000DFEE7 File Offset: 0x000DE0E7
		public static int ReadByteArrayFromPacket(byte[] buffer, int offset, int bufferCapacity, ref bool bufferReadValid)
		{
			return MBAPI.IMBNetwork.ReadByteArrayFromPacket(buffer, offset, bufferCapacity, ref bufferReadValid);
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000DFEF8 File Offset: 0x000DE0F8
		public static void WriteBannerCodeToPacket(string bannerCode)
		{
			List<BannerData> list;
			Banner.TryGetBannerDataFromCode(bannerCode, out list);
			GameNetworkMessage.WriteIntToPacket(list.Count, CompressionBasic.BannerDataCountCompressionInfo);
			for (int i = 0; i < list.Count; i++)
			{
				BannerData bannerData = list[i];
				GameNetworkMessage.WriteIntToPacket(bannerData.MeshId, CompressionBasic.BannerDataMeshIdCompressionInfo);
				GameNetworkMessage.WriteIntToPacket(bannerData.ColorId, CompressionBasic.BannerDataColorIndexCompressionInfo);
				GameNetworkMessage.WriteIntToPacket(bannerData.ColorId2, CompressionBasic.BannerDataColorIndexCompressionInfo);
				GameNetworkMessage.WriteIntToPacket((int)bannerData.Size.X, CompressionBasic.BannerDataSizeCompressionInfo);
				GameNetworkMessage.WriteIntToPacket((int)bannerData.Size.Y, CompressionBasic.BannerDataSizeCompressionInfo);
				GameNetworkMessage.WriteIntToPacket((int)bannerData.Position.X, CompressionBasic.BannerDataSizeCompressionInfo);
				GameNetworkMessage.WriteIntToPacket((int)bannerData.Position.Y, CompressionBasic.BannerDataSizeCompressionInfo);
				GameNetworkMessage.WriteBoolToPacket(bannerData.DrawStroke);
				GameNetworkMessage.WriteBoolToPacket(bannerData.Mirror);
				GameNetworkMessage.WriteIntToPacket((int)bannerData.Rotation, CompressionBasic.BannerDataRotationCompressionInfo);
			}
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000DFFF8 File Offset: 0x000DE1F8
		public static string ReadBannerCodeFromPacket(ref bool bufferReadValid)
		{
			int num = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataCountCompressionInfo, ref bufferReadValid);
			MBList<BannerData> mblist = new MBList<BannerData>(num);
			for (int i = 0; i < num; i++)
			{
				BannerData item = new BannerData(GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataMeshIdCompressionInfo, ref bufferReadValid), GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataColorIndexCompressionInfo, ref bufferReadValid), GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataColorIndexCompressionInfo, ref bufferReadValid), new Vec2((float)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataSizeCompressionInfo, ref bufferReadValid), (float)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataSizeCompressionInfo, ref bufferReadValid)), new Vec2((float)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataSizeCompressionInfo, ref bufferReadValid), (float)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataSizeCompressionInfo, ref bufferReadValid)), GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid), GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid), (float)GameNetworkMessage.ReadIntFromPacket(CompressionBasic.BannerDataRotationCompressionInfo, ref bufferReadValid) * 0.0027777778f);
				mblist.Add(item);
			}
			return Banner.GetBannerCodeFromBannerDataList(mblist);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000E00B6 File Offset: 0x000DE2B6
		public static void WriteByteArrayToPacket(byte[] value, int offset, int size)
		{
			MBAPI.IMBNetwork.WriteByteArrayToPacket(value, offset, size);
			DebugNetworkEventStatistics.AddDataToStatistic(MathF.Min(size, 1024) + 10);
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000E00D8 File Offset: 0x000DE2D8
		public static MBActionSet ReadActionSetReferenceFromPacket(CompressionInfo.Integer compressionInfo, ref bool bufferReadValid)
		{
			if (bufferReadValid)
			{
				int i;
				bufferReadValid = MBAPI.IMBNetwork.ReadIntFromPacket(ref compressionInfo, out i);
				return new MBActionSet(i);
			}
			return MBActionSet.InvalidActionSet;
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000E0105 File Offset: 0x000DE305
		public static void WriteActionSetReferenceToPacket(MBActionSet actionSet, CompressionInfo.Integer compressionInfo)
		{
			MBAPI.IMBNetwork.WriteIntToPacket(actionSet.Index, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000E0128 File Offset: 0x000DE328
		public static int ReadAgentIndexFromPacket(ref bool bufferReadValid)
		{
			CompressionInfo.Integer agentCompressionInfo = CompressionMission.AgentCompressionInfo;
			int result = -1;
			bufferReadValid = (bufferReadValid && MBAPI.IMBNetwork.ReadIntFromPacket(ref agentCompressionInfo, out result));
			return result;
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000E0158 File Offset: 0x000DE358
		public static void WriteAgentIndexToPacket(int agentIndex)
		{
			CompressionInfo.Integer agentCompressionInfo = CompressionMission.AgentCompressionInfo;
			MBAPI.IMBNetwork.WriteIntToPacket(agentIndex, ref agentCompressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(agentCompressionInfo.GetNumBits());
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000E0184 File Offset: 0x000DE384
		public static MBObjectBase ReadObjectReferenceFromPacket(MBObjectManager objectManager, CompressionInfo.UnsignedInteger compressionInfo, ref bool bufferReadValid)
		{
			uint num = GameNetworkMessage.ReadUintFromPacket(compressionInfo, ref bufferReadValid);
			if (bufferReadValid && num > 0U)
			{
				MBGUID objectId = new MBGUID(num);
				return objectManager.GetObject(objectId);
			}
			return null;
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000E01B4 File Offset: 0x000DE3B4
		public static void WriteObjectReferenceToPacket(MBObjectBase value, CompressionInfo.UnsignedInteger compressionInfo)
		{
			MBAPI.IMBNetwork.WriteUintToPacket((value != null) ? value.Id.InternalValue : 0U, ref compressionInfo);
			DebugNetworkEventStatistics.AddDataToStatistic(compressionInfo.GetNumBits());
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000E01F0 File Offset: 0x000DE3F0
		public static VirtualPlayer ReadVirtualPlayerReferenceToPacket(ref bool bufferReadValid, bool canReturnNull = false)
		{
			int num = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.PlayerCompressionInfo, ref bufferReadValid);
			bool flag = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			if ((num >= 0 && !GameNetworkMessage.IsClientMissionOver) & bufferReadValid)
			{
				VirtualPlayer result;
				if (!flag)
				{
					result = GameNetwork.VirtualPlayers[num];
				}
				else
				{
					result = GameNetwork.DisconnectedNetworkPeers[num].VirtualPlayer;
				}
				return result;
			}
			return null;
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000E0245 File Offset: 0x000DE445
		public static NetworkCommunicator ReadNetworkPeerReferenceFromPacket(ref bool bufferReadValid, bool canReturnNull = false)
		{
			VirtualPlayer virtualPlayer = GameNetworkMessage.ReadVirtualPlayerReferenceToPacket(ref bufferReadValid, canReturnNull);
			return ((virtualPlayer != null) ? virtualPlayer.Communicator : null) as NetworkCommunicator;
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000E0260 File Offset: 0x000DE460
		public static void WriteVirtualPlayerReferenceToPacket(VirtualPlayer virtualPlayer)
		{
			bool value = false;
			int num = (virtualPlayer != null) ? virtualPlayer.Index : -1;
			if (num >= 0 && GameNetwork.VirtualPlayers[num] != virtualPlayer)
			{
				for (int i = 0; i < GameNetwork.DisconnectedNetworkPeers.Count; i++)
				{
					if (GameNetwork.DisconnectedNetworkPeers[i].VirtualPlayer == virtualPlayer)
					{
						num = i;
						value = true;
						break;
					}
				}
			}
			GameNetworkMessage.WriteIntToPacket(num, CompressionBasic.PlayerCompressionInfo);
			GameNetworkMessage.WriteBoolToPacket(value);
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000E02C9 File Offset: 0x000DE4C9
		public static void WriteNetworkPeerReferenceToPacket(NetworkCommunicator networkCommunicator)
		{
			GameNetworkMessage.WriteVirtualPlayerReferenceToPacket((networkCommunicator != null) ? networkCommunicator.VirtualPlayer : null);
		}

		// Token: 0x06003651 RID: 13905 RVA: 0x000E02DC File Offset: 0x000DE4DC
		public static int ReadTeamIndexFromPacket(ref bool bufferReadValid)
		{
			return GameNetworkMessage.ReadIntFromPacket(CompressionMission.TeamCompressionInfo, ref bufferReadValid);
		}

		// Token: 0x06003652 RID: 13906 RVA: 0x000E02E9 File Offset: 0x000DE4E9
		public static void WriteTeamIndexToPacket(int teamIndex)
		{
			GameNetworkMessage.WriteIntToPacket(teamIndex, CompressionMission.TeamCompressionInfo);
		}

		// Token: 0x06003653 RID: 13907 RVA: 0x000E02F8 File Offset: 0x000DE4F8
		public static MissionObjectId ReadMissionObjectIdFromPacket(ref bool bufferReadValid)
		{
			bool createdAtRuntime = GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid);
			int num = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.MissionObjectIDCompressionInfo, ref bufferReadValid);
			if (!bufferReadValid || num == -1 || GameNetworkMessage.IsClientMissionOver)
			{
				if (num != -1)
				{
					MBDebug.Print(string.Concat(new object[]
					{
						"Reading null MissionObject because IsClientMissionOver: ",
						GameNetworkMessage.IsClientMissionOver.ToString(),
						" valid read: ",
						bufferReadValid.ToString(),
						" MissionObject ID: ",
						num,
						" runtime: ",
						createdAtRuntime.ToString()
					}), 0, Debug.DebugColor.White, 17592186044416UL);
				}
				return new MissionObjectId(-1, false);
			}
			return new MissionObjectId(num, createdAtRuntime);
		}

		// Token: 0x06003654 RID: 13908 RVA: 0x000E03A2 File Offset: 0x000DE5A2
		public static void WriteMissionObjectIdToPacket(MissionObjectId value)
		{
			GameNetworkMessage.WriteBoolToPacket(value.CreatedAtRuntime);
			GameNetworkMessage.WriteIntToPacket(value.Id, CompressionBasic.MissionObjectIDCompressionInfo);
		}

		// Token: 0x06003655 RID: 13909 RVA: 0x000E03C0 File Offset: 0x000DE5C0
		public static Vec3 ReadVec3FromPacket(CompressionInfo.Float compressionInfo, ref bool bufferReadValid)
		{
			float x = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
			float y = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
			float z = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
			return new Vec3(x, y, z, -1f);
		}

		// Token: 0x06003656 RID: 13910 RVA: 0x000E03F0 File Offset: 0x000DE5F0
		public static void WriteVec3ToPacket(Vec3 value, CompressionInfo.Float compressionInfo)
		{
			GameNetworkMessage.WriteFloatToPacket(value.x, compressionInfo);
			GameNetworkMessage.WriteFloatToPacket(value.y, compressionInfo);
			GameNetworkMessage.WriteFloatToPacket(value.z, compressionInfo);
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x000E0418 File Offset: 0x000DE618
		public static Vec2 ReadVec2FromPacket(CompressionInfo.Float compressionInfo, ref bool bufferReadValid)
		{
			float a = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
			float b = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
			return new Vec2(a, b);
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x000E043A File Offset: 0x000DE63A
		public static void WriteVec2ToPacket(Vec2 value, CompressionInfo.Float compressionInfo)
		{
			GameNetworkMessage.WriteFloatToPacket(value.x, compressionInfo);
			GameNetworkMessage.WriteFloatToPacket(value.y, compressionInfo);
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x000E0454 File Offset: 0x000DE654
		public static Mat3 ReadRotationMatrixFromPacket(ref bool bufferReadValid)
		{
			Vec3 vec = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref bufferReadValid);
			Vec3 vec2 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref bufferReadValid);
			Vec3 vec3 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.UnitVectorCompressionInfo, ref bufferReadValid);
			return new Mat3(ref vec, ref vec2, ref vec3);
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x000E0490 File Offset: 0x000DE690
		public static void WriteRotationMatrixToPacket(Mat3 value)
		{
			GameNetworkMessage.WriteVec3ToPacket(value.s, CompressionBasic.UnitVectorCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(value.f, CompressionBasic.UnitVectorCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(value.u, CompressionBasic.UnitVectorCompressionInfo);
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x000E04C4 File Offset: 0x000DE6C4
		public static MatrixFrame ReadMatrixFrameFromPacket(ref bool bufferReadValid)
		{
			Vec3 vec = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.PositionCompressionInfo, ref bufferReadValid);
			Vec3 vec2 = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.ScaleCompressionInfo, ref bufferReadValid);
			Mat3 mat = GameNetworkMessage.ReadRotationMatrixFromPacket(ref bufferReadValid);
			MatrixFrame result = new MatrixFrame(ref mat, ref vec);
			result.Scale(vec2);
			return result;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x000E0504 File Offset: 0x000DE704
		public static void WriteMatrixFrameToPacket(MatrixFrame frame)
		{
			Vec3 scaleVector = frame.rotation.GetScaleVector();
			MatrixFrame matrixFrame = frame;
			Vec3 vec = new Vec3(1f / scaleVector.x, 1f / scaleVector.y, 1f / scaleVector.z, -1f);
			matrixFrame.Scale(vec);
			GameNetworkMessage.WriteVec3ToPacket(matrixFrame.origin, CompressionBasic.PositionCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(scaleVector, CompressionBasic.ScaleCompressionInfo);
			GameNetworkMessage.WriteRotationMatrixToPacket(matrixFrame.rotation);
		}

		// Token: 0x0600365D RID: 13917 RVA: 0x000E0580 File Offset: 0x000DE780
		public static MatrixFrame ReadNonUniformTransformFromPacket(CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo, ref bool bufferReadValid)
		{
			MatrixFrame result = GameNetworkMessage.ReadUnitTransformFromPacket(positionCompressionInfo, quaternionCompressionInfo, ref bufferReadValid);
			Vec3 vec = GameNetworkMessage.ReadVec3FromPacket(CompressionBasic.ScaleCompressionInfo, ref bufferReadValid);
			result.rotation.ApplyScaleLocal(vec);
			return result;
		}

		// Token: 0x0600365E RID: 13918 RVA: 0x000E05B4 File Offset: 0x000DE7B4
		public static void WriteNonUniformTransformToPacket(MatrixFrame frame, CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo)
		{
			MatrixFrame frame2 = frame;
			Vec3 value = frame2.rotation.MakeUnit();
			GameNetworkMessage.WriteUnitTransformToPacket(frame2, positionCompressionInfo, quaternionCompressionInfo);
			GameNetworkMessage.WriteVec3ToPacket(value, CompressionBasic.ScaleCompressionInfo);
		}

		// Token: 0x0600365F RID: 13919 RVA: 0x000E05E4 File Offset: 0x000DE7E4
		public static MatrixFrame ReadTransformFromPacket(CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo, ref bool bufferReadValid)
		{
			MatrixFrame result = GameNetworkMessage.ReadUnitTransformFromPacket(positionCompressionInfo, quaternionCompressionInfo, ref bufferReadValid);
			if (GameNetworkMessage.ReadBoolFromPacket(ref bufferReadValid))
			{
				float scaleAmount = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.ScaleCompressionInfo, ref bufferReadValid);
				result.rotation.ApplyScaleLocal(scaleAmount);
			}
			return result;
		}

		// Token: 0x06003660 RID: 13920 RVA: 0x000E061C File Offset: 0x000DE81C
		public static void WriteTransformToPacket(MatrixFrame frame, CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo)
		{
			MatrixFrame frame2 = frame;
			Vec3 vec = frame2.rotation.MakeUnit();
			GameNetworkMessage.WriteUnitTransformToPacket(frame2, positionCompressionInfo, quaternionCompressionInfo);
			bool flag = !vec.x.ApproximatelyEqualsTo(1f, CompressionBasic.ScaleCompressionInfo.GetPrecision());
			GameNetworkMessage.WriteBoolToPacket(flag);
			if (flag)
			{
				GameNetworkMessage.WriteFloatToPacket(vec.x, CompressionBasic.ScaleCompressionInfo);
			}
		}

		// Token: 0x06003661 RID: 13921 RVA: 0x000E0678 File Offset: 0x000DE878
		public static MatrixFrame ReadUnitTransformFromPacket(CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo, ref bool bufferReadValid)
		{
			return new MatrixFrame
			{
				origin = GameNetworkMessage.ReadVec3FromPacket(positionCompressionInfo, ref bufferReadValid),
				rotation = GameNetworkMessage.ReadQuaternionFromPacket(quaternionCompressionInfo, ref bufferReadValid).ToMat3()
			};
		}

		// Token: 0x06003662 RID: 13922 RVA: 0x000E06B2 File Offset: 0x000DE8B2
		public static void WriteUnitTransformToPacket(MatrixFrame frame, CompressionInfo.Float positionCompressionInfo, CompressionInfo.Float quaternionCompressionInfo)
		{
			GameNetworkMessage.WriteVec3ToPacket(frame.origin, positionCompressionInfo);
			GameNetworkMessage.WriteQuaternionToPacket(frame.rotation.ToQuaternion(), quaternionCompressionInfo);
		}

		// Token: 0x06003663 RID: 13923 RVA: 0x000E06D4 File Offset: 0x000DE8D4
		public static Quaternion ReadQuaternionFromPacket(CompressionInfo.Float compressionInfo, ref bool bufferReadValid)
		{
			Quaternion result = default(Quaternion);
			float num = 0f;
			int num2 = GameNetworkMessage.ReadIntFromPacket(CompressionBasic.OmittedQuaternionComponentIndexCompressionInfo, ref bufferReadValid);
			for (int i = 0; i < 4; i++)
			{
				if (i != num2)
				{
					result[i] = GameNetworkMessage.ReadFloatFromPacket(compressionInfo, ref bufferReadValid);
					num += result[i] * result[i];
				}
			}
			result[num2] = MathF.Sqrt(1f - num);
			result.SafeNormalize();
			return result;
		}

		// Token: 0x06003664 RID: 13924 RVA: 0x000E074C File Offset: 0x000DE94C
		public static void WriteQuaternionToPacket(Quaternion q, CompressionInfo.Float compressionInfo)
		{
			int num = -1;
			float num2 = 0f;
			Quaternion quaternion = q;
			quaternion.SafeNormalize();
			for (int i = 0; i < 4; i++)
			{
				float num3 = MathF.Abs(quaternion[i]);
				if (num3 > num2)
				{
					num2 = num3;
					num = i;
				}
			}
			if (quaternion[num] < 0f)
			{
				quaternion.Flip();
			}
			GameNetworkMessage.WriteIntToPacket(num, CompressionBasic.OmittedQuaternionComponentIndexCompressionInfo);
			for (int j = 0; j < 4; j++)
			{
				if (j != num)
				{
					GameNetworkMessage.WriteFloatToPacket(quaternion[j], compressionInfo);
				}
			}
		}

		// Token: 0x06003665 RID: 13925 RVA: 0x000E07D8 File Offset: 0x000DE9D8
		public static void WriteBodyPropertiesToPacket(BodyProperties bodyProperties)
		{
			GameNetworkMessage.WriteFloatToPacket(bodyProperties.Age, CompressionBasic.AgentAgeCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(bodyProperties.Weight, CompressionBasic.FaceKeyDataCompressionInfo);
			GameNetworkMessage.WriteFloatToPacket(bodyProperties.Build, CompressionBasic.FaceKeyDataCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart1, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart2, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart3, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart4, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart5, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart6, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart7, CompressionBasic.DebugULongNonCompressionInfo);
			GameNetworkMessage.WriteUlongToPacket(bodyProperties.KeyPart8, CompressionBasic.DebugULongNonCompressionInfo);
		}

		// Token: 0x06003666 RID: 13926 RVA: 0x000E08A0 File Offset: 0x000DEAA0
		public static BodyProperties ReadBodyPropertiesFromPacket(ref bool bufferReadValid)
		{
			float age = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.AgentAgeCompressionInfo, ref bufferReadValid);
			float weight = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.FaceKeyDataCompressionInfo, ref bufferReadValid);
			float build = GameNetworkMessage.ReadFloatFromPacket(CompressionBasic.FaceKeyDataCompressionInfo, ref bufferReadValid);
			ulong keyPart = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart2 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart3 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart4 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart5 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart6 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart7 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			ulong keyPart8 = GameNetworkMessage.ReadUlongFromPacket(CompressionBasic.DebugULongNonCompressionInfo, ref bufferReadValid);
			if (bufferReadValid)
			{
				return new BodyProperties(new DynamicBodyProperties(age, weight, build), new StaticBodyProperties(keyPart, keyPart2, keyPart3, keyPart4, keyPart5, keyPart6, keyPart7, keyPart8));
			}
			return default(BodyProperties);
		}

		// Token: 0x0400173D RID: 5949
		private static readonly Encoding StringEncoding = new UTF8Encoding();

		// Token: 0x0400173E RID: 5950
		private static CompressionInfo.Integer TestValueCompressionInfo = new CompressionInfo.Integer(0, 3);

		// Token: 0x0400173F RID: 5951
		private const int ConstTestValue = 5;

		// Token: 0x0200068E RID: 1678
		// (Invoke) Token: 0x060041F0 RID: 16880
		public delegate bool ClientMessageHandlerDelegate<T>(NetworkCommunicator peer, T message) where T : GameNetworkMessage;

		// Token: 0x0200068F RID: 1679
		// (Invoke) Token: 0x060041F4 RID: 16884
		public delegate void ServerMessageHandlerDelegate<T>(T message) where T : GameNetworkMessage;
	}
}

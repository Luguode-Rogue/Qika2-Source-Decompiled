using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001AF RID: 431
	[ScriptingInterfaceBase]
	internal interface IMBNetwork
	{
		// Token: 0x060018A4 RID: 6308
		[EngineMethod("get_multiplayer_disabled", false, null, false)]
		bool GetMultiplayerDisabled();

		// Token: 0x060018A5 RID: 6309
		[EngineMethod("is_dedicated_server", false, null, false)]
		bool IsDedicatedServer();

		// Token: 0x060018A6 RID: 6310
		[EngineMethod("initialize_server_side", false, null, false)]
		void InitializeServerSide(int port);

		// Token: 0x060018A7 RID: 6311
		[EngineMethod("initialize_client_side", false, null, false)]
		void InitializeClientSide(string serverAddress, int port, int sessionKey, int playerIndex);

		// Token: 0x060018A8 RID: 6312
		[EngineMethod("terminate_server_side", false, null, false)]
		void TerminateServerSide();

		// Token: 0x060018A9 RID: 6313
		[EngineMethod("terminate_client_side", false, null, false)]
		void TerminateClientSide();

		// Token: 0x060018AA RID: 6314
		[EngineMethod("server_ping", false, null, false)]
		void ServerPing(string serverAddress, int port);

		// Token: 0x060018AB RID: 6315
		[EngineMethod("add_peer_to_disconnect", false, null, false)]
		void AddPeerToDisconnect(int peer);

		// Token: 0x060018AC RID: 6316
		[EngineMethod("prepare_new_udp_session", false, null, false)]
		void PrepareNewUdpSession(int player, int sessionKey);

		// Token: 0x060018AD RID: 6317
		[EngineMethod("get_active_udp_sessions_ip_address", false, null, false)]
		string GetActiveUdpSessionsIpAddress();

		// Token: 0x060018AE RID: 6318
		[EngineMethod("can_add_new_players_on_server", false, null, false)]
		bool CanAddNewPlayersOnServer(int numPlayers);

		// Token: 0x060018AF RID: 6319
		[EngineMethod("add_new_player_on_server", false, null, false)]
		int AddNewPlayerOnServer(bool serverPlayer);

		// Token: 0x060018B0 RID: 6320
		[EngineMethod("add_new_bot_on_server", false, null, false)]
		int AddNewBotOnServer();

		// Token: 0x060018B1 RID: 6321
		[EngineMethod("remove_bot_on_server", false, null, false)]
		void RemoveBotOnServer(int botPlayerIndex);

		// Token: 0x060018B2 RID: 6322
		[EngineMethod("reset_mission_data", false, null, false)]
		void ResetMissionData();

		// Token: 0x060018B3 RID: 6323
		[EngineMethod("begin_broadcast_module_event", false, null, false)]
		void BeginBroadcastModuleEvent();

		// Token: 0x060018B4 RID: 6324
		[EngineMethod("end_broadcast_module_event", false, null, false)]
		void EndBroadcastModuleEvent(int broadcastFlags, int targetPlayer, bool isReliable);

		// Token: 0x060018B5 RID: 6325
		[EngineMethod("elapsed_time_since_last_udp_packet_arrived", false, null, false)]
		double ElapsedTimeSinceLastUdpPacketArrived();

		// Token: 0x060018B6 RID: 6326
		[EngineMethod("begin_module_event_as_client", false, null, false)]
		void BeginModuleEventAsClient(bool isReliable);

		// Token: 0x060018B7 RID: 6327
		[EngineMethod("end_module_event_as_client", false, null, false)]
		void EndModuleEventAsClient(bool isReliable);

		// Token: 0x060018B8 RID: 6328
		[EngineMethod("read_int_from_packet", false, null, false)]
		bool ReadIntFromPacket(ref CompressionInfo.Integer compressionInfo, out int output);

		// Token: 0x060018B9 RID: 6329
		[EngineMethod("read_uint_from_packet", false, null, false)]
		bool ReadUintFromPacket(ref CompressionInfo.UnsignedInteger compressionInfo, out uint output);

		// Token: 0x060018BA RID: 6330
		[EngineMethod("read_long_from_packet", false, null, false)]
		bool ReadLongFromPacket(ref CompressionInfo.LongInteger compressionInfo, out long output);

		// Token: 0x060018BB RID: 6331
		[EngineMethod("read_ulong_from_packet", false, null, false)]
		bool ReadUlongFromPacket(ref CompressionInfo.UnsignedLongInteger compressionInfo, out ulong output);

		// Token: 0x060018BC RID: 6332
		[EngineMethod("read_float_from_packet", false, null, false)]
		bool ReadFloatFromPacket(ref CompressionInfo.Float compressionInfo, out float output);

		// Token: 0x060018BD RID: 6333
		[EngineMethod("read_string_from_packet", false, null, false)]
		string ReadStringFromPacket(ref bool bufferReadValid);

		// Token: 0x060018BE RID: 6334
		[EngineMethod("write_int_to_packet", false, null, false)]
		void WriteIntToPacket(int value, ref CompressionInfo.Integer compressionInfo);

		// Token: 0x060018BF RID: 6335
		[EngineMethod("write_uint_to_packet", false, null, false)]
		void WriteUintToPacket(uint value, ref CompressionInfo.UnsignedInteger compressionInfo);

		// Token: 0x060018C0 RID: 6336
		[EngineMethod("write_long_to_packet", false, null, false)]
		void WriteLongToPacket(long value, ref CompressionInfo.LongInteger compressionInfo);

		// Token: 0x060018C1 RID: 6337
		[EngineMethod("write_ulong_to_packet", false, null, false)]
		void WriteUlongToPacket(ulong value, ref CompressionInfo.UnsignedLongInteger compressionInfo);

		// Token: 0x060018C2 RID: 6338
		[EngineMethod("write_float_to_packet", false, null, false)]
		void WriteFloatToPacket(float value, ref CompressionInfo.Float compressionInfo);

		// Token: 0x060018C3 RID: 6339
		[EngineMethod("write_string_to_packet", false, null, false)]
		void WriteStringToPacket(string value);

		// Token: 0x060018C4 RID: 6340
		[EngineMethod("read_byte_array_from_packet", false, null, false)]
		int ReadByteArrayFromPacket(byte[] buffer, int offset, int bufferCapacity, ref bool bufferReadValid);

		// Token: 0x060018C5 RID: 6341
		[EngineMethod("write_byte_array_to_packet", false, null, false)]
		void WriteByteArrayToPacket(byte[] value, int offset, int size);

		// Token: 0x060018C6 RID: 6342
		[EngineMethod("set_server_bandwidth_limit_in_mbps", false, null, false)]
		void SetServerBandwidthLimitInMbps(double value);

		// Token: 0x060018C7 RID: 6343
		[EngineMethod("set_server_tick_rate", false, null, false)]
		void SetServerTickRate(double value);

		// Token: 0x060018C8 RID: 6344
		[EngineMethod("reset_debug_variables", false, null, false)]
		void ResetDebugVariables();

		// Token: 0x060018C9 RID: 6345
		[EngineMethod("print_debug_stats", false, null, false)]
		void PrintDebugStats();

		// Token: 0x060018CA RID: 6346
		[EngineMethod("get_average_packet_loss_ratio", false, null, false)]
		float GetAveragePacketLossRatio();

		// Token: 0x060018CB RID: 6347
		[EngineMethod("get_debug_uploads_in_bits", false, null, false)]
		void GetDebugUploadsInBits(ref GameNetwork.DebugNetworkPacketStatisticsStruct networkStatisticsStruct, ref GameNetwork.DebugNetworkPositionCompressionStatisticsStruct posStatisticsStruct);

		// Token: 0x060018CC RID: 6348
		[EngineMethod("reset_debug_uploads", false, null, false)]
		void ResetDebugUploads();

		// Token: 0x060018CD RID: 6349
		[EngineMethod("print_replication_table_statistics", false, null, false)]
		void PrintReplicationTableStatistics();

		// Token: 0x060018CE RID: 6350
		[EngineMethod("clear_replication_table_statistics", false, null, false)]
		void ClearReplicationTableStatistics();

		// Token: 0x060018CF RID: 6351
		[EngineMethod("set_server_frame_rate", false, null, false)]
		void SetServerFrameRate(double limit);
	}
}

using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B0 RID: 432
	[ScriptingInterfaceBase]
	internal interface IMBPeer
	{
		// Token: 0x060018D0 RID: 6352
		[EngineMethod("set_user_data", false, null, false)]
		void SetUserData(int index, MBNetworkPeer data);

		// Token: 0x060018D1 RID: 6353
		[EngineMethod("set_controlled_agent", false, null, false)]
		void SetControlledAgent(int index, UIntPtr missionPointer, int agentIndex);

		// Token: 0x060018D2 RID: 6354
		[EngineMethod("set_team", false, null, false)]
		void SetTeam(int index, int teamIndex);

		// Token: 0x060018D3 RID: 6355
		[EngineMethod("is_active", false, null, false)]
		bool IsActive(int index);

		// Token: 0x060018D4 RID: 6356
		[EngineMethod("set_is_synchronized", false, null, false)]
		void SetIsSynchronized(int index, bool value);

		// Token: 0x060018D5 RID: 6357
		[EngineMethod("get_is_synchronized", false, null, false)]
		bool GetIsSynchronized(int index);

		// Token: 0x060018D6 RID: 6358
		[EngineMethod("send_existing_objects", false, null, false)]
		void SendExistingObjects(int index, UIntPtr missionPointer);

		// Token: 0x060018D7 RID: 6359
		[EngineMethod("begin_module_event", false, null, false)]
		void BeginModuleEvent(int index, bool isReliable);

		// Token: 0x060018D8 RID: 6360
		[EngineMethod("end_module_event", false, null, false)]
		void EndModuleEvent(bool isReliable);

		// Token: 0x060018D9 RID: 6361
		[EngineMethod("get_average_ping_in_milliseconds", false, null, false)]
		double GetAveragePingInMilliseconds(int index);

		// Token: 0x060018DA RID: 6362
		[EngineMethod("get_average_loss_percent", false, null, false)]
		double GetAverageLossPercent(int index);

		// Token: 0x060018DB RID: 6363
		[EngineMethod("set_relevant_game_options", false, null, false)]
		void SetRelevantGameOptions(int index, bool sendMeBloodEvents, bool sendMeSoundEvents);

		// Token: 0x060018DC RID: 6364
		[EngineMethod("get_reversed_host", false, null, false)]
		uint GetReversedHost(int index);

		// Token: 0x060018DD RID: 6365
		[EngineMethod("get_host", false, null, false)]
		uint GetHost(int index);

		// Token: 0x060018DE RID: 6366
		[EngineMethod("get_port", false, null, false)]
		ushort GetPort(int index);
	}
}

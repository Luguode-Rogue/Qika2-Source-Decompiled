using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B7 RID: 439
	[ScriptingInterfaceBase]
	internal interface IMBWorld
	{
		// Token: 0x060018FF RID: 6399
		[EngineMethod("get_global_time", false, null, false)]
		float GetGlobalTime(MBCommon.TimeType timeType);

		// Token: 0x06001900 RID: 6400
		[EngineMethod("get_last_messages", false, null, false)]
		string GetLastMessages();

		// Token: 0x06001901 RID: 6401
		[EngineMethod("get_game_type", false, null, false)]
		int GetGameType();

		// Token: 0x06001902 RID: 6402
		[EngineMethod("set_game_type", false, null, false)]
		void SetGameType(int gameType);

		// Token: 0x06001903 RID: 6403
		[EngineMethod("pause_game", false, null, false)]
		void PauseGame();

		// Token: 0x06001904 RID: 6404
		[EngineMethod("unpause_game", false, null, false)]
		void UnpauseGame();

		// Token: 0x06001905 RID: 6405
		[EngineMethod("set_mesh_used", false, null, false)]
		void SetMeshUsed(string meshName);

		// Token: 0x06001906 RID: 6406
		[EngineMethod("set_material_used", false, null, false)]
		void SetMaterialUsed(string materialName);

		// Token: 0x06001907 RID: 6407
		[EngineMethod("set_body_used", false, null, false)]
		void SetBodyUsed(string bodyName);

		// Token: 0x06001908 RID: 6408
		[EngineMethod("fix_skeletons", false, null, false)]
		void FixSkeletons();

		// Token: 0x06001909 RID: 6409
		[EngineMethod("check_resource_modifications", false, null, false)]
		void CheckResourceModifications();
	}
}

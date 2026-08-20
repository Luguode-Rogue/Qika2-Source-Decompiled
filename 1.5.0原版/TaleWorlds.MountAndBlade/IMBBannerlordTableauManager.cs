using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001BF RID: 447
	[ScriptingInterfaceBase]
	internal interface IMBBannerlordTableauManager
	{
		// Token: 0x0600194C RID: 6476
		[EngineMethod("request_character_tableau_render", false, null, false)]
		void RequestCharacterTableauRender(int characterCodeId, string path, UIntPtr poseEntity, UIntPtr cameraObject, int tableauType);

		// Token: 0x0600194D RID: 6477
		[EngineMethod("initialize_character_tableau_render_system", false, null, false)]
		void InitializeCharacterTableauRenderSystem();

		// Token: 0x0600194E RID: 6478
		[EngineMethod("get_number_of_pending_tableau_requests", false, null, false)]
		int GetNumberOfPendingTableauRequests();
	}
}

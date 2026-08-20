using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001A5 RID: 421
	[ScriptingInterfaceBase]
	internal interface IMBTestRun
	{
		// Token: 0x060016A3 RID: 5795
		[EngineMethod("auto_continue", false, null, false)]
		int AutoContinue(int type);

		// Token: 0x060016A4 RID: 5796
		[EngineMethod("get_fps", false, null, false)]
		int GetFPS();

		// Token: 0x060016A5 RID: 5797
		[EngineMethod("enter_edit_mode", false, null, false)]
		bool EnterEditMode();

		// Token: 0x060016A6 RID: 5798
		[EngineMethod("open_scene", false, null, false)]
		bool OpenScene(string sceneName);

		// Token: 0x060016A7 RID: 5799
		[EngineMethod("close_scene", false, null, false)]
		bool CloseScene();

		// Token: 0x060016A8 RID: 5800
		[EngineMethod("save_scene", false, null, false)]
		bool SaveScene();

		// Token: 0x060016A9 RID: 5801
		[EngineMethod("open_default_scene", false, null, false)]
		bool OpenDefaultScene();

		// Token: 0x060016AA RID: 5802
		[EngineMethod("leave_edit_mode", false, null, false)]
		bool LeaveEditMode();

		// Token: 0x060016AB RID: 5803
		[EngineMethod("new_scene", false, null, false)]
		bool NewScene();

		// Token: 0x060016AC RID: 5804
		[EngineMethod("start_mission", false, null, false)]
		void StartMission();
	}
}

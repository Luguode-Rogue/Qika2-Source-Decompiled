using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B3 RID: 435
	[ScriptingInterfaceBase]
	internal interface IMBScreen
	{
		// Token: 0x060018F1 RID: 6385
		[EngineMethod("on_exit_button_click", false, null, false)]
		void OnExitButtonClick();

		// Token: 0x060018F2 RID: 6386
		[EngineMethod("on_edit_mode_enter_press", false, null, false)]
		void OnEditModeEnterPress();

		// Token: 0x060018F3 RID: 6387
		[EngineMethod("on_edit_mode_enter_release", false, null, false)]
		void OnEditModeEnterRelease();
	}
}

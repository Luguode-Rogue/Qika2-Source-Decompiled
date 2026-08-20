using System;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B8 RID: 440
	[ScriptingInterfaceBase]
	internal interface IMBMessageManager
	{
		// Token: 0x0600190A RID: 6410
		[EngineMethod("display_message", false, null, false)]
		void DisplayMessage(string message);

		// Token: 0x0600190B RID: 6411
		[EngineMethod("display_message_with_color", false, null, false)]
		void DisplayMessageWithColor(string message, uint color);

		// Token: 0x0600190C RID: 6412
		[EngineMethod("set_message_manager", false, null, false)]
		void SetMessageManager(MessageManagerBase messageManager);
	}
}

using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001BA RID: 442
	[ScriptingInterfaceBase]
	internal interface IMBGame
	{
		// Token: 0x06001914 RID: 6420
		[EngineMethod("start_new", false, null, false)]
		void StartNew();

		// Token: 0x06001915 RID: 6421
		[EngineMethod("load_module_data", false, null, false)]
		void LoadModuleData(bool isLoadGame);
	}
}

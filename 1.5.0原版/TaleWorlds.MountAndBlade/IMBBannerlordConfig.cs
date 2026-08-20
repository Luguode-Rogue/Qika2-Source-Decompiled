using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001C0 RID: 448
	[ScriptingInterfaceBase]
	internal interface IMBBannerlordConfig
	{
		// Token: 0x0600194F RID: 6479
		[EngineMethod("validate_options", false, null, false)]
		void ValidateOptions();
	}
}

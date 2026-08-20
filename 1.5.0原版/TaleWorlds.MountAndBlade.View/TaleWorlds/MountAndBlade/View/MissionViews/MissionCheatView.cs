using System;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x0200006F RID: 111
	[DefaultView]
	public abstract class MissionCheatView : MissionView
	{
		// Token: 0x06000441 RID: 1089
		public abstract bool GetIsCheatsAvailable();

		// Token: 0x06000442 RID: 1090
		public abstract void InitializeScreen();

		// Token: 0x06000443 RID: 1091
		public abstract void FinalizeScreen();
	}
}

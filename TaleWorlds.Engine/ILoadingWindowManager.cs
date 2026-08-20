using System;

namespace TaleWorlds.Engine
{
	// Token: 0x02000051 RID: 81
	public interface ILoadingWindowManager
	{
		// Token: 0x0600087A RID: 2170
		void EnableLoadingWindow();

		// Token: 0x0600087B RID: 2171
		void DisableLoadingWindow();

		// Token: 0x0600087C RID: 2172
		void SetCurrentModeIsMultiplayer(bool isMultiplayer);

		// Token: 0x0600087D RID: 2173
		void Initialize();

		// Token: 0x0600087E RID: 2174
		void Destroy();
	}
}

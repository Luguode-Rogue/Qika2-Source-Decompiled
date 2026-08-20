using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001D6 RID: 470
	public interface IMusicHandler
	{
		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001C27 RID: 7207
		bool IsPausable { get; }

		// Token: 0x06001C28 RID: 7208
		void OnUpdated(float dt);
	}
}

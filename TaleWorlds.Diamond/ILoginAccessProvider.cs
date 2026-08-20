using System;
using TaleWorlds.Library;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000017 RID: 23
	public interface ILoginAccessProvider
	{
		// Token: 0x0600007A RID: 122
		void Initialize(string preferredUserName, PlatformInitParams initParams);

		// Token: 0x0600007B RID: 123
		string GetUserName();

		// Token: 0x0600007C RID: 124
		PlayerId GetPlayerId();

		// Token: 0x0600007D RID: 125
		AccessObjectResult CreateAccessObject();
	}
}

using System;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x0200009F RID: 159
	public interface ISaveManager
	{
		// Token: 0x06001348 RID: 4936
		int GetAutoSaveInterval();

		// Token: 0x06001349 RID: 4937
		bool IsAutoSaveDisabled();

		// Token: 0x0600134A RID: 4938
		void OnSaveOver(bool isSuccessful, string newSaveGameName);
	}
}

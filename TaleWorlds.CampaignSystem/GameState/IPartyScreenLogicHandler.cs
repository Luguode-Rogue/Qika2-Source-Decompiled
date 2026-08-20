using System;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B3 RID: 947
	public interface IPartyScreenLogicHandler
	{
		// Token: 0x06003745 RID: 14149
		void RequestUserInput(string text, Action accept, Action cancel);
	}
}

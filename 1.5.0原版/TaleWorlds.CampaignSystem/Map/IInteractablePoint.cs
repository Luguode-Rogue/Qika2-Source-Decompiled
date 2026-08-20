using System;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.Map
{
	// Token: 0x02000226 RID: 550
	public interface IInteractablePoint
	{
		// Token: 0x06002138 RID: 8504
		CampaignVec2 GetInteractionPosition(MobileParty interactingParty);

		// Token: 0x06002139 RID: 8505
		bool CanPartyInteract(MobileParty mobileParty, float dt);

		// Token: 0x0600213A RID: 8506
		void OnPartyInteraction(MobileParty mobileParty);
	}
}

using System;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x0200021B RID: 539
	public interface ICharacterCreationStateHandler
	{
		// Token: 0x060020BC RID: 8380
		void OnCharacterCreationFinalized();

		// Token: 0x060020BD RID: 8381
		void OnRefresh();

		// Token: 0x060020BE RID: 8382
		void OnStageCreated(CharacterCreationStageBase stage);
	}
}

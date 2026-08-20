using System;

namespace TaleWorlds.CampaignSystem.CharacterCreationContent
{
	// Token: 0x02000219 RID: 537
	public interface ICharacterCreationContentHandler
	{
		// Token: 0x060020B7 RID: 8375
		void InitializeContent(CharacterCreationManager characterCreationManager);

		// Token: 0x060020B8 RID: 8376
		void AfterInitializeContent(CharacterCreationManager characterCreationManager);

		// Token: 0x060020B9 RID: 8377
		void OnStageCompleted(CharacterCreationStageBase stage);

		// Token: 0x060020BA RID: 8378
		void OnCharacterCreationFinalize(CharacterCreationManager characterCreationManager);
	}
}

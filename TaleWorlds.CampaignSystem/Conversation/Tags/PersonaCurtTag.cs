using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;

namespace TaleWorlds.CampaignSystem.Conversation.Tags
{
	// Token: 0x02000299 RID: 665
	public class PersonaCurtTag : ConversationTag
	{
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x0009EE36 File Offset: 0x0009D036
		public override string StringId
		{
			get
			{
				return "PersonaCurtTag";
			}
		}

		// Token: 0x06002492 RID: 9362 RVA: 0x0009EE3D File Offset: 0x0009D03D
		public override bool IsApplicableTo(CharacterObject character)
		{
			return character.IsHero && character.GetPersona() == DefaultTraits.PersonaCurt;
		}

		// Token: 0x04000ADE RID: 2782
		public const string Id = "PersonaCurtTag";
	}
}

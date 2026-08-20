using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem.MapNotificationTypes;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200041D RID: 1053
	public interface IEducationLogic
	{
		// Token: 0x06004332 RID: 17202
		void Finalize(Hero child, List<string> chosenOptions);

		// Token: 0x06004333 RID: 17203
		void GetOptionProperties(Hero child, string optionKey, List<string> previousChoices, out TextObject optionTitle, out TextObject description, out TextObject effect, out ValueTuple<CharacterAttribute, int>[] attributes, out ValueTuple<SkillObject, int>[] skills, out ValueTuple<SkillObject, int>[] focusPoints, out EducationCampaignBehavior.EducationCharacterProperties[] characterProperties);

		// Token: 0x06004334 RID: 17204
		void GetPageProperties(Hero child, List<string> previousChoices, out TextObject title, out TextObject description, out TextObject instruction, out EducationCampaignBehavior.EducationCharacterProperties[] defaultProperties, out string[] availableOptions);

		// Token: 0x06004335 RID: 17205
		void GetStageProperties(Hero child, out int pageCount);

		// Token: 0x06004336 RID: 17206
		bool IsValidEducationNotification(EducationMapNotification educationMapNotification);
	}
}

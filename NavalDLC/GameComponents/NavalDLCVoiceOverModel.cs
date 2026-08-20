using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Localization;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000140 RID: 320
	public class NavalDLCVoiceOverModel : VoiceOverModel
	{
		// Token: 0x060015A7 RID: 5543 RVA: 0x00098548 File Offset: 0x00096748
		public override string GetSoundPathForCharacter(CharacterObject character, VoiceObject voiceObject)
		{
			return base.BaseModel.GetSoundPathForCharacter(character, voiceObject);
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x00098557 File Offset: 0x00096757
		public override string GetAccentClass(CultureObject culture, bool isHighClass)
		{
			if (culture.StringId == "nord")
			{
				return "nord";
			}
			if (culture.StringId == "southern_pirates")
			{
				return "southern_pirates";
			}
			return base.BaseModel.GetAccentClass(culture, isHighClass);
		}

		// Token: 0x04000B69 RID: 2921
		private const string NordClass = "nord";

		// Token: 0x04000B6A RID: 2922
		private const string CultureSouthernPirates = "southern_pirates";

		// Token: 0x04000B6B RID: 2923
		private const string SouthernPiratesClass = "southern_pirates";
	}
}

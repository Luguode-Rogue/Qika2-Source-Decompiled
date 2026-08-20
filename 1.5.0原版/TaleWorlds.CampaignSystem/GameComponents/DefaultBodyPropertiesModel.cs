using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x020000FE RID: 254
	public class DefaultBodyPropertiesModel : BodyPropertiesModel
	{
		// Token: 0x0600171A RID: 5914 RVA: 0x0006BB3A File Offset: 0x00069D3A
		public override int[] GetHairIndicesForCulture(int race, int gender, float age, CultureObject culture)
		{
			return FaceGen.GetHairIndicesByTag(race, gender, age, culture.StringId);
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x0006BB4B File Offset: 0x00069D4B
		public override int[] GetBeardIndicesForCulture(int race, int gender, float age, CultureObject culture)
		{
			return FaceGen.GetFacialIndicesByTag(race, gender, age, culture.StringId);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0006BB5C File Offset: 0x00069D5C
		public override int[] GetTattooIndicesForCulture(int race, int gender, float age, CultureObject culture)
		{
			return FaceGen.GetTattooIndicesByTag(race, gender, age, culture.StringId);
		}
	}
}

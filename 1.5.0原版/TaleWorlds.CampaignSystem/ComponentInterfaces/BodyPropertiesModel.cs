using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000208 RID: 520
	public abstract class BodyPropertiesModel : MBGameModel<BodyPropertiesModel>
	{
		// Token: 0x06002037 RID: 8247
		public abstract int[] GetHairIndicesForCulture(int race, int gender, float age, CultureObject culture);

		// Token: 0x06002038 RID: 8248
		public abstract int[] GetBeardIndicesForCulture(int race, int gender, float age, CultureObject culture);

		// Token: 0x06002039 RID: 8249
		public abstract int[] GetTattooIndicesForCulture(int race, int gender, float age, CultureObject culture);
	}
}

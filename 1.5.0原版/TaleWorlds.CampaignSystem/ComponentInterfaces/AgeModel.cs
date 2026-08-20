using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x020001E7 RID: 487
	public abstract class AgeModel : MBGameModel<AgeModel>
	{
		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001F4A RID: 8010
		public abstract int BecomeInfantAge { get; }

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001F4B RID: 8011
		public abstract int BecomeChildAge { get; }

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001F4C RID: 8012
		public abstract int BecomeTeenagerAge { get; }

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001F4D RID: 8013
		public abstract int HeroComesOfAge { get; }

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001F4E RID: 8014
		public abstract int BecomeOldAge { get; }

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06001F4F RID: 8015
		public abstract int MiddleAdultHoodAge { get; }

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06001F50 RID: 8016
		public abstract int MaxAge { get; }

		// Token: 0x06001F51 RID: 8017
		public abstract void GetAgeLimitForLocation(CharacterObject character, out int minimumAge, out int maximumAge, string additionalTags = "");
	}
}

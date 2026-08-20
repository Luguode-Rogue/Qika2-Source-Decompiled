using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;

namespace TaleWorlds.CampaignSystem.GameComponents
{
	// Token: 0x0200016A RID: 362
	public class DefaultValuationModel : ValuationModel
	{
		// Token: 0x06001B8E RID: 7054 RVA: 0x0008EA73 File Offset: 0x0008CC73
		public override float GetMilitaryValueOfParty(MobileParty party)
		{
			return party.Party.CalculateCurrentStrength() * 15f;
		}

		// Token: 0x06001B8F RID: 7055 RVA: 0x0008EA86 File Offset: 0x0008CC86
		public override float GetValueOfTroop(CharacterObject troop)
		{
			return troop.GetPower() * 15f;
		}

		// Token: 0x06001B90 RID: 7056 RVA: 0x0008EA94 File Offset: 0x0008CC94
		public override float GetValueOfHero(Hero hero)
		{
			if (hero.Clan != null)
			{
				return ((float)hero.Clan.Gold * 0.15f + (float)((1 + hero.Clan.Tier * hero.Clan.Tier) * 500)) * ((hero.Clan.Leader == hero) ? 4f : 1f);
			}
			return 500f;
		}
	}
}

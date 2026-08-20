using System;
using TaleWorlds.CampaignSystem.Actions;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000447 RID: 1095
	public class PartyConfigurationCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004641 RID: 17985 RVA: 0x00155F4C File Offset: 0x0015414C
		public override void RegisterEvents()
		{
			CampaignEvents.OnHeroChangedClanEvent.AddNonSerializedListener(this, new Action<Hero, Clan>(this.OnHeroChangedClan));
			CampaignEvents.OnBeforePlayerCharacterChangedEvent.AddNonSerializedListener(this, new Action<Hero, Hero>(this.OnBeforePlayerCharacterChanged));
			CampaignEvents.CompanionRemoved.AddNonSerializedListener(this, new Action<Hero, RemoveCompanionAction.RemoveCompanionDetail>(this.OnCompanionRemoved));
		}

		// Token: 0x06004642 RID: 17986 RVA: 0x00155F9E File Offset: 0x0015419E
		private void OnCompanionRemoved(Hero hero, RemoveCompanionAction.RemoveCompanionDetail detail)
		{
			if (hero != null)
			{
				hero.ResetPartyConfiguration();
			}
		}

		// Token: 0x06004643 RID: 17987 RVA: 0x00155FA9 File Offset: 0x001541A9
		private void OnBeforePlayerCharacterChanged(Hero _, Hero hero)
		{
			if (hero != null)
			{
				hero.ResetPartyConfiguration();
			}
		}

		// Token: 0x06004644 RID: 17988 RVA: 0x00155FB4 File Offset: 0x001541B4
		private void OnHeroChangedClan(Hero hero, Clan clan)
		{
			if (clan == Clan.PlayerClan)
			{
				hero.ResetPartyConfiguration();
			}
		}

		// Token: 0x06004645 RID: 17989 RVA: 0x00155FC4 File Offset: 0x001541C4
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

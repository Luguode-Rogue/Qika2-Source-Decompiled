using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x02000485 RID: 1157
	public class CommentOnPlayerMeetLordBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AE9 RID: 19177 RVA: 0x00179839 File Offset: 0x00177A39
		public override void RegisterEvents()
		{
			CampaignEvents.OnPlayerMetHeroEvent.AddNonSerializedListener(this, new Action<Hero>(this.OnPlayerMetCharacter));
		}

		// Token: 0x06004AEA RID: 19178 RVA: 0x00179852 File Offset: 0x00177A52
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004AEB RID: 19179 RVA: 0x00179854 File Offset: 0x00177A54
		private void OnPlayerMetCharacter(Hero hero)
		{
			if (hero.Mother != Hero.MainHero && hero.Father != Hero.MainHero)
			{
				LogEntry.AddLogEntry(new PlayerMeetLordLogEntry(hero));
			}
		}
	}
}

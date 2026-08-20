using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x02000476 RID: 1142
	public class CommentCharacterBornBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AAC RID: 19116 RVA: 0x00179183 File Offset: 0x00177383
		public override void RegisterEvents()
		{
			CampaignEvents.HeroCreated.AddNonSerializedListener(this, new Action<Hero, bool>(this.HeroCreated));
		}

		// Token: 0x06004AAD RID: 19117 RVA: 0x0017919C File Offset: 0x0017739C
		private void HeroCreated(Hero hero, bool isBornNaturally)
		{
			if (isBornNaturally)
			{
				LogEntry.AddLogEntry(new CharacterBornLogEntry(hero));
			}
		}

		// Token: 0x06004AAE RID: 19118 RVA: 0x001791AC File Offset: 0x001773AC
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

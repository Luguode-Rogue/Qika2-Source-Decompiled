using System;
using TaleWorlds.CampaignSystem.LogEntries;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x0200047F RID: 1151
	public class CommentOnDefeatCharacterBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AD1 RID: 19153 RVA: 0x0017965D File Offset: 0x0017785D
		public override void RegisterEvents()
		{
			CampaignEvents.CharacterDefeated.AddNonSerializedListener(this, new Action<Hero, Hero>(this.OnCharacterDefeated));
		}

		// Token: 0x06004AD2 RID: 19154 RVA: 0x00179676 File Offset: 0x00177876
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004AD3 RID: 19155 RVA: 0x00179678 File Offset: 0x00177878
		private void OnCharacterDefeated(Hero winner, Hero loser)
		{
			LogEntry.AddLogEntry(new DefeatCharacterLogEntry(winner, loser));
		}
	}
}

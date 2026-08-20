using System;
using System.Linq;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.MapNotificationTypes;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors.CommentBehaviors
{
	// Token: 0x0200047B RID: 1147
	public class CommentOnCharacterKilledBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004AC0 RID: 19136 RVA: 0x00179409 File Offset: 0x00177609
		public override void RegisterEvents()
		{
			CampaignEvents.BeforeHeroKilledEvent.AddNonSerializedListener(this, new Action<Hero, Hero, KillCharacterAction.KillCharacterActionDetail, bool>(this.OnBeforeHeroKilled));
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x00179422 File Offset: 0x00177622
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x00179424 File Offset: 0x00177624
		private void OnBeforeHeroKilled(Hero victim, Hero killer, KillCharacterAction.KillCharacterActionDetail detail, bool showNotification)
		{
			if (victim.Clan != null && !Clan.BanditFactions.Contains(victim.Clan))
			{
				CharacterKilledLogEntry characterKilledLogEntry = new CharacterKilledLogEntry(victim, killer, detail);
				LogEntry.AddLogEntry(characterKilledLogEntry);
				if (this.IsRelatedToPlayer(victim) && (detail != KillCharacterAction.KillCharacterActionDetail.Executed || killer != Hero.MainHero) && (detail != KillCharacterAction.KillCharacterActionDetail.Executed || !killer.Clan.HasBloodFeudWithPlayer))
				{
					Campaign.Current.CampaignInformationManager.NewMapNoticeAdded(new DeathMapNotification(victim, killer, characterKilledLogEntry.GetEncyclopediaText(), detail, CampaignTime.Now));
				}
			}
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x001794A4 File Offset: 0x001776A4
		private bool IsRelatedToPlayer(Hero victim)
		{
			bool flag = victim == Hero.MainHero.Mother || victim == Hero.MainHero.Father || victim == Hero.MainHero.Spouse || victim == Hero.MainHero;
			if (!flag)
			{
				foreach (Hero hero in Hero.MainHero.Children)
				{
					if (victim == hero)
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				foreach (Hero hero2 in Hero.MainHero.Siblings)
				{
					if (victim == hero2)
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}
	}
}

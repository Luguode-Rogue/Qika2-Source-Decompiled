using System;
using SandBox.Conversation;
using SandBox.Missions.AgentBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Settlements.Locations;

namespace SandBox.CampaignBehaviors
{
	// Token: 0x020000D8 RID: 216
	internal class CompanionDismissCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x060009CC RID: 2508 RVA: 0x00048E7F File Offset: 0x0004707F
		public override void RegisterEvents()
		{
			CampaignEvents.CompanionRemoved.AddNonSerializedListener(this, new Action<Hero, RemoveCompanionAction.RemoveCompanionDetail>(this.OnCompanionRemoved));
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x00048E98 File Offset: 0x00047098
		private void OnCompanionRemoved(Hero companion, RemoveCompanionAction.RemoveCompanionDetail detail)
		{
			if (LocationComplex.Current != null)
			{
				LocationComplex.Current.RemoveCharacterIfExists(companion);
			}
			if (PlayerEncounter.LocationEncounter != null)
			{
				PlayerEncounter.LocationEncounter.RemoveAccompanyingCharacter(companion);
			}
			if (detail == RemoveCompanionAction.RemoveCompanionDetail.Fire && Hero.MainHero.CurrentSettlement != null)
			{
				AgentNavigator agentNavigator = ConversationMission.OneToOneConversationAgent.GetComponent<CampaignAgentComponent>().AgentNavigator;
				if (((agentNavigator != null) ? agentNavigator.GetActiveBehavior() : null) is FollowAgentBehavior)
				{
					agentNavigator.GetBehaviorGroup<DailyBehaviorGroup>().RemoveBehavior<FollowAgentBehavior>();
				}
			}
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00048F06 File Offset: 0x00047106
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

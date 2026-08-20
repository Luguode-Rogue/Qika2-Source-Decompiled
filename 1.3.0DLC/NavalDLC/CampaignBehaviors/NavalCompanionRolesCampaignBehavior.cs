using System;
using Helpers;
using SandBox.CampaignBehaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016A RID: 362
	public class NavalCompanionRolesCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06001802 RID: 6146 RVA: 0x000A45C9 File Offset: 0x000A27C9
		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnSessionLaunched));
		}

		// Token: 0x06001803 RID: 6147 RVA: 0x000A45E2 File Offset: 0x000A27E2
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x06001804 RID: 6148 RVA: 0x000A45E4 File Offset: 0x000A27E4
		public void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
		{
			this.AddDialogs(campaignGameStarter);
		}

		// Token: 0x06001805 RID: 6149 RVA: 0x000A45F0 File Offset: 0x000A27F0
		private void AddDialogs(CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddPlayerLine("companion_becomes_first_mate", "companion_roles", "companion_okay", "{=FRTvNn9Q}I no longer need you as First Mate.", new ConversationSentence.OnConditionDelegate(this.companion_fire_first_mate_on_condition), new ConversationSentence.OnConsequenceDelegate(this.remove_first_mate_role_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_becomes_navigator", "companion_roles", "companion_okay", "{=1dO4mgZI}I no longer need you as Navigator.", new ConversationSentence.OnConditionDelegate(this.companion_fire_navigator_on_condition), new ConversationSentence.OnConsequenceDelegate(this.remove_navigator_role_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_becomes_first_mate_2", "companion_roles", "give_companion_roles", "{=fqva0OdY}First Mate {CURRENTLY_HELD_FIRST_MATE}", new ConversationSentence.OnConditionDelegate(this.companion_becomes_first_mate_on_condition), new ConversationSentence.OnConsequenceDelegate(this.companion_becomes_first_mate_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(this.companion_becomes_first_mate_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("companion_becomes_navigator_2", "companion_roles", "give_companion_roles", "{=jjISJIcf}Navigator {CURRENTLY_HELD_NAVIGATOR}", new ConversationSentence.OnConditionDelegate(this.companion_becomes_navigator_on_condition), new ConversationSentence.OnConsequenceDelegate(this.companion_becomes_navigator_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(this.companion_becomes_navigator_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("companion_becomes_first_mate_3", "too_many_roles_responses", "companion_okay_to_role_selection", "{=FRTvNn9Q}I no longer need you as First Mate.", new ConversationSentence.OnConditionDelegate(this.companion_fire_first_mate_on_condition), new ConversationSentence.OnConsequenceDelegate(this.remove_first_mate_role_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("companion_becomes_navigator_3", "too_many_roles_responses", "companion_okay_to_role_selection", "{=1dO4mgZI}I no longer need you as Navigator.", new ConversationSentence.OnConditionDelegate(this.companion_fire_navigator_on_condition), new ConversationSentence.OnConsequenceDelegate(this.remove_navigator_role_on_consequence), 100, null, null);
			campaignGameStarter.AddPlayerLine("tavernkeeper_companion_info_player_select_first_mate", "tavernkeeper_list_companion_types", "player_selected_companion_type", "{=bdMwsaY6}I need a first mate who can enforce discipline and keep the ship battle-ready.", null, new ConversationSentence.OnConsequenceDelegate(this.tavernkeeper_companion_info_player_select_first_mate_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(NavalCompanionRolesCampaignBehavior.companion_type_select_clickable_condition), null);
			campaignGameStarter.AddPlayerLine("tavernkeeper_companion_info_player_select_navigator", "tavernkeeper_list_companion_types", "player_selected_companion_type", "{=bzoUl6DI}I need a navigator who knows winds, currents and coasts, and can help me sail swiftly.", null, new ConversationSentence.OnConsequenceDelegate(this.tavernkeeper_companion_info_player_select_navigator_on_consequence), 100, new ConversationSentence.OnClickableConditionDelegate(NavalCompanionRolesCampaignBehavior.companion_type_select_clickable_condition), null);
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x000A47CB File Offset: 0x000A29CB
		private bool companion_becomes_first_mate_clickable_condition(out TextObject explanation)
		{
			return this.party_role_assignment_clickable_condition(PartyRole.FirstMate, out explanation);
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x000A47D8 File Offset: 0x000A29D8
		private bool companion_becomes_first_mate_on_condition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			Hero roleHolder = oneToOneConversationHero.PartyBelongedTo.GetRoleHolder(PartyRole.FirstMate);
			if (roleHolder != null)
			{
				TextObject textObject = new TextObject("{=QEp8t8u0}(Currently held by {COMPANION.LINK})", null);
				StringHelpers.SetCharacterProperties("COMPANION", roleHolder.CharacterObject, textObject, false);
				MBTextManager.SetTextVariable("CURRENTLY_HELD_FIRST_MATE", textObject, false);
			}
			else
			{
				MBTextManager.SetTextVariable("CURRENTLY_HELD_FIRST_MATE", "{=kNQMkh3j}(Currently unassigned)", false);
			}
			return roleHolder != oneToOneConversationHero;
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x000A4840 File Offset: 0x000A2A40
		private void companion_becomes_first_mate_on_consequence()
		{
			Hero.OneToOneConversationHero.PartyBelongedTo.SetPartyFirstMate(Hero.OneToOneConversationHero);
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x000A4856 File Offset: 0x000A2A56
		private bool companion_becomes_navigator_clickable_condition(out TextObject explanation)
		{
			return this.party_role_assignment_clickable_condition(PartyRole.Navigator, out explanation);
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x000A4864 File Offset: 0x000A2A64
		private bool companion_becomes_navigator_on_condition()
		{
			Hero oneToOneConversationHero = Hero.OneToOneConversationHero;
			Hero roleHolder = oneToOneConversationHero.PartyBelongedTo.GetRoleHolder(PartyRole.Navigator);
			if (roleHolder != null)
			{
				TextObject textObject = new TextObject("{=QEp8t8u0}(Currently held by {COMPANION.LINK})", null);
				StringHelpers.SetCharacterProperties("COMPANION", roleHolder.CharacterObject, textObject, false);
				MBTextManager.SetTextVariable("CURRENTLY_HELD_NAVIGATOR", textObject, false);
			}
			else
			{
				MBTextManager.SetTextVariable("CURRENTLY_HELD_NAVIGATOR", "{=kNQMkh3j}(Currently unassigned)", false);
			}
			return roleHolder != oneToOneConversationHero;
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x000A48CC File Offset: 0x000A2ACC
		private void companion_becomes_navigator_on_consequence()
		{
			Hero.OneToOneConversationHero.PartyBelongedTo.SetPartyNavigator(Hero.OneToOneConversationHero);
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x000A48E2 File Offset: 0x000A2AE2
		private bool companion_fire_first_mate_on_condition()
		{
			return this.CanFireHeroFromRole(PartyRole.FirstMate, Hero.OneToOneConversationHero);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x000A48F1 File Offset: 0x000A2AF1
		private bool companion_fire_navigator_on_condition()
		{
			return this.CanFireHeroFromRole(PartyRole.Navigator, Hero.OneToOneConversationHero);
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x000A4900 File Offset: 0x000A2B00
		private void remove_first_mate_role_on_consequence()
		{
			Hero.OneToOneConversationHero.PartyBelongedTo.RemovePartyRoleOfHero(Hero.OneToOneConversationHero, PartyRole.FirstMate);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x000A4918 File Offset: 0x000A2B18
		private void remove_navigator_role_on_consequence()
		{
			Hero.OneToOneConversationHero.PartyBelongedTo.RemovePartyRoleOfHero(Hero.OneToOneConversationHero, PartyRole.Navigator);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x000A4930 File Offset: 0x000A2B30
		private bool party_role_assignment_clickable_condition(PartyRole role, out TextObject explanation)
		{
			bool flag = Campaign.Current.Models.ClanMemberPartyRoleModel.IsHeroAssignableForPartyRoleInParty(role, Hero.OneToOneConversationHero, Hero.OneToOneConversationHero.PartyBelongedTo);
			if (!flag)
			{
				explanation = new TextObject("{=zcTOL3gI}Not eligible for the role.", null);
				return flag;
			}
			explanation = TextObject.GetEmpty();
			return flag;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x000A496E File Offset: 0x000A2B6E
		private bool CanFireHeroFromRole(PartyRole role, Hero hero)
		{
			return hero.PartyBelongedTo.GetRoleHolder(role) == hero && hero != hero.PartyBelongedTo.LeaderHero;
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x000A4994 File Offset: 0x000A2B94
		private void tavernkeeper_companion_info_player_select_first_mate_on_consequence()
		{
			TavernEmployeesCampaignBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<TavernEmployeesCampaignBehavior>();
			if (behavior != null)
			{
				behavior.FindCompanionWithType(PartyRole.FirstMate);
				return;
			}
			Debug.FailedAssert("TavernEmployeesCampaignBehavior does not exist!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\NavalCompanionRolesCampaignBehavior.cs", "tavernkeeper_companion_info_player_select_first_mate_on_consequence", 159);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x000A49D8 File Offset: 0x000A2BD8
		private void tavernkeeper_companion_info_player_select_navigator_on_consequence()
		{
			TavernEmployeesCampaignBehavior behavior = Campaign.Current.CampaignBehaviorManager.GetBehavior<TavernEmployeesCampaignBehavior>();
			if (behavior != null)
			{
				behavior.FindCompanionWithType(PartyRole.Navigator);
				return;
			}
			Debug.FailedAssert("TavernEmployeesCampaignBehavior does not exist!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\CampaignBehaviors\\NavalCompanionRolesCampaignBehavior.cs", "tavernkeeper_companion_info_player_select_navigator_on_consequence", 172);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x000A4A1A File Offset: 0x000A2C1A
		private static bool companion_type_select_clickable_condition(out TextObject explanation)
		{
			explanation = new TextObject("{=!}{COMPANION_INQUIRY_COST}{GOLD_ICON}.", null);
			MBTextManager.SetTextVariable("COMPANION_INQUIRY_COST", 2);
			if (Hero.MainHero.Gold < 2)
			{
				explanation = new TextObject("{=xVZVYNan}You don't have enough{GOLD_ICON}.", null);
				return false;
			}
			return true;
		}
	}
}

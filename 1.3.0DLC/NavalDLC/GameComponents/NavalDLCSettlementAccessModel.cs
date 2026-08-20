using System;
using NavalDLC.Storyline;
using NavalDLC.Storyline.Quests;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000131 RID: 305
	public class NavalDLCSettlementAccessModel : SettlementAccessModel
	{
		// Token: 0x0600152E RID: 5422 RVA: 0x00095A10 File Offset: 0x00093C10
		public override bool CanMainHeroAccessLocation(Settlement settlement, string locationId, out bool disableOption, out TextObject disabledText)
		{
			if (locationId.Equals("center"))
			{
				if (NavalStorylineData.IsNavalStoryLineActive())
				{
					disableOption = true;
					disabledText = new TextObject("{=ILnr9eCQ}Door is locked!", null);
					return false;
				}
			}
			else if (locationId == "port")
			{
				return this.CanMainHeroEnterPort(settlement, out disabledText, out disableOption);
			}
			return base.BaseModel.CanMainHeroAccessLocation(settlement, locationId, out disableOption, out disabledText);
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x00095A6C File Offset: 0x00093C6C
		public override void CanMainHeroEnterSettlement(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterSettlement(settlement, out accessDetails);
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x00095A7B File Offset: 0x00093C7B
		public override void CanMainHeroEnterLordsHall(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterLordsHall(settlement, out accessDetails);
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x00095A8A File Offset: 0x00093C8A
		public override void CanMainHeroEnterDungeon(Settlement settlement, out SettlementAccessModel.AccessDetails accessDetails)
		{
			base.BaseModel.CanMainHeroEnterDungeon(settlement, out accessDetails);
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00095A99 File Offset: 0x00093C99
		public override bool CanMainHeroDoSettlementAction(Settlement settlement, SettlementAccessModel.SettlementAction settlementAction, out bool disableOption, out TextObject disabledText)
		{
			if (settlement.IsVillage && MobileParty.MainParty.IsCurrentlyAtSea && settlementAction == SettlementAccessModel.SettlementAction.WaitInSettlement)
			{
				disableOption = true;
				disabledText = new TextObject("{=qVbAvzJM}You cannot wait in the village while you are at sea.", null);
				return false;
			}
			return base.BaseModel.CanMainHeroDoSettlementAction(settlement, settlementAction, out disableOption, out disabledText);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x00095AD6 File Offset: 0x00093CD6
		public override bool IsRequestMeetingOptionAvailable(Settlement settlement, out bool disableOption, out TextObject disabledText)
		{
			if (MobileParty.MainParty.IsCurrentlyAtSea)
			{
				disableOption = true;
				disabledText = new TextObject("{=W0YmExzK}You can not request a meeting while you are at sea.", null);
				return true;
			}
			return base.BaseModel.IsRequestMeetingOptionAvailable(settlement, out disableOption, out disabledText);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00095B04 File Offset: 0x00093D04
		private bool CanMainHeroEnterPort(Settlement settlement, out TextObject disabledText, out bool disableOption)
		{
			bool result = true;
			disabledText = TextObject.GetEmpty();
			disableOption = false;
			if (Settlement.CurrentSettlement == NavalStorylineData.HomeSettlement && Campaign.Current.QuestManager.IsThereActiveQuestWithType(typeof(SpeakToGunnarAndSisterQuest)) && Mission.Current != null)
			{
				result = false;
				disableOption = true;
				disabledText = new TextObject("{=UjERCi2F}This feature is disabled.", null);
			}
			else if (Campaign.Current.IsMainHeroDisguised)
			{
				if (Mission.Current == null)
				{
					disabledText = new TextObject("{=i1npbbc4}You cannot enter the port while in disguise.", null);
				}
				else
				{
					disabledText = new TextObject("{=ILnr9eCQ}Door is locked!", null);
				}
				result = false;
				disableOption = true;
			}
			return result;
		}
	}
}

using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x0200045D RID: 1117
	public class RecruitPrisonersCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x06004827 RID: 18471 RVA: 0x00164EDC File Offset: 0x001630DC
		public override void RegisterEvents()
		{
			CampaignEvents.OnMainPartyPrisonerRecruitedEvent.AddNonSerializedListener(this, new Action<FlattenedTroopRoster>(this.OnMainPartyPrisonerRecruited));
			CampaignEvents.DailyTickPartyEvent.AddNonSerializedListener(this, new Action<MobileParty>(this.DailyTickAIMobileParty));
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.HourlyTickMainParty));
		}

		// Token: 0x06004828 RID: 18472 RVA: 0x00164F30 File Offset: 0x00163130
		private void HourlyTickMainParty()
		{
			MobileParty mainParty = MobileParty.MainParty;
			TroopRoster memberRoster = mainParty.MemberRoster;
			TroopRoster prisonRoster = mainParty.PrisonRoster;
			if (memberRoster.Count != 0 && memberRoster.TotalManCount > 0 && prisonRoster.Count != 0 && prisonRoster.TotalRegulars > 0 && mainParty.MapEvent == null)
			{
				int num = MBRandom.RandomInt(0, prisonRoster.Count);
				bool flag = false;
				for (int i = num; i < prisonRoster.Count + num; i++)
				{
					int index = i % prisonRoster.Count;
					CharacterObject characterAtIndex = prisonRoster.GetCharacterAtIndex(index);
					if (characterAtIndex.IsRegular)
					{
						CharacterObject characterObject = characterAtIndex;
						int elementNumber = mainParty.PrisonRoster.GetElementNumber(index);
						int num2 = Campaign.Current.Models.PrisonerRecruitmentCalculationModel.CalculateRecruitableNumber(mainParty.Party, characterObject);
						if (!flag && num2 < elementNumber)
						{
							flag = this.GenerateConformityForTroop(mainParty, characterObject, 1);
						}
					}
					if (flag)
					{
						break;
					}
				}
			}
		}

		// Token: 0x06004829 RID: 18473 RVA: 0x0016501C File Offset: 0x0016321C
		private void DailyTickAIMobileParty(MobileParty mobileParty)
		{
			if (!mobileParty.IsMainParty && mobileParty.IsLordParty && mobileParty.MapEvent == null)
			{
				TroopRoster prisonRoster = mobileParty.PrisonRoster;
				if (prisonRoster.Count != 0 && prisonRoster.TotalRegulars > 0)
				{
					int num = MBRandom.RandomInt(0, prisonRoster.Count);
					bool flag = false;
					for (int i = num; i < prisonRoster.Count + num; i++)
					{
						int index = i % prisonRoster.Count;
						CharacterObject characterAtIndex = prisonRoster.GetCharacterAtIndex(index);
						if (characterAtIndex.IsRegular)
						{
							CharacterObject characterObject = characterAtIndex;
							int elementNumber = mobileParty.PrisonRoster.GetElementNumber(index);
							int num2 = Campaign.Current.Models.PrisonerRecruitmentCalculationModel.CalculateRecruitableNumber(mobileParty.Party, characterObject);
							if (!flag && num2 < elementNumber)
							{
								flag = this.GenerateConformityForTroop(mobileParty, characterObject, CampaignTime.HoursInDay);
							}
							if (Campaign.Current.Models.PrisonerRecruitmentCalculationModel.ShouldPartyRecruitPrisoners(mobileParty.Party))
							{
								int conformityCost;
								if (this.IsPrisonerRecruitable(mobileParty, characterObject, out conformityCost))
								{
									int num3 = mobileParty.Party.PartySizeLimit - mobileParty.MemberRoster.TotalManCount;
									int num4 = MathF.Min((num3 > 0) ? ((num3 > num2) ? num2 : num3) : 0, prisonRoster.GetElementNumber(characterObject));
									int characterWage = Campaign.Current.Models.PartyWageModel.GetCharacterWage(characterObject);
									num4 = MathF.Min(num4, mobileParty.GetAvailableWageBudget() / characterWage);
									if (num4 > 0)
									{
										this.RecruitPrisonersAi(mobileParty, characterObject, num4, conformityCost);
									}
								}
							}
							else if (flag)
							{
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600482A RID: 18474 RVA: 0x001651A4 File Offset: 0x001633A4
		private bool GenerateConformityForTroop(MobileParty mobileParty, CharacterObject troop, int hours = 1)
		{
			int xpAmount = Campaign.Current.Models.PrisonerRecruitmentCalculationModel.GetConformityChangePerHour(mobileParty.Party, troop).RoundedResultNumber * hours;
			mobileParty.PrisonRoster.AddXpToTroop(troop, xpAmount);
			return true;
		}

		// Token: 0x0600482B RID: 18475 RVA: 0x001651E8 File Offset: 0x001633E8
		private void ApplyPrisonerRecruitmentEffects(MobileParty mobileParty, CharacterObject troop, int num)
		{
			float prisonerRecruitmentMoraleEffect = Campaign.Current.Models.PrisonerRecruitmentCalculationModel.GetPrisonerRecruitmentMoraleEffect(mobileParty.Party, troop, num);
			mobileParty.RecentEventsMorale += prisonerRecruitmentMoraleEffect;
		}

		// Token: 0x0600482C RID: 18476 RVA: 0x00165220 File Offset: 0x00163420
		private void RecruitPrisonersAi(MobileParty mobileParty, CharacterObject troop, int num, int conformityCost)
		{
			mobileParty.PrisonRoster.GetElementNumber(troop);
			mobileParty.PrisonRoster.GetElementXp(troop);
			mobileParty.PrisonRoster.AddToCounts(troop, -num, false, 0, -conformityCost * num, true, -1);
			mobileParty.MemberRoster.AddToCounts(troop, num, false, 0, 0, true, -1);
			CampaignEventDispatcher.Instance.OnTroopRecruited(mobileParty.LeaderHero, null, null, troop, num);
			this.ApplyPrisonerRecruitmentEffects(mobileParty, troop, num);
		}

		// Token: 0x0600482D RID: 18477 RVA: 0x0016528F File Offset: 0x0016348F
		private bool IsPrisonerRecruitable(MobileParty mobileParty, CharacterObject character, out int conformityNeeded)
		{
			return Campaign.Current.Models.PrisonerRecruitmentCalculationModel.IsPrisonerRecruitable(mobileParty.Party, character, out conformityNeeded);
		}

		// Token: 0x0600482E RID: 18478 RVA: 0x001652B0 File Offset: 0x001634B0
		private void OnMainPartyPrisonerRecruited(FlattenedTroopRoster flattenedTroopRosters)
		{
			foreach (CharacterObject characterObject in flattenedTroopRosters.Troops)
			{
				CampaignEventDispatcher.Instance.OnUnitRecruited(characterObject, 1);
				this.ApplyPrisonerRecruitmentEffects(MobileParty.MainParty, characterObject, 1);
			}
		}

		// Token: 0x0600482F RID: 18479 RVA: 0x00165310 File Offset: 0x00163510
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

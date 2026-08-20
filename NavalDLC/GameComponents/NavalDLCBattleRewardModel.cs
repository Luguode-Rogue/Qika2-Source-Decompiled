using System;
using System.Collections.Generic;
using System.Linq;
using Helpers;
using NavalDLC.CampaignBehaviors;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.LinQuick;

namespace NavalDLC.GameComponents
{
	// Token: 0x0200010D RID: 269
	public class NavalDLCBattleRewardModel : BattleRewardModel
	{
		// Token: 0x060013B9 RID: 5049 RVA: 0x0008EFFA File Offset: 0x0008D1FA
		public override int CalculateGoldLossAfterDefeat(Hero partyLeaderHero)
		{
			return base.BaseModel.CalculateGoldLossAfterDefeat(partyLeaderHero);
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0008F008 File Offset: 0x0008D208
		public override ExplainedNumber CalculateInfluenceGain(PartyBase winnerParty, float influenceValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float influenceMultiplierForWinnerSide, bool includeDescriptions)
		{
			return base.BaseModel.CalculateInfluenceGain(winnerParty, influenceValueOfBattleForWinnerSide, contributionShareOfWinnerParty, influenceMultiplierForWinnerSide, includeDescriptions);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0008F01C File Offset: 0x0008D21C
		public override float CalculateMoraleChangeOnRoundVictory(PartyBase party, MapEventSide partySide, BattleSideEnum roundWinner)
		{
			return base.BaseModel.CalculateMoraleChangeOnRoundVictory(party, partySide, roundWinner);
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0008F02C File Offset: 0x0008D22C
		public override ExplainedNumber CalculateMoraleGainVictory(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, bool includeDescriptions)
		{
			return base.BaseModel.CalculateMoraleGainVictory(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, includeDescriptions);
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0008F03E File Offset: 0x0008D23E
		public override int CalculatePlunderedGoldAmountFromDefeatedParty(PartyBase defeatedParty)
		{
			return base.BaseModel.CalculatePlunderedGoldAmountFromDefeatedParty(defeatedParty);
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0008F04C File Offset: 0x0008D24C
		public override ExplainedNumber CalculateRenownGain(PartyBase winnerParty, float renownValueOfBattleForWinnerSide, float contributionShareOfWinnerParty, float renownMultiplierForWinnerSide, bool includeDescriptions)
		{
			return base.BaseModel.CalculateRenownGain(winnerParty, renownValueOfBattleForWinnerSide, contributionShareOfWinnerParty, renownMultiplierForWinnerSide, includeDescriptions);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0008F060 File Offset: 0x0008D260
		public override float GetAITradePenalty()
		{
			return base.BaseModel.GetAITradePenalty();
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0008F06D File Offset: 0x0008D26D
		public override float GetBannerLootChanceFromDefeatedHero(Hero defeatedHero)
		{
			return base.BaseModel.GetBannerLootChanceFromDefeatedHero(defeatedHero);
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0008F07B File Offset: 0x0008D27B
		public override ItemObject GetBannerRewardForWinningMapEvent(MapEvent mapEvent)
		{
			return base.BaseModel.GetBannerRewardForWinningMapEvent(mapEvent);
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0008F089 File Offset: 0x0008D289
		public override float GetExpectedLootedItemValueFromCasualty(Hero winnerPartyLeaderHero, CharacterObject casualtyCharacter)
		{
			return base.BaseModel.GetExpectedLootedItemValueFromCasualty(winnerPartyLeaderHero, casualtyCharacter);
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0008F098 File Offset: 0x0008D298
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootCasualtyChances(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			return base.BaseModel.GetLootCasualtyChances(winnerParties, defeatedParty);
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0008F0A7 File Offset: 0x0008D2A7
		public override EquipmentElement GetLootedItemFromTroop(CharacterObject character, float targetValue)
		{
			return base.BaseModel.GetLootedItemFromTroop(character, targetValue);
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0008F0B6 File Offset: 0x0008D2B6
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootGoldChances(MBReadOnlyList<MapEventParty> winnerParties)
		{
			return base.BaseModel.GetLootGoldChances(winnerParties);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0008F0C4 File Offset: 0x0008D2C4
		public override MBList<KeyValuePair<MapEventParty, float>> GetLootItemChancesForWinnerParties(MBReadOnlyList<MapEventParty> winnerParties, PartyBase defeatedParty)
		{
			MBList<KeyValuePair<MapEventParty, float>> lootItemChancesForWinnerParties = base.BaseModel.GetLootItemChancesForWinnerParties(winnerParties, defeatedParty);
			if (defeatedParty.IsMobile && (defeatedParty.MobileParty.IsCaravan || defeatedParty.MobileParty.IsVillager))
			{
				for (int i = 0; i < lootItemChancesForWinnerParties.Count; i++)
				{
					PartyBase party = lootItemChancesForWinnerParties[i].Key.Party;
					ExplainedNumber explainedNumber = new ExplainedNumber(lootItemChancesForWinnerParties[i].Value, false, null);
					FeatHelper.ApplyCultureFeat(party, NavalCulturalFeats.NordHostileActionBonusFeat, ref explainedNumber);
					if (defeatedParty.MobileParty.IsCaravan && defeatedParty.MobileParty.CaravanPartyComponent.CanHaveNavalNavigationCapability)
					{
						PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.PiratesProwess, party.MobileParty, false, ref explainedNumber);
					}
					lootItemChancesForWinnerParties[i] = new KeyValuePair<MapEventParty, float>(lootItemChancesForWinnerParties[i].Key, explainedNumber.ResultNumber);
				}
			}
			return lootItemChancesForWinnerParties;
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0008F1B4 File Offset: 0x0008D3B4
		public override void GetCaptureMemberChancesForWinnerParties(MapEvent endedMapEvent, MBReadOnlyList<MapEventParty> winnerParties, out MBList<KeyValuePair<MapEventParty, float>> woundedMemberChances, out MBList<KeyValuePair<MapEventParty, float>> healthyMemberChances)
		{
			woundedMemberChances = new MBList<KeyValuePair<MapEventParty, float>>();
			healthyMemberChances = new MBList<KeyValuePair<MapEventParty, float>>();
			base.BaseModel.GetCaptureMemberChancesForWinnerParties(endedMapEvent, winnerParties, out woundedMemberChances, out healthyMemberChances);
			float num = 0f;
			for (int i = 0; i < woundedMemberChances.Count; i++)
			{
				KeyValuePair<MapEventParty, float> keyValuePair = woundedMemberChances[i];
				MapEventParty key = keyValuePair.Key;
				ExplainedNumber explainedNumber = new ExplainedNumber(keyValuePair.Value, false, null);
				if (key.Party.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.RiverRaider, key.Party.MobileParty, false, ref explainedNumber);
				}
				woundedMemberChances[i] = new KeyValuePair<MapEventParty, float>(key, explainedNumber.ResultNumber);
				num += woundedMemberChances[i].Value;
			}
			if (num > 0f)
			{
				for (int j = 0; j < woundedMemberChances.Count; j++)
				{
					woundedMemberChances[j] = new KeyValuePair<MapEventParty, float>(woundedMemberChances[j].Key, woundedMemberChances[j].Value / num);
				}
			}
			num = 0f;
			for (int k = 0; k < healthyMemberChances.Count; k++)
			{
				KeyValuePair<MapEventParty, float> keyValuePair2 = healthyMemberChances[k];
				MapEventParty key2 = keyValuePair2.Key;
				ExplainedNumber explainedNumber2 = new ExplainedNumber(keyValuePair2.Value, false, null);
				if (key2.Party.IsMobile)
				{
					PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.RiverRaider, key2.Party.MobileParty, false, ref explainedNumber2);
				}
				healthyMemberChances[k] = new KeyValuePair<MapEventParty, float>(key2, explainedNumber2.ResultNumber);
				num += healthyMemberChances[k].Value;
			}
			if (num > 0f)
			{
				for (int l = 0; l < healthyMemberChances.Count; l++)
				{
					healthyMemberChances[l] = new KeyValuePair<MapEventParty, float>(healthyMemberChances[l].Key, healthyMemberChances[l].Value / num);
				}
			}
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0008F3AE File Offset: 0x0008D5AE
		public override MBReadOnlyList<KeyValuePair<MapEventParty, float>> GetLootPrisonerChances(MBReadOnlyList<MapEventParty> winnerParties, TroopRosterElement prisonerElement)
		{
			return base.BaseModel.GetLootPrisonerChances(winnerParties, prisonerElement);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0008F3BD File Offset: 0x0008D5BD
		public override float CalculateShipDamageAfterDefeat(Ship ship)
		{
			return ship.MaxHitPoints * MBRandom.RandomFloatRanged(0.2f, 0.5f);
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0008F3D8 File Offset: 0x0008D5D8
		public override MBReadOnlyList<KeyValuePair<Ship, MapEventParty>> DistributeDefeatedPartyShipsAmongWinners(MapEvent mapEvent, MBReadOnlyList<Ship> shipsToLoot, MBReadOnlyList<MapEventParty> winnerParties)
		{
			if (mapEvent.IsPlayerMapEvent && NavalStorylineData.IsNavalStoryLineActive())
			{
				return new MBReadOnlyList<KeyValuePair<Ship, MapEventParty>>();
			}
			Dictionary<Ship, MapEventParty> dictionary = new Dictionary<Ship, MapEventParty>();
			MBList<Ship> mblist = new MBList<Ship>();
			foreach (Ship ship in shipsToLoot)
			{
				dictionary.Add(ship, null);
				if (MBRandom.RandomFloat < 0.5f)
				{
					if (ship.CanEquipFigurehead)
					{
						ship.ChangeFigurehead(null);
					}
					mblist.Add(ship);
				}
			}
			IEnumerable<MapEventParty> source = winnerParties.WhereQ((MapEventParty x) => x.Party.IsMobile && x.Party.MobileParty.PartyComponent.CanHaveNavalNavigationCapability && !x.Party.MobileParty.IsPatrolParty);
			if (source.AnyQ<MapEventParty>())
			{
				float winnerPartiesTotalScoreForLootingShips = source.SumQ((MapEventParty x) => this.PartyLootShipScore(x));
				List<MapEventParty> list = source.OrderByQ((MapEventParty x) => (float)x.Party.Ships.Count + (1f - this.PartyLootShipScore(x) / winnerPartiesTotalScoreForLootingShips)).ToList<MapEventParty>();
				List<MapEventParty> source2 = new List<MapEventParty>();
				if (mblist.Count < list.Count)
				{
					source2 = list.GetRange(mblist.Count, list.Count - mblist.Count).ToList<MapEventParty>();
					list.RemoveRange(mblist.Count, list.Count - mblist.Count);
				}
				list = (from x in list
				orderby this.PartyLootShipScore(x) descending
				select x).ToList<MapEventParty>();
				if (source2.AnyQ<MapEventParty>())
				{
					list.AddRange((from x in source2
					orderby this.PartyLootShipScore(x) descending
					select x).ToList<MapEventParty>());
				}
				bool flag = true;
				while (flag && mblist.Count > 0)
				{
					flag = false;
					foreach (MapEventParty mapEventParty in list)
					{
						MBList<Ship> mblist2 = mapEventParty.Ships.ToMBList<Ship>();
						foreach (KeyValuePair<Ship, MapEventParty> keyValuePair in dictionary)
						{
							if (keyValuePair.Value == mapEventParty)
							{
								mblist2.Add(keyValuePair.Key);
							}
						}
						Ship shipToLootForWinnerParty = this.GetShipToLootForWinnerParty(mapEventParty, mblist2, mblist);
						if (shipToLootForWinnerParty != null)
						{
							flag = true;
							dictionary[shipToLootForWinnerParty] = mapEventParty;
							mblist.Remove(shipToLootForWinnerParty);
						}
						if (mblist.Count == 0)
						{
							break;
						}
					}
					if (mblist.Count > 0)
					{
						list = (from x in list
						orderby this.PartyLootShipScore(x) descending
						select x).ToList<MapEventParty>();
					}
				}
			}
			if (mblist.Count > 0)
			{
				if (winnerParties.AnyQ((MapEventParty x) => x.Party == PartyBase.MainParty))
				{
					mblist.Shuffle<Ship>();
					int num = dictionary.CountQ(delegate(KeyValuePair<Ship, MapEventParty> x)
					{
						MapEventParty value = x.Value;
						return ((value != null) ? value.Party : null) == PartyBase.MainParty;
					});
					if (mblist.Count + num > 25)
					{
						mblist = mblist.Take(25 - num).ToMBList<Ship>();
					}
					MapEventParty mapEventParty2 = winnerParties.Find((MapEventParty x) => x.Party == PartyBase.MainParty);
					int num2 = 0;
					foreach (MapEventParty mapEventParty3 in winnerParties)
					{
						int contributionToBattle = mapEventParty3.ContributionToBattle;
						num2 += contributionToBattle;
					}
					foreach (Ship key in mblist)
					{
						if (MBRandom.RandomInt(num2) >= mapEventParty2.ContributionToBattle)
						{
							break;
						}
						dictionary[key] = mapEventParty2;
					}
				}
			}
			return dictionary.ToMBList<KeyValuePair<Ship, MapEventParty>>();
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0008F7CC File Offset: 0x0008D9CC
		private float PartyLootShipScore(MapEventParty party)
		{
			ExplainedNumber explainedNumber = new ExplainedNumber((float)party.ContributionToBattle, false, null);
			explainedNumber.Add((float)party.Party.MemberRoster.TotalManCount, null, null);
			if (party.Party.LeaderHero != null)
			{
				Hero leaderHero = party.Party.LeaderHero;
				if (leaderHero.IsKingdomLeader)
				{
					explainedNumber.Add(50000f, null, null);
				}
				else if (leaderHero.IsClanLeader)
				{
					explainedNumber.Add(20000f, null, null);
				}
				if (leaderHero.Clan != null)
				{
					float value = MBMath.Map((float)leaderHero.Clan.Tier, (float)Campaign.Current.Models.ClanTierModel.MinClanTier, (float)Campaign.Current.Models.ClanTierModel.MaxClanTier, 5000f, 10000f);
					explainedNumber.Add(value, null, null);
				}
			}
			MobileParty mobileParty = party.Party.MobileParty;
			if (((mobileParty != null) ? mobileParty.ActualClan : null) != null)
			{
				float value2 = MBMath.Map((float)party.Party.MobileParty.ActualClan.Tier, (float)Campaign.Current.Models.ClanTierModel.MinClanTier, (float)Campaign.Current.Models.ClanTierModel.MaxClanTier, 5000f, 10000f);
				explainedNumber.Add(value2, null, null);
			}
			if (party.Party.IsMobile)
			{
				PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.GildedPurse, party.Party.MobileParty, true, ref explainedNumber);
			}
			return (float)explainedNumber.RoundedResultNumber;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0008F948 File Offset: 0x0008DB48
		private Ship GetShipToLootForWinnerParty(MapEventParty winnerParty, MBList<Ship> partyShipsToConsider, MBList<Ship> lootableShips)
		{
			float num = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(winnerParty.Party.MobileParty, partyShipsToConsider);
			Ship result = null;
			foreach (Ship ship in lootableShips)
			{
				if (Campaign.Current.Models.ShipDistributionModel.CanPartyTakeShip(winnerParty.Party, ship))
				{
					partyShipsToConsider.Add(ship);
					float scoreForPartyShipComposition = Campaign.Current.Models.ShipDistributionModel.GetScoreForPartyShipComposition(winnerParty.Party.MobileParty, partyShipsToConsider);
					partyShipsToConsider.Remove(ship);
					if (scoreForPartyShipComposition > num)
					{
						num = scoreForPartyShipComposition;
						result = ship;
					}
				}
			}
			return result;
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0008FA0C File Offset: 0x0008DC0C
		public override float GetMainPartyMemberScatterChance()
		{
			return base.BaseModel.GetMainPartyMemberScatterChance();
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x0008FA19 File Offset: 0x0008DC19
		public override int GetPlayerGainedRelationAmount(MapEvent mapEvent, Hero hero)
		{
			return base.BaseModel.GetPlayerGainedRelationAmount(mapEvent, hero);
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0008FA28 File Offset: 0x0008DC28
		public override float GetShipSiegeEngineHitMoraleEffect(Ship ship, SiegeEngineType siegeEngineType)
		{
			return 0f;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x0008FA30 File Offset: 0x0008DC30
		public override float GetSunkenShipMoraleEffect(PartyBase shipOwner, Ship ship)
		{
			float result = -2f;
			switch (ship.ShipHull.Type)
			{
			case ShipHull.ShipType.Light:
				result = -1f;
				break;
			case ShipHull.ShipType.Medium:
				result = -2f;
				break;
			case ShipHull.ShipType.Heavy:
				result = -3f;
				break;
			default:
				Debug.FailedAssert("Ship type not handled", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\NavalDLC\\GameComponents\\NavalDLCBattleRewardModel.cs", "GetSunkenShipMoraleEffect", 434);
				break;
			}
			return result;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x0008FA98 File Offset: 0x0008DC98
		public override MBReadOnlyList<MapEventParty> GetWinnerPartiesThatCanPlunderGoldFromShips(MBReadOnlyList<MapEventParty> winnerParties)
		{
			MBList<MapEventParty> mblist = new MBList<MapEventParty>();
			foreach (MapEventParty mapEventParty in winnerParties)
			{
				if (mapEventParty.Party != PartyBase.MainParty && mapEventParty.ContributionToBattle > 0 && mapEventParty.Party.IsMobile && !mapEventParty.Party.MobileParty.IsBandit && !mapEventParty.Party.MobileParty.IsCaravan)
				{
					mblist.Add(mapEventParty);
				}
			}
			return mblist;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x0008FB34 File Offset: 0x0008DD34
		public override Figurehead GetFigureheadLoot(MBReadOnlyList<MapEventParty> defeatedParties, PartyBase defeatedSideLeaderParty)
		{
			Figurehead result = null;
			if (this.CanUnlockFigurehead())
			{
				IEnumerable<Hero> heroes = defeatedParties.WhereQ((MapEventParty x) => x.Party.LeaderHero != null).SelectQ((MapEventParty x) => x.Party.LeaderHero);
				float figureheadDropChanceForHeroes = this.GetFigureheadDropChanceForHeroes(heroes);
				if (MBRandom.RandomFloat <= figureheadDropChanceForHeroes)
				{
					List<Figurehead> unlockedFigureheadsByMainHero = Campaign.Current.UnlockedFigureheadsByMainHero;
					List<ValueTuple<Figurehead, float>> list = new List<ValueTuple<Figurehead, float>>();
					foreach (MapEventParty mapEventParty in defeatedParties)
					{
						foreach (Ship ship in mapEventParty.Ships)
						{
							if (ship.Figurehead != null && !unlockedFigureheadsByMainHero.Contains(ship.Figurehead))
							{
								if (mapEventParty.Party == defeatedSideLeaderParty)
								{
									MobileParty mobileParty = defeatedSideLeaderParty.MobileParty;
									MobileParty mobileParty2;
									if (mobileParty == null)
									{
										mobileParty2 = null;
									}
									else
									{
										Army army = mobileParty.Army;
										mobileParty2 = ((army != null) ? army.LeaderParty : null);
									}
									if (mobileParty2 == defeatedSideLeaderParty.MobileParty)
									{
										list.Add(new ValueTuple<Figurehead, float>(ship.Figurehead, 0.2f));
										continue;
									}
								}
								list.Add(new ValueTuple<Figurehead, float>(ship.Figurehead, 0.1f));
							}
						}
					}
					return MBRandom.ChooseWeighted<Figurehead>(list);
				}
			}
			return result;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x0008FCC8 File Offset: 0x0008DEC8
		private bool CanUnlockFigurehead()
		{
			return Campaign.Current.GetCampaignBehavior<NavalDLCFigureheadCampaignBehavior>().LastFigureheadLootTime.ElapsedDaysUntilNow >= 8f;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x0008FCF8 File Offset: 0x0008DEF8
		private float GetFigureheadDropChanceForHeroes(IEnumerable<Hero> heroes)
		{
			float num = 0f;
			foreach (Hero hero in heroes)
			{
				IFaction mapFaction = hero.MapFaction;
				if (mapFaction != null && mapFaction.IsKingdomFaction && hero.MapFaction.Leader == hero)
				{
					num = 0.6f;
					break;
				}
				Clan clan = hero.Clan;
				if (((clan != null) ? clan.Leader : null) == hero && num < 0.5f)
				{
					num = 0.5f;
				}
				else if (hero.Clan != null && num < 0.4f)
				{
					num = 0.4f;
				}
			}
			return num;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x0008FDA8 File Offset: 0x0008DFA8
		public override bool CanTroopBeTakenPrisoner(CharacterObject troop)
		{
			return base.BaseModel.CanTroopBeTakenPrisoner(troop);
		}
	}
}

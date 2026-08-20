using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.ComponentInterfaces;
using NavalDLC.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000137 RID: 311
	public class NavalDLCShipDeploymentModel : ShipDeploymentModel
	{
		// Token: 0x06001560 RID: 5472 RVA: 0x00096378 File Offset: 0x00094578
		public override int GetShipDeploymentLimit(MobileParty party)
		{
			int num = ShipDeploymentModel.IgnoreDeploymentLimits ? 8 : 3;
			ExplainedNumber explainedNumber = new ExplainedNumber((float)num, false, null);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.PortAuthority, BattleEnvironment.Naval, party, true, ref explainedNumber);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.BlessingsOfTheSea, BattleEnvironment.Naval, party, true, ref explainedNumber);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Boatswain.MerchantFleet, BattleEnvironment.Naval, party, true, ref explainedNumber);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.Stormrider, BattleEnvironment.Naval, party, false, ref explainedNumber);
			PerkHelper.AddPerkBonusForParty(NavalPerks.Shipmaster.MasterAndCommander, BattleEnvironment.Naval, party, false, ref explainedNumber);
			return (int)explainedNumber.ResultNumber;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x000963F4 File Offset: 0x000945F4
		public override void GetMapEventPartiesOfPlayerTeams(MBReadOnlyList<MapEventParty> playerSideMapEventParties, bool isPlayerSergeant, out MapEventParty playerMapEventParty, out MBList<MapEventParty> playerTeamMapEventParties, out MBList<MapEventParty> playerAllyTeamMapEventParties)
		{
			MobileParty mainParty = MobileParty.MainParty;
			playerMapEventParty = playerSideMapEventParties.FirstOrDefault((MapEventParty mep) => !mep.IsNpcParty);
			Army army = mainParty.Army;
			playerTeamMapEventParties = new MBList<MapEventParty>();
			playerAllyTeamMapEventParties = new MBList<MapEventParty>();
			IBattleCombatant battleCombatant;
			bool flag = MissionCombatantsLogic.SupportsAllyTeamOnPlayerSide(from mapEventParty in playerSideMapEventParties
			select mapEventParty.Party, playerMapEventParty.Party, isPlayerSergeant, false, out battleCombatant);
			foreach (MapEventParty mapEventParty2 in playerSideMapEventParties)
			{
				if (PartyBase.IsPartyUnderPlayerCommand(mapEventParty2.Party) || !flag)
				{
					playerTeamMapEventParties.Add(mapEventParty2);
				}
				else
				{
					playerAllyTeamMapEventParties.Add(mapEventParty2);
				}
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x000964D8 File Offset: 0x000946D8
		public override void GetShipDeploymentLimitsOfPlayerTeams(MBList<MapEventParty> playerTeamMapEventParties, MBList<MapEventParty> playerAllyTeamMapEventParties, out NavalShipDeploymentLimit playerTeamDeploymentLimit, out NavalShipDeploymentLimit playerAllyTeamDeploymentLimit)
		{
			if (!playerAllyTeamMapEventParties.IsEmpty<MapEventParty>())
			{
				playerTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerTeamMapEventParties);
				playerAllyTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerAllyTeamMapEventParties);
				int netDeploymentLimit = playerTeamDeploymentLimit.NetDeploymentLimit;
				int netDeploymentLimit2 = playerAllyTeamDeploymentLimit.NetDeploymentLimit;
				int num = netDeploymentLimit + netDeploymentLimit2;
				if (num > 8)
				{
					num = 8;
					float num2 = (float)netDeploymentLimit / (float)(netDeploymentLimit + netDeploymentLimit2);
					int num3 = MathF.Min(MathF.Max(1, MathF.Round(num2 * (float)num)), netDeploymentLimit);
					int num4 = num - num3;
					if (num3 > playerTeamDeploymentLimit.SkeletalCrewLimit)
					{
						int num5 = num3 - playerTeamDeploymentLimit.SkeletalCrewLimit;
						num3 -= num5;
						num4 = MathF.Min(num4 + num5, playerAllyTeamDeploymentLimit.SkeletalCrewLimit);
					}
					if (num4 > playerAllyTeamDeploymentLimit.SkeletalCrewLimit)
					{
						int num6 = num4 - playerAllyTeamDeploymentLimit.SkeletalCrewLimit;
						num4 -= num6;
						num3 = MathF.Min(num3 + num6, playerTeamDeploymentLimit.SkeletalCrewLimit);
					}
					playerTeamDeploymentLimit = new NavalShipDeploymentLimit(playerTeamDeploymentLimit.PartiesLimit, playerTeamDeploymentLimit.SkeletalCrewLimit, num3);
					playerAllyTeamDeploymentLimit = new NavalShipDeploymentLimit(playerAllyTeamDeploymentLimit.PartiesLimit, playerAllyTeamDeploymentLimit.SkeletalCrewLimit, num4);
					return;
				}
			}
			else
			{
				playerTeamDeploymentLimit = this.GetTeamShipDeploymentLimit(playerTeamMapEventParties);
				playerAllyTeamDeploymentLimit = NavalShipDeploymentLimit.Invalid();
			}
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x00096600 File Offset: 0x00094800
		public override NavalShipDeploymentLimit GetTeamShipDeploymentLimit(MBReadOnlyList<MapEventParty> teamMapEventParties)
		{
			int num = 0;
			MBList<Ship> mblist = new MBList<Ship>();
			int num2 = 0;
			foreach (MapEventParty mapEventParty in teamMapEventParties)
			{
				MobileParty mobileParty = mapEventParty.Party.MobileParty;
				if (mobileParty != null)
				{
					mblist.AddRange(mobileParty.Ships);
					num += mobileParty.Party.NumberOfHealthyMembers;
					num2 += NavalDLCManager.Instance.GameModels.ShipDeploymentModel.GetShipDeploymentLimit(mobileParty);
				}
			}
			mblist.Sort((Ship s1, Ship s2) => s1.SkeletalCrewCapacity.CompareTo(s2.SkeletalCrewCapacity));
			int num3 = num;
			int num4 = 0;
			foreach (Ship ship in mblist)
			{
				if (num3 < ship.SkeletalCrewCapacity)
				{
					break;
				}
				num3 -= ship.SkeletalCrewCapacity;
				num4++;
			}
			num4 = MathF.Min(MathF.Max(num4, 1), 8);
			num2 = MathF.Min(num2, 8);
			return new NavalShipDeploymentLimit(num2, num4, MathF.Max(num2, num4));
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0009673C File Offset: 0x0009493C
		public override Ship GetSuitablePlayerShip(MapEventParty playerMapEventParty, MBList<MapEventParty> playerTeamMapEventParties)
		{
			int playerTeamTroopCount = playerTeamMapEventParties.Sum((MapEventParty mep) => mep.Party.NumberOfHealthyMembers);
			Ship result;
			if (!playerMapEventParty.Ships.IsEmpty<Ship>())
			{
				IEnumerable<Ship> source = from s1 in playerMapEventParty.Ships
				where s1.SkeletalCrewCapacity <= playerTeamTroopCount
				select s1;
				if (!source.IsEmpty<Ship>())
				{
					result = source.MaxBy((Ship ship) => ship.GetCombatFactor());
				}
				else
				{
					result = playerMapEventParty.Ships.MinBy((Ship ship) => ship.SkeletalCrewCapacity);
				}
			}
			else
			{
				MBList<Ship> mblist = new MBList<Ship>();
				foreach (MapEventParty mapEventParty in playerTeamMapEventParties)
				{
					mblist.AddRange(mapEventParty.Ships);
				}
				IEnumerable<Ship> source2 = from s1 in mblist
				where s1.SkeletalCrewCapacity <= playerTeamTroopCount
				select s1;
				if (!source2.IsEmpty<Ship>())
				{
					result = source2.MinBy((Ship ship) => ship.GetCombatFactor());
				}
				else
				{
					result = mblist.MinBy((Ship ship) => ship.SkeletalCrewCapacity);
				}
			}
			return result;
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x000968C0 File Offset: 0x00094AC0
		public override void FillShipsOfTeamParties(MBReadOnlyList<MapEventParty> teamMapEventParties, NavalShipDeploymentLimit shipDeploymentLimit, MBList<IShipOrigin> teamShips)
		{
			int netDeploymentLimit = shipDeploymentLimit.NetDeploymentLimit;
			IOrderedEnumerable<MapEventParty> orderedEnumerable = from teamEventParty in teamMapEventParties
			orderby NavalDLCShipDeploymentModel.GetNavalPartyPriority(teamEventParty.Party) descending
			select teamEventParty;
			int troopCount = orderedEnumerable.Sum((MapEventParty party) => party.Party.NumberOfHealthyMembers);
			MBList<ValueTuple<Ship, MapEventParty, bool>> candidateShips = new MBList<ValueTuple<Ship, MapEventParty, bool>>();
			foreach (IShipOrigin shipOrigin in teamShips)
			{
				foreach (MapEventParty mapEventParty in orderedEnumerable)
				{
					if (mapEventParty.Ships.Contains(shipOrigin))
					{
						candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>((Ship)shipOrigin, mapEventParty, true));
						break;
					}
				}
			}
			teamShips.Clear();
			int num = 0;
			Dictionary<MapEventParty, MBQueue<ValueTuple<Ship, bool>>> dictionary = new Dictionary<MapEventParty, MBQueue<ValueTuple<Ship, bool>>>();
			MBList<ValueTuple<Ship, bool>> mblist = new MBList<ValueTuple<Ship, bool>>();
			Predicate<ValueTuple<Ship, bool>> <>9__2;
			foreach (MapEventParty mapEventParty2 in orderedEnumerable)
			{
				foreach (Ship item in mapEventParty2.Ships)
				{
					mblist.Add(new ValueTuple<Ship, bool>(item, false));
				}
				if (!candidateShips.IsEmpty<ValueTuple<Ship, MapEventParty, bool>>())
				{
					List<ValueTuple<Ship, bool>> list = mblist;
					Predicate<ValueTuple<Ship, bool>> match;
					if ((match = <>9__2) == null)
					{
						match = (<>9__2 = (([TupleElementNames(new string[]
						{
							"ship",
							"isReplaced"
						})] ValueTuple<Ship, bool> teamShipTuple) => candidateShips.Any(([TupleElementNames(new string[]
						{
							"ship",
							"party",
							"fixedShip"
						})] ValueTuple<Ship, MapEventParty, bool> candidateShipTuple) => candidateShipTuple.Item1 == teamShipTuple.Item1)));
					}
					list.RemoveAll(match);
				}
				mblist.Sort(([TupleElementNames(new string[]
				{
					"ship",
					"isReplaced"
				})] ValueTuple<Ship, bool> firstShipTuple, [TupleElementNames(new string[]
				{
					"ship",
					"isReplaced"
				})] ValueTuple<Ship, bool> secondShipTuple) => secondShipTuple.Item1.GetCombatFactor().CompareTo(firstShipTuple.Item1.GetCombatFactor()));
				num += mblist.Count;
				dictionary[mapEventParty2] = new MBQueue<ValueTuple<Ship, bool>>(mblist);
				mblist.Clear();
			}
			bool flag = true;
			while (flag && candidateShips.Count < netDeploymentLimit)
			{
				flag = false;
				foreach (MapEventParty mapEventParty3 in orderedEnumerable)
				{
					MBQueue<ValueTuple<Ship, bool>> mbqueue = dictionary[mapEventParty3];
					if (!mbqueue.IsEmpty<ValueTuple<Ship, bool>>())
					{
						ValueTuple<Ship, bool> valueTuple = mbqueue.Dequeue();
						num--;
						candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>(valueTuple.Item1, mapEventParty3, false));
						flag = true;
					}
				}
			}
			if (num > 0)
			{
				int num2;
				bool flag2 = NavalDLCShipDeploymentModel.CanShipsBeFilled(troopCount, 0.65f, candidateShips, out num2);
				bool flag3 = true;
				while (flag3 && !flag2)
				{
					flag3 = false;
					for (int i = num2; i >= 0; i--)
					{
						ValueTuple<Ship, MapEventParty, bool> valueTuple2 = candidateShips[i];
						if (!valueTuple2.Item3)
						{
							MapEventParty item2 = valueTuple2.Item2;
							MBQueue<ValueTuple<Ship, bool>> mbqueue2 = dictionary[item2];
							if (!mbqueue2.IsEmpty<ValueTuple<Ship, bool>>())
							{
								ValueTuple<Ship, bool> valueTuple3 = mbqueue2.Peek();
								if (!valueTuple3.Item2)
								{
									mbqueue2.Dequeue();
									mbqueue2.Enqueue(new ValueTuple<Ship, bool>(valueTuple2.Item1, true));
									candidateShips[i] = new ValueTuple<Ship, MapEventParty, bool>(valueTuple3.Item1, item2, false);
									flag3 = true;
								}
							}
						}
						flag2 = NavalDLCShipDeploymentModel.CanShipsBeFilled(troopCount, 0.65f, candidateShips, out num2);
						if (flag2)
						{
							break;
						}
					}
				}
			}
			if (num > 0)
			{
				flag = true;
				while (flag)
				{
					flag = false;
					foreach (MapEventParty mapEventParty4 in orderedEnumerable)
					{
						MBQueue<ValueTuple<Ship, bool>> mbqueue3 = dictionary[mapEventParty4];
						if (!mbqueue3.IsEmpty<ValueTuple<Ship, bool>>())
						{
							ValueTuple<Ship, bool> valueTuple4 = mbqueue3.Dequeue();
							num--;
							candidateShips.Add(new ValueTuple<Ship, MapEventParty, bool>(valueTuple4.Item1, mapEventParty4, false));
							flag = true;
						}
					}
				}
			}
			dictionary.Clear();
			if (candidateShips.Count > netDeploymentLimit)
			{
				bool flag4 = false;
				bool flag5 = true;
				while (!flag4 && flag5)
				{
					flag5 = false;
					flag4 = NavalDLCShipDeploymentModel.IsSkeletalCrewLimitationSatisfied(candidateShips, troopCount, netDeploymentLimit);
					if (!flag4)
					{
						for (int j = netDeploymentLimit - 1; j >= 0; j--)
						{
							ValueTuple<Ship, MapEventParty, bool> valueTuple5 = candidateShips[j];
							if (!valueTuple5.Item3)
							{
								int skeletalCrewCapacity = valueTuple5.Item1.SkeletalCrewCapacity;
								int index = -1;
								if (NavalDLCShipDeploymentModel.FindBestSwapShipBelowSkeletalCrewLimit(candidateShips, valueTuple5, netDeploymentLimit, true, out index))
								{
									ValueTuple<Ship, MapEventParty, bool> value = candidateShips[j];
									candidateShips[j] = candidateShips[index];
									candidateShips[index] = value;
									flag5 = true;
									break;
								}
								if (NavalDLCShipDeploymentModel.FindBestSwapShipBelowSkeletalCrewLimit(candidateShips, valueTuple5, netDeploymentLimit, false, out index))
								{
									ValueTuple<Ship, MapEventParty, bool> value2 = candidateShips[j];
									candidateShips[j] = candidateShips[index];
									candidateShips[index] = value2;
									flag5 = true;
									break;
								}
							}
						}
					}
				}
			}
			if (candidateShips.Count > netDeploymentLimit)
			{
				MBList<ValueTuple<Ship, MapEventParty, bool>> mblist2 = candidateShips.Skip(netDeploymentLimit).ToMBList<ValueTuple<Ship, MapEventParty, bool>>();
				candidateShips.RemoveRange(netDeploymentLimit, candidateShips.Count - netDeploymentLimit);
				mblist2.Sort(([TupleElementNames(new string[]
				{
					"ship",
					"party",
					"fixedShip"
				})] ValueTuple<Ship, MapEventParty, bool> s1, [TupleElementNames(new string[]
				{
					"ship",
					"party",
					"fixedShip"
				})] ValueTuple<Ship, MapEventParty, bool> s2) => s2.Item1.TotalCrewCapacity.CompareTo(s1.Item1.TotalCrewCapacity));
				candidateShips.AddRange(mblist2);
			}
			foreach (ValueTuple<Ship, MapEventParty, bool> valueTuple6 in candidateShips)
			{
				teamShips.Add(valueTuple6.Item1);
			}
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00096ED0 File Offset: 0x000950D0
		public override void GetOrderedCaptainsForPlayerTeamShips(MBReadOnlyList<MapEventParty> playerTeamMapEventParties, MBReadOnlyList<IShipOrigin> playerTeamShips, out List<string> playerTeamCaptainsByPriority)
		{
			List<string> list = HeroHelper.OrderHeroesOnPlayerSideByPriority(true, true);
			playerTeamCaptainsByPriority = new List<string>(playerTeamShips.Count);
			using (List<IShipOrigin>.Enumerator enumerator = playerTeamShips.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					IShipOrigin ship = enumerator.Current;
					MapEventParty shipParty = playerTeamMapEventParties.FirstOrDefault((MapEventParty mep) => mep.Ships.Contains(ship));
					string text = list.FirstOrDefault(delegate(string heroId)
					{
						Hero leaderHero = shipParty.Party.LeaderHero;
						return leaderHero != null && leaderHero.StringId.Equals(heroId);
					});
					if (text != null)
					{
						playerTeamCaptainsByPriority.Add(text);
						list.Remove(text);
					}
					else
					{
						playerTeamCaptainsByPriority.Add(string.Empty);
					}
				}
			}
			int num = 0;
			while (num < playerTeamCaptainsByPriority.Count && list.Count > 0)
			{
				if (playerTeamCaptainsByPriority[num].IsEmpty<char>())
				{
					playerTeamCaptainsByPriority[num] = list[0];
					list.RemoveAt(0);
				}
				num++;
			}
			int num2 = -1;
			int num3 = playerTeamCaptainsByPriority.Count - 1;
			while (num3 >= 0 && playerTeamCaptainsByPriority[num3].IsEmpty<char>())
			{
				num2 = num3;
				num3--;
			}
			if (num2 >= 0)
			{
				playerTeamCaptainsByPriority.RemoveRange(num2, playerTeamCaptainsByPriority.Count - num2);
			}
			int num4 = 0;
			for (int i = 0; i < playerTeamCaptainsByPriority.Count; i++)
			{
				if (playerTeamCaptainsByPriority[i].IsEmpty<char>())
				{
					for (int j = playerTeamCaptainsByPriority.Count - 1 - num4; j > i; j--)
					{
						if (!playerTeamCaptainsByPriority[j].IsEmpty<char>())
						{
							playerTeamCaptainsByPriority[i] = playerTeamCaptainsByPriority[j];
							playerTeamCaptainsByPriority[j] = string.Empty;
							num4++;
							break;
						}
					}
				}
			}
			playerTeamCaptainsByPriority.RemoveAll((string entry) => entry.IsEmpty<char>());
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x000970BC File Offset: 0x000952BC
		public override int GetMaximumDeployableTroopCountForTeam(MBList<IShipOrigin> teamShips, bool isPlayerTeam = false)
		{
			int num = 0;
			if (teamShips != null && teamShips.Count > 0)
			{
				int num2 = MathF.Min(8, teamShips.Count);
				if (isPlayerTeam)
				{
					List<IShipOrigin> list = (from ship in teamShips
					orderby ship.TotalCrewCapacity descending
					select ship).ToList<IShipOrigin>();
					for (int i = 0; i < num2; i++)
					{
						num += list[i].TotalCrewCapacity;
					}
				}
				else
				{
					for (int j = 0; j < num2; j++)
					{
						num += teamShips[j].TotalCrewCapacity;
					}
				}
			}
			return num;
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00097154 File Offset: 0x00095354
		private static float GetNavalPartyPriority(PartyBase party)
		{
			float num = 0f;
			IFaction mapFaction = party.MapFaction;
			if (mapFaction != null && mapFaction.IsClan)
			{
				Clan clan = (Clan)mapFaction;
				Hero leaderHero = party.LeaderHero;
				Kingdom kingdom = clan.Kingdom;
				if (leaderHero != null)
				{
					if (kingdom != null && leaderHero == kingdom.Leader)
					{
						num += 100000f;
					}
					if (leaderHero == clan.Leader)
					{
						num += 10000f;
					}
				}
				int maxClanTier = Campaign.Current.Models.ClanTierModel.MaxClanTier;
				int minClanTier = Campaign.Current.Models.ClanTierModel.MinClanTier;
				float num2 = MathF.Clamp((float)(clan.Tier - minClanTier) / (float)maxClanTier, 0f, 1f);
				num += num2 * 1000f;
			}
			return num;
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00097218 File Offset: 0x00095418
		private static bool CanShipsBeFilled(int troopCount, float fillPercentage, [TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBReadOnlyList<ValueTuple<Ship, MapEventParty, bool>> ships, out int firstUnfilledIndex)
		{
			int num = troopCount;
			for (int i = ships.Count - 1; i >= 0; i--)
			{
				int num2 = (int)((float)ships[i].Item1.TotalCrewCapacity * fillPercentage);
				if (num < num2)
				{
					firstUnfilledIndex = i;
					return false;
				}
				num -= num2;
			}
			firstUnfilledIndex = -1;
			return true;
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00097264 File Offset: 0x00095464
		private static bool IsSkeletalCrewLimitationSatisfied([TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBList<ValueTuple<Ship, MapEventParty, bool>> ships, int troopCount, int shipsToProcessCount)
		{
			int num = MathF.Min(shipsToProcessCount, ships.Count);
			int num2 = troopCount;
			for (int i = 0; i < num; i++)
			{
				ValueTuple<Ship, MapEventParty, bool> valueTuple = ships[i];
				if (num2 < valueTuple.Item1.SkeletalCrewCapacity)
				{
					break;
				}
				num2 -= valueTuple.Item1.SkeletalCrewCapacity;
			}
			return num2 >= 0;
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x000972B8 File Offset: 0x000954B8
		private static bool FindBestSwapShipBelowSkeletalCrewLimit([TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] MBList<ValueTuple<Ship, MapEventParty, bool>> ships, [TupleElementNames(new string[]
		{
			"ship",
			"party",
			"fixedShip"
		})] ValueTuple<Ship, MapEventParty, bool> shipTupleToBeSwapped, int startIndex, bool checkTeamMatch, out int swapIndex)
		{
			swapIndex = -1;
			int num = 0;
			int skeletalCrewCapacity = shipTupleToBeSwapped.Item1.SkeletalCrewCapacity;
			for (int i = startIndex; i < ships.Count; i++)
			{
				ValueTuple<Ship, MapEventParty, bool> valueTuple = ships[i];
				if (!valueTuple.Item3 && (!checkTeamMatch || valueTuple.Item2 == shipTupleToBeSwapped.Item2))
				{
					int skeletalCrewCapacity2 = valueTuple.Item1.SkeletalCrewCapacity;
					if (skeletalCrewCapacity2 < skeletalCrewCapacity && skeletalCrewCapacity2 > num)
					{
						swapIndex = i;
						num = skeletalCrewCapacity2;
					}
				}
			}
			return swapIndex > -1;
		}

		// Token: 0x04000B60 RID: 2912
		private const int BaseShipDeploymentLimit = 3;

		// Token: 0x04000B61 RID: 2913
		private const int MaxShipDeploymentLimit = 8;
	}
}

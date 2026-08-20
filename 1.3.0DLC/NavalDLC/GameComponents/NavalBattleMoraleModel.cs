using System;
using System.Runtime.CompilerServices;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Missions.MissionLogics;
using NavalDLC.Missions.Objects;
using SandBox.GameComponents;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;

namespace NavalDLC.GameComponents
{
	// Token: 0x02000108 RID: 264
	public class NavalBattleMoraleModel : BattleMoraleModel
	{
		// Token: 0x06001370 RID: 4976 RVA: 0x0008E32F File Offset: 0x0008C52F
		private NavalShipsLogic GetNavalShipsLogic()
		{
			return Mission.Current.GetMissionBehavior<NavalShipsLogic>();
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x0008E33C File Offset: 0x0008C53C
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentIncapacitated(Agent affectedAgent, AgentState affectedAgentState, Agent affectorAgent, in KillingBlow killingBlow)
		{
			Team team = affectedAgent.Team;
			float casualtiesFactor = this.CalculateCasualtiesFactor((team != null) ? team.Side : BattleSideEnum.None);
			ValueTuple<ExplainedNumber, ExplainedNumber> valueTuple = SandboxBattleMoraleModel.CalculateMaxMoraleChangeDueToAgentIncapacitatedExplained(affectedAgent, affectedAgentState, affectorAgent, killingBlow, casualtiesFactor);
			ExplainedNumber item = valueTuple.Item1;
			ExplainedNumber item2 = valueTuple.Item2;
			if (((affectorAgent != null) ? affectorAgent.Character : null) is CharacterObject)
			{
				object obj;
				if (affectorAgent == null)
				{
					obj = null;
				}
				else
				{
					Formation formation = affectorAgent.Formation;
					if (formation == null)
					{
						obj = null;
					}
					else
					{
						Agent captain = formation.Captain;
						obj = ((captain != null) ? captain.Character : null);
					}
				}
				CharacterObject characterObject = obj as CharacterObject;
				if (characterObject != null)
				{
					PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Mariner.TerrorOfTheSeas, affectorAgent.CurrentBattleEnvironment, characterObject, ref item);
				}
			}
			return new ValueTuple<float, float>(MathF.Max(item.ResultNumber, 0f), MathF.Max(item2.ResultNumber, 0f));
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x0008E3F5 File Offset: 0x0008C5F5
		[return: TupleElementNames(new string[]
		{
			"affectedSideMaxMoraleLoss",
			"affectorSideMaxMoraleGain"
		})]
		public override ValueTuple<float, float> CalculateMaxMoraleChangeDueToAgentPanicked(Agent agent)
		{
			return base.BaseModel.CalculateMaxMoraleChangeDueToAgentPanicked(agent);
		}

		// Token: 0x06001373 RID: 4979 RVA: 0x0008E403 File Offset: 0x0008C603
		public override float CalculateMoraleChangeToCharacter(Agent agent, float maxMoraleChange)
		{
			return base.BaseModel.CalculateMoraleChangeToCharacter(agent, maxMoraleChange);
		}

		// Token: 0x06001374 RID: 4980 RVA: 0x0008E414 File Offset: 0x0008C614
		public override float GetEffectiveInitialMorale(Agent agent, float baseMorale)
		{
			ExplainedNumber effectiveInitialMoraleExplained = SandboxBattleMoraleModel.GetEffectiveInitialMoraleExplained(agent, baseMorale);
			object obj;
			if (agent == null)
			{
				obj = null;
			}
			else
			{
				IAgentOriginBase origin = agent.Origin;
				obj = ((origin != null) ? origin.BattleCombatant : null);
			}
			PartyBase partyBase = (PartyBase)obj;
			MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
			CharacterObject characterObject = ((agent != null) ? agent.Character : null) as CharacterObject;
			bool flag = false;
			Ship ship = null;
			if (mobileParty != null && characterObject != null)
			{
				BattleEnvironment currentBattleEnvironment = agent.CurrentBattleEnvironment;
				Army army = mobileParty.Army;
				CharacterObject characterObject2;
				if (army == null)
				{
					characterObject2 = null;
				}
				else
				{
					MobileParty leaderParty = army.LeaderParty;
					if (leaderParty == null)
					{
						characterObject2 = null;
					}
					else
					{
						Hero leaderHero = leaderParty.LeaderHero;
						characterObject2 = ((leaderHero != null) ? leaderHero.CharacterObject : null);
					}
				}
				CharacterObject characterObject3 = characterObject2;
				Hero leaderHero2 = mobileParty.LeaderHero;
				CharacterObject characterObject4 = (leaderHero2 != null) ? leaderHero2.CharacterObject : null;
				Formation formation = agent.Formation;
				object obj2;
				if (formation == null)
				{
					obj2 = null;
				}
				else
				{
					Agent captain = formation.Captain;
					obj2 = ((captain != null) ? captain.Character : null);
				}
				CharacterObject characterObject5 = obj2 as CharacterObject;
				if (characterObject == characterObject5)
				{
				}
				if (partyBase != null)
				{
					MBReadOnlyList<Ship> ships = partyBase.Ships;
					int? num = (ships != null) ? new int?(ships.Count) : null;
					int num2 = 0;
					if (num.GetValueOrDefault() > num2 & num != null)
					{
						ship = partyBase.FlagShip;
						Figurehead figurehead = (ship != null) ? ship.Figurehead : null;
						flag = (characterObject3 != null && characterObject3.GetPerkValue(NavalPerks.Shipmaster.Commodore) && ship != null && figurehead != null);
						if (flag && figurehead == DefaultFigureheads.Lion)
						{
							effectiveInitialMoraleExplained.Add(figurehead.EffectAmount, null, null);
						}
					}
				}
				CharacterObject characterObject6 = (characterObject3 != characterObject) ? characterObject3 : null;
				characterObject4 = ((characterObject4 != characterObject) ? characterObject4 : null);
				if (characterObject4 != null)
				{
					if (Mission.Current.IsNavalBattle)
					{
						PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.RallyingCry, currentBattleEnvironment, mobileParty, true, ref effectiveInitialMoraleExplained);
						if (characterObject.IsMariner)
						{
							PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.AxeOfTheNorthwind, currentBattleEnvironment, mobileParty, false, ref effectiveInitialMoraleExplained);
						}
						else
						{
							PerkHelper.AddPerkBonusForParty(NavalPerks.Mariner.SunnyDisposition, currentBattleEnvironment, mobileParty, false, ref effectiveInitialMoraleExplained);
						}
					}
					if (characterObject4.IsHero)
					{
						Clan clan = characterObject4.HeroObject.Clan;
						if (((clan != null) ? clan.Kingdom : null) != null && characterObject4.HeroObject.Clan.Kingdom.HasPolicy(NavalPolicies.FraternalFleetDoctrine))
						{
							effectiveInitialMoraleExplained.AddFactor(0.2f, NavalPolicies.FraternalFleetDoctrine.Name);
						}
					}
				}
			}
			NavalShipsLogic missionBehavior = Mission.Current.GetMissionBehavior<NavalShipsLogic>();
			if (missionBehavior != null)
			{
				foreach (MissionShip missionShip in missionBehavior.AllShips)
				{
					Ship ship2 = missionShip.ShipOrigin as Ship;
					if (!flag || ship2 != ship)
					{
						Ship ship3 = missionShip.ShipOrigin as Ship;
						Figurehead figurehead2 = (ship3 != null) ? ship3.Figurehead : null;
						if (figurehead2 != null && figurehead2 == DefaultFigureheads.Lion && missionShip.GetIsAgentOnShip(agent, false))
						{
							effectiveInitialMoraleExplained.Add(figurehead2.EffectAmount, null, null);
						}
					}
				}
			}
			return effectiveInitialMoraleExplained.ResultNumber;
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0008E700 File Offset: 0x0008C900
		public override bool CanPanicDueToMorale(Agent agent)
		{
			return base.BaseModel.CanPanicDueToMorale(agent);
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x0008E70E File Offset: 0x0008C90E
		public override float CalculateCasualtiesFactor(BattleSideEnum battleSide)
		{
			return base.BaseModel.CalculateCasualtiesFactor(battleSide);
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x0008E71C File Offset: 0x0008C91C
		public override float GetAverageMorale(Formation formation)
		{
			return base.BaseModel.GetAverageMorale(formation);
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x0008E72C File Offset: 0x0008C92C
		public CharacterObject GetEnemyArmyLeaderCharacter(IShipOrigin shipOrigin)
		{
			ShipAssignment shipAssignment;
			this.GetNavalShipsLogic().FindAssignmentOfShipOrigin(shipOrigin, out shipAssignment);
			Agent agent;
			if (shipAssignment == null)
			{
				agent = null;
			}
			else
			{
				Formation formation = shipAssignment.Formation;
				agent = ((formation != null) ? formation.GetFirstUnit() : null);
			}
			Agent agent2 = agent;
			if (agent2 != null)
			{
				foreach (Team team in Mission.Current.Teams)
				{
					if (team.IsEnemyOf(agent2.Team) && team.ActiveAgents.Count > 0)
					{
						Agent agent3 = team.ActiveAgents[0];
						object obj;
						if (agent3 == null)
						{
							obj = null;
						}
						else
						{
							IAgentOriginBase origin = agent3.Origin;
							obj = ((origin != null) ? origin.BattleCombatant : null);
						}
						PartyBase partyBase = (PartyBase)obj;
						MobileParty mobileParty = (partyBase != null && partyBase.IsMobile) ? partyBase.MobileParty : null;
						CharacterObject result;
						if (mobileParty == null)
						{
							result = null;
						}
						else
						{
							Army army = mobileParty.Army;
							if (army == null)
							{
								result = null;
							}
							else
							{
								MobileParty leaderParty = army.LeaderParty;
								if (leaderParty == null)
								{
									result = null;
								}
								else
								{
									Hero leaderHero = leaderParty.LeaderHero;
									result = ((leaderHero != null) ? leaderHero.CharacterObject : null);
								}
							}
						}
						return result;
					}
				}
			}
			return null;
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x0008E84C File Offset: 0x0008CA4C
		public override float CalculateMoraleChangeOnShipSunk(IShipOrigin shipOrigin)
		{
			float num = base.BaseModel.CalculateMoraleChangeOnShipSunk(shipOrigin);
			CharacterObject enemyArmyLeaderCharacter = this.GetEnemyArmyLeaderCharacter(shipOrigin);
			if (enemyArmyLeaderCharacter != null && enemyArmyLeaderCharacter.GetPerkValue(NavalPerks.Mariner.EnemyOfTheWood))
			{
				num += NavalPerks.Mariner.EnemyOfTheWood.PrimaryBonus;
			}
			return num;
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x0008E88C File Offset: 0x0008CA8C
		public override float CalculateMoraleOnRamming(Agent agent, IShipOrigin rammingShip, IShipOrigin rammedShip)
		{
			float baseNumber = base.BaseModel.CalculateMoraleOnRamming(agent, rammingShip, rammedShip);
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			Formation formation = agent.Formation;
			Agent agent2 = (formation != null) ? formation.Captain : null;
			CharacterObject characterObject = ((agent2 != null) ? agent2.Character : null) as CharacterObject;
			if (((agent != null) ? agent.Character : null) == characterObject)
			{
				characterObject = null;
			}
			PerkHelper.AddPerkBonusFromCaptain(NavalPerks.Shipmaster.ShockAndAwe, agent.CurrentBattleEnvironment, characterObject, ref explainedNumber);
			Figurehead figurehead = (rammingShip as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.Ram)
			{
				explainedNumber.AddFactor(figurehead.EffectAmount, null);
			}
			return explainedNumber.ResultNumber;
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x0008E928 File Offset: 0x0008CB28
		public override float CalculateMoraleOnShipsConnected(Agent agent, IShipOrigin ownerShip, IShipOrigin targetShip)
		{
			float baseNumber = base.BaseModel.CalculateMoraleOnShipsConnected(agent, ownerShip, targetShip);
			ExplainedNumber explainedNumber = new ExplainedNumber(baseNumber, false, null);
			Figurehead figurehead = (ownerShip as Ship).Figurehead;
			if (figurehead != null && figurehead == DefaultFigureheads.Dragon)
			{
				explainedNumber.Add(figurehead.EffectAmount, null, null);
			}
			return explainedNumber.ResultNumber;
		}
	}
}

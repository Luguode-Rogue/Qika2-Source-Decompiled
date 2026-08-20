using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000290 RID: 656
	public class MissionCombatantsLogic : MissionLogic
	{
		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x060024AF RID: 9391 RVA: 0x00085F93 File Offset: 0x00084193
		public BattleSideEnum PlayerSide
		{
			get
			{
				if (this.PlayerBattleCombatant == null)
				{
					return BattleSideEnum.None;
				}
				if (this.PlayerBattleCombatant != this.DefenderLeaderBattleCombatant)
				{
					return BattleSideEnum.Attacker;
				}
				return BattleSideEnum.Defender;
			}
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x00085FB0 File Offset: 0x000841B0
		public MissionCombatantsLogic(IEnumerable<IBattleCombatant> battleCombatants, IBattleCombatant playerBattleCombatant, IBattleCombatant defenderLeaderBattleCombatant, IBattleCombatant attackerLeaderBattleCombatant, Mission.MissionTeamAITypeEnum teamAIType, bool isPlayerSergeant)
		{
			if (battleCombatants == null)
			{
				battleCombatants = new IBattleCombatant[]
				{
					defenderLeaderBattleCombatant,
					attackerLeaderBattleCombatant
				};
			}
			this.BattleCombatants = battleCombatants;
			this.PlayerBattleCombatant = playerBattleCombatant;
			this.DefenderLeaderBattleCombatant = defenderLeaderBattleCombatant;
			this.AttackerLeaderBattleCombatant = attackerLeaderBattleCombatant;
			this.TeamAIType = teamAIType;
			this.IsPlayerSergeant = isPlayerSergeant;
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x00086004 File Offset: 0x00084204
		public bool SupportsAllyTeamOnPlayerSide(out IBattleCombatant allyCombatant)
		{
			allyCombatant = null;
			BattleSideEnum playerSide = this.PlayerBattleCombatant.Side;
			bool isNavalLandHybridMission = this.TeamAIType == Mission.MissionTeamAITypeEnum.NavalRaid;
			return MissionCombatantsLogic.SupportsAllyTeamOnPlayerSide(from cmbt in this.BattleCombatants
			where cmbt.Side == playerSide
			select cmbt, this.PlayerBattleCombatant, this.IsPlayerSergeant, isNavalLandHybridMission, out allyCombatant);
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x00086064 File Offset: 0x00084264
		public Banner GetBannerForSide(BattleSideEnum side)
		{
			if (side != BattleSideEnum.Defender)
			{
				return this.AttackerLeaderBattleCombatant.Banner;
			}
			return this.DefenderLeaderBattleCombatant.Banner;
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x00086080 File Offset: 0x00084280
		public BasicCultureObject GetCultureForPlayerSide()
		{
			return this.PlayerBattleCombatant.BasicCulture;
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x00086090 File Offset: 0x00084290
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			if (!base.Mission.Teams.IsEmpty<Team>())
			{
				throw new MBIllegalValueException("Number of teams is not 0.");
			}
			BattleSideEnum playerSide = this.PlayerBattleCombatant.Side;
			BattleSideEnum oppositeSide = playerSide.GetOppositeSide();
			if (playerSide == BattleSideEnum.Defender)
			{
				this.AddPlayerTeam(playerSide);
			}
			else
			{
				this.AddEnemyTeam(oppositeSide);
			}
			if (playerSide == BattleSideEnum.Attacker)
			{
				this.AddPlayerTeam(playerSide);
			}
			else
			{
				this.AddEnemyTeam(oppositeSide);
			}
			bool isNavalLandHybridMission = this.TeamAIType == Mission.MissionTeamAITypeEnum.NavalRaid;
			IBattleCombatant allyCombatant;
			if (MissionCombatantsLogic.SupportsAllyTeamOnPlayerSide(from cmbt in this.BattleCombatants
			where cmbt.Side == playerSide
			select cmbt, this.PlayerBattleCombatant, this.IsPlayerSergeant, isNavalLandHybridMission, out allyCombatant))
			{
				this.AddPlayerAllyTeam(playerSide, allyCombatant);
			}
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x00086164 File Offset: 0x00084364
		public override void EarlyStart()
		{
			Mission.Current.MissionTeamAIType = this.TeamAIType;
			switch (this.TeamAIType)
			{
			case Mission.MissionTeamAITypeEnum.FieldBattle:
				using (List<Team>.Enumerator enumerator = Mission.Current.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Team team8 = enumerator.Current;
						team8.AddTeamAI(new TeamAIGeneral(base.Mission, team8, 10f, 1f), false);
					}
					goto IL_182;
				}
				break;
			case Mission.MissionTeamAITypeEnum.Siege:
				break;
			case Mission.MissionTeamAITypeEnum.SallyOut:
				goto IL_104;
			default:
				goto IL_182;
			}
			using (List<Team>.Enumerator enumerator = Mission.Current.Teams.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Team team2 = enumerator.Current;
					if (team2.Side == BattleSideEnum.Attacker)
					{
						team2.AddTeamAI(new TeamAISiegeAttacker(base.Mission, team2, 5f, 1f), false);
					}
					if (team2.Side == BattleSideEnum.Defender)
					{
						team2.AddTeamAI(new TeamAISiegeDefender(base.Mission, team2, 5f, 1f), false);
					}
				}
				goto IL_182;
			}
			IL_104:
			foreach (Team team3 in Mission.Current.Teams)
			{
				if (team3.Side == BattleSideEnum.Attacker)
				{
					team3.AddTeamAI(new TeamAISallyOutDefender(base.Mission, team3, 5f, 1f), false);
				}
				else
				{
					team3.AddTeamAI(new TeamAISallyOutAttacker(base.Mission, team3, 5f, 1f), false);
				}
			}
			IL_182:
			if (Mission.Current.Teams.Count > 0)
			{
				switch (Mission.Current.MissionTeamAIType)
				{
				case Mission.MissionTeamAITypeEnum.NoTeamAI:
					using (List<Team>.Enumerator enumerator = Mission.Current.Teams.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							Team team4 = enumerator.Current;
							if (team4.HasTeamAi)
							{
								team4.AddTacticOption(new TacticCharge(team4));
							}
						}
						goto IL_4AD;
					}
					break;
				case Mission.MissionTeamAITypeEnum.FieldBattle:
					break;
				case Mission.MissionTeamAITypeEnum.Siege:
					goto IL_3C4;
				case Mission.MissionTeamAITypeEnum.SallyOut:
					goto IL_433;
				default:
					goto IL_4AD;
				}
				using (List<Team>.Enumerator enumerator = Mission.Current.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Team team = enumerator.Current;
						if (team.HasTeamAi)
						{
							int num = (from bc in this.BattleCombatants
							where bc.Side == team.Side
							select bc).Max((IBattleCombatant bcs) => bcs.GetTacticsSkillAmount());
							team.AddTacticOption(new TacticCharge(team));
							if ((float)num >= 20f)
							{
								team.AddTacticOption(new TacticFullScaleAttack(team));
								if (team.Side == BattleSideEnum.Defender)
								{
									team.AddTacticOption(new TacticDefensiveEngagement(team));
									team.AddTacticOption(new TacticDefensiveLine(team));
								}
								if (team.Side == BattleSideEnum.Attacker)
								{
									team.AddTacticOption(new TacticRangedHarrassmentOffensive(team));
								}
							}
							if ((float)num >= 50f)
							{
								team.AddTacticOption(new TacticFrontalCavalryCharge(team));
								if (team.Side == BattleSideEnum.Defender)
								{
									team.AddTacticOption(new TacticDefensiveRing(team));
									team.AddTacticOption(new TacticHoldChokePoint(team));
								}
								if (team.Side == BattleSideEnum.Attacker)
								{
									team.AddTacticOption(new TacticCoordinatedRetreat(team));
								}
							}
						}
					}
					goto IL_4AD;
				}
				IL_3C4:
				using (List<Team>.Enumerator enumerator = Mission.Current.Teams.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Team team5 = enumerator.Current;
						if (team5.HasTeamAi)
						{
							if (team5.Side == BattleSideEnum.Attacker)
							{
								team5.AddTacticOption(new TacticBreachWalls(team5));
							}
							if (team5.Side == BattleSideEnum.Defender)
							{
								team5.AddTacticOption(new TacticDefendCastle(team5));
							}
						}
					}
					goto IL_4AD;
				}
				IL_433:
				foreach (Team team6 in Mission.Current.Teams)
				{
					if (team6.HasTeamAi)
					{
						if (team6.Side == BattleSideEnum.Defender)
						{
							team6.AddTacticOption(new TacticSallyOutHitAndRun(team6));
						}
						if (team6.Side == BattleSideEnum.Attacker)
						{
							team6.AddTacticOption(new TacticSallyOutDefense(team6));
						}
						team6.AddTacticOption(new TacticCharge(team6));
					}
				}
				IL_4AD:
				foreach (Team team7 in base.Mission.Teams)
				{
					team7.QuerySystem.Expire();
					team7.ResetTactic();
				}
			}
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x00086728 File Offset: 0x00084928
		public override void AfterStart()
		{
			base.Mission.SetMissionMode(MissionMode.Battle, true);
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x00086737 File Offset: 0x00084937
		public IEnumerable<IBattleCombatant> GetAllCombatants()
		{
			foreach (IBattleCombatant battleCombatant in this.BattleCombatants)
			{
				yield return battleCombatant;
			}
			IEnumerator<IBattleCombatant> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x00086748 File Offset: 0x00084948
		protected void AddPlayerTeam(BattleSideEnum playerSide)
		{
			base.Mission.Teams.Add(playerSide, this.PlayerBattleCombatant.PrimaryColorPair.Item1, this.PlayerBattleCombatant.PrimaryColorPair.Item2, this.PlayerBattleCombatant.Banner, true, false, true);
			base.Mission.PlayerTeam = ((playerSide == BattleSideEnum.Attacker) ? base.Mission.AttackerTeam : base.Mission.DefenderTeam);
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x000867BC File Offset: 0x000849BC
		protected void AddEnemyTeam(BattleSideEnum enemySide)
		{
			IBattleCombatant battleCombatant = (enemySide == BattleSideEnum.Attacker) ? this.AttackerLeaderBattleCombatant : this.DefenderLeaderBattleCombatant;
			base.Mission.Teams.Add(enemySide, battleCombatant.PrimaryColorPair.Item1, battleCombatant.PrimaryColorPair.Item2, battleCombatant.Banner, true, false, true);
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x00086810 File Offset: 0x00084A10
		protected void AddPlayerAllyTeam(BattleSideEnum playerSide, IBattleCombatant allyCombatant)
		{
			base.Mission.Teams.Add(playerSide, allyCombatant.PrimaryColorPair.Item1, allyCombatant.PrimaryColorPair.Item2, allyCombatant.Banner, true, false, true);
			if (playerSide != BattleSideEnum.Attacker)
			{
				Team defenderAllyTeam = base.Mission.DefenderAllyTeam;
				return;
			}
			Team attackerAllyTeam = base.Mission.AttackerAllyTeam;
		}

		// Token: 0x060024BB RID: 9403 RVA: 0x0008686C File Offset: 0x00084A6C
		public static bool SupportsAllyTeamOnPlayerSide(IEnumerable<IBattleCombatant> playerSideBattleCombatants, IBattleCombatant playerBattleCombatant, bool isPlayerSergeant, bool isNavalLandHybridMission, out IBattleCombatant allyCombatant)
		{
			allyCombatant = null;
			if (isNavalLandHybridMission)
			{
				return false;
			}
			BasicCharacterObject general = playerBattleCombatant.General;
			foreach (IBattleCombatant battleCombatant in playerSideBattleCombatants)
			{
				if (battleCombatant != playerBattleCombatant && (!isPlayerSergeant || battleCombatant.General != general) && !battleCombatant.IsUnderPlayersCommand(playerBattleCombatant.Side) && battleCombatant.GetNumberOfMissionReadyTroops() > 0)
				{
					allyCombatant = battleCombatant;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000E2F RID: 3631
		protected readonly IEnumerable<IBattleCombatant> BattleCombatants;

		// Token: 0x04000E30 RID: 3632
		protected readonly IBattleCombatant PlayerBattleCombatant;

		// Token: 0x04000E31 RID: 3633
		protected readonly IBattleCombatant DefenderLeaderBattleCombatant;

		// Token: 0x04000E32 RID: 3634
		protected readonly IBattleCombatant AttackerLeaderBattleCombatant;

		// Token: 0x04000E33 RID: 3635
		protected readonly Mission.MissionTeamAITypeEnum TeamAIType;

		// Token: 0x04000E34 RID: 3636
		protected readonly bool IsPlayerSergeant;
	}
}

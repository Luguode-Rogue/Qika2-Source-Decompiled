using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.Missions.Handlers;
using TaleWorlds.MountAndBlade.Source.Missions;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000279 RID: 633
	public class BattleEndLogic : MissionLogic, IBattleEndLogic
	{
		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060023A1 RID: 9121 RVA: 0x0007F01A File Offset: 0x0007D21A
		public bool PlayerVictory
		{
			get
			{
				return (this._isEnemySideRetreating || this._isEnemySideDepleted) && !this._isEnemyDefenderPulledBack;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x0007F037 File Offset: 0x0007D237
		public bool EnemyVictory
		{
			get
			{
				return this._isPlayerSideRetreating || this._isPlayerSideDepleted;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x0007F049 File Offset: 0x0007D249
		public bool IsEnemySideRetreating
		{
			get
			{
				return this._isEnemySideRetreating;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x0007F051 File Offset: 0x0007D251
		// (set) Token: 0x060023A5 RID: 9125 RVA: 0x0007F059 File Offset: 0x0007D259
		private bool _notificationsDisabled { get; set; }

		// Token: 0x060023A6 RID: 9126 RVA: 0x0007F062 File Offset: 0x0007D262
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			this._checkRetreatingTimer = new BasicMissionTimer();
			this._missionAgentSpawnLogic = base.Mission.GetMissionBehavior<IMissionAgentSpawnLogic>();
		}

		// Token: 0x060023A7 RID: 9127 RVA: 0x0007F088 File Offset: 0x0007D288
		public override void OnMissionTick(float dt)
		{
			if (base.Mission.IsMissionEnding)
			{
				if (this._notificationsDisabled)
				{
					this._scoreBoardOpenedOnceOnMissionEnd = true;
				}
				if (this._missionEndedMessageShown && !this._scoreBoardOpenedOnceOnMissionEnd)
				{
					if (this._checkRetreatingTimer.ElapsedTime > 7f)
					{
						this.CheckIsEnemySideRetreatingOrOneSideDepleted();
						this._checkRetreatingTimer.Reset();
						if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerDefeated)
						{
							GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_lost_press_tab_to_view_results", null), 0, null, null, "");
						}
						else if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerVictory)
						{
							if (this._isEnemySideDepleted)
							{
								GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
								MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_won_press_tab_to_view_results", null), 0, null, null, "");
							}
						}
						else
						{
							GameTexts.SetVariable("leave_key", HyperlinkTexts.GetKeyHyperlinkText(HotKeyManager.GetHotKeyId("Generic", 4), 1f));
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_finished_press_tab_to_view_results", null), 0, null, null, "");
						}
					}
				}
				else if (this._checkRetreatingTimer.ElapsedTime > 3f && !this._scoreBoardOpenedOnceOnMissionEnd)
				{
					if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerDefeated)
					{
						if (this._isPlayerSideDepleted)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_lost", null), 0, null, null, "");
						}
						else if (this._isPlayerSideRetreating)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_friendlies_are_fleeing_you_lost", null), 0, null, null, "");
						}
					}
					else if (base.Mission.MissionResult != null && base.Mission.MissionResult.PlayerVictory)
					{
						if (this._isEnemySideDepleted)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_won", null), 0, null, null, "");
						}
						else if (this._isEnemySideRetreating)
						{
							MBInformationManager.AddQuickInformation(GameTexts.FindText("str_enemies_are_fleeing_you_won", null), 0, null, null, "");
						}
					}
					else
					{
						MBInformationManager.AddQuickInformation(GameTexts.FindText("str_battle_finished", null), 0, null, null, "");
					}
					this._missionEndedMessageShown = true;
					this._checkRetreatingTimer.Reset();
				}
				if (!this._victoryReactionsActivated)
				{
					AgentVictoryLogic missionBehavior = base.Mission.GetMissionBehavior<AgentVictoryLogic>();
					if (missionBehavior != null)
					{
						this.CheckIsEnemySideRetreatingOrOneSideDepleted();
						if (this._isEnemySideDepleted)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnBattleEnd(base.Mission.PlayerTeam.Side);
							this._victoryReactionsActivated = true;
							return;
						}
						if (this._isPlayerSideDepleted)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnBattleEnd(base.Mission.PlayerEnemyTeam.Side);
							this._victoryReactionsActivated = true;
							return;
						}
						if (this._isEnemySideRetreating && !this._victoryReactionsActivatedForRetreating)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnRetreat(base.Mission.PlayerTeam.Side);
							this._victoryReactionsActivatedForRetreating = true;
							return;
						}
						if (this._isPlayerSideRetreating && !this._victoryReactionsActivatedForRetreating)
						{
							missionBehavior.SetTimersOfVictoryReactionsOnRetreat(base.Mission.PlayerEnemyTeam.Side);
							this._victoryReactionsActivatedForRetreating = true;
							return;
						}
					}
				}
			}
			else if (this._checkRetreatingTimer.ElapsedTime > 1f)
			{
				this.CheckIsEnemySideRetreatingOrOneSideDepleted();
				this._checkRetreatingTimer.Reset();
			}
		}

		// Token: 0x060023A8 RID: 9128 RVA: 0x0007F3F4 File Offset: 0x0007D5F4
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			if (this._enemyDefenderPullbackEnabled && this._troopNumberNeededForEnemyDefenderPullBack > 0 && affectedAgent.IsHuman && agentState == AgentState.Routed && affectedAgent.Team != null && affectedAgent.Team.Side == BattleSideEnum.Defender && affectedAgent.Team.Side != base.Mission.PlayerTeam.Side)
			{
				this._troopNumberNeededForEnemyDefenderPullBack--;
				this._isEnemyDefenderPulledBack = (this._troopNumberNeededForEnemyDefenderPullBack <= 0);
			}
		}

		// Token: 0x060023A9 RID: 9129 RVA: 0x0007F470 File Offset: 0x0007D670
		public override bool MissionEnded(ref MissionResult missionResult)
		{
			bool flag = false;
			if (this._isEnemySideDepleted && this._isEnemyDefenderPulledBack)
			{
				missionResult = MissionResult.CreateDefenderPushedBack();
				flag = true;
			}
			else if (this._isEnemySideRetreating || this._isEnemySideDepleted)
			{
				missionResult = MissionResult.CreateSuccessful(base.Mission, this._isEnemySideRetreating);
				flag = true;
			}
			else if (this._isPlayerSideRetreating || this._isPlayerSideDepleted)
			{
				missionResult = MissionResult.CreateDefeated(base.Mission);
				flag = true;
			}
			if (flag)
			{
				this._missionAgentSpawnLogic.StopSpawner(BattleSideEnum.Attacker);
				this._missionAgentSpawnLogic.StopSpawner(BattleSideEnum.Defender);
			}
			return flag;
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x0007F4FC File Offset: 0x0007D6FC
		protected override void OnEndMission()
		{
			if (this._isEnemySideRetreating)
			{
				foreach (Agent agent in base.Mission.PlayerEnemyTeam.ActiveAgents)
				{
					bool flag = agent.GetMorale() < 0.01f;
					IAgentOriginBase origin = agent.Origin;
					if (origin != null)
					{
						origin.SetRouted(!flag);
					}
				}
			}
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x0007F57C File Offset: 0x0007D77C
		public void ChangeCanCheckForEndCondition(bool canCheckForEndCondition)
		{
			this._canCheckForEndCondition = canCheckForEndCondition;
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x0007F588 File Offset: 0x0007D788
		public BattleEndLogic.ExitResult TryExit()
		{
			if (GameNetwork.IsClientOrReplay)
			{
				return BattleEndLogic.ExitResult.False;
			}
			if (base.Mission.MissionEnded || (!this.PlayerVictory && !this.EnemyVictory))
			{
				Agent mainAgent = base.Mission.MainAgent;
				if (mainAgent == null || !mainAgent.IsActive() || !base.Mission.IsPlayerCloseToAnEnemy(5f))
				{
					if (base.Mission.MissionEnded || this._isEnemySideRetreating)
					{
						base.Mission.EndMission();
						return BattleEndLogic.ExitResult.True;
					}
					if (Mission.Current.IsSiegeBattle && base.Mission.PlayerTeam.IsDefender)
					{
						return BattleEndLogic.ExitResult.SurrenderSiege;
					}
					return BattleEndLogic.ExitResult.NeedsPlayerConfirmation;
				}
			}
			return BattleEndLogic.ExitResult.False;
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x0007F62B File Offset: 0x0007D82B
		public void EnableEnemyDefenderPullBack(int neededTroopNumber)
		{
			this._enemyDefenderPullbackEnabled = true;
			this._troopNumberNeededForEnemyDefenderPullBack = neededTroopNumber;
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x0007F63B File Offset: 0x0007D83B
		public void SetNotificationDisabled(bool value)
		{
			this._notificationsDisabled = value;
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x0007F644 File Offset: 0x0007D844
		private void CheckIsEnemySideRetreatingOrOneSideDepleted()
		{
			if (!this._canCheckForEndConditionSiege)
			{
				this._canCheckForEndConditionSiege = (base.Mission.GetMissionBehavior<BattleDeploymentHandler>() == null);
				return;
			}
			if (this._canCheckForEndCondition)
			{
				BattleSideEnum side = base.Mission.PlayerTeam.Side;
				BattleSideEnum oppositeSide = side.GetOppositeSide();
				this._isPlayerSideDepleted = this._missionAgentSpawnLogic.IsSideDepleted(side);
				this._isEnemySideDepleted = this._missionAgentSpawnLogic.IsSideDepleted(oppositeSide);
				if (!this._isEnemySideDepleted && !this._isPlayerSideDepleted && base.Mission.GetMissionBehavior<HideoutPhasedMissionController>() == null)
				{
					float num = this._missionAgentSpawnLogic.GetReinforcementInterval(side) + 3f;
					if (base.Mission.MainAgent != null && base.Mission.MainAgent.IsPlayerControlled && base.Mission.MainAgent.IsActive())
					{
						this._playerSideNotYetRetreatingTime = MissionTime.Now;
					}
					else
					{
						bool flag = true;
						foreach (Team team in base.Mission.Teams)
						{
							if (team.IsFriendOf(base.Mission.PlayerTeam))
							{
								using (List<Agent>.Enumerator enumerator2 = team.ActiveAgents.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										if (!enumerator2.Current.IsRunningAway)
										{
											flag = false;
											break;
										}
									}
								}
							}
						}
						if (!flag)
						{
							this._playerSideNotYetRetreatingTime = MissionTime.Now;
						}
					}
					if (this._playerSideNotYetRetreatingTime.ElapsedSeconds > num)
					{
						this._isPlayerSideRetreating = true;
					}
					if (oppositeSide != BattleSideEnum.Defender || !this._enemyDefenderPullbackEnabled)
					{
						float num2 = this._missionAgentSpawnLogic.GetReinforcementInterval(oppositeSide) + 3f;
						bool flag2 = true;
						foreach (Team team2 in base.Mission.Teams)
						{
							if (team2.IsEnemyOf(base.Mission.PlayerTeam))
							{
								using (List<Agent>.Enumerator enumerator2 = team2.ActiveAgents.GetEnumerator())
								{
									while (enumerator2.MoveNext())
									{
										if (!enumerator2.Current.IsRunningAway)
										{
											flag2 = false;
											break;
										}
									}
								}
							}
						}
						if (!flag2)
						{
							this._enemySideNotYetRetreatingTime = MissionTime.Now;
						}
						if (this._enemySideNotYetRetreatingTime.ElapsedSeconds > num2)
						{
							this._isEnemySideRetreating = true;
						}
					}
				}
			}
		}

		// Token: 0x04000DAD RID: 3501
		private IMissionAgentSpawnLogic _missionAgentSpawnLogic;

		// Token: 0x04000DAE RID: 3502
		private MissionTime _enemySideNotYetRetreatingTime;

		// Token: 0x04000DAF RID: 3503
		private MissionTime _playerSideNotYetRetreatingTime;

		// Token: 0x04000DB0 RID: 3504
		private BasicMissionTimer _checkRetreatingTimer;

		// Token: 0x04000DB1 RID: 3505
		private bool _isEnemySideRetreating;

		// Token: 0x04000DB2 RID: 3506
		private bool _isPlayerSideRetreating;

		// Token: 0x04000DB3 RID: 3507
		private bool _isEnemySideDepleted;

		// Token: 0x04000DB4 RID: 3508
		private bool _isPlayerSideDepleted;

		// Token: 0x04000DB5 RID: 3509
		private bool _isEnemyDefenderPulledBack;

		// Token: 0x04000DB6 RID: 3510
		private bool _canCheckForEndCondition = true;

		// Token: 0x04000DB7 RID: 3511
		private bool _canCheckForEndConditionSiege;

		// Token: 0x04000DB8 RID: 3512
		private bool _enemyDefenderPullbackEnabled;

		// Token: 0x04000DB9 RID: 3513
		private int _troopNumberNeededForEnemyDefenderPullBack;

		// Token: 0x04000DBA RID: 3514
		private bool _missionEndedMessageShown;

		// Token: 0x04000DBB RID: 3515
		private bool _victoryReactionsActivated;

		// Token: 0x04000DBC RID: 3516
		private bool _victoryReactionsActivatedForRetreating;

		// Token: 0x04000DBD RID: 3517
		private bool _scoreBoardOpenedOnceOnMissionEnd;

		// Token: 0x02000554 RID: 1364
		public enum ExitResult
		{
			// Token: 0x04001E15 RID: 7701
			False,
			// Token: 0x04001E16 RID: 7702
			NeedsPlayerConfirmation,
			// Token: 0x04001E17 RID: 7703
			SurrenderSiege,
			// Token: 0x04001E18 RID: 7704
			True
		}
	}
}

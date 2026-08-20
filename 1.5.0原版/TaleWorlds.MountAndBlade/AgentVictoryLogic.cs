using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000272 RID: 626
	public class AgentVictoryLogic : MissionLogic
	{
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06002347 RID: 9031 RVA: 0x0007D412 File Offset: 0x0007B612
		public AgentVictoryLogic.CheerActionGroupEnum CheerActionGroup
		{
			get
			{
				return this._cheerActionGroup;
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x0007D41A File Offset: 0x0007B61A
		public AgentVictoryLogic.CheerReactionTimeSettings CheerReactionTimerData
		{
			get
			{
				return this._cheerReactionTimerData;
			}
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x0007D424 File Offset: 0x0007B624
		public override void AfterStart()
		{
			base.Mission.MissionCloseTimeAfterFinish = 60f;
			this._cheeringAgents = new List<AgentVictoryLogic.CheeringAgent>();
			this.SetCheerReactionTimerSettings(1f, 8f);
			if (base.Mission.PlayerTeam != null)
			{
				base.Mission.PlayerTeam.PlayerOrderController.OnOrderIssued += new OnOrderIssuedDelegate(this.MasterOrderControllerOnOrderIssued);
			}
			Mission.Current.IsBattleInRetreatEvent += this.CheckIfIsInRetreat;
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x0007D4A0 File Offset: 0x0007B6A0
		private void MasterOrderControllerOnOrderIssued(OrderType orderType, IEnumerable<Formation> appliedFormations, OrderController orderController, object[] delegateparams)
		{
			MBList<Formation> mblist = appliedFormations.ToMBList<Formation>();
			for (int i = this._cheeringAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._cheeringAgents[i].Agent;
				if (mblist.Contains(agent.Formation))
				{
					this._cheeringAgents[i].OrderReceived();
				}
			}
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x0007D500 File Offset: 0x0007B700
		public void SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum cheerActionGroup = AgentVictoryLogic.CheerActionGroupEnum.None)
		{
			this._cheerActionGroup = cheerActionGroup;
			switch (this._cheerActionGroup)
			{
			case AgentVictoryLogic.CheerActionGroupEnum.LowCheerActions:
				this._selectedCheerActions = this._lowCheerActions;
				return;
			case AgentVictoryLogic.CheerActionGroupEnum.MidCheerActions:
				this._selectedCheerActions = this._midCheerActions;
				return;
			case AgentVictoryLogic.CheerActionGroupEnum.HighCheerActions:
				this._selectedCheerActions = this._highCheerActions;
				return;
			default:
				this._selectedCheerActions = null;
				return;
			}
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x0007D55F File Offset: 0x0007B75F
		public void SetCheerReactionTimerSettings(float minDuration = 1f, float maxDuration = 8f)
		{
			this._cheerReactionTimerData = new AgentVictoryLogic.CheerReactionTimeSettings(minDuration, maxDuration);
		}

		// Token: 0x0600234D RID: 9037 RVA: 0x0007D56E File Offset: 0x0007B76E
		public override void OnClearScene()
		{
			this._cheeringAgents.Clear();
		}

		// Token: 0x0600234E RID: 9038 RVA: 0x0007D57C File Offset: 0x0007B77C
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow killingBlow)
		{
			VictoryComponent component = affectedAgent.GetComponent<VictoryComponent>();
			if (component != null)
			{
				affectedAgent.RemoveComponent(component);
			}
			for (int i = 0; i < this._cheeringAgents.Count; i++)
			{
				if (this._cheeringAgents[i].Agent == affectedAgent)
				{
					this._cheeringAgents.RemoveAt(i);
					return;
				}
			}
		}

		// Token: 0x0600234F RID: 9039 RVA: 0x0007D5D2 File Offset: 0x0007B7D2
		protected override void OnEndMission()
		{
			Mission.Current.IsBattleInRetreatEvent -= this.CheckIfIsInRetreat;
		}

		// Token: 0x06002350 RID: 9040 RVA: 0x0007D5EA File Offset: 0x0007B7EA
		public override void OnMissionTick(float dt)
		{
			if (this._cheeringAgents.Count > 0)
			{
				this.CheckAnimationAndVoice();
			}
		}

		// Token: 0x06002351 RID: 9041 RVA: 0x0007D600 File Offset: 0x0007B800
		private void CheckAnimationAndVoice()
		{
			for (int i = this._cheeringAgents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._cheeringAgents[i].Agent;
				bool gotOrderRecently = this._cheeringAgents[i].GotOrderRecently;
				bool isCheeringOnRetreat = this._cheeringAgents[i].IsCheeringOnRetreat;
				bool isCheeringPaused = this._cheeringAgents[i].IsCheeringPaused;
				VictoryComponent component = agent.GetComponent<VictoryComponent>();
				if (component != null)
				{
					HumanAIComponent component2 = agent.GetComponent<HumanAIComponent>();
					bool flag = ((component2 != null) ? component2.GetCurrentlyMovingGameObject() : null) != null;
					bool flag2 = agent.GetCurrentAnimationFlag(0).HasAnyFlag(AnimFlags.anf_synch_with_ladder_movement) || agent.GetCurrentAnimationFlag(1).HasAnyFlag(AnimFlags.anf_synch_with_ladder_movement);
					bool flag3 = agent.IsInWater() || agent.IsUsingGameObject || flag || flag2;
					if (this.CheckIfIsInRetreat() && gotOrderRecently)
					{
						agent.RemoveComponent(component);
						agent.SetActionChannel(1, ActionIndexCache.act_none, false, (AnimFlags)((long)Math.Min(agent.GetCurrentActionPriority(1), 73)), 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
						if (MBRandom.RandomFloat > 0.25f)
						{
							agent.MakeVoice(SkinVoiceManager.VoiceType.Yell, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
						}
						if (isCheeringOnRetreat)
						{
							agent.ClearTargetFrame();
						}
						this._cheeringAgents.RemoveAt(i);
					}
					else if (isCheeringPaused != flag3)
					{
						this._cheeringAgents[i].UpdatePauseState(flag3);
						isCheeringPaused = this._cheeringAgents[i].IsCheeringPaused;
					}
					if ((!this.CheckIfIsInRetreat() || !gotOrderRecently) && !isCheeringPaused && component.CheckTimer())
					{
						if (!agent.IsActive())
						{
							Debug.FailedAssert("Agent trying to cheer without being active", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Missions\\MissionLogics\\AgentVictoryLogic.cs", "CheckAnimationAndVoice", 250);
							Debug.Print("Agent trying to cheer without being active", 0, Debug.DebugColor.White, 17592186044416UL);
						}
						bool flag4;
						this.ChooseWeaponToCheerWithCheerAndUpdateTimer(agent, out flag4);
						if (flag4)
						{
							component.ChangeTimerDuration(6f, 12f);
						}
					}
				}
			}
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x0007D7F8 File Offset: 0x0007B9F8
		private void SelectVictoryCondition(BattleSideEnum side)
		{
			if (this._cheerActionGroup == AgentVictoryLogic.CheerActionGroupEnum.None)
			{
				BattleObserverMissionLogic missionBehavior = Mission.Current.GetMissionBehavior<BattleObserverMissionLogic>();
				if (missionBehavior != null)
				{
					float deathToBuiltAgentRatioForSide = missionBehavior.GetDeathToBuiltAgentRatioForSide(side);
					if (deathToBuiltAgentRatioForSide < 0.25f)
					{
						this.SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum.HighCheerActions);
						return;
					}
					if (deathToBuiltAgentRatioForSide < 0.75f)
					{
						this.SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum.MidCheerActions);
						return;
					}
					this.SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum.LowCheerActions);
					return;
				}
				else
				{
					this.SetCheerActionGroup(AgentVictoryLogic.CheerActionGroupEnum.MidCheerActions);
				}
			}
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x0007D854 File Offset: 0x0007BA54
		public void SetTimersOfVictoryReactionsOnBattleEnd(BattleSideEnum side)
		{
			this._isInRetreat = false;
			this.SelectVictoryCondition(side);
			foreach (Team team in base.Mission.Teams)
			{
				if (team.Side == side)
				{
					foreach (Formation formation in team.FormationsIncludingSpecialAndEmpty)
					{
						if (formation.CountOfUnits > 0)
						{
							formation.SetMovementOrder(MovementOrder.MovementOrderStop);
						}
					}
				}
			}
			foreach (Agent agent in base.Mission.Agents)
			{
				if (agent.IsHuman && agent.IsAIControlled && agent.Team != null && side == agent.Team.Side && agent.CurrentWatchState == Agent.WatchState.Alarmed && agent.GetComponent<VictoryComponent>() == null)
				{
					this.RegisterAgentForCheerCheck(agent, false, this._cheerReactionTimerData.MinDuration, this._cheerReactionTimerData.MaxDuration);
				}
			}
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x0007D9AC File Offset: 0x0007BBAC
		private void RegisterAgentForCheerCheck(Agent agent, bool isCheeringOnRetreat, float minReactionTime, float maxReactionTime)
		{
			agent.AddComponent(new VictoryComponent(agent, new RandomTimer(base.Mission.CurrentTime, minReactionTime, maxReactionTime)));
			this._cheeringAgents.Add(new AgentVictoryLogic.CheeringAgent(agent, isCheeringOnRetreat));
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x0007D9E0 File Offset: 0x0007BBE0
		public void SetTimersOfVictoryReactionsOnRetreat(BattleSideEnum side)
		{
			this._isInRetreat = true;
			this.SelectVictoryCondition(side);
			List<Agent> list = (from agent in base.Mission.Agents
			where agent.IsHuman && agent.IsAIControlled && agent.Team.Side == side
			select agent).ToList<Agent>();
			int num = (int)((float)list.Count * 0.5f);
			List<Agent> list2 = new List<Agent>();
			int num2 = 0;
			while (num2 < list.Count && list2.Count != num)
			{
				Agent agent3 = list[num2];
				EquipmentIndex primaryWieldedItemIndex = agent3.GetPrimaryWieldedItemIndex();
				bool flag = primaryWieldedItemIndex != EquipmentIndex.None && agent3.Equipment[primaryWieldedItemIndex].Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnAnyAction);
				EquipmentIndex offhandWieldedItemIndex = agent3.GetOffhandWieldedItemIndex();
				bool flag2 = offhandWieldedItemIndex != EquipmentIndex.None && agent3.Equipment[offhandWieldedItemIndex].Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnAnyAction);
				HumanAIComponent component = agent3.GetComponent<HumanAIComponent>();
				bool flag3 = ((component != null) ? component.GetCurrentlyMovingGameObject() : null) != null;
				bool flag4 = agent3.GetCurrentAnimationFlag(0).HasAnyFlag(AnimFlags.anf_synch_with_ladder_movement) || agent3.GetCurrentAnimationFlag(1).HasAnyFlag(AnimFlags.anf_synch_with_ladder_movement);
				if (!agent3.IsInWater() && !flag && !flag2 && !agent3.IsUsingGameObject && !flag3 && !flag4)
				{
					int num3 = list.Count - num2;
					int num4 = num - list2.Count;
					int num5 = num3 - num4;
					float num6 = MBMath.ClampFloat((float)(num - num5) / (float)num, 0f, 1f);
					float num7;
					Vec3 v;
					if (num6 < 1f && agent3.TryGetImmediateEnemyAgentMovementData(out num7, out v))
					{
						float maximumForwardUnlimitedSpeed = agent3.GetMaximumForwardUnlimitedSpeed();
						float num8 = num7;
						if (maximumForwardUnlimitedSpeed > num8)
						{
							float num9 = (agent3.Position - v).LengthSquared / (maximumForwardUnlimitedSpeed - num8);
							if (num9 < 900f)
							{
								float num10 = num6 - -1f;
								float num11 = num9 / 900f;
								num6 = -1f + num10 * num11;
							}
						}
					}
					if (MBRandom.RandomFloat <= 0.5f + 0.5f * num6)
					{
						list2.Add(agent3);
					}
				}
				num2++;
			}
			foreach (Agent agent2 in list2)
			{
				MatrixFrame frame = agent2.Frame;
				Vec2 asVec = frame.origin.AsVec2;
				Vec3 f = frame.rotation.f;
				agent2.SetTargetPositionAndDirectionSynched(ref asVec, ref f);
				this.SetTimersOfVictoryReactionsForSingleAgent(agent2, this._cheerReactionTimerData.MinDuration, this._cheerReactionTimerData.MaxDuration, true);
			}
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x0007DCAC File Offset: 0x0007BEAC
		public void SetTimersOfVictoryReactionsOnTournamentVictoryForAgent(Agent agent, float minStartTime, float maxStartTime)
		{
			this._selectedCheerActions = this._midCheerActions;
			this.SetTimersOfVictoryReactionsForSingleAgent(agent, minStartTime, maxStartTime, false);
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x0007DCC4 File Offset: 0x0007BEC4
		private void SetTimersOfVictoryReactionsForSingleAgent(Agent agent, float minStartTime, float maxStartTime, bool isCheeringOnRetreat)
		{
			if (agent.IsActive() && agent.IsHuman && agent.IsAIControlled)
			{
				this.RegisterAgentForCheerCheck(agent, isCheeringOnRetreat, minStartTime, maxStartTime);
			}
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x0007DCEC File Offset: 0x0007BEEC
		private void ChooseWeaponToCheerWithCheerAndUpdateTimer(Agent cheerAgent, out bool resetTimer)
		{
			resetTimer = false;
			if (cheerAgent.GetCurrentActionType(1) != Agent.ActionCodeType.EquipUnequip)
			{
				EquipmentIndex primaryWieldedItemIndex = cheerAgent.GetPrimaryWieldedItemIndex();
				bool flag = primaryWieldedItemIndex != EquipmentIndex.None && !cheerAgent.Equipment[primaryWieldedItemIndex].Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnAnyAction);
				if (!flag)
				{
					EquipmentIndex equipmentIndex = EquipmentIndex.None;
					for (EquipmentIndex equipmentIndex2 = EquipmentIndex.WeaponItemBeginSlot; equipmentIndex2 < EquipmentIndex.ExtraWeaponSlot; equipmentIndex2++)
					{
						if (!cheerAgent.Equipment[equipmentIndex2].IsEmpty && !cheerAgent.Equipment[equipmentIndex2].Item.ItemFlags.HasAnyFlag(ItemFlags.DropOnAnyAction))
						{
							equipmentIndex = equipmentIndex2;
							break;
						}
					}
					if (equipmentIndex == EquipmentIndex.None)
					{
						if (primaryWieldedItemIndex != EquipmentIndex.None)
						{
							cheerAgent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.WithAnimation);
						}
						else
						{
							flag = true;
						}
					}
					else
					{
						cheerAgent.TryToWieldWeaponInSlot(equipmentIndex, Agent.WeaponWieldActionType.WithAnimation, false);
					}
				}
				if (flag)
				{
					ActionIndexCache[] array = this._selectedCheerActions;
					if (cheerAgent.HasMount)
					{
						array = this._midCheerActions;
					}
					cheerAgent.SetActionChannel(1, array[MBRandom.RandomInt(array.Length)], false, (AnimFlags)0UL, 0f, 1f, -0.2f, 0.4f, 0f, false, -0.2f, 0, true);
					cheerAgent.MakeVoice(SkinVoiceManager.VoiceType.Victory, SkinVoiceManager.CombatVoiceNetworkPredictionType.NoPrediction);
					resetTimer = true;
				}
			}
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x0007DE21 File Offset: 0x0007C021
		private bool CheckIfIsInRetreat()
		{
			return this._isInRetreat;
		}

		// Token: 0x04000D87 RID: 3463
		private const float HighCheerThreshold = 0.25f;

		// Token: 0x04000D88 RID: 3464
		private const float MidCheerThreshold = 0.75f;

		// Token: 0x04000D89 RID: 3465
		private const float YellIfOrderedInRetreatProbability = 0.25f;

		// Token: 0x04000D8A RID: 3466
		private AgentVictoryLogic.CheerActionGroupEnum _cheerActionGroup;

		// Token: 0x04000D8B RID: 3467
		private AgentVictoryLogic.CheerReactionTimeSettings _cheerReactionTimerData;

		// Token: 0x04000D8C RID: 3468
		private readonly ActionIndexCache[] _lowCheerActions = new ActionIndexCache[]
		{
			ActionIndexCache.act_cheering_low_01,
			ActionIndexCache.act_cheering_low_02,
			ActionIndexCache.act_cheering_low_03,
			ActionIndexCache.act_cheering_low_04,
			ActionIndexCache.act_cheering_low_05,
			ActionIndexCache.act_cheering_low_06,
			ActionIndexCache.act_cheering_low_07,
			ActionIndexCache.act_cheering_low_08,
			ActionIndexCache.act_cheering_low_09,
			ActionIndexCache.act_cheering_low_10
		};

		// Token: 0x04000D8D RID: 3469
		private readonly ActionIndexCache[] _midCheerActions = new ActionIndexCache[]
		{
			ActionIndexCache.act_cheer_1,
			ActionIndexCache.act_cheer_2,
			ActionIndexCache.act_cheer_3,
			ActionIndexCache.act_cheer_4
		};

		// Token: 0x04000D8E RID: 3470
		private readonly ActionIndexCache[] _highCheerActions = new ActionIndexCache[]
		{
			ActionIndexCache.act_cheering_high_01,
			ActionIndexCache.act_cheering_high_02,
			ActionIndexCache.act_cheering_high_03,
			ActionIndexCache.act_cheering_high_04,
			ActionIndexCache.act_cheering_high_05,
			ActionIndexCache.act_cheering_high_06,
			ActionIndexCache.act_cheering_high_07,
			ActionIndexCache.act_cheering_high_08
		};

		// Token: 0x04000D8F RID: 3471
		private ActionIndexCache[] _selectedCheerActions;

		// Token: 0x04000D90 RID: 3472
		private List<AgentVictoryLogic.CheeringAgent> _cheeringAgents;

		// Token: 0x04000D91 RID: 3473
		private bool _isInRetreat;

		// Token: 0x0200054B RID: 1355
		public enum CheerActionGroupEnum
		{
			// Token: 0x04001DF8 RID: 7672
			None,
			// Token: 0x04001DF9 RID: 7673
			LowCheerActions,
			// Token: 0x04001DFA RID: 7674
			MidCheerActions,
			// Token: 0x04001DFB RID: 7675
			HighCheerActions
		}

		// Token: 0x0200054C RID: 1356
		public struct CheerReactionTimeSettings
		{
			// Token: 0x06003D0D RID: 15629 RVA: 0x000F3EF8 File Offset: 0x000F20F8
			public CheerReactionTimeSettings(float minDuration, float maxDuration)
			{
				this.MinDuration = minDuration;
				this.MaxDuration = maxDuration;
			}

			// Token: 0x04001DFC RID: 7676
			public readonly float MinDuration;

			// Token: 0x04001DFD RID: 7677
			public readonly float MaxDuration;
		}

		// Token: 0x0200054D RID: 1357
		private class CheeringAgent
		{
			// Token: 0x17000A6B RID: 2667
			// (get) Token: 0x06003D0E RID: 15630 RVA: 0x000F3F08 File Offset: 0x000F2108
			// (set) Token: 0x06003D0F RID: 15631 RVA: 0x000F3F10 File Offset: 0x000F2110
			public bool GotOrderRecently { get; private set; }

			// Token: 0x17000A6C RID: 2668
			// (get) Token: 0x06003D10 RID: 15632 RVA: 0x000F3F19 File Offset: 0x000F2119
			// (set) Token: 0x06003D11 RID: 15633 RVA: 0x000F3F21 File Offset: 0x000F2121
			public bool IsCheeringPaused { get; private set; }

			// Token: 0x06003D12 RID: 15634 RVA: 0x000F3F2A File Offset: 0x000F212A
			public CheeringAgent(Agent agent, bool isCheeringOnRetreat)
			{
				this.Agent = agent;
				this.IsCheeringOnRetreat = isCheeringOnRetreat;
			}

			// Token: 0x06003D13 RID: 15635 RVA: 0x000F3F40 File Offset: 0x000F2140
			public void OrderReceived()
			{
				this.GotOrderRecently = true;
			}

			// Token: 0x06003D14 RID: 15636 RVA: 0x000F3F49 File Offset: 0x000F2149
			internal void UpdatePauseState(bool shouldCheeringBePaused)
			{
				this.IsCheeringPaused = shouldCheeringBePaused;
			}

			// Token: 0x04001DFE RID: 7678
			public readonly Agent Agent;

			// Token: 0x04001DFF RID: 7679
			public readonly bool IsCheeringOnRetreat;
		}
	}
}

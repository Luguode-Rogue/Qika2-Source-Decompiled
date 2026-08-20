using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Objects.Usables;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000181 RID: 385
	public class ClimbingMachineDetachment : IDetachment
	{
		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x0004C2D4 File Offset: 0x0004A4D4
		public MBReadOnlyList<Formation> UserFormations
		{
			get
			{
				return this._userFormations;
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x0004C2DC File Offset: 0x0004A4DC
		public bool IsLoose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x0004C2DF File Offset: 0x0004A4DF
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x0004C2E7 File Offset: 0x0004A4E7
		public bool IsActive { get; private set; }

		// Token: 0x0600149E RID: 5278 RVA: 0x0004C2F0 File Offset: 0x0004A4F0
		public ClimbingMachineDetachment(in MBList<ClimbingMachine> climbingMachines)
		{
			this._agents = new List<Agent>();
			this._userFormations = new MBList<Formation>();
			this._climbingMachines = climbingMachines;
			this._climberAgents = new MBList<Agent>();
			this.IsActive = true;
		}

		// Token: 0x0600149F RID: 5279 RVA: 0x0004C328 File Offset: 0x0004A528
		public void Deactivate()
		{
			this.IsActive = false;
		}

		// Token: 0x060014A0 RID: 5280 RVA: 0x0004C331 File Offset: 0x0004A531
		public void AddAgent(Agent agent, int slotIndex, Agent.AIScriptedFrameFlags customFlags = Agent.AIScriptedFrameFlags.None)
		{
			this._agents.Add(agent);
		}

		// Token: 0x060014A1 RID: 5281 RVA: 0x0004C33F File Offset: 0x0004A53F
		public void AddAgentAtSlotIndex(Agent agent, int slotIndex)
		{
			this.AddAgent(agent, slotIndex, Agent.AIScriptedFrameFlags.None);
			Formation formation = agent.Formation;
			if (formation != null)
			{
				formation.DetachUnit(agent, true);
			}
			agent.Detachment = this;
			agent.SetDetachmentWeight(1f);
		}

		// Token: 0x060014A2 RID: 5282 RVA: 0x0004C36F File Offset: 0x0004A56F
		void IDetachment.FormationStartUsing(Formation formation)
		{
			this._userFormations.Add(formation);
		}

		// Token: 0x060014A3 RID: 5283 RVA: 0x0004C37D File Offset: 0x0004A57D
		void IDetachment.FormationStopUsing(Formation formation)
		{
			this._userFormations.Remove(formation);
		}

		// Token: 0x060014A4 RID: 5284 RVA: 0x0004C38C File Offset: 0x0004A58C
		public bool IsUsedByFormation(Formation formation)
		{
			return this._userFormations.Contains(formation);
		}

		// Token: 0x060014A5 RID: 5285 RVA: 0x0004C39A File Offset: 0x0004A59A
		Agent IDetachment.GetMovingAgentAtSlotIndex(int slotIndex)
		{
			if (slotIndex >= this._agents.Count)
			{
				return null;
			}
			return this._agents[slotIndex];
		}

		// Token: 0x060014A6 RID: 5286 RVA: 0x0004C3B8 File Offset: 0x0004A5B8
		void IDetachment.GetSlotIndexWeightTuples(List<ValueTuple<int, float>> slotIndexWeightTuples)
		{
		}

		// Token: 0x060014A7 RID: 5287 RVA: 0x0004C3BA File Offset: 0x0004A5BA
		bool IDetachment.IsSlotAtIndexAvailableForAgent(int slotIndex, Agent agent)
		{
			return false;
		}

		// Token: 0x060014A8 RID: 5288 RVA: 0x0004C3BD File Offset: 0x0004A5BD
		bool IDetachment.IsAgentEligible(Agent agent)
		{
			return agent.Detachment == this;
		}

		// Token: 0x060014A9 RID: 5289 RVA: 0x0004C3C8 File Offset: 0x0004A5C8
		void IDetachment.UnmarkDetachment()
		{
		}

		// Token: 0x060014AA RID: 5290 RVA: 0x0004C3CA File Offset: 0x0004A5CA
		bool IDetachment.IsDetachmentRecentlyEvaluated()
		{
			return true;
		}

		// Token: 0x060014AB RID: 5291 RVA: 0x0004C3CD File Offset: 0x0004A5CD
		void IDetachment.MarkSlotAtIndex(int slotIndex)
		{
		}

		// Token: 0x060014AC RID: 5292 RVA: 0x0004C3CF File Offset: 0x0004A5CF
		bool IDetachment.IsAgentUsingOrInterested(Agent agent)
		{
			return this._agents.Contains(agent);
		}

		// Token: 0x060014AD RID: 5293 RVA: 0x0004C3E0 File Offset: 0x0004A5E0
		void IDetachment.OnFormationLeave(Formation formation)
		{
			for (int i = this._agents.Count - 1; i >= 0; i--)
			{
				Agent agent = this._agents[i];
				if (agent.Formation == formation && !agent.IsPlayerControlled)
				{
					((IDetachment)this).RemoveAgent(agent);
					formation.AttachUnit(agent);
				}
			}
		}

		// Token: 0x060014AE RID: 5294 RVA: 0x0004C431 File Offset: 0x0004A631
		public bool IsStandingPointAvailableForAgent(Agent agent)
		{
			return false;
		}

		// Token: 0x060014AF RID: 5295 RVA: 0x0004C434 File Offset: 0x0004A634
		public List<float> GetTemplateCostsOfAgent(Agent candidate, List<float> oldValue)
		{
			return oldValue;
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x0004C437 File Offset: 0x0004A637
		float IDetachment.GetExactCostOfAgentAtSlot(Agent candidate, int slotIndex)
		{
			return float.MaxValue;
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x0004C43E File Offset: 0x0004A63E
		public float GetTemplateWeightOfAgent(Agent candidate)
		{
			return float.MaxValue;
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x0004C448 File Offset: 0x0004A648
		public float? GetWeightOfAgentAtNextSlot(List<Agent> newAgents, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x0004C464 File Offset: 0x0004A664
		public float? GetWeightOfAgentAtNextSlot(List<ValueTuple<Agent, float>> agentTemplateScores, out Agent match)
		{
			match = null;
			return null;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x0004C47D File Offset: 0x0004A67D
		public float? GetWeightOfAgentAtOccupiedSlot(Agent detachedAgent, List<Agent> newAgents, out Agent match)
		{
			match = null;
			return new float?(float.MaxValue);
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0004C48C File Offset: 0x0004A68C
		public void RemoveAgent(Agent agent)
		{
			this._agents.Remove(agent);
			agent.DisableScriptedMovement();
			agent.DisableScriptedCombatMovement();
			this._climberAgents.Remove(agent);
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0004C4B4 File Offset: 0x0004A6B4
		public int GetNumberOfUsableSlots()
		{
			return int.MaxValue;
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x0004C4BC File Offset: 0x0004A6BC
		public WorldFrame? GetAgentFrame(Agent agent)
		{
			return null;
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0004C4D4 File Offset: 0x0004A6D4
		public float? GetWeightOfNextSlot(BattleSideEnum side)
		{
			return null;
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x0004C4EA File Offset: 0x0004A6EA
		public float GetWeightOfOccupiedSlot(Agent agent)
		{
			return float.MinValue;
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0004C4F1 File Offset: 0x0004A6F1
		float IDetachment.GetDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0004C4F8 File Offset: 0x0004A6F8
		void IDetachment.ResetEvaluation()
		{
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0004C4FA File Offset: 0x0004A6FA
		bool IDetachment.IsEvaluated()
		{
			return true;
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0004C4FD File Offset: 0x0004A6FD
		void IDetachment.SetAsEvaluated()
		{
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x0004C4FF File Offset: 0x0004A6FF
		float IDetachment.GetDetachmentWeightFromCache()
		{
			return float.MinValue;
		}

		// Token: 0x060014BF RID: 5311 RVA: 0x0004C506 File Offset: 0x0004A706
		float IDetachment.ComputeAndCacheDetachmentWeight(BattleSideEnum side)
		{
			return float.MinValue;
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0004C510 File Offset: 0x0004A710
		public void TickClimbingMachines()
		{
			if (!this.IsActive)
			{
				return;
			}
			if (this._userFormations.Count > 0)
			{
				for (int i = this._userFormations[0].UnitsWithoutLooseDetachedOnes.Count - 1; i >= 0; i--)
				{
					Agent agent;
					if ((agent = (this._userFormations[0].UnitsWithoutLooseDetachedOnes[i] as Agent)) != null && !agent.IsPlayerControlled && agent.IsDetachableFromFormation && agent.IsInWater() && agent.Formation != null && !this._climberAgents.Contains(agent))
					{
						if (agent.AIMoveToGameObjectIsEnabled() || agent.CurrentlyUsedGameObject != null)
						{
							agent.StopUsingGameObject(true, Agent.StopUsingGameObjectFlags.None);
						}
						this._climberAgents.Add(agent);
						this.AddAgentAtSlotIndex(agent, 0);
						if (agent.GetPrimaryWieldedItemIndex() != EquipmentIndex.None)
						{
							agent.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
						}
						if (agent.GetOffhandWieldedItemIndex() != EquipmentIndex.None)
						{
							agent.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.Instant);
						}
						if (agent.GetAgentFlags().HasAnyFlag(AgentFlag.CanAttack | AgentFlag.CanDefend))
						{
							agent.SetAgentFlags(agent.GetAgentFlags() & ~(AgentFlag.CanAttack | AgentFlag.CanDefend));
						}
					}
				}
				for (int j = this._userFormations[0].DetachedUnits.Count - 1; j >= 0; j--)
				{
					Agent agent2 = this._userFormations[0].DetachedUnits[j];
					if (!agent2.IsPlayerControlled && agent2.IsDetachableFromFormation && agent2.Detachment != this && agent2.IsInWater())
					{
						agent2.Detachment.RemoveAgent(agent2);
						if (agent2.Formation != null && !this._climberAgents.Contains(agent2))
						{
							agent2.Formation.AttachUnit(agent2);
							this._climberAgents.Add(agent2);
							this.AddAgentAtSlotIndex(agent2, 0);
							if (agent2.GetPrimaryWieldedItemIndex() != EquipmentIndex.None)
							{
								agent2.TryToSheathWeaponInHand(Agent.HandIndex.MainHand, Agent.WeaponWieldActionType.Instant);
							}
							if (agent2.GetOffhandWieldedItemIndex() != EquipmentIndex.None)
							{
								agent2.TryToSheathWeaponInHand(Agent.HandIndex.OffHand, Agent.WeaponWieldActionType.Instant);
							}
							if (agent2.GetAgentFlags().HasAnyFlag(AgentFlag.CanAttack | AgentFlag.CanDefend))
							{
								agent2.SetAgentFlags(agent2.GetAgentFlags() & ~(AgentFlag.CanAttack | AgentFlag.CanDefend));
							}
						}
					}
				}
				for (int k = this._climberAgents.Count - 1; k >= 0; k--)
				{
					Agent agent3 = this._climberAgents[k];
					if (agent3.IsActive())
					{
						if (agent3.IsInWater())
						{
							float num = float.MaxValue;
							ClimbingMachine climbingMachine = null;
							foreach (ClimbingMachine climbingMachine2 in this._climbingMachines)
							{
								float num2 = climbingMachine2.GameEntity.GlobalPosition.DistanceSquared(agent3.Position) * (Vec2.DotProduct((agent3.Position.AsVec2 - climbingMachine2.GameEntity.GlobalPosition.AsVec2).Normalized(), climbingMachine2.PilotStandingPoint.GameEntity.GetGlobalFrame().rotation.f.AsVec2.Normalized()) + 2f);
								if (num2 < num)
								{
									num = num2;
									climbingMachine = climbingMachine2;
								}
							}
							if (climbingMachine != null)
							{
								StandingPoint standingPoint = null;
								foreach (StandingPoint standingPoint2 in climbingMachine.StandingPoints)
								{
									if (!standingPoint2.HasUser && !standingPoint2.IsDeactivated)
									{
										standingPoint = standingPoint2;
										break;
									}
								}
								if (standingPoint != null && agent3.CanReachAndUseObject(standingPoint, standingPoint.GetUserFrameForAgent(agent3).Origin.AsVec2.DistanceSquared(agent3.Position.AsVec2)) && MathF.Abs(standingPoint.GameEntity.GlobalPosition.z - agent3.Position.z) < 1.5f)
								{
									agent3.DisableScriptedMovement();
									agent3.UseGameObject(standingPoint, -1);
								}
								else
								{
									WorldPosition worldPosition = new WorldPosition(climbingMachine.GameEntity.Scene, climbingMachine.GameEntity.GlobalPosition);
									agent3.SetScriptedPosition(ref worldPosition, false, Agent.AIScriptedFrameFlags.None);
								}
							}
						}
						else if (agent3.CurrentlyUsedGameObject == null)
						{
							this._climberAgents.RemoveAt(k);
							this.RemoveAgent(agent3);
							Formation formation = agent3.Formation;
							if (formation != null)
							{
								formation.AttachUnit(agent3);
							}
						}
					}
					else
					{
						this._climberAgents.RemoveAt(k);
						this.RemoveAgent(agent3);
						Formation formation2 = agent3.Formation;
						if (formation2 != null)
						{
							formation2.AttachUnit(agent3);
						}
					}
				}
			}
		}

		// Token: 0x0400057E RID: 1406
		private const int Capacity = 2147483647;

		// Token: 0x0400057F RID: 1407
		private readonly List<Agent> _agents;

		// Token: 0x04000580 RID: 1408
		private readonly MBList<Formation> _userFormations;

		// Token: 0x04000581 RID: 1409
		private readonly MBReadOnlyList<ClimbingMachine> _climbingMachines;

		// Token: 0x04000582 RID: 1410
		private readonly MBList<Agent> _climberAgents;
	}
}

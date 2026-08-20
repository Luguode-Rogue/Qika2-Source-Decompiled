using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200014D RID: 333
	public class DetachmentManager
	{
		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0003172A File Offset: 0x0002F92A
		public MBReadOnlyList<ValueTuple<IDetachment, DetachmentData>> Detachments
		{
			get
			{
				return this._detachments;
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00031734 File Offset: 0x0002F934
		public DetachmentManager(Team team)
		{
			this._detachments = new MBList<ValueTuple<IDetachment, DetachmentData>>();
			this._detachmentDataDictionary = new Dictionary<IDetachment, DetachmentData>();
			this._team = team;
			team.OnFormationsChanged += this.Team_OnFormationsChanged;
			this._slotIndexWeightTuplesCache = new List<ValueTuple<int, float>>();
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00031784 File Offset: 0x0002F984
		private void Team_OnFormationsChanged(Team team, Formation formation)
		{
			float currentTime = Mission.Current.CurrentTime;
			foreach (IDetachment key in formation.Detachments)
			{
				DetachmentData detachmentData = this._detachmentDataDictionary[key];
				detachmentData.agentScores.Clear();
				detachmentData.firstTime = currentTime;
			}
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x000317F8 File Offset: 0x0002F9F8
		public void Clear()
		{
			this._team.OnFormationsChanged -= this.Team_OnFormationsChanged;
			this._team.OnFormationsChanged += this.Team_OnFormationsChanged;
			foreach (ValueTuple<IDetachment, DetachmentData> valueTuple in this.Detachments.ToList<ValueTuple<IDetachment, DetachmentData>>())
			{
				this.DestroyDetachment(valueTuple.Item1);
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00031884 File Offset: 0x0002FA84
		public bool ContainsDetachment(IDetachment detachment)
		{
			return this._detachmentDataDictionary.ContainsKey(detachment);
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00031894 File Offset: 0x0002FA94
		public void MakeDetachment(IDetachment detachment)
		{
			DetachmentData detachmentData = new DetachmentData();
			this._detachments.Add(new ValueTuple<IDetachment, DetachmentData>(detachment, detachmentData));
			this._detachmentDataDictionary[detachment] = detachmentData;
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000318C8 File Offset: 0x0002FAC8
		public void DestroyDetachment(IDetachment destroyedDetachment)
		{
			for (int i = 0; i < this._detachments.Count; i++)
			{
				ValueTuple<IDetachment, DetachmentData> valueTuple = this._detachments[i];
				if (valueTuple.Item1 == destroyedDetachment)
				{
					for (int j = valueTuple.Item2.joinedFormations.Count - 1; j >= 0; j--)
					{
						valueTuple.Item2.joinedFormations[j].LeaveDetachment(destroyedDetachment);
					}
					this._detachments.RemoveAt(i);
					break;
				}
			}
			this._detachmentDataDictionary.Remove(destroyedDetachment);
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x00031950 File Offset: 0x0002FB50
		public void OnFormationJoinDetachment(Formation formation, IDetachment joinedDetachment)
		{
			DetachmentData detachmentData = this._detachmentDataDictionary[joinedDetachment];
			detachmentData.joinedFormations.Add(formation);
			detachmentData.firstTime = Mission.Current.CurrentTime;
			joinedDetachment.FormationStartUsing(formation);
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00031980 File Offset: 0x0002FB80
		public void OnFormationLeaveDetachment(Formation formation, IDetachment leftDetachment)
		{
			DetachmentData detachmentData = this._detachmentDataDictionary[leftDetachment];
			detachmentData.joinedFormations.Remove(formation);
			detachmentData.agentScores.RemoveAll((ValueTuple<Agent, List<float>> ags) => ags.Item1.Formation == formation);
			detachmentData.firstTime = Mission.Current.CurrentTime;
			leftDetachment.FormationStopUsing(formation);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x000319EC File Offset: 0x0002FBEC
		public void TickDetachments()
		{
			float currentTime = Mission.Current.CurrentTime;
			if (!Mission.Current.IsLoadingFinished || !Mission.Current.AllowAiTicking)
			{
				using (List<ValueTuple<IDetachment, DetachmentData>>.Enumerator enumerator = this._detachments.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						ValueTuple<IDetachment, DetachmentData> valueTuple = enumerator.Current;
						valueTuple.Item2.firstTime = currentTime;
					}
					return;
				}
			}
			foreach (ValueTuple<IDetachment, DetachmentData> valueTuple2 in this._detachments)
			{
				if (valueTuple2.Item1.ComputeAndCacheDetachmentWeight(this._team.Side) > -3.4028235E+38f && valueTuple2.Item2.IsPrecalculated())
				{
					valueTuple2.Item1.ResetEvaluation();
				}
			}
			bool flag = this._detachments.Count == 0;
			while (!flag)
			{
				ValueTuple<IDetachment, DetachmentData> valueTuple3 = new ValueTuple<IDetachment, DetachmentData>(null, null);
				float num = float.MinValue;
				foreach (ValueTuple<IDetachment, DetachmentData> valueTuple4 in this._detachments)
				{
					if (this._team.Mission.Mode != MissionMode.Deployment || !this._team.IsAttacker || (!(valueTuple4.Item1 is SiegeLadder) && !(valueTuple4.Item1 is StrategicArea)))
					{
						float detachmentWeightFromCache = valueTuple4.Item1.GetDetachmentWeightFromCache();
						if (num < detachmentWeightFromCache && valueTuple4.Item2.IsPrecalculated() && !valueTuple4.Item1.IsEvaluated())
						{
							num = detachmentWeightFromCache;
							valueTuple3 = valueTuple4;
						}
					}
				}
				if (valueTuple3.Item1 != null)
				{
					IDetachment item = valueTuple3.Item1;
					DetachmentData item2 = valueTuple3.Item2;
					if (valueTuple3.Item1.IsDetachmentRecentlyEvaluated())
					{
						foreach (ValueTuple<IDetachment, DetachmentData> valueTuple5 in this._detachments)
						{
							if (!valueTuple5.Item1.IsEvaluated())
							{
								valueTuple5.Item1.UnmarkDetachment();
							}
						}
					}
					item.GetSlotIndexWeightTuples(this._slotIndexWeightTuplesCache);
					while (!flag && this._slotIndexWeightTuplesCache.Count > 0)
					{
						ValueTuple<int, float> valueTuple6 = new ValueTuple<int, float>(0, 0f);
						float num2 = float.MinValue;
						foreach (ValueTuple<int, float> valueTuple7 in this._slotIndexWeightTuplesCache)
						{
							if (num2 < valueTuple7.Item2)
							{
								num2 = valueTuple7.Item2;
								valueTuple6 = valueTuple7;
							}
						}
						float num3 = float.MaxValue;
						int num4 = -1;
						for (int i = 0; i < item2.agentScores.Count; i++)
						{
							ValueTuple<Agent, List<float>> valueTuple8 = item2.agentScores[i];
							if (item.IsSlotAtIndexAvailableForAgent(valueTuple6.Item1, valueTuple8.Item1))
							{
								float num5 = valueTuple8.Item2[valueTuple6.Item1];
								if (num3 > num5)
								{
									num3 = num5;
									num4 = i;
								}
							}
						}
						if (num4 != -1)
						{
							Agent movingAgentAtSlotIndex = item.GetMovingAgentAtSlotIndex(valueTuple6.Item1);
							float num6 = float.MaxValue;
							if (movingAgentAtSlotIndex != null)
							{
								int num7 = -1;
								for (int j = 0; j < item2.agentScores.Count; j++)
								{
									if (item2.agentScores[j].Item1 == movingAgentAtSlotIndex)
									{
										num7 = j;
										break;
									}
								}
								float exactCostOfAgentAtSlot = item.GetExactCostOfAgentAtSlot(movingAgentAtSlotIndex, valueTuple6.Item1);
								if (num7 != -1)
								{
									item2.agentScores[num7].Item2[valueTuple6.Item1] = exactCostOfAgentAtSlot;
								}
								num6 = exactCostOfAgentAtSlot;
							}
							if (movingAgentAtSlotIndex != null)
							{
								item.MarkSlotAtIndex(valueTuple6.Item1);
							}
							ValueTuple<Agent, List<float>> valueTuple9 = item2.agentScores[num4];
							float num8 = valueTuple9.Item2[valueTuple6.Item1];
							if (movingAgentAtSlotIndex != null && num6 <= num8)
							{
								flag = true;
							}
							else if (movingAgentAtSlotIndex != null)
							{
								float exactCostOfAgentAtSlot2 = item.GetExactCostOfAgentAtSlot(valueTuple9.Item1, valueTuple6.Item1);
								valueTuple9.Item2[valueTuple6.Item1] = exactCostOfAgentAtSlot2;
								if (num6 <= exactCostOfAgentAtSlot2)
								{
									flag = true;
								}
							}
							if (!flag)
							{
								item.AddAgentAtSlotIndex(valueTuple9.Item1, valueTuple6.Item1);
								flag = true;
							}
						}
						else
						{
							this._slotIndexWeightTuplesCache.Remove(valueTuple6);
						}
					}
					this._slotIndexWeightTuplesCache.Clear();
					if (!flag)
					{
						valueTuple3.Item1.SetAsEvaluated();
					}
				}
				else
				{
					flag = true;
				}
			}
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00031E94 File Offset: 0x00030094
		public void TickAgent(Agent agent)
		{
			bool isDetachedFromFormation = agent.IsDetachedFromFormation;
			if (agent.IsDetachableFromFormation)
			{
				if (isDetachedFromFormation && !agent.Detachment.IsAgentEligible(agent))
				{
					agent.Detachment.RemoveAgent(agent);
					Formation formation = agent.Formation;
					if (formation != null)
					{
						formation.AttachUnit(agent);
					}
				}
				if (!agent.IsDetachedFromFormation)
				{
					float currentTime = Mission.Current.CurrentTime;
					bool flag = currentTime - agent.LastDetachmentTickAgentTime > 1.5f;
					using (List<IDetachment>.Enumerator enumerator = agent.Formation.Detachments.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							IDetachment detachment = enumerator.Current;
							float detachmentWeight = detachment.GetDetachmentWeight(agent.Formation.Team.Side);
							DetachmentData detachmentData = this._detachmentDataDictionary[detachment];
							if (detachmentWeight > -3.4028235E+38f)
							{
								int num = -1;
								for (int i = 0; i < detachmentData.agentScores.Count; i++)
								{
									if (detachmentData.agentScores[i].Item1 == agent)
									{
										num = i;
										break;
									}
								}
								if (num == -1)
								{
									if (detachmentData.agentScores.Count == 0)
									{
										detachmentData.firstTime = currentTime;
									}
									List<float> templateCostsOfAgent = detachment.GetTemplateCostsOfAgent(agent, null);
									detachmentData.agentScores.Add(new ValueTuple<Agent, List<float>>(agent, templateCostsOfAgent));
									agent.SetLastDetachmentTickAgentTime(currentTime);
								}
								else if (flag)
								{
									ValueTuple<Agent, List<float>> valueTuple = detachmentData.agentScores[num];
									detachmentData.agentScores[num] = new ValueTuple<Agent, List<float>>(valueTuple.Item1, detachment.GetTemplateCostsOfAgent(agent, valueTuple.Item2));
									agent.SetLastDetachmentTickAgentTime(currentTime);
								}
							}
							else
							{
								detachmentData.firstTime = currentTime;
							}
						}
						return;
					}
				}
				if (agent.AIMoveToGameObjectIsEnabled())
				{
					float currentTime2 = Mission.Current.CurrentTime;
					DetachmentData detachmentData2 = this._detachmentDataDictionary[agent.Detachment];
					int num2 = -1;
					for (int j = 0; j < detachmentData2.agentScores.Count; j++)
					{
						if (detachmentData2.agentScores[j].Item1 == agent)
						{
							num2 = j;
							break;
						}
					}
					if (num2 == -1)
					{
						if (detachmentData2.agentScores.Count == 0)
						{
							detachmentData2.firstTime = currentTime2;
						}
						List<float> templateCostsOfAgent2 = agent.Detachment.GetTemplateCostsOfAgent(agent, null);
						detachmentData2.agentScores.Add(new ValueTuple<Agent, List<float>>(agent, templateCostsOfAgent2));
						agent.SetLastDetachmentTickAgentTime(currentTime2);
						return;
					}
					if (currentTime2 - agent.LastDetachmentTickAgentTime > 1.5f)
					{
						ValueTuple<Agent, List<float>> valueTuple2 = detachmentData2.agentScores[num2];
						detachmentData2.agentScores[num2] = new ValueTuple<Agent, List<float>>(valueTuple2.Item1, agent.Detachment.GetTemplateCostsOfAgent(agent, valueTuple2.Item2));
						agent.SetLastDetachmentTickAgentTime(currentTime2);
					}
				}
			}
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x00032160 File Offset: 0x00030360
		public void OnAgentRemoved(Agent agent)
		{
			Predicate<ValueTuple<Agent, List<float>>> <>9__0;
			foreach (IDetachment key in agent.Formation.Detachments)
			{
				List<ValueTuple<Agent, List<float>>> agentScores = this._detachmentDataDictionary[key].agentScores;
				Predicate<ValueTuple<Agent, List<float>>> match;
				if ((match = <>9__0) == null)
				{
					match = (<>9__0 = ((ValueTuple<Agent, List<float>> ags) => ags.Item1 == agent));
				}
				agentScores.RemoveAll(match);
			}
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x000321FC File Offset: 0x000303FC
		public void RemoveScoresOfAgentFromDetachments(Agent agent)
		{
			foreach (ValueTuple<IDetachment, DetachmentData> valueTuple in this._detachments)
			{
				if (!agent.AIMoveToGameObjectIsEnabled() || agent.Detachment != valueTuple.Item1)
				{
					valueTuple.Item2.RemoveScoreOfAgent(agent);
				}
			}
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0003226C File Offset: 0x0003046C
		public void RemoveScoresOfAgentFromDetachment(Agent agent, IDetachment detachmentToBeRemovedFrom)
		{
			foreach (ValueTuple<IDetachment, DetachmentData> valueTuple in this._detachments)
			{
				if (detachmentToBeRemovedFrom == valueTuple.Item1)
				{
					valueTuple.Item2.RemoveScoreOfAgent(agent);
				}
			}
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x000322D0 File Offset: 0x000304D0
		public void AddAgentAsMovingToDetachment(Agent agent, IDetachment detachment)
		{
			if (detachment != null)
			{
				this._detachmentDataDictionary[detachment].MovingAgentCount++;
			}
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x000322EE File Offset: 0x000304EE
		public void RemoveAgentAsMovingToDetachment(Agent agent)
		{
			if (agent.Detachment != null)
			{
				this._detachmentDataDictionary[agent.Detachment].MovingAgentCount--;
			}
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00032316 File Offset: 0x00030516
		public void AddAgentAsDefendingToDetachment(Agent agent, IDetachment detachment)
		{
			this._detachmentDataDictionary[detachment].DefendingAgentCount++;
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x00032334 File Offset: 0x00030534
		public void RemoveAgentAsDefendingToDetachment(Agent agent)
		{
			if (!this._detachmentDataDictionary.ContainsKey(agent.Detachment))
			{
				Debug.Print("DUMP-1671 | " + ((agent.Detachment != null) ? agent.Detachment.ToString() : "null"), 0, Debug.DebugColor.White, 17592186044416UL);
			}
			this._detachmentDataDictionary[agent.Detachment].DefendingAgentCount--;
		}

		// Token: 0x0600115C RID: 4444 RVA: 0x000323A7 File Offset: 0x000305A7
		[Conditional("DEBUG")]
		private void AssertDetachments()
		{
		}

		// Token: 0x0600115D RID: 4445 RVA: 0x000323AC File Offset: 0x000305AC
		[Conditional("DEBUG")]
		public void AssertDetachment(Team team, IDetachment detachment)
		{
			from f in this._detachmentDataDictionary[detachment].joinedFormations
			where f.CountOfUnits > 0
			select f;
			from f in team.FormationsIncludingSpecialAndEmpty
			where f.CountOfUnits > 0 && f.Detachments.Contains(detachment)
			select f;
		}

		// Token: 0x04000401 RID: 1025
		private readonly MBList<ValueTuple<IDetachment, DetachmentData>> _detachments;

		// Token: 0x04000402 RID: 1026
		private readonly Dictionary<IDetachment, DetachmentData> _detachmentDataDictionary;

		// Token: 0x04000403 RID: 1027
		private readonly List<ValueTuple<int, float>> _slotIndexWeightTuplesCache;

		// Token: 0x04000404 RID: 1028
		private readonly Team _team;
	}
}

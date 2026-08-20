using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200030F RID: 783
	public class MPConditionalEffect
	{
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x000ADB6A File Offset: 0x000ABD6A
		public MBReadOnlyList<MPPerkCondition> Conditions { get; }

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x000ADB72 File Offset: 0x000ABD72
		public MBReadOnlyList<MPPerkEffectBase> Effects { get; }

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06002D02 RID: 11522 RVA: 0x000ADB7C File Offset: 0x000ABD7C
		public MPPerkCondition.PerkEventFlags EventFlags
		{
			get
			{
				MPPerkCondition.PerkEventFlags perkEventFlags = MPPerkCondition.PerkEventFlags.None;
				foreach (MPPerkCondition mpperkCondition in this.Conditions)
				{
					perkEventFlags |= mpperkCondition.EventFlags;
				}
				return perkEventFlags;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002D03 RID: 11523 RVA: 0x000ADBD4 File Offset: 0x000ABDD4
		public bool IsTickRequired
		{
			get
			{
				using (List<MPPerkEffectBase>.Enumerator enumerator = this.Effects.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.IsTickRequired)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x000ADC30 File Offset: 0x000ABE30
		public MPConditionalEffect(List<string> gameModes, XmlNode node)
		{
			MBList<MPPerkCondition> mblist = new MBList<MPPerkCondition>();
			MBList<MPPerkEffectBase> mblist2 = new MBList<MPPerkEffectBase>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.Name == "Conditions")
				{
					using (IEnumerator enumerator2 = xmlNode.ChildNodes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlNode xmlNode2 = (XmlNode)obj2;
							if (xmlNode2.NodeType == XmlNodeType.Element)
							{
								mblist.Add(MPPerkCondition.CreateFrom(gameModes, xmlNode2));
							}
						}
						continue;
					}
				}
				if (xmlNode.Name == "Effects")
				{
					foreach (object obj3 in xmlNode.ChildNodes)
					{
						XmlNode xmlNode3 = (XmlNode)obj3;
						if (xmlNode3.NodeType == XmlNodeType.Element)
						{
							MPPerkEffect item = MPPerkEffect.CreateFrom(xmlNode3);
							mblist2.Add(item);
						}
					}
				}
			}
			this.Conditions = mblist;
			this.Effects = mblist2;
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x000ADD94 File Offset: 0x000ABF94
		public bool Check(MissionPeer peer)
		{
			using (List<MPPerkCondition>.Enumerator enumerator = this.Conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Check(peer))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002D06 RID: 11526 RVA: 0x000ADDF0 File Offset: 0x000ABFF0
		public bool Check(Agent agent)
		{
			using (List<MPPerkCondition>.Enumerator enumerator = this.Conditions.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (!enumerator.Current.Check(agent))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002D07 RID: 11527 RVA: 0x000ADE4C File Offset: 0x000AC04C
		public void OnEvent(bool isWarmup, MissionPeer peer, MPConditionalEffect.ConditionalEffectContainer container)
		{
			if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) <= 0)
			{
				if (peer == null)
				{
					return;
				}
				Agent controlledAgent = peer.ControlledAgent;
				bool? flag = (controlledAgent != null) ? new bool?(controlledAgent.IsActive()) : null;
				bool flag2 = true;
				if (!(flag.GetValueOrDefault() == flag2 & flag != null))
				{
					return;
				}
			}
			bool flag3 = true;
			foreach (MPPerkCondition mpperkCondition in this.Conditions)
			{
				if (mpperkCondition.IsPeerCondition && !mpperkCondition.Check(peer))
				{
					flag3 = false;
					break;
				}
			}
			if (!flag3)
			{
				if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0)
				{
					MBReadOnlyList<IFormationUnit> mbreadOnlyList;
					if (peer == null)
					{
						mbreadOnlyList = null;
					}
					else
					{
						Formation controlledFormation = peer.ControlledFormation;
						mbreadOnlyList = ((controlledFormation != null) ? controlledFormation.Arrangement.GetAllUnits() : null);
					}
					MBReadOnlyList<IFormationUnit> mbreadOnlyList2 = mbreadOnlyList;
					if (mbreadOnlyList2 == null)
					{
						return;
					}
					using (List<IFormationUnit>.Enumerator enumerator2 = mbreadOnlyList2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Agent agent;
							if ((agent = (enumerator2.Current as Agent)) != null && agent.IsActive())
							{
								this.UpdateAgentState(isWarmup, container, agent, false);
							}
						}
						return;
					}
				}
				this.UpdateAgentState(isWarmup, container, peer.ControlledAgent, false);
				return;
			}
			if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0)
			{
				MBReadOnlyList<IFormationUnit> mbreadOnlyList3;
				if (peer == null)
				{
					mbreadOnlyList3 = null;
				}
				else
				{
					Formation controlledFormation2 = peer.ControlledFormation;
					mbreadOnlyList3 = ((controlledFormation2 != null) ? controlledFormation2.Arrangement.GetAllUnits() : null);
				}
				MBReadOnlyList<IFormationUnit> mbreadOnlyList4 = mbreadOnlyList3;
				if (mbreadOnlyList4 == null)
				{
					return;
				}
				using (List<IFormationUnit>.Enumerator enumerator2 = mbreadOnlyList4.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						Agent agent2;
						if ((agent2 = (enumerator2.Current as Agent)) != null && agent2.IsActive())
						{
							bool state = true;
							foreach (MPPerkCondition mpperkCondition2 in this.Conditions)
							{
								if (!mpperkCondition2.IsPeerCondition && !mpperkCondition2.Check(agent2))
								{
									state = false;
									break;
								}
							}
							this.UpdateAgentState(isWarmup, container, agent2, state);
						}
					}
					return;
				}
			}
			bool state2 = true;
			foreach (MPPerkCondition mpperkCondition3 in this.Conditions)
			{
				if (!mpperkCondition3.IsPeerCondition && !mpperkCondition3.Check(peer.ControlledAgent))
				{
					state2 = false;
					break;
				}
			}
			this.UpdateAgentState(isWarmup, container, peer.ControlledAgent, state2);
		}

		// Token: 0x06002D08 RID: 11528 RVA: 0x000AE0EC File Offset: 0x000AC2EC
		public void OnEvent(bool isWarmup, Agent agent, MPConditionalEffect.ConditionalEffectContainer container)
		{
			if (agent != null)
			{
				bool state = true;
				using (List<MPPerkCondition>.Enumerator enumerator = this.Conditions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (!enumerator.Current.Check(agent))
						{
							state = false;
							break;
						}
					}
				}
				this.UpdateAgentState(isWarmup, container, agent, state);
			}
		}

		// Token: 0x06002D09 RID: 11529 RVA: 0x000AE154 File Offset: 0x000AC354
		public void OnTick(bool isWarmup, MissionPeer peer, int tickCount)
		{
			if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) <= 0)
			{
				if (peer == null)
				{
					return;
				}
				Agent controlledAgent = peer.ControlledAgent;
				bool? flag = (controlledAgent != null) ? new bool?(controlledAgent.IsActive()) : null;
				bool flag2 = true;
				if (!(flag.GetValueOrDefault() == flag2 & flag != null))
				{
					return;
				}
			}
			bool flag3 = true;
			foreach (MPPerkCondition mpperkCondition in this.Conditions)
			{
				if (mpperkCondition.IsPeerCondition && !mpperkCondition.Check(peer))
				{
					flag3 = false;
					break;
				}
			}
			if (flag3)
			{
				if (MultiplayerOptions.OptionType.NumberOfBotsPerFormation.GetIntValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions) > 0)
				{
					MBReadOnlyList<IFormationUnit> mbreadOnlyList;
					if (peer == null)
					{
						mbreadOnlyList = null;
					}
					else
					{
						Formation controlledFormation = peer.ControlledFormation;
						mbreadOnlyList = ((controlledFormation != null) ? controlledFormation.Arrangement.GetAllUnits() : null);
					}
					MBReadOnlyList<IFormationUnit> mbreadOnlyList2 = mbreadOnlyList;
					if (mbreadOnlyList2 == null)
					{
						return;
					}
					using (List<IFormationUnit>.Enumerator enumerator2 = mbreadOnlyList2.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							Agent agent;
							if ((agent = (enumerator2.Current as Agent)) != null && agent.IsActive())
							{
								bool flag4 = true;
								foreach (MPPerkCondition mpperkCondition2 in this.Conditions)
								{
									if (!mpperkCondition2.IsPeerCondition && !mpperkCondition2.Check(agent))
									{
										flag4 = false;
										break;
									}
								}
								if (flag4)
								{
									foreach (MPPerkEffectBase mpperkEffectBase in this.Effects)
									{
										if ((!isWarmup || !mpperkEffectBase.IsDisabledInWarmup) && mpperkEffectBase.IsTickRequired)
										{
											mpperkEffectBase.OnTick(agent, tickCount);
										}
									}
								}
							}
						}
						return;
					}
				}
				bool flag5 = true;
				foreach (MPPerkCondition mpperkCondition3 in this.Conditions)
				{
					if (!mpperkCondition3.IsPeerCondition && !mpperkCondition3.Check(peer.ControlledAgent))
					{
						flag5 = false;
						break;
					}
				}
				if (flag5)
				{
					foreach (MPPerkEffectBase mpperkEffectBase2 in this.Effects)
					{
						if ((!isWarmup || !mpperkEffectBase2.IsDisabledInWarmup) && mpperkEffectBase2.IsTickRequired)
						{
							mpperkEffectBase2.OnTick(peer.ControlledAgent, tickCount);
						}
					}
				}
			}
		}

		// Token: 0x06002D0A RID: 11530 RVA: 0x000AE414 File Offset: 0x000AC614
		private void UpdateAgentState(bool isWarmup, MPConditionalEffect.ConditionalEffectContainer container, Agent agent, bool state)
		{
			if (container.GetState(this, agent) != state)
			{
				container.SetState(this, agent, state);
				foreach (MPPerkEffectBase mpperkEffectBase in this.Effects)
				{
					if (!isWarmup || !mpperkEffectBase.IsDisabledInWarmup)
					{
						mpperkEffectBase.OnUpdate(agent, state);
					}
				}
			}
		}

		// Token: 0x020005FC RID: 1532
		public class ConditionalEffectContainer : List<MPConditionalEffect>
		{
			// Token: 0x06003FC8 RID: 16328 RVA: 0x000F918C File Offset: 0x000F738C
			public ConditionalEffectContainer()
			{
			}

			// Token: 0x06003FC9 RID: 16329 RVA: 0x000F9194 File Offset: 0x000F7394
			public ConditionalEffectContainer(IEnumerable<MPConditionalEffect> conditionalEffects) : base(conditionalEffects)
			{
			}

			// Token: 0x06003FCA RID: 16330 RVA: 0x000F91A0 File Offset: 0x000F73A0
			public bool GetState(MPConditionalEffect conditionalEffect, Agent agent)
			{
				ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState> conditionalWeakTable;
				MPConditionalEffect.ConditionalEffectContainer.ConditionState conditionState;
				return this._states != null && this._states.TryGetValue(conditionalEffect, out conditionalWeakTable) && conditionalWeakTable.TryGetValue(agent, out conditionState) && conditionState.IsSatisfied;
			}

			// Token: 0x06003FCB RID: 16331 RVA: 0x000F91D8 File Offset: 0x000F73D8
			public void SetState(MPConditionalEffect conditionalEffect, Agent agent, bool state)
			{
				if (this._states == null)
				{
					this._states = new Dictionary<MPConditionalEffect, ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState>>();
					ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState> conditionalWeakTable = new ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState>();
					conditionalWeakTable.Add(agent, new MPConditionalEffect.ConditionalEffectContainer.ConditionState
					{
						IsSatisfied = state
					});
					this._states.Add(conditionalEffect, conditionalWeakTable);
					return;
				}
				ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState> conditionalWeakTable2;
				if (!this._states.TryGetValue(conditionalEffect, out conditionalWeakTable2))
				{
					conditionalWeakTable2 = new ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState>();
					conditionalWeakTable2.Add(agent, new MPConditionalEffect.ConditionalEffectContainer.ConditionState
					{
						IsSatisfied = state
					});
					this._states.Add(conditionalEffect, conditionalWeakTable2);
					return;
				}
				MPConditionalEffect.ConditionalEffectContainer.ConditionState conditionState;
				if (!conditionalWeakTable2.TryGetValue(agent, out conditionState))
				{
					conditionalWeakTable2.Add(agent, new MPConditionalEffect.ConditionalEffectContainer.ConditionState
					{
						IsSatisfied = state
					});
					return;
				}
				conditionState.IsSatisfied = state;
			}

			// Token: 0x06003FCC RID: 16332 RVA: 0x000F927C File Offset: 0x000F747C
			public void ResetStates()
			{
				this._states = null;
			}

			// Token: 0x0400204D RID: 8269
			private Dictionary<MPConditionalEffect, ConditionalWeakTable<Agent, MPConditionalEffect.ConditionalEffectContainer.ConditionState>> _states;

			// Token: 0x020006CD RID: 1741
			private class ConditionState
			{
				// Token: 0x17000B26 RID: 2854
				// (get) Token: 0x060042CB RID: 17099 RVA: 0x000FF933 File Offset: 0x000FDB33
				// (set) Token: 0x060042CC RID: 17100 RVA: 0x000FF93B File Offset: 0x000FDB3B
				public bool IsSatisfied { get; set; }
			}
		}
	}
}

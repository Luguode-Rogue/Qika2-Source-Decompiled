using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x02000069 RID: 105
	public class MissionAgentContourControllerView : MissionView
	{
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0001E419 File Offset: 0x0001C619
		private bool _isAllowedByOption
		{
			get
			{
				return !BannerlordConfig.HideBattleUI || GameNetwork.IsMultiplayer;
			}
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0001E42C File Offset: 0x0001C62C
		public MissionAgentContourControllerView()
		{
			this._contourAgents = new List<Agent>();
			this._isMultiplayer = GameNetwork.IsSessionActive;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0001E4CA File Offset: 0x0001C6CA
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (this._isAllowedByOption)
			{
				bool getUIDebugMode = NativeConfig.GetUIDebugMode;
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0001E4E4 File Offset: 0x0001C6E4
		private void PopulateContourListWithAgents()
		{
			this._contourAgents.Clear();
			Mission mission = base.Mission;
			bool flag;
			if (mission == null)
			{
				flag = (null != null);
			}
			else
			{
				Team playerTeam = mission.PlayerTeam;
				flag = (((playerTeam != null) ? playerTeam.PlayerOrderController : null) != null);
			}
			if (flag)
			{
				foreach (Formation formation in Mission.Current.PlayerTeam.PlayerOrderController.SelectedFormations)
				{
					formation.ApplyActionOnEachUnit(delegate(Agent agent)
					{
						if (!agent.IsMainAgent)
						{
							this._contourAgents.Add(agent);
						}
					}, null);
				}
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0001E57C File Offset: 0x0001C77C
		public override void OnFocusGained(Agent agent, IFocusable focusableObject, bool isInteractable)
		{
			base.OnFocusGained(agent, focusableObject, isInteractable);
			bool isAllowedByOption = this._isAllowedByOption;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0001E58E File Offset: 0x0001C78E
		public override void OnFocusLost(Agent agent, IFocusable focusableObject)
		{
			base.OnFocusLost(agent, focusableObject);
			if (this._isAllowedByOption)
			{
				this.RemoveContourFromFocusedAgent();
				this._currentFocusedAgent = null;
			}
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0001E5AD File Offset: 0x0001C7AD
		private void AddContourToFocusedAgent()
		{
			if (this._currentFocusedAgent != null && !this._isContourAppliedToFocusedAgent)
			{
				MBAgentVisuals agentVisuals = this._currentFocusedAgent.AgentVisuals;
				if (agentVisuals != null)
				{
					agentVisuals.SetContourColor(new uint?(this._focusedContourColor), true);
				}
				this._isContourAppliedToFocusedAgent = true;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0001E5E8 File Offset: 0x0001C7E8
		private void RemoveContourFromFocusedAgent()
		{
			if (this._currentFocusedAgent != null && this._isContourAppliedToFocusedAgent)
			{
				if (this._contourAgents.Contains(this._currentFocusedAgent))
				{
					MBAgentVisuals agentVisuals = this._currentFocusedAgent.AgentVisuals;
					if (agentVisuals != null)
					{
						agentVisuals.SetContourColor(new uint?(this._nonFocusedContourColor), true);
					}
				}
				else
				{
					MBAgentVisuals agentVisuals2 = this._currentFocusedAgent.AgentVisuals;
					if (agentVisuals2 != null)
					{
						agentVisuals2.SetContourColor(null, true);
					}
				}
				this._isContourAppliedToFocusedAgent = false;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0001E664 File Offset: 0x0001C864
		private void ApplyContourToAllAgents()
		{
			if (!this._isContourAppliedToAllAgents)
			{
				foreach (Agent agent in this._contourAgents)
				{
					uint value = (agent == this._currentFocusedAgent) ? this._focusedContourColor : (this._isMultiplayer ? this._friendlyContourColor : this._nonFocusedContourColor);
					MBAgentVisuals agentVisuals = agent.AgentVisuals;
					if (agentVisuals != null)
					{
						agentVisuals.SetContourColor(new uint?(value), true);
					}
				}
				this._isContourAppliedToAllAgents = true;
			}
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0001E700 File Offset: 0x0001C900
		private void RemoveContourFromAllAgents()
		{
			if (this._isContourAppliedToAllAgents)
			{
				foreach (Agent agent in this._contourAgents)
				{
					if (this._currentFocusedAgent == null || agent != this._currentFocusedAgent)
					{
						MBAgentVisuals agentVisuals = agent.AgentVisuals;
						if (agentVisuals != null)
						{
							agentVisuals.SetContourColor(null, true);
						}
					}
				}
				this._isContourAppliedToAllAgents = false;
			}
		}

		// Token: 0x0400025C RID: 604
		private const bool IsEnabled = false;

		// Token: 0x0400025D RID: 605
		private uint _nonFocusedContourColor = new Color(0.85f, 0.85f, 0.85f, 1f).ToUnsignedInteger();

		// Token: 0x0400025E RID: 606
		private uint _focusedContourColor = new Color(1f, 0.84f, 0.35f, 1f).ToUnsignedInteger();

		// Token: 0x0400025F RID: 607
		private uint _friendlyContourColor = new Color(0.44f, 0.83f, 0.26f, 1f).ToUnsignedInteger();

		// Token: 0x04000260 RID: 608
		private List<Agent> _contourAgents;

		// Token: 0x04000261 RID: 609
		private Agent _currentFocusedAgent;

		// Token: 0x04000262 RID: 610
		private bool _isContourAppliedToAllAgents;

		// Token: 0x04000263 RID: 611
		private bool _isContourAppliedToFocusedAgent;

		// Token: 0x04000264 RID: 612
		private bool _isMultiplayer;
	}
}

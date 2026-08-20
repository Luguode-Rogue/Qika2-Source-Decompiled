using System;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade.MissionRepresentatives;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002B3 RID: 691
	public class MissionMultiplayerGameModeDuelClient : MissionMultiplayerGameModeBaseClient
	{
		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x00090C56 File Offset: 0x0008EE56
		public override bool IsGameModeUsingGold
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002712 RID: 10002 RVA: 0x00090C59 File Offset: 0x0008EE59
		public override bool IsGameModeTactical
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x00090C5C File Offset: 0x0008EE5C
		public override bool IsGameModeUsingRoundCountdown
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06002714 RID: 10004 RVA: 0x00090C5F File Offset: 0x0008EE5F
		public override bool IsGameModeUsingAllowCultureChange
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x00090C62 File Offset: 0x0008EE62
		public override bool IsGameModeUsingAllowTroopChange
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06002716 RID: 10006 RVA: 0x00090C65 File Offset: 0x0008EE65
		public override MultiplayerGameType GameType
		{
			get
			{
				return MultiplayerGameType.Duel;
			}
		}

		// Token: 0x17000786 RID: 1926
		// (get) Token: 0x06002717 RID: 10007 RVA: 0x00090C68 File Offset: 0x0008EE68
		public bool IsInDuel
		{
			get
			{
				MissionPeer component = GameNetwork.MyPeer.GetComponent<MissionPeer>();
				bool? flag;
				if (component == null)
				{
					flag = null;
				}
				else
				{
					Team team = component.Team;
					flag = ((team != null) ? new bool?(team.IsDefender) : null);
				}
				return flag ?? false;
			}
		}

		// Token: 0x17000787 RID: 1927
		// (get) Token: 0x06002718 RID: 10008 RVA: 0x00090CBF File Offset: 0x0008EEBF
		// (set) Token: 0x06002719 RID: 10009 RVA: 0x00090CC7 File Offset: 0x0008EEC7
		public DuelMissionRepresentative MyRepresentative { get; private set; }

		// Token: 0x0600271A RID: 10010 RVA: 0x00090CD0 File Offset: 0x0008EED0
		private void OnMyClientSynchronized()
		{
			this.MyRepresentative = GameNetwork.MyPeer.GetComponent<DuelMissionRepresentative>();
			Action onMyRepresentativeAssigned = this.OnMyRepresentativeAssigned;
			if (onMyRepresentativeAssigned != null)
			{
				onMyRepresentativeAssigned();
			}
			this.MyRepresentative.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Add);
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x00090CFF File Offset: 0x0008EEFF
		public override int GetGoldAmount()
		{
			return 0;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00090D02 File Offset: 0x0008EF02
		public override void OnGoldAmountChangedForRepresentative(MissionRepresentativeBase representative, int goldAmount)
		{
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x00090D04 File Offset: 0x0008EF04
		public override void OnBehaviorInitialize()
		{
			base.OnBehaviorInitialize();
			base.MissionNetworkComponent.OnMyClientSynchronized += this.OnMyClientSynchronized;
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x00090D23 File Offset: 0x0008EF23
		public override void OnRemoveBehavior()
		{
			base.OnRemoveBehavior();
			base.MissionNetworkComponent.OnMyClientSynchronized -= this.OnMyClientSynchronized;
			if (this.MyRepresentative != null)
			{
				this.MyRepresentative.AddRemoveMessageHandlers(GameNetwork.NetworkMessageHandlerRegisterer.RegisterMode.Remove);
			}
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x00090D56 File Offset: 0x0008EF56
		public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
		{
			base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);
			if (this.MyRepresentative != null)
			{
				this.MyRepresentative.CheckHasRequestFromAndRemoveRequestIfNeeded(affectedAgent.MissionPeer);
			}
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x00090D80 File Offset: 0x0008EF80
		public override bool CanRequestCultureChange()
		{
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			return ((missionPeer != null) ? missionPeer.Team : null) != null && missionPeer.Team.IsAttacker;
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x00090DBC File Offset: 0x0008EFBC
		public override bool CanRequestTroopChange()
		{
			NetworkCommunicator myPeer = GameNetwork.MyPeer;
			MissionPeer missionPeer = (myPeer != null) ? myPeer.GetComponent<MissionPeer>() : null;
			return ((missionPeer != null) ? missionPeer.Team : null) != null && missionPeer.Team.IsAttacker;
		}

		// Token: 0x04000ED3 RID: 3795
		public Action OnMyRepresentativeAssigned;
	}
}

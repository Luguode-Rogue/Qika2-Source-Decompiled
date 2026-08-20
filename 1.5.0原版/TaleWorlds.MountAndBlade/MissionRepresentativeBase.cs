using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CF RID: 719
	public abstract class MissionRepresentativeBase : PeerComponent
	{
		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x060029CF RID: 10703 RVA: 0x0009DC25 File Offset: 0x0009BE25
		protected MissionRepresentativeBase.PlayerTypes PlayerType
		{
			get
			{
				if (!base.Peer.Communicator.IsNetworkActive)
				{
					return MissionRepresentativeBase.PlayerTypes.Bot;
				}
				if (!base.Peer.Communicator.IsServerPeer)
				{
					return MissionRepresentativeBase.PlayerTypes.Client;
				}
				return MissionRepresentativeBase.PlayerTypes.Server;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060029D0 RID: 10704 RVA: 0x0009DC50 File Offset: 0x0009BE50
		// (set) Token: 0x060029D1 RID: 10705 RVA: 0x0009DC58 File Offset: 0x0009BE58
		public Agent ControlledAgent { get; private set; }

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060029D2 RID: 10706 RVA: 0x0009DC64 File Offset: 0x0009BE64
		// (set) Token: 0x060029D3 RID: 10707 RVA: 0x0009DCA4 File Offset: 0x0009BEA4
		public int Gold
		{
			get
			{
				if (this._gold < 0)
				{
					return this._gold;
				}
				bool flag;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.UnlimitedGold, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out flag);
				if (!flag)
				{
					return this._gold;
				}
				return 2000;
			}
			private set
			{
				if (value < 0)
				{
					this._gold = value;
					return;
				}
				bool flag;
				MultiplayerOptions.Instance.GetOptionFromOptionType(MultiplayerOptions.OptionType.UnlimitedGold, MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions).GetValue(out flag);
				this._gold = ((!flag) ? value : 2000);
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x060029D4 RID: 10708 RVA: 0x0009DCE2 File Offset: 0x0009BEE2
		public MissionPeer MissionPeer
		{
			get
			{
				if (this._missionPeer == null)
				{
					this._missionPeer = base.GetComponent<MissionPeer>();
				}
				return this._missionPeer;
			}
		}

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x060029D5 RID: 10709 RVA: 0x0009DD00 File Offset: 0x0009BF00
		// (remove) Token: 0x060029D6 RID: 10710 RVA: 0x0009DD38 File Offset: 0x0009BF38
		public event Action OnGoldUpdated;

		// Token: 0x060029D8 RID: 10712 RVA: 0x0009DD75 File Offset: 0x0009BF75
		public void SetAgent(Agent agent)
		{
			this.ControlledAgent = agent;
			if (this.ControlledAgent != null)
			{
				this.ControlledAgent.SetMissionRepresentative(this);
				this.OnAgentSpawned();
			}
		}

		// Token: 0x060029D9 RID: 10713 RVA: 0x0009DD98 File Offset: 0x0009BF98
		public virtual void OnAgentSpawned()
		{
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x0009DD9A File Offset: 0x0009BF9A
		public virtual void Tick(float dt)
		{
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x0009DD9C File Offset: 0x0009BF9C
		public void UpdateGold(int gold)
		{
			this.Gold = gold;
			Action onGoldUpdated = this.OnGoldUpdated;
			if (onGoldUpdated == null)
			{
				return;
			}
			onGoldUpdated();
		}

		// Token: 0x0400100C RID: 4108
		private int _gold;

		// Token: 0x0400100D RID: 4109
		private MissionPeer _missionPeer;

		// Token: 0x020005B7 RID: 1463
		protected enum PlayerTypes
		{
			// Token: 0x04001F2C RID: 7980
			Bot,
			// Token: 0x04001F2D RID: 7981
			Client,
			// Token: 0x04001F2E RID: 7982
			Server
		}
	}
}

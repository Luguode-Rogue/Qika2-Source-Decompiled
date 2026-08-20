using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker.Targets;
using TaleWorlds.MountAndBlade.Objects;
using TaleWorlds.PlatformService;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.FlagMarker
{
	// Token: 0x02000096 RID: 150
	public class MultiplayerMissionMarkerVM : ViewModel
	{
		// Token: 0x06000ED9 RID: 3801 RVA: 0x0002D9DC File Offset: 0x0002BBDC
		public MultiplayerMissionMarkerVM(Camera missionCamera)
		{
			this._missionCamera = missionCamera;
			this.FlagTargets = new MBBindingList<MissionFlagMarkerTargetVM>();
			this.PeerTargets = new MBBindingList<MissionPeerMarkerTargetVM>();
			this.SiegeEngineTargets = new MBBindingList<MissionSiegeEngineMarkerTargetVM>();
			this.AlwaysVisibleTargets = new MBBindingList<MissionAlwaysVisibleMarkerTargetVM>();
			this._teammateDictionary = new Dictionary<MissionPeer, MissionPeerMarkerTargetVM>();
			this._distanceComparer = new MultiplayerMissionMarkerVM.MarkerDistanceComparer();
			this._commanderInfo = Mission.Current.GetMissionBehavior<ICommanderInfo>();
			if (this._commanderInfo != null)
			{
				this._commanderInfo.OnFlagNumberChangedEvent += this.OnFlagNumberChangedEvent;
				this._commanderInfo.OnCapturePointOwnerChangedEvent += this.OnCapturePointOwnerChangedEvent;
				this.OnFlagNumberChangedEvent();
				this._siegeClient = Mission.Current.GetMissionBehavior<MissionMultiplayerSiegeClient>();
				if (this._siegeClient != null)
				{
					this._siegeClient.OnCapturePointRemainingMoraleGainsChangedEvent += this.OnCapturePointRemainingMoraleGainsChanged;
				}
			}
			MissionPeer.OnTeamChanged += this.OnTeamChanged;
			this._friendIDs = new List<PlayerId>();
			foreach (IFriendListService friendListService in PlatformServices.Instance.GetFriendListServices())
			{
				this._friendIDs.AddRange(friendListService.GetAllFriends());
			}
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x0002DB00 File Offset: 0x0002BD00
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this._commanderInfo != null)
			{
				this._commanderInfo.OnFlagNumberChangedEvent -= this.OnFlagNumberChangedEvent;
				this._commanderInfo.OnCapturePointOwnerChangedEvent -= this.OnCapturePointOwnerChangedEvent;
				if (this._siegeClient != null)
				{
					this._siegeClient.OnCapturePointRemainingMoraleGainsChangedEvent -= this.OnCapturePointRemainingMoraleGainsChanged;
				}
			}
			MissionPeer.OnTeamChanged -= this.OnTeamChanged;
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x0002DB7C File Offset: 0x0002BD7C
		public void Tick(float dt)
		{
			this.OnRefreshPeerMarkers();
			this.UpdateAlwaysVisibleTargetScreenPosition();
			if (this.IsEnabled)
			{
				this.UpdateTargetScreenPositions();
				this._fadeOutTimerStarted = false;
				this._fadeOutTimer = 0f;
				this._prevEnabledState = this.IsEnabled;
			}
			else
			{
				if (this._prevEnabledState)
				{
					this._fadeOutTimerStarted = true;
				}
				if (this._fadeOutTimerStarted)
				{
					this._fadeOutTimer += dt;
				}
				if (this._fadeOutTimer < 2f)
				{
					this.UpdateTargetScreenPositions();
				}
				else
				{
					this._fadeOutTimerStarted = false;
				}
			}
			this._prevEnabledState = this.IsEnabled;
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x0002DC10 File Offset: 0x0002BE10
		private void OnCapturePointRemainingMoraleGainsChanged(int[] remainingMoraleGainsArr)
		{
			foreach (MissionFlagMarkerTargetVM missionFlagMarkerTargetVM in this.FlagTargets)
			{
				int flagIndex = missionFlagMarkerTargetVM.TargetFlag.FlagIndex;
				if (flagIndex >= 0 && flagIndex < remainingMoraleGainsArr.Length)
				{
					missionFlagMarkerTargetVM.OnRemainingMoraleChanged(remainingMoraleGainsArr[flagIndex]);
				}
			}
			Debug.Print("OnCapturePointRemainingMoraleGainsChanged: " + remainingMoraleGainsArr.Length, 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0002DC98 File Offset: 0x0002BE98
		private void OnTeamChanged(NetworkCommunicator peer, Team previousTeam, Team newTeam)
		{
			if (this._commanderInfo != null)
			{
				this.OnFlagNumberChangedEvent();
			}
			if (peer.IsMine)
			{
				this.SiegeEngineTargets.Clear();
				foreach (WeakGameEntity weakGameEntity in Mission.Current.GetActiveEntitiesWithScriptComponentOfType<SiegeWeapon>())
				{
					SiegeWeapon firstScriptOfType = weakGameEntity.GetFirstScriptOfType<SiegeWeapon>();
					if (newTeam.Side == firstScriptOfType.Side)
					{
						this.SiegeEngineTargets.Add(new MissionSiegeEngineMarkerTargetVM(firstScriptOfType));
					}
				}
			}
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0002DD2C File Offset: 0x0002BF2C
		private void UpdateTargetScreenPositions()
		{
			this.PeerTargets.ApplyActionOnAllItems(delegate(MissionPeerMarkerTargetVM pt)
			{
				pt.UpdateScreenPosition(this._missionCamera);
			});
			this.FlagTargets.ApplyActionOnAllItems(delegate(MissionFlagMarkerTargetVM ft)
			{
				ft.UpdateScreenPosition(this._missionCamera);
			});
			this.SiegeEngineTargets.ApplyActionOnAllItems(delegate(MissionSiegeEngineMarkerTargetVM st)
			{
				st.UpdateScreenPosition(this._missionCamera);
			});
			this.PeerTargets.Sort(this._distanceComparer);
			this.FlagTargets.Sort(this._distanceComparer);
			this.SiegeEngineTargets.Sort(this._distanceComparer);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0002DDB4 File Offset: 0x0002BFB4
		private void UpdateAlwaysVisibleTargetScreenPosition()
		{
			foreach (MissionAlwaysVisibleMarkerTargetVM missionAlwaysVisibleMarkerTargetVM in this.AlwaysVisibleTargets)
			{
				missionAlwaysVisibleMarkerTargetVM.UpdateScreenPosition(this._missionCamera);
			}
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0002DE04 File Offset: 0x0002C004
		private void OnFlagNumberChangedEvent()
		{
			this.ResetCapturePointLists();
			this.InitCapturePoints();
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0002DE14 File Offset: 0x0002C014
		private void InitCapturePoints()
		{
			if (this._commanderInfo != null)
			{
				foreach (FlagCapturePoint flag in (from c in this._commanderInfo.AllCapturePoints
				where !c.IsDeactivated
				select c).ToArray<FlagCapturePoint>())
				{
					MissionFlagMarkerTargetVM missionFlagMarkerTargetVM = new MissionFlagMarkerTargetVM(flag);
					this.FlagTargets.Add(missionFlagMarkerTargetVM);
					missionFlagMarkerTargetVM.OnOwnerChanged(this._commanderInfo.GetFlagOwner(flag));
					missionFlagMarkerTargetVM.IsEnabled = this.IsEnabled;
				}
			}
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0002DEA1 File Offset: 0x0002C0A1
		private void ResetCapturePointLists()
		{
			this.FlagTargets.Clear();
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0002DEB0 File Offset: 0x0002C0B0
		private void OnCapturePointOwnerChangedEvent(FlagCapturePoint flag, Team team)
		{
			foreach (MissionFlagMarkerTargetVM missionFlagMarkerTargetVM in this.FlagTargets)
			{
				if (missionFlagMarkerTargetVM.TargetFlag == flag)
				{
					missionFlagMarkerTargetVM.OnOwnerChanged(team);
				}
			}
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002DF08 File Offset: 0x0002C108
		private void OnRefreshPeerMarkers()
		{
			if (GameNetwork.MyPeer == null)
			{
				return;
			}
			Agent controlledAgent = GameNetwork.MyPeer.ControlledAgent;
			BattleSideEnum battleSideEnum = (controlledAgent != null) ? controlledAgent.Team.Side : BattleSideEnum.None;
			List<MissionPeerMarkerTargetVM> list = this.PeerTargets.ToList<MissionPeerMarkerTargetVM>();
			using (List<MissionPeer>.Enumerator enumerator = VirtualPlayer.Peers<MissionPeer>().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					MissionPeer missionPeer = enumerator.Current;
					MissionPeer missionPeer2 = missionPeer;
					if (((missionPeer2 != null) ? missionPeer2.Team : null) != null && !missionPeer.IsMine && missionPeer.Team.Side == battleSideEnum)
					{
						IEnumerable<MissionPeerMarkerTargetVM> source = this.PeerTargets.Where(delegate(MissionPeerMarkerTargetVM t)
						{
							MissionPeer targetPeer2 = t.TargetPeer;
							return targetPeer2 != null && targetPeer2.Peer.Id.Equals(missionPeer.Peer.Id);
						});
						if (source.Any<MissionPeerMarkerTargetVM>())
						{
							MissionPeerMarkerTargetVM currentMarker = source.First<MissionPeerMarkerTargetVM>();
							IEnumerable<MissionAlwaysVisibleMarkerTargetVM> source2 = from t in this.AlwaysVisibleTargets
							where t.TargetPeer.Peer.Id.Equals(currentMarker.TargetPeer.Peer.Id)
							select t;
							if (BannerlordConfig.EnableDeathIcon && !missionPeer.IsControlledAgentActive)
							{
								if (source2.Any<MissionAlwaysVisibleMarkerTargetVM>())
								{
									continue;
								}
								MissionPeer targetPeer = source.First<MissionPeerMarkerTargetVM>().TargetPeer;
								if (((targetPeer != null) ? targetPeer.ControlledAgent : null) != null)
								{
									MissionAlwaysVisibleMarkerTargetVM missionAlwaysVisibleMarkerTargetVM = new MissionAlwaysVisibleMarkerTargetVM(currentMarker.TargetPeer, source.First<MissionPeerMarkerTargetVM>().WorldPosition, new Action<MissionAlwaysVisibleMarkerTargetVM>(this.OnRemoveAlwaysVisibleMarker));
									missionAlwaysVisibleMarkerTargetVM.UpdateScreenPosition(this._missionCamera);
									this.AlwaysVisibleTargets.Add(missionAlwaysVisibleMarkerTargetVM);
									continue;
								}
								continue;
							}
						}
						if (!this._teammateDictionary.ContainsKey(missionPeer))
						{
							MissionPeerMarkerTargetVM missionPeerMarkerTargetVM = new MissionPeerMarkerTargetVM(missionPeer, this._friendIDs.Contains(missionPeer.Peer.Id));
							this.PeerTargets.Add(missionPeerMarkerTargetVM);
							this._teammateDictionary.Add(missionPeer, missionPeerMarkerTargetVM);
						}
						else
						{
							list.Remove(this._teammateDictionary[missionPeer]);
						}
					}
				}
			}
			using (List<MissionPeerMarkerTargetVM>.Enumerator enumerator2 = list.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					MissionPeerMarkerTargetVM missionPeerMarkerTargetVM2;
					if ((missionPeerMarkerTargetVM2 = enumerator2.Current) != null)
					{
						this.PeerTargets.Remove(missionPeerMarkerTargetVM2);
						this._teammateDictionary.Remove(missionPeerMarkerTargetVM2.TargetPeer);
					}
				}
			}
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x0002E194 File Offset: 0x0002C394
		public void OnRemoveAlwaysVisibleMarker(MissionAlwaysVisibleMarkerTargetVM marker)
		{
			this.AlwaysVisibleTargets.Remove(marker);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x0002E1A4 File Offset: 0x0002C3A4
		private void UpdateTargetStates(bool state)
		{
			this.PeerTargets.ApplyActionOnAllItems(delegate(MissionPeerMarkerTargetVM pt)
			{
				pt.IsEnabled = state;
			});
			this.FlagTargets.ApplyActionOnAllItems(delegate(MissionFlagMarkerTargetVM ft)
			{
				ft.IsEnabled = state;
			});
			this.SiegeEngineTargets.ApplyActionOnAllItems(delegate(MissionSiegeEngineMarkerTargetVM st)
			{
				st.IsEnabled = state;
			});
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x0002E203 File Offset: 0x0002C403
		// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x0002E20B File Offset: 0x0002C40B
		[DataSourceProperty]
		public MBBindingList<MissionFlagMarkerTargetVM> FlagTargets
		{
			get
			{
				return this._flagTargets;
			}
			set
			{
				if (value != this._flagTargets)
				{
					this._flagTargets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionFlagMarkerTargetVM>>(value, "FlagTargets");
				}
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x0002E229 File Offset: 0x0002C429
		// (set) Token: 0x06000EEA RID: 3818 RVA: 0x0002E231 File Offset: 0x0002C431
		[DataSourceProperty]
		public MBBindingList<MissionPeerMarkerTargetVM> PeerTargets
		{
			get
			{
				return this._peerTargets;
			}
			set
			{
				if (value != this._peerTargets)
				{
					this._peerTargets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionPeerMarkerTargetVM>>(value, "PeerTargets");
				}
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x0002E24F File Offset: 0x0002C44F
		// (set) Token: 0x06000EEC RID: 3820 RVA: 0x0002E257 File Offset: 0x0002C457
		[DataSourceProperty]
		public MBBindingList<MissionSiegeEngineMarkerTargetVM> SiegeEngineTargets
		{
			get
			{
				return this._siegeEngineTargets;
			}
			set
			{
				if (value != this._siegeEngineTargets)
				{
					this._siegeEngineTargets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionSiegeEngineMarkerTargetVM>>(value, "SiegeEngineTargets");
				}
			}
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x0002E275 File Offset: 0x0002C475
		// (set) Token: 0x06000EEE RID: 3822 RVA: 0x0002E27D File Offset: 0x0002C47D
		[DataSourceProperty]
		public MBBindingList<MissionAlwaysVisibleMarkerTargetVM> AlwaysVisibleTargets
		{
			get
			{
				return this._alwaysVisibleTargets;
			}
			set
			{
				if (value != this._alwaysVisibleTargets)
				{
					this._alwaysVisibleTargets = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionAlwaysVisibleMarkerTargetVM>>(value, "AlwaysVisibleTargets");
				}
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0002E29B File Offset: 0x0002C49B
		// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0002E2A3 File Offset: 0x0002C4A3
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
					this.UpdateTargetStates(value);
				}
			}
		}

		// Token: 0x040006D6 RID: 1750
		private readonly Camera _missionCamera;

		// Token: 0x040006D7 RID: 1751
		private bool _prevEnabledState;

		// Token: 0x040006D8 RID: 1752
		private bool _fadeOutTimerStarted;

		// Token: 0x040006D9 RID: 1753
		private float _fadeOutTimer;

		// Token: 0x040006DA RID: 1754
		private MultiplayerMissionMarkerVM.MarkerDistanceComparer _distanceComparer;

		// Token: 0x040006DB RID: 1755
		private readonly ICommanderInfo _commanderInfo;

		// Token: 0x040006DC RID: 1756
		private readonly Dictionary<MissionPeer, MissionPeerMarkerTargetVM> _teammateDictionary;

		// Token: 0x040006DD RID: 1757
		private readonly MissionMultiplayerSiegeClient _siegeClient;

		// Token: 0x040006DE RID: 1758
		private readonly List<PlayerId> _friendIDs;

		// Token: 0x040006DF RID: 1759
		private MBBindingList<MissionFlagMarkerTargetVM> _flagTargets;

		// Token: 0x040006E0 RID: 1760
		private MBBindingList<MissionPeerMarkerTargetVM> _peerTargets;

		// Token: 0x040006E1 RID: 1761
		private MBBindingList<MissionSiegeEngineMarkerTargetVM> _siegeEngineTargets;

		// Token: 0x040006E2 RID: 1762
		private MBBindingList<MissionAlwaysVisibleMarkerTargetVM> _alwaysVisibleTargets;

		// Token: 0x040006E3 RID: 1763
		private bool _isEnabled;

		// Token: 0x02000184 RID: 388
		public class MarkerDistanceComparer : IComparer<MissionMarkerTargetVM>
		{
			// Token: 0x060012D3 RID: 4819 RVA: 0x0003B670 File Offset: 0x00039870
			public int Compare(MissionMarkerTargetVM x, MissionMarkerTargetVM y)
			{
				return y.Distance.CompareTo(x.Distance);
			}
		}
	}
}

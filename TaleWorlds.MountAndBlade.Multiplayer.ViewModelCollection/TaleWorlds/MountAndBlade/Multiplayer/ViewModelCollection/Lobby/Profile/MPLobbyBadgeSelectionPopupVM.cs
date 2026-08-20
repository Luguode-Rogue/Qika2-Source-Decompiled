using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;
using TaleWorlds.MountAndBlade.Diamond.MultiplayerBadges;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Profile
{
	// Token: 0x02000035 RID: 53
	public class MPLobbyBadgeSelectionPopupVM : ViewModel
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00011699 File Offset: 0x0000F899
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x000116A1 File Offset: 0x0000F8A1
		public List<LobbyNotification> ActiveNotifications { get; private set; }

		// Token: 0x060004EB RID: 1259 RVA: 0x000116AA File Offset: 0x0000F8AA
		public MPLobbyBadgeSelectionPopupVM(Action onBadgeNotificationRead, Action onBadgeSelectionUpdated, Action<MPLobbyAchievementBadgeGroupVM> onBadgeProgressInfoRequested)
		{
			this._onBadgeNotificationRead = onBadgeNotificationRead;
			this._onBadgeSelectionUpdated = onBadgeSelectionUpdated;
			this._onBadgeProgressInfoRequested = onBadgeProgressInfoRequested;
			this.ActiveNotifications = new List<LobbyNotification>();
			this.Badges = new MBBindingList<MPLobbyBadgeItemVM>();
			this.AchivementBadgeGroups = new MBBindingList<MPLobbyAchievementBadgeGroupVM>();
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000116E8 File Offset: 0x0000F8E8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CloseText = GameTexts.FindText("str_close", null).ToString();
			this.BadgesText = new TextObject("{=nqYaiEo2}My Badges", null).ToString();
			this.SpecialBadgesText = new TextObject("{=yI9EV0II}Special Badges", null).ToString();
			this.AchievementBadgesText = new TextObject("{=n6yb5VCI}Achievement Badges", null).ToString();
			this.AchivementBadgeGroups.ApplyActionOnAllItems(delegate(MPLobbyAchievementBadgeGroupVM g)
			{
				g.RefreshValues();
			});
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001177D File Offset: 0x0000F97D
		public void RefreshPlayerData(PlayerData playerData)
		{
			this.UpdateBadges(false);
			this.UpdateBadgeSelection();
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001178C File Offset: 0x0000F98C
		public void RefreshKeyBindings(HotKey inspectProgressKey)
		{
			this._inspectProgressKey = inspectProgressKey;
			foreach (MPLobbyAchievementBadgeGroupVM mplobbyAchievementBadgeGroupVM in this.AchivementBadgeGroups)
			{
				mplobbyAchievementBadgeGroupVM.RefreshKeyBindings(inspectProgressKey);
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000117E0 File Offset: 0x0000F9E0
		public async void UpdateBadges(bool shouldClear = false)
		{
			Badge[] playerEarnedBadges = await NetworkMain.GameClient.GetPlayerBadges();
			this._playerEarnedBadges = playerEarnedBadges;
			if (shouldClear)
			{
				this.Badges.Clear();
			}
			if (!this.Badges.Any((MPLobbyBadgeItemVM b) => b.Badge == null))
			{
				this.Badges.Add(new MPLobbyBadgeItemVM(null, new Action(this.UpdateBadgeSelection), (Badge b) => true, new Action<MPLobbyBadgeItemVM>(this.OnBadgeInspected)));
			}
			if (BadgeManager.Badges != null)
			{
				using (List<Badge>.Enumerator enumerator = BadgeManager.Badges.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Badge badge = enumerator.Current;
						if ((badge.IsActive && !badge.IsVisibleOnlyWhenEarned) || this._playerEarnedBadges.Contains(badge))
						{
							if (badge.GroupId != null)
							{
								MPLobbyAchievementBadgeGroupVM mplobbyAchievementBadgeGroupVM = this.AchivementBadgeGroups.FirstOrDefault((MPLobbyAchievementBadgeGroupVM g) => g.GroupID == badge.GroupId);
								if (mplobbyAchievementBadgeGroupVM == null)
								{
									mplobbyAchievementBadgeGroupVM = new MPLobbyAchievementBadgeGroupVM(badge.GroupId, this._onBadgeProgressInfoRequested);
									mplobbyAchievementBadgeGroupVM.RefreshKeyBindings(this._inspectProgressKey);
									this.AchivementBadgeGroups.Add(mplobbyAchievementBadgeGroupVM);
									mplobbyAchievementBadgeGroupVM.OnGroupBadgeAdded(new MPLobbyBadgeItemVM(badge, new Action(this.UpdateBadgeSelection), new Func<Badge, bool>(this.HasPlayerEarnedBadge), new Action<MPLobbyBadgeItemVM>(this.OnBadgeInspected)));
								}
								else
								{
									MPLobbyBadgeItemVM mplobbyBadgeItemVM = mplobbyAchievementBadgeGroupVM.Badges.FirstOrDefault((MPLobbyBadgeItemVM b) => b.Badge == badge);
									if (mplobbyBadgeItemVM == null)
									{
										mplobbyAchievementBadgeGroupVM.OnGroupBadgeAdded(new MPLobbyBadgeItemVM(badge, new Action(this.UpdateBadgeSelection), new Func<Badge, bool>(this.HasPlayerEarnedBadge), new Action<MPLobbyBadgeItemVM>(this.OnBadgeInspected)));
									}
									else
									{
										mplobbyBadgeItemVM.UpdateWith(badge);
									}
								}
							}
							else
							{
								MPLobbyBadgeItemVM mplobbyBadgeItemVM2 = this.Badges.SingleOrDefault((MPLobbyBadgeItemVM b) => b.Badge == badge);
								if (mplobbyBadgeItemVM2 == null)
								{
									this.Badges.Add(new MPLobbyBadgeItemVM(badge, new Action(this.UpdateBadgeSelection), new Func<Badge, bool>(this.HasPlayerEarnedBadge), new Action<MPLobbyBadgeItemVM>(this.OnBadgeInspected)));
								}
								else
								{
									mplobbyBadgeItemVM2.UpdateWith(badge);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00011824 File Offset: 0x0000FA24
		public void UpdateBadgeSelection()
		{
			foreach (MPLobbyBadgeItemVM mplobbyBadgeItemVM in this.Badges)
			{
				mplobbyBadgeItemVM.UpdateIsSelected();
			}
			foreach (MPLobbyAchievementBadgeGroupVM mplobbyAchievementBadgeGroupVM in this.AchivementBadgeGroups)
			{
				mplobbyAchievementBadgeGroupVM.UpdateBadgeSelection();
			}
			Action onBadgeSelectionUpdated = this._onBadgeSelectionUpdated;
			if (onBadgeSelectionUpdated == null)
			{
				return;
			}
			onBadgeSelectionUpdated();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000118B8 File Offset: 0x0000FAB8
		private bool HasPlayerEarnedBadge(Badge badge)
		{
			Badge[] playerEarnedBadges = this._playerEarnedBadges;
			return playerEarnedBadges != null && playerEarnedBadges.Contains(badge);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000118CC File Offset: 0x0000FACC
		public void OnNotificationReceived(LobbyNotification notification)
		{
			string badgeID = notification.Parameters["badge_id"];
			IEnumerable<MPLobbyBadgeItemVM> badges = this.Badges;
			Func<MPLobbyBadgeItemVM, bool> <>9__0;
			Func<MPLobbyBadgeItemVM, bool> predicate;
			if ((predicate = <>9__0) == null)
			{
				predicate = (<>9__0 = ((MPLobbyBadgeItemVM badge) => badge.BadgeId == badgeID));
			}
			foreach (MPLobbyBadgeItemVM mplobbyBadgeItemVM in badges.Where(predicate))
			{
				mplobbyBadgeItemVM.HasNotification = true;
			}
			this.ActiveNotifications.Add(notification);
			this.RefreshNotificationInfo();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001196C File Offset: 0x0000FB6C
		public void OnBadgeInspected(MPLobbyBadgeItemVM badge)
		{
			this.InspectedBadge = badge;
			if (badge != null)
			{
				string badgeID = badge.BadgeId;
				foreach (LobbyNotification lobbyNotification in from n in this.ActiveNotifications
				where n.Parameters["badge_id"] == badgeID
				select n)
				{
					NetworkMain.GameClient.MarkNotificationAsRead(lobbyNotification.Id);
				}
				this.ActiveNotifications.RemoveAll((LobbyNotification n) => n.Parameters["badge_id"] == badgeID);
				this.RefreshNotificationInfo();
				Action onBadgeNotificationRead = this._onBadgeNotificationRead;
				if (onBadgeNotificationRead == null)
				{
					return;
				}
				onBadgeNotificationRead();
			}
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00011A20 File Offset: 0x0000FC20
		private void RefreshNotificationInfo()
		{
			this.HasNotifications = (this.ActiveNotifications.Count > 0);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00011A36 File Offset: 0x0000FC36
		public void Open()
		{
			this.IsEnabled = true;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00011A3F File Offset: 0x0000FC3F
		public void ExecuteClosePopup()
		{
			this.IsEnabled = false;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00011A48 File Offset: 0x0000FC48
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey == null)
			{
				return;
			}
			cancelInputKey.OnFinalize();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00011A60 File Offset: 0x0000FC60
		public void SetCancelInputKey(HotKey hotKey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00011A6F File Offset: 0x0000FC6F
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x00011A77 File Offset: 0x0000FC77
		[DataSourceProperty]
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChanged("CancelInputKey");
				}
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x00011A94 File Offset: 0x0000FC94
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x00011A9C File Offset: 0x0000FC9C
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
				}
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00011ABA File Offset: 0x0000FCBA
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x00011AC2 File Offset: 0x0000FCC2
		[DataSourceProperty]
		public bool HasNotifications
		{
			get
			{
				return this._hasNotifications;
			}
			set
			{
				if (value != this._hasNotifications)
				{
					this._hasNotifications = value;
					base.OnPropertyChangedWithValue(value, "HasNotifications");
				}
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00011AE0 File Offset: 0x0000FCE0
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x00011AE8 File Offset: 0x0000FCE8
		[DataSourceProperty]
		public string CloseText
		{
			get
			{
				return this._closeText;
			}
			set
			{
				if (value != this._closeText)
				{
					this._closeText = value;
					base.OnPropertyChangedWithValue<string>(value, "CloseText");
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00011B0B File Offset: 0x0000FD0B
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00011B13 File Offset: 0x0000FD13
		[DataSourceProperty]
		public string BadgesText
		{
			get
			{
				return this._badgesText;
			}
			set
			{
				if (value != this._badgesText)
				{
					this._badgesText = value;
					base.OnPropertyChangedWithValue<string>(value, "BadgesText");
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00011B36 File Offset: 0x0000FD36
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00011B3E File Offset: 0x0000FD3E
		[DataSourceProperty]
		public string SpecialBadgesText
		{
			get
			{
				return this._specialBadgesText;
			}
			set
			{
				if (value != this._specialBadgesText)
				{
					this._specialBadgesText = value;
					base.OnPropertyChangedWithValue<string>(value, "SpecialBadgesText");
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00011B61 File Offset: 0x0000FD61
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00011B69 File Offset: 0x0000FD69
		[DataSourceProperty]
		public string AchievementBadgesText
		{
			get
			{
				return this._achievementBadgesText;
			}
			set
			{
				if (value != this._achievementBadgesText)
				{
					this._achievementBadgesText = value;
					base.OnPropertyChangedWithValue<string>(value, "AchievementBadgesText");
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00011B8C File Offset: 0x0000FD8C
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00011B94 File Offset: 0x0000FD94
		[DataSourceProperty]
		public MBBindingList<MPLobbyBadgeItemVM> Badges
		{
			get
			{
				return this._badges;
			}
			set
			{
				if (value != this._badges)
				{
					this._badges = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyBadgeItemVM>>(value, "Badges");
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00011BB2 File Offset: 0x0000FDB2
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x00011BBA File Offset: 0x0000FDBA
		[DataSourceProperty]
		public MBBindingList<MPLobbyAchievementBadgeGroupVM> AchivementBadgeGroups
		{
			get
			{
				return this._achievementBadgeGroups;
			}
			set
			{
				if (value != this._achievementBadgeGroups)
				{
					this._achievementBadgeGroups = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPLobbyAchievementBadgeGroupVM>>(value, "AchivementBadgeGroups");
				}
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00011BD8 File Offset: 0x0000FDD8
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x00011BE0 File Offset: 0x0000FDE0
		[DataSourceProperty]
		public MPLobbyBadgeItemVM InspectedBadge
		{
			get
			{
				return this._inspectedBadge;
			}
			set
			{
				if (value != this._inspectedBadge)
				{
					this._inspectedBadge = value;
					base.OnPropertyChangedWithValue<MPLobbyBadgeItemVM>(value, "InspectedBadge");
				}
			}
		}

		// Token: 0x04000261 RID: 609
		private Badge[] _playerEarnedBadges;

		// Token: 0x04000263 RID: 611
		private Action _onBadgeNotificationRead;

		// Token: 0x04000264 RID: 612
		private Action<MPLobbyAchievementBadgeGroupVM> _onBadgeProgressInfoRequested;

		// Token: 0x04000265 RID: 613
		private Action _onBadgeSelectionUpdated;

		// Token: 0x04000266 RID: 614
		private HotKey _inspectProgressKey;

		// Token: 0x04000267 RID: 615
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000268 RID: 616
		private bool _isEnabled;

		// Token: 0x04000269 RID: 617
		private bool _hasNotifications;

		// Token: 0x0400026A RID: 618
		private string _closeText;

		// Token: 0x0400026B RID: 619
		private string _badgesText;

		// Token: 0x0400026C RID: 620
		private string _specialBadgesText;

		// Token: 0x0400026D RID: 621
		private string _achievementBadgesText;

		// Token: 0x0400026E RID: 622
		private MBBindingList<MPLobbyBadgeItemVM> _badges;

		// Token: 0x0400026F RID: 623
		private MBBindingList<MPLobbyAchievementBadgeGroupVM> _achievementBadgeGroups;

		// Token: 0x04000270 RID: 624
		private MPLobbyBadgeItemVM _inspectedBadge;
	}
}

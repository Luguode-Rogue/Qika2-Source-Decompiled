using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Home
{
	// Token: 0x0200004D RID: 77
	public class MPAnnouncementsVM : ViewModel
	{
		// Token: 0x060006B9 RID: 1721 RVA: 0x00015B56 File Offset: 0x00013D56
		public MPAnnouncementsVM(float? announcementUpdateIntervalInSeconds)
		{
			this._updateTimer = null;
			this._announcementUpdateIntervalInSeconds = announcementUpdateIntervalInSeconds;
			this.AnnouncementList = new MBBindingList<MPAnnouncementItemVM>();
			this.RefreshValues();
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00015B82 File Offset: 0x00013D82
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=lQ0T2pbY}Events & Announcements", null).ToString();
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00015BA0 File Offset: 0x00013DA0
		public void OnTick(float dt)
		{
			if (!NetworkMain.GameClient.AtLobby)
			{
				this._updateTimer = null;
				return;
			}
			if (this._announcementUpdateIntervalInSeconds != null)
			{
				float? num = this._announcementUpdateIntervalInSeconds;
				float num2 = 0f;
				if ((num.GetValueOrDefault() > num2 & num != null) && !this._isRefreshingAnnouncements)
				{
					if (this._updateTimer != null)
					{
						num = this._updateTimer;
						float? announcementUpdateIntervalInSeconds = this._announcementUpdateIntervalInSeconds;
						if (!(num.GetValueOrDefault() > announcementUpdateIntervalInSeconds.GetValueOrDefault() & (num != null & announcementUpdateIntervalInSeconds != null)))
						{
							this._updateTimer += dt;
							return;
						}
					}
					this.RefreshAnnouncements();
					this._updateTimer = new float?(0f);
					return;
				}
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00015C8A File Offset: 0x00013E8A
		private void RefreshAnnouncements()
		{
			this._isRefreshingAnnouncements = true;
			this.UpdateAnnouncements();
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00015C9C File Offset: 0x00013E9C
		public async void UpdateAnnouncements()
		{
			PublishedLobbyNewsArticle[] array = await NetworkMain.GameClient.GetLobbyNews();
			this.AnnouncementList.Clear();
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					MPAnnouncementItemVM item = new MPAnnouncementItemVM(array[i]);
					this.AnnouncementList.Add(item);
				}
			}
			this.HasValidAnnouncements = (this.AnnouncementList.Count > 0 && ApplicationPlatform.IsPlatformWindows() && ApplicationPlatform.CurrentPlatform != Platform.GDKDesktop);
			this._isRefreshingAnnouncements = false;
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00015CD5 File Offset: 0x00013ED5
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x00015CDD File Offset: 0x00013EDD
		[DataSourceProperty]
		public bool HasValidAnnouncements
		{
			get
			{
				return this._hasValidAnnouncements;
			}
			set
			{
				if (value != this._hasValidAnnouncements)
				{
					this._hasValidAnnouncements = value;
					base.OnPropertyChangedWithValue(value, "HasValidAnnouncements");
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x00015CFB File Offset: 0x00013EFB
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x00015D03 File Offset: 0x00013F03
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x00015D26 File Offset: 0x00013F26
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x00015D2E File Offset: 0x00013F2E
		[DataSourceProperty]
		public MBBindingList<MPAnnouncementItemVM> AnnouncementList
		{
			get
			{
				return this._announcementList;
			}
			set
			{
				if (value != this._announcementList)
				{
					this._announcementList = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPAnnouncementItemVM>>(value, "AnnouncementList");
				}
			}
		}

		// Token: 0x04000329 RID: 809
		private readonly float? _announcementUpdateIntervalInSeconds;

		// Token: 0x0400032A RID: 810
		private float? _updateTimer;

		// Token: 0x0400032B RID: 811
		private bool _isRefreshingAnnouncements;

		// Token: 0x0400032C RID: 812
		private bool _hasValidAnnouncements;

		// Token: 0x0400032D RID: 813
		private string _titleText;

		// Token: 0x0400032E RID: 814
		private MBBindingList<MPAnnouncementItemVM> _announcementList;
	}
}

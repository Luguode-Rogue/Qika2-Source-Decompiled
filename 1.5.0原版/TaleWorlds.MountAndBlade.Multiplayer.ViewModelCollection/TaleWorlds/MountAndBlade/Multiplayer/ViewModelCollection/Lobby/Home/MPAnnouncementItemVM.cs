using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Home
{
	// Token: 0x0200004C RID: 76
	public class MPAnnouncementItemVM : ViewModel
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060006A4 RID: 1700 RVA: 0x00015844 File Offset: 0x00013A44
		// (remove) Token: 0x060006A5 RID: 1701 RVA: 0x00015878 File Offset: 0x00013A78
		public static event Action<MPAnnouncementItemVM> OnInspect;

		// Token: 0x060006A6 RID: 1702 RVA: 0x000158AC File Offset: 0x00013AAC
		public MPAnnouncementItemVM(PublishedLobbyNewsArticle announcement)
		{
			this._announcement = announcement;
			this.IsPinned = announcement.Pinned;
			this.Type = announcement.Type;
			this.TypeName = this.GetAnnouncementTypeName(this.Type);
			this.Title = this.ParseMarkup(announcement.Title);
			this.Description = this.ParseMarkup(announcement.Description);
			this.UpdateDateText();
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x0001591A File Offset: 0x00013B1A
		public void ExecuteInspect()
		{
			Action<MPAnnouncementItemVM> onInspect = MPAnnouncementItemVM.OnInspect;
			if (onInspect == null)
			{
				return;
			}
			onInspect(this);
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x0001592C File Offset: 0x00013B2C
		private string ParseMarkup(string markupText)
		{
			return markupText;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00015930 File Offset: 0x00013B30
		private void UpdateDateText()
		{
			this.IsSingleDate = (string.IsNullOrEmpty(this._announcement.DateStart) || string.IsNullOrEmpty(this._announcement.DateEnd) || this._announcement.DateStart == this._announcement.DateEnd);
			string text = string.Empty;
			if (this.IsSingleDate)
			{
				string text2 = this._announcement.DateStart;
				if (string.IsNullOrEmpty(text2))
				{
					text2 = this._announcement.DateEnd;
				}
				text = text2;
			}
			else
			{
				TextObject textObject = GameTexts.FindText("str_LEFT_dash_RIGHT", null);
				textObject.SetTextVariable("LEFT", this._announcement.DateStart);
				textObject.SetTextVariable("RIGHT", this._announcement.DateEnd);
				text = textObject.ToString();
			}
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Replace('\\', '.');
				text = text.Replace('/', '.');
			}
			this.DateText = text;
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00015A1B File Offset: 0x00013C1B
		private string GetAnnouncementTypeName(int announcementType)
		{
			if (announcementType == 1)
			{
				return "Event";
			}
			if (announcementType != 2)
			{
				return string.Empty;
			}
			return "Announcement";
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00015A38 File Offset: 0x00013C38
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00015A40 File Offset: 0x00013C40
		[DataSourceProperty]
		public bool IsSingleDate
		{
			get
			{
				return this._isSingleDate;
			}
			set
			{
				if (value != this._isSingleDate)
				{
					this._isSingleDate = value;
					base.OnPropertyChangedWithValue(value, "IsSingleDate");
				}
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00015A5E File Offset: 0x00013C5E
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00015A66 File Offset: 0x00013C66
		[DataSourceProperty]
		public bool IsPinned
		{
			get
			{
				return this._isPinned;
			}
			set
			{
				if (value != this._isPinned)
				{
					this._isPinned = value;
					base.OnPropertyChangedWithValue(value, "IsPinned");
				}
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00015A84 File Offset: 0x00013C84
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00015A8C File Offset: 0x00013C8C
		[DataSourceProperty]
		public int Type
		{
			get
			{
				return this._type;
			}
			set
			{
				if (value != this._type)
				{
					this._type = value;
					base.OnPropertyChangedWithValue(value, "Type");
				}
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060006B1 RID: 1713 RVA: 0x00015AAA File Offset: 0x00013CAA
		// (set) Token: 0x060006B2 RID: 1714 RVA: 0x00015AB2 File Offset: 0x00013CB2
		[DataSourceProperty]
		public string TypeName
		{
			get
			{
				return this._typeName;
			}
			set
			{
				if (value != this._typeName)
				{
					this._typeName = value;
					base.OnPropertyChangedWithValue<string>(value, "TypeName");
				}
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x00015AD5 File Offset: 0x00013CD5
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x00015ADD File Offset: 0x00013CDD
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x00015B00 File Offset: 0x00013D00
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x00015B08 File Offset: 0x00013D08
		[DataSourceProperty]
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				if (value != this._description)
				{
					this._description = value;
					base.OnPropertyChangedWithValue<string>(value, "Description");
				}
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00015B2B File Offset: 0x00013D2B
		// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00015B33 File Offset: 0x00013D33
		[DataSourceProperty]
		public string DateText
		{
			get
			{
				return this._dateText;
			}
			set
			{
				if (value != this._dateText)
				{
					this._dateText = value;
					base.OnPropertyChangedWithValue<string>(value, "DateText");
				}
			}
		}

		// Token: 0x04000321 RID: 801
		private readonly PublishedLobbyNewsArticle _announcement;

		// Token: 0x04000322 RID: 802
		private bool _isSingleDate;

		// Token: 0x04000323 RID: 803
		private bool _isPinned;

		// Token: 0x04000324 RID: 804
		private int _type;

		// Token: 0x04000325 RID: 805
		private string _typeName;

		// Token: 0x04000326 RID: 806
		private string _title;

		// Token: 0x04000327 RID: 807
		private string _description;

		// Token: 0x04000328 RID: 808
		private string _dateText;
	}
}

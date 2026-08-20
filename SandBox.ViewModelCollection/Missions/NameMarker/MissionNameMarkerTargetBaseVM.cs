using System;
using TaleWorlds.CampaignSystem.ViewModelCollection.Quests;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x02000033 RID: 51
	public abstract class MissionNameMarkerTargetBaseVM : ViewModel
	{
		// Token: 0x060003E1 RID: 993 RVA: 0x000107FA File Offset: 0x0000E9FA
		public MissionNameMarkerTargetBaseVM()
		{
			this.Quests = new MBBindingList<QuestMarkerVM>();
		}

		// Token: 0x060003E2 RID: 994
		public abstract void UpdatePosition(Camera missionCamera);

		// Token: 0x060003E3 RID: 995
		public abstract bool Equals(MissionNameMarkerTargetBaseVM other);

		// Token: 0x060003E4 RID: 996
		protected abstract TextObject GetName();

		// Token: 0x060003E5 RID: 997 RVA: 0x00010823 File Offset: 0x0000EA23
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this.GetName().ToString();
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0001083C File Offset: 0x0000EA3C
		protected void UpdatePositionWith(Camera missionCamera, Vec3 worldPosition)
		{
			float a = -100f;
			float b = -100f;
			float num = 0f;
			MBWindowManager.WorldToScreenInsideUsableArea(missionCamera, worldPosition, ref a, ref b, ref num);
			if (num > 0f)
			{
				this.ScreenPosition = new Vec2(a, b);
				this.Distance = (int)(worldPosition - missionCamera.Position).Length;
				return;
			}
			this.Distance = -1;
			this.ScreenPosition = new Vec2(-500f, -500f);
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x000108B6 File Offset: 0x0000EAB6
		public void SetEnabledState(bool enabled)
		{
			this.IsEnabled = (this.IsPersistent || enabled);
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000108C6 File Offset: 0x0000EAC6
		// (set) Token: 0x060003E9 RID: 1001 RVA: 0x000108CE File Offset: 0x0000EACE
		[DataSourceProperty]
		public MBBindingList<QuestMarkerVM> Quests
		{
			get
			{
				return this._quests;
			}
			set
			{
				if (value != this._quests)
				{
					this._quests = value;
					base.OnPropertyChangedWithValue<MBBindingList<QuestMarkerVM>>(value, "Quests");
				}
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x000108EC File Offset: 0x0000EAEC
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x000108F4 File Offset: 0x0000EAF4
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value.x != this._screenPosition.x || value.y != this._screenPosition.y)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0001092F File Offset: 0x0000EB2F
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x00010937 File Offset: 0x0000EB37
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0001095A File Offset: 0x0000EB5A
		// (set) Token: 0x060003EF RID: 1007 RVA: 0x00010962 File Offset: 0x0000EB62
		[DataSourceProperty]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChangedWithValue<string>(value, "IconType");
				}
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x00010985 File Offset: 0x0000EB85
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0001098D File Offset: 0x0000EB8D
		[DataSourceProperty]
		public string NameType
		{
			get
			{
				return this._nameType;
			}
			set
			{
				if (value != this._nameType)
				{
					this._nameType = value;
					base.OnPropertyChangedWithValue<string>(value, "NameType");
				}
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000109B0 File Offset: 0x0000EBB0
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x000109B8 File Offset: 0x0000EBB8
		[DataSourceProperty]
		public int Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (value != this._distance)
				{
					this._distance = value;
					base.OnPropertyChangedWithValue(value, "Distance");
				}
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000109D6 File Offset: 0x0000EBD6
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x000109DE File Offset: 0x0000EBDE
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

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000109FC File Offset: 0x0000EBFC
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x00010A04 File Offset: 0x0000EC04
		[DataSourceProperty]
		public bool IsTracked
		{
			get
			{
				return this._isTracked;
			}
			set
			{
				if (value != this._isTracked)
				{
					this._isTracked = value;
					base.OnPropertyChangedWithValue(value, "IsTracked");
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x00010A22 File Offset: 0x0000EC22
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x00010A2A File Offset: 0x0000EC2A
		[DataSourceProperty]
		public bool IsQuestMainStory
		{
			get
			{
				return this._isQuestMainStory;
			}
			set
			{
				if (value != this._isQuestMainStory)
				{
					this._isQuestMainStory = value;
					base.OnPropertyChangedWithValue(value, "IsQuestMainStory");
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00010A48 File Offset: 0x0000EC48
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00010A50 File Offset: 0x0000EC50
		[DataSourceProperty]
		public bool IsEnemy
		{
			get
			{
				return this._isEnemy;
			}
			set
			{
				if (value != this._isEnemy)
				{
					this._isEnemy = value;
					base.OnPropertyChangedWithValue(value, "IsEnemy");
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x00010A6E File Offset: 0x0000EC6E
		// (set) Token: 0x060003FD RID: 1021 RVA: 0x00010A76 File Offset: 0x0000EC76
		[DataSourceProperty]
		public bool IsFriendly
		{
			get
			{
				return this._isFriendly;
			}
			set
			{
				if (value != this._isFriendly)
				{
					this._isFriendly = value;
					base.OnPropertyChangedWithValue(value, "IsFriendly");
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003FE RID: 1022 RVA: 0x00010A94 File Offset: 0x0000EC94
		// (set) Token: 0x060003FF RID: 1023 RVA: 0x00010A9C File Offset: 0x0000EC9C
		[DataSourceProperty]
		public bool IsPersistent
		{
			get
			{
				return this._isPersistent;
			}
			set
			{
				if (value != this._isPersistent)
				{
					this._isPersistent = value;
					base.OnPropertyChangedWithValue(value, "IsPersistent");
					if (this.IsPersistent)
					{
						this.SetEnabledState(true);
						return;
					}
					if (!this.IsEnabled)
					{
						this.SetEnabledState(false);
					}
				}
			}
		}

		// Token: 0x0400020A RID: 522
		private MBBindingList<QuestMarkerVM> _quests;

		// Token: 0x0400020B RID: 523
		private Vec2 _screenPosition;

		// Token: 0x0400020C RID: 524
		private int _distance;

		// Token: 0x0400020D RID: 525
		private string _name;

		// Token: 0x0400020E RID: 526
		private string _iconType = string.Empty;

		// Token: 0x0400020F RID: 527
		private string _nameType = string.Empty;

		// Token: 0x04000210 RID: 528
		private bool _isEnabled;

		// Token: 0x04000211 RID: 529
		private bool _isTracked;

		// Token: 0x04000212 RID: 530
		private bool _isQuestMainStory;

		// Token: 0x04000213 RID: 531
		private bool _isEnemy;

		// Token: 0x04000214 RID: 532
		private bool _isFriendly;

		// Token: 0x04000215 RID: 533
		private bool _isPersistent;
	}
}

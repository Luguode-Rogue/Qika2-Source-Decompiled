using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker;

namespace NavalDLC.ViewModelCollection.HUD.ShipMarker
{
	// Token: 0x02000038 RID: 56
	public class NavalShipMarkerItemVM : ViewModel
	{
		// Token: 0x06000475 RID: 1141 RVA: 0x00014AC8 File Offset: 0x00012CC8
		public NavalShipMarkerItemVM(Formation formation, MissionShip ship)
		{
			this.Formation = formation;
			this.Ship = ship;
			this._formationType = MissionFormationMarkerTargetVM.GetFormationType(this.Formation.RepresentativeClass);
			string str = "Ship_";
			MissionShip ship2 = this.Ship;
			this._shipType = str + ((ship2 != null) ? ship2.ShipOrigin.Hull.Type.ToString() : null);
			if (this.Formation.Team.IsPlayerTeam)
			{
				this.TeamType = 0;
			}
			else if (this.Formation.Team.IsPlayerAlly)
			{
				this.TeamType = 1;
			}
			else
			{
				this.TeamType = 2;
			}
			this.Refresh();
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00014B7C File Offset: 0x00012D7C
		public void Refresh()
		{
			this.Size = this.Formation.CountOfUnits;
			this.HasAnyTroops = (this.Size > 0);
			this.MarkerType = (this.IsShipActive() ? this._shipType : this._formationType);
			this.HitPoints = (this.IsShipActive() ? this.Ship.HitPoints : 0f);
			MissionShip ship = this.Ship;
			this.MaxHitPoints = ((ship != null) ? ship.MaxHealth : 1f);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00014C01 File Offset: 0x00012E01
		public void SetTargetedState(bool isFocused, bool isTargetingAShip)
		{
			this.IsCenterOfFocus = isFocused;
			this.IsTargetingAShip = isTargetingAShip;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00014C14 File Offset: 0x00012E14
		public bool IsShipActive()
		{
			return this.Ship != null && !this.Ship.IsDisabled && !this.Ship.IsSinking && !this.Ship.IsRemoved && this.Ship.HitPoints > 0f;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00014C64 File Offset: 0x00012E64
		// (set) Token: 0x0600047A RID: 1146 RVA: 0x00014C6C File Offset: 0x00012E6C
		[DataSourceProperty]
		public int TeamType
		{
			get
			{
				return this._teamType;
			}
			set
			{
				if (value != this._teamType)
				{
					this._teamType = value;
					base.OnPropertyChangedWithValue(value, "TeamType");
				}
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00014C8A File Offset: 0x00012E8A
		// (set) Token: 0x0600047C RID: 1148 RVA: 0x00014C92 File Offset: 0x00012E92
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

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00014CB0 File Offset: 0x00012EB0
		// (set) Token: 0x0600047E RID: 1150 RVA: 0x00014CB8 File Offset: 0x00012EB8
		[DataSourceProperty]
		public bool IsCenterOfFocus
		{
			get
			{
				return this._isCenterOfFocus;
			}
			set
			{
				if (this._isCenterOfFocus != value)
				{
					this._isCenterOfFocus = value;
					base.OnPropertyChangedWithValue(value, "IsCenterOfFocus");
				}
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00014CD6 File Offset: 0x00012ED6
		// (set) Token: 0x06000480 RID: 1152 RVA: 0x00014CDE File Offset: 0x00012EDE
		[DataSourceProperty]
		public bool IsShipTargetRelevant
		{
			get
			{
				return this._isShipTargetRelevant;
			}
			set
			{
				if (this._isShipTargetRelevant != value)
				{
					this._isShipTargetRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsShipTargetRelevant");
				}
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00014CFC File Offset: 0x00012EFC
		// (set) Token: 0x06000482 RID: 1154 RVA: 0x00014D04 File Offset: 0x00012F04
		[DataSourceProperty]
		public bool IsTargetingAShip
		{
			get
			{
				return this._isTargetingAShip;
			}
			set
			{
				if (this._isTargetingAShip != value)
				{
					this._isTargetingAShip = value;
					base.OnPropertyChangedWithValue(value, "IsTargetingAShip");
				}
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000483 RID: 1155 RVA: 0x00014D22 File Offset: 0x00012F22
		// (set) Token: 0x06000484 RID: 1156 RVA: 0x00014D2A File Offset: 0x00012F2A
		[DataSourceProperty]
		public bool ShowDistanceTexts
		{
			get
			{
				return this._showDistanceTexts;
			}
			set
			{
				if (this._showDistanceTexts != value)
				{
					this._showDistanceTexts = value;
					base.OnPropertyChangedWithValue(value, "ShowDistanceTexts");
				}
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00014D48 File Offset: 0x00012F48
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00014D50 File Offset: 0x00012F50
		[DataSourceProperty]
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				if (value != this._size)
				{
					this._size = value;
					base.OnPropertyChangedWithValue(value, "Size");
				}
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00014D6E File Offset: 0x00012F6E
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00014D76 File Offset: 0x00012F76
		[DataSourceProperty]
		public int WSign
		{
			get
			{
				return this._wSign;
			}
			set
			{
				if (value != this._wSign)
				{
					this._wSign = value;
					base.OnPropertyChangedWithValue(value, "WSign");
				}
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00014D94 File Offset: 0x00012F94
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00014D9C File Offset: 0x00012F9C
		[DataSourceProperty]
		public float Distance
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

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00014DBA File Offset: 0x00012FBA
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00014DC2 File Offset: 0x00012FC2
		[DataSourceProperty]
		public string DistanceText
		{
			get
			{
				return this._distanceText;
			}
			set
			{
				if (value != this._distanceText)
				{
					this._distanceText = value;
					base.OnPropertyChangedWithValue<string>(value, "DistanceText");
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00014DE5 File Offset: 0x00012FE5
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00014DED File Offset: 0x00012FED
		[DataSourceProperty]
		public int CrewCount
		{
			get
			{
				return this._crewCount;
			}
			set
			{
				if (value != this._crewCount)
				{
					this._crewCount = value;
					base.OnPropertyChangedWithValue(value, "CrewCount");
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00014E0B File Offset: 0x0001300B
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x00014E13 File Offset: 0x00013013
		[DataSourceProperty]
		public string MarkerType
		{
			get
			{
				return this._markerType;
			}
			set
			{
				if (value != this._markerType)
				{
					this._markerType = value;
					base.OnPropertyChangedWithValue<string>(value, "MarkerType");
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00014E36 File Offset: 0x00013036
		// (set) Token: 0x06000492 RID: 1170 RVA: 0x00014E3E File Offset: 0x0001303E
		[DataSourceProperty]
		public Vec2 ScreenPosition
		{
			get
			{
				return this._screenPosition;
			}
			set
			{
				if (value != this._screenPosition)
				{
					this._screenPosition = value;
					base.OnPropertyChangedWithValue(value, "ScreenPosition");
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00014E61 File Offset: 0x00013061
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x00014E69 File Offset: 0x00013069
		[DataSourceProperty]
		public float HitPoints
		{
			get
			{
				return this._hitPoints;
			}
			set
			{
				if (value != this._hitPoints)
				{
					this._hitPoints = value;
					base.OnPropertyChangedWithValue(value, "HitPoints");
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00014E87 File Offset: 0x00013087
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00014E8F File Offset: 0x0001308F
		[DataSourceProperty]
		public float MaxHitPoints
		{
			get
			{
				return this._maxHitPoints;
			}
			set
			{
				if (value != this._maxHitPoints)
				{
					this._maxHitPoints = value;
					base.OnPropertyChangedWithValue(value, "MaxHitPoints");
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00014EAD File Offset: 0x000130AD
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x00014EB5 File Offset: 0x000130B5
		[DataSourceProperty]
		public bool HasAnyTroops
		{
			get
			{
				return this._hasAnyTroops;
			}
			set
			{
				if (value != this._hasAnyTroops)
				{
					this._hasAnyTroops = value;
					base.OnPropertyChangedWithValue(value, "HasAnyTroops");
				}
			}
		}

		// Token: 0x040001B8 RID: 440
		public readonly Formation Formation;

		// Token: 0x040001B9 RID: 441
		public readonly MissionShip Ship;

		// Token: 0x040001BA RID: 442
		private readonly string _formationType;

		// Token: 0x040001BB RID: 443
		private readonly string _shipType;

		// Token: 0x040001BC RID: 444
		private int _teamType;

		// Token: 0x040001BD RID: 445
		private bool _isEnabled;

		// Token: 0x040001BE RID: 446
		private bool _isCenterOfFocus;

		// Token: 0x040001BF RID: 447
		private bool _isShipTargetRelevant;

		// Token: 0x040001C0 RID: 448
		private bool _isTargetingAShip;

		// Token: 0x040001C1 RID: 449
		private bool _showDistanceTexts;

		// Token: 0x040001C2 RID: 450
		private int _size;

		// Token: 0x040001C3 RID: 451
		private int _wSign;

		// Token: 0x040001C4 RID: 452
		private float _distance;

		// Token: 0x040001C5 RID: 453
		private string _distanceText;

		// Token: 0x040001C6 RID: 454
		private string _markerType;

		// Token: 0x040001C7 RID: 455
		private Vec2 _screenPosition;

		// Token: 0x040001C8 RID: 456
		private int _crewCount;

		// Token: 0x040001C9 RID: 457
		private float _hitPoints;

		// Token: 0x040001CA RID: 458
		private float _maxHitPoints;

		// Token: 0x040001CB RID: 459
		private bool _hasAnyTroops;

		// Token: 0x0200007E RID: 126
		public enum TeamTypes
		{
			// Token: 0x04000276 RID: 630
			PlayerTeam,
			// Token: 0x04000277 RID: 631
			PlayerAllyTeam,
			// Token: 0x04000278 RID: 632
			EnemyTeam
		}
	}
}

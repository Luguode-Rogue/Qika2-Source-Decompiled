using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.FormationMarker
{
	// Token: 0x02000064 RID: 100
	public class MissionSiegeEngineMarkerTargetVM : ViewModel
	{
		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0001B793 File Offset: 0x00019993
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x0001B79B File Offset: 0x0001999B
		public SiegeWeapon Engine { get; private set; }

		// Token: 0x060007DD RID: 2013 RVA: 0x0001B7A4 File Offset: 0x000199A4
		public MissionSiegeEngineMarkerTargetVM(SiegeWeapon engine, bool isEnemy)
		{
			this.Engine = engine;
			this.EngineType = this.Engine.GetSiegeEngineType().StringId;
			this.IsEnemy = isEnemy;
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0001B7D0 File Offset: 0x000199D0
		public void Refresh()
		{
			this.HitPoints = MathF.Ceiling(this.Engine.DestructionComponent.HitPoint / this.Engine.DestructionComponent.MaxHitPoint * 100f);
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0001B804 File Offset: 0x00019A04
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0001B80C File Offset: 0x00019A0C
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (this._isEnabled != value)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0001B82A File Offset: 0x00019A2A
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0001B832 File Offset: 0x00019A32
		[DataSourceProperty]
		public bool IsEnemy
		{
			get
			{
				return this._isEnemy;
			}
			set
			{
				if (this._isEnemy != value)
				{
					this._isEnemy = value;
					base.OnPropertyChangedWithValue(value, "IsEnemy");
				}
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0001B850 File Offset: 0x00019A50
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0001B858 File Offset: 0x00019A58
		[DataSourceProperty]
		public string EngineType
		{
			get
			{
				return this._engineType;
			}
			set
			{
				if (this._engineType != value)
				{
					this._engineType = value;
					base.OnPropertyChangedWithValue<string>(value, "EngineType");
				}
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0001B87B File Offset: 0x00019A7B
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x0001B883 File Offset: 0x00019A83
		[DataSourceProperty]
		public bool IsBehind
		{
			get
			{
				return this._isBehind;
			}
			set
			{
				if (this._isBehind != value)
				{
					this._isBehind = value;
					base.OnPropertyChangedWithValue(value, "IsBehind");
				}
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0001B8A1 File Offset: 0x00019AA1
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x0001B8A9 File Offset: 0x00019AA9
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x0001B8E4 File Offset: 0x00019AE4
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x0001B8EC File Offset: 0x00019AEC
		[DataSourceProperty]
		public float Distance
		{
			get
			{
				return this._distance;
			}
			set
			{
				if (this._distance != value && !float.IsNaN(value))
				{
					this._distance = value;
					base.OnPropertyChangedWithValue(value, "Distance");
				}
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x0001B912 File Offset: 0x00019B12
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0001B91A File Offset: 0x00019B1A
		[DataSourceProperty]
		public int HitPoints
		{
			get
			{
				return this._hitPoints;
			}
			set
			{
				if (this._hitPoints != value)
				{
					this._hitPoints = value;
					base.OnPropertyChangedWithValue(value, "HitPoints");
				}
			}
		}

		// Token: 0x04000390 RID: 912
		private Vec2 _screenPosition;

		// Token: 0x04000391 RID: 913
		private float _distance;

		// Token: 0x04000392 RID: 914
		private bool _isEnabled;

		// Token: 0x04000393 RID: 915
		private bool _isBehind;

		// Token: 0x04000394 RID: 916
		private bool _isEnemy;

		// Token: 0x04000395 RID: 917
		private string _engineType;

		// Token: 0x04000396 RID: 918
		private int _hitPoints;
	}
}

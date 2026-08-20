using System;
using TaleWorlds.Library;

namespace NavalDLC.ViewModelCollection.Missions.ShipControl
{
	// Token: 0x0200002B RID: 43
	public class MissionHitPointPropertiesVM : ViewModel
	{
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000137A2 File Offset: 0x000119A2
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x000137AA File Offset: 0x000119AA
		[DataSourceProperty]
		public bool IsRelevant
		{
			get
			{
				return this._isRelevant;
			}
			set
			{
				if (value != this._isRelevant)
				{
					this._isRelevant = value;
					base.OnPropertyChangedWithValue(value, "IsRelevant");
				}
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000137C8 File Offset: 0x000119C8
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x000137D0 File Offset: 0x000119D0
		[DataSourceProperty]
		public int ActiveHitPoints
		{
			get
			{
				return this._activeHitPoints;
			}
			set
			{
				if (value != this._activeHitPoints)
				{
					this._activeHitPoints = value;
					base.OnPropertyChangedWithValue(value, "ActiveHitPoints");
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x000137EE File Offset: 0x000119EE
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x000137F6 File Offset: 0x000119F6
		[DataSourceProperty]
		public int MaxHitPoints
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

		// Token: 0x04000183 RID: 387
		private bool _isRelevant;

		// Token: 0x04000184 RID: 388
		private int _activeHitPoints;

		// Token: 0x04000185 RID: 389
		private int _maxHitPoints;
	}
}

using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.AfterBattle
{
	// Token: 0x02000087 RID: 135
	public abstract class MPAfterBattleRewardItemVM : ViewModel
	{
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x000290C8 File Offset: 0x000272C8
		// (set) Token: 0x06000D50 RID: 3408 RVA: 0x000290D0 File Offset: 0x000272D0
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

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x000290EE File Offset: 0x000272EE
		// (set) Token: 0x06000D52 RID: 3410 RVA: 0x000290F6 File Offset: 0x000272F6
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

		// Token: 0x04000616 RID: 1558
		private int _type;

		// Token: 0x04000617 RID: 1559
		private string _name;

		// Token: 0x0200017D RID: 381
		public enum RewardType
		{
			// Token: 0x04000A33 RID: 2611
			Loot,
			// Token: 0x04000A34 RID: 2612
			Badge
		}
	}
}

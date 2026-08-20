using System;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Missions.Multiplayer;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.EndOfRound
{
	// Token: 0x0200009F RID: 159
	public class MultiplayerEndOfRoundSideVM : ViewModel
	{
		// Token: 0x06000F45 RID: 3909 RVA: 0x0002F09C File Offset: 0x0002D29C
		public void SetData(BasicCultureObject culture, int score, bool isWinner, MultiplayerBattleColors.MultiplayerCultureColorInfo cultureColors)
		{
			this._culture = culture;
			this.CultureID = culture.StringId;
			this.Score = score;
			this.IsWinner = isWinner;
			this.CultureColor1 = cultureColors.Color1;
			this.CultureColor2 = cultureColors.Color2;
			this.RefreshValues();
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x0002F0EA File Offset: 0x0002D2EA
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CultureName = this._culture.Name.ToString();
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0002F108 File Offset: 0x0002D308
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x0002F110 File Offset: 0x0002D310
		[DataSourceProperty]
		public bool IsWinner
		{
			get
			{
				return this._isWinner;
			}
			set
			{
				if (value != this._isWinner)
				{
					this._isWinner = value;
					base.OnPropertyChangedWithValue(value, "IsWinner");
				}
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0002F12E File Offset: 0x0002D32E
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x0002F136 File Offset: 0x0002D336
		[DataSourceProperty]
		public Color CultureColor1
		{
			get
			{
				return this._cultureColor1;
			}
			set
			{
				if (value != this._cultureColor1)
				{
					this._cultureColor1 = value;
					base.OnPropertyChangedWithValue(value, "CultureColor1");
				}
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0002F159 File Offset: 0x0002D359
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x0002F161 File Offset: 0x0002D361
		[DataSourceProperty]
		public Color CultureColor2
		{
			get
			{
				return this._cultureColor2;
			}
			set
			{
				if (value != this._cultureColor2)
				{
					this._cultureColor2 = value;
					base.OnPropertyChangedWithValue(value, "CultureColor2");
				}
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0002F184 File Offset: 0x0002D384
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x0002F18C File Offset: 0x0002D38C
		[DataSourceProperty]
		public string CultureID
		{
			get
			{
				return this._cultureID;
			}
			set
			{
				if (value != this._cultureID)
				{
					this._cultureID = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureID");
				}
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0002F1AF File Offset: 0x0002D3AF
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x0002F1B7 File Offset: 0x0002D3B7
		[DataSourceProperty]
		public string CultureName
		{
			get
			{
				return this._cultureName;
			}
			set
			{
				if (value != this._cultureName)
				{
					this._cultureName = value;
					base.OnPropertyChangedWithValue<string>(value, "CultureName");
				}
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0002F1DA File Offset: 0x0002D3DA
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x0002F1E2 File Offset: 0x0002D3E2
		[DataSourceProperty]
		public int Score
		{
			get
			{
				return this._score;
			}
			set
			{
				if (value != this._score)
				{
					this._score = value;
					base.OnPropertyChangedWithValue(value, "Score");
				}
			}
		}

		// Token: 0x0400070A RID: 1802
		private BasicCultureObject _culture;

		// Token: 0x0400070B RID: 1803
		private bool _isWinner;

		// Token: 0x0400070C RID: 1804
		private string _cultureID;

		// Token: 0x0400070D RID: 1805
		private Color _cultureColor1;

		// Token: 0x0400070E RID: 1806
		private Color _cultureColor2;

		// Token: 0x0400070F RID: 1807
		private string _cultureName;

		// Token: 0x04000710 RID: 1808
		private int _score;
	}
}

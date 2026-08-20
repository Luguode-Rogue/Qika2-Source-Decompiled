using System;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.Compass
{
	// Token: 0x02000068 RID: 104
	public class CompassTargetVM : ViewModel
	{
		// Token: 0x06000804 RID: 2052 RVA: 0x0001BB70 File Offset: 0x00019D70
		public CompassTargetVM(TargetIconType iconType, uint color, uint color2, Banner banner, bool isAttacker, bool isAlly)
		{
			this.IconType = iconType.ToString();
			this.LetterCode = this.GetLetterCode(iconType);
			this.RefreshColor(color, color2);
			this.IsFlag = (iconType >= TargetIconType.Flag_A && iconType <= TargetIconType.Flag_I);
			this.IsAttacker = isAttacker;
			this.IsEnemy = !isAlly;
			if (banner == null)
			{
				this.Banner = new BannerImageIdentifierVM(null, false);
				return;
			}
			this.Banner = new BannerImageIdentifierVM(banner, false);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0001BBF4 File Offset: 0x00019DF4
		private string GetLetterCode(TargetIconType iconType)
		{
			switch (iconType)
			{
			case TargetIconType.Flag_A:
				return "A";
			case TargetIconType.Flag_B:
				return "B";
			case TargetIconType.Flag_C:
				return "C";
			case TargetIconType.Flag_D:
				return "D";
			case TargetIconType.Flag_E:
				return "E";
			case TargetIconType.Flag_F:
				return "F";
			case TargetIconType.Flag_G:
				return "G";
			case TargetIconType.Flag_H:
				return "H";
			case TargetIconType.Flag_I:
				return "I";
			default:
				return "";
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0001BC6C File Offset: 0x00019E6C
		public void RefreshColor(uint color, uint color2)
		{
			if (color != 0U)
			{
				string text = color.ToString("X");
				char c = text[0];
				char c2 = text[1];
				text = text.Remove(0, 2);
				text = text.Add(c.ToString() + c2.ToString(), false);
				this.Color = "#" + text;
			}
			else
			{
				this.Color = "#FFFFFFFF";
			}
			if (color2 != 0U)
			{
				string text2 = color2.ToString("X");
				char c3 = text2[0];
				char c4 = text2[1];
				text2 = text2.Remove(0, 2);
				text2 = text2.Add(c3.ToString() + c4.ToString(), false);
				this.Color2 = "#" + text2;
				return;
			}
			this.Color2 = "#FFFFFFFF";
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0001BD3E File Offset: 0x00019F3E
		public virtual void Refresh(float circleX, float x, float distance)
		{
			this.FullPosition = circleX;
			this.Position = x;
			this.Distance = MathF.Round(distance);
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0001BD5A File Offset: 0x00019F5A
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x0001BD64 File Offset: 0x00019F64
		[DataSourceProperty]
		public BannerImageIdentifierVM Banner
		{
			get
			{
				return this._banner;
			}
			set
			{
				if (value != this._banner && (value == null || this._banner == null || this._banner.Id != value.Id))
				{
					this._banner = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "Banner");
				}
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0001BDB0 File Offset: 0x00019FB0
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x0001BDB8 File Offset: 0x00019FB8
		[DataSourceProperty]
		public bool IsFlag
		{
			get
			{
				return this._isFlag;
			}
			set
			{
				if (value != this._isFlag)
				{
					this._isFlag = value;
					base.OnPropertyChangedWithValue(value, "IsFlag");
				}
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x0001BDD6 File Offset: 0x00019FD6
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x0001BDDE File Offset: 0x00019FDE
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

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x0001BDFC File Offset: 0x00019FFC
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x0001BE04 File Offset: 0x0001A004
		[DataSourceProperty]
		public string Color2
		{
			get
			{
				return this._color2;
			}
			set
			{
				if (value != this._color2)
				{
					this._color2 = value;
					base.OnPropertyChangedWithValue<string>(value, "Color2");
				}
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x0001BE27 File Offset: 0x0001A027
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x0001BE2F File Offset: 0x0001A02F
		[DataSourceProperty]
		public string Color
		{
			get
			{
				return this._color;
			}
			set
			{
				if (value != this._color)
				{
					this._color = value;
					base.OnPropertyChangedWithValue<string>(value, "Color");
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0001BE52 File Offset: 0x0001A052
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x0001BE5A File Offset: 0x0001A05A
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
					this.IconSpriteType = value;
				}
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0001BE84 File Offset: 0x0001A084
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0001BE8C File Offset: 0x0001A08C
		[DataSourceProperty]
		public string IconSpriteType
		{
			get
			{
				return this._iconSpriteType;
			}
			set
			{
				if (value != this._iconSpriteType)
				{
					this._iconSpriteType = value;
					base.OnPropertyChangedWithValue<string>(value, "IconSpriteType");
				}
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0001BEAF File Offset: 0x0001A0AF
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0001BEB7 File Offset: 0x0001A0B7
		[DataSourceProperty]
		public string LetterCode
		{
			get
			{
				return this._letterCode;
			}
			set
			{
				if (value != this._letterCode)
				{
					this._letterCode = value;
					base.OnPropertyChangedWithValue<string>(value, "LetterCode");
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0001BEDA File Offset: 0x0001A0DA
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0001BEE2 File Offset: 0x0001A0E2
		[DataSourceProperty]
		public float FullPosition
		{
			get
			{
				return this._fullPosition;
			}
			set
			{
				if (MathF.Abs(value - this._fullPosition) > 1E-45f)
				{
					this._fullPosition = value;
					base.OnPropertyChangedWithValue(value, "FullPosition");
				}
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0001BF0B File Offset: 0x0001A10B
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0001BF13 File Offset: 0x0001A113
		[DataSourceProperty]
		public float Position
		{
			get
			{
				return this._position;
			}
			set
			{
				if (MathF.Abs(value - this._position) > 1E-45f)
				{
					this._position = value;
					base.OnPropertyChangedWithValue(value, "Position");
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0001BF3C File Offset: 0x0001A13C
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x0001BF44 File Offset: 0x0001A144
		[DataSourceProperty]
		public bool IsAttacker
		{
			get
			{
				return this._isAttacker;
			}
			set
			{
				if (value != this._isAttacker)
				{
					this._isAttacker = value;
					base.OnPropertyChangedWithValue(value, "IsAttacker");
				}
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0001BF62 File Offset: 0x0001A162
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x0001BF6A File Offset: 0x0001A16A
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

		// Token: 0x040003A1 RID: 929
		private int _distance;

		// Token: 0x040003A2 RID: 930
		private string _color;

		// Token: 0x040003A3 RID: 931
		private string _color2;

		// Token: 0x040003A4 RID: 932
		private BannerImageIdentifierVM _banner;

		// Token: 0x040003A5 RID: 933
		private string _iconType;

		// Token: 0x040003A6 RID: 934
		private string _iconSpriteType;

		// Token: 0x040003A7 RID: 935
		private string _letterCode;

		// Token: 0x040003A8 RID: 936
		private float _position;

		// Token: 0x040003A9 RID: 937
		private float _fullPosition;

		// Token: 0x040003AA RID: 938
		private bool _isAttacker;

		// Token: 0x040003AB RID: 939
		private bool _isEnemy;

		// Token: 0x040003AC RID: 940
		private bool _isFlag;
	}
}

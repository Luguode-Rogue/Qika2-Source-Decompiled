using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.HUD.Compass
{
	// Token: 0x02000067 RID: 103
	public class CompassMarkerVM : ViewModel
	{
		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0001BA32 File Offset: 0x00019C32
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0001BA3A File Offset: 0x00019C3A
		public float Angle { get; private set; }

		// Token: 0x060007F8 RID: 2040 RVA: 0x0001BA43 File Offset: 0x00019C43
		public CompassMarkerVM(bool isPrimary, float angle, string text)
		{
			this.IsPrimary = isPrimary;
			this.Angle = angle;
			this.Text = (this.IsPrimary ? text : ("-" + text + "-"));
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0001BA7A File Offset: 0x00019C7A
		public void Refresh(float circleX, float x, float distance)
		{
			this.FullPosition = circleX;
			this.Position = x;
			this.Distance = MathF.Round(distance);
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0001BA96 File Offset: 0x00019C96
		// (set) Token: 0x060007FB RID: 2043 RVA: 0x0001BA9E File Offset: 0x00019C9E
		[DataSourceProperty]
		public bool IsPrimary
		{
			get
			{
				return this._isPrimary;
			}
			set
			{
				if (value != this._isPrimary)
				{
					this._isPrimary = value;
					base.OnPropertyChangedWithValue(value, "IsPrimary");
				}
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0001BABC File Offset: 0x00019CBC
		// (set) Token: 0x060007FD RID: 2045 RVA: 0x0001BAC4 File Offset: 0x00019CC4
		[DataSourceProperty]
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				if (value != this._text)
				{
					this._text = value;
					base.OnPropertyChangedWithValue<string>(value, "Text");
				}
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0001BAE7 File Offset: 0x00019CE7
		// (set) Token: 0x060007FF RID: 2047 RVA: 0x0001BAEF File Offset: 0x00019CEF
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

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0001BB0D File Offset: 0x00019D0D
		// (set) Token: 0x06000801 RID: 2049 RVA: 0x0001BB15 File Offset: 0x00019D15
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

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0001BB3E File Offset: 0x00019D3E
		// (set) Token: 0x06000803 RID: 2051 RVA: 0x0001BB46 File Offset: 0x00019D46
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

		// Token: 0x0400039C RID: 924
		private bool _isPrimary;

		// Token: 0x0400039D RID: 925
		private string _text;

		// Token: 0x0400039E RID: 926
		private int _distance;

		// Token: 0x0400039F RID: 927
		private float _position;

		// Token: 0x040003A0 RID: 928
		private float _fullPosition;
	}
}

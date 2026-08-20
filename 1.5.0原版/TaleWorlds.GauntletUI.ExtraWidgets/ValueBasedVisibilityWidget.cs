using System;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.GauntletUI.ExtraWidgets
{
	// Token: 0x02000018 RID: 24
	public class ValueBasedVisibilityWidget : Widget
	{
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00007405 File Offset: 0x00005605
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000740D File Offset: 0x0000560D
		public ValueBasedVisibilityWidget.WatchTypes WatchType
		{
			get
			{
				return this._watchType;
			}
			set
			{
				if (value != this._watchType)
				{
					this._watchType = value;
					this.UpdateIsVisible();
				}
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007425 File Offset: 0x00005625
		public ValueBasedVisibilityWidget(UIContext context) : base(context)
		{
			this.UpdateIsVisible();
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007440 File Offset: 0x00005640
		private void UpdateIsVisible()
		{
			switch (this.WatchType)
			{
			case ValueBasedVisibilityWidget.WatchTypes.Equal:
				base.IsVisible = (this.IndexToWatchFloat == this.IndexToBeVisibleFloat);
				return;
			case ValueBasedVisibilityWidget.WatchTypes.BiggerThan:
				base.IsVisible = (this.IndexToWatchFloat > this.IndexToBeVisibleFloat);
				return;
			case ValueBasedVisibilityWidget.WatchTypes.BiggerThanEqual:
				base.IsVisible = (this.IndexToWatchFloat >= this.IndexToBeVisibleFloat);
				return;
			case ValueBasedVisibilityWidget.WatchTypes.LessThan:
				base.IsVisible = (this.IndexToWatchFloat < this.IndexToBeVisibleFloat);
				return;
			case ValueBasedVisibilityWidget.WatchTypes.LessThanEqual:
				base.IsVisible = (this.IndexToWatchFloat <= this.IndexToBeVisibleFloat);
				return;
			case ValueBasedVisibilityWidget.WatchTypes.NotEqual:
				base.IsVisible = (this.IndexToWatchFloat != this.IndexToBeVisibleFloat);
				return;
			default:
				return;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000143 RID: 323 RVA: 0x000074F9 File Offset: 0x000056F9
		// (set) Token: 0x06000144 RID: 324 RVA: 0x00007502 File Offset: 0x00005702
		[Editor(false)]
		public int IndexToWatch
		{
			get
			{
				return (int)this.IndexToWatchFloat;
			}
			set
			{
				this.IndexToWatchFloat = (float)value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000750C File Offset: 0x0000570C
		// (set) Token: 0x06000146 RID: 326 RVA: 0x00007514 File Offset: 0x00005714
		[Editor(false)]
		public float IndexToWatchFloat
		{
			get
			{
				return this._indexToWatchFloat;
			}
			set
			{
				if (this._indexToWatchFloat != value)
				{
					this._indexToWatchFloat = value;
					base.OnPropertyChanged(value, "IndexToWatchFloat");
					this.UpdateIsVisible();
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00007538 File Offset: 0x00005738
		// (set) Token: 0x06000148 RID: 328 RVA: 0x00007541 File Offset: 0x00005741
		[Editor(false)]
		public int IndexToBeVisible
		{
			get
			{
				return (int)this.IndexToBeVisibleFloat;
			}
			set
			{
				this.IndexToBeVisibleFloat = (float)value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000754B File Offset: 0x0000574B
		// (set) Token: 0x0600014A RID: 330 RVA: 0x00007553 File Offset: 0x00005753
		[Editor(false)]
		public float IndexToBeVisibleFloat
		{
			get
			{
				return this._indexToBeVisibleFloat;
			}
			set
			{
				if (this._indexToBeVisibleFloat != value)
				{
					this._indexToBeVisibleFloat = value;
					base.OnPropertyChanged(value, "IndexToBeVisibleFloat");
					this.UpdateIsVisible();
				}
			}
		}

		// Token: 0x0400009D RID: 157
		private ValueBasedVisibilityWidget.WatchTypes _watchType;

		// Token: 0x0400009E RID: 158
		private float _indexToBeVisibleFloat;

		// Token: 0x0400009F RID: 159
		private float _indexToWatchFloat = -1f;

		// Token: 0x02000020 RID: 32
		public enum WatchTypes
		{
			// Token: 0x040000CF RID: 207
			Equal,
			// Token: 0x040000D0 RID: 208
			BiggerThan,
			// Token: 0x040000D1 RID: 209
			BiggerThanEqual,
			// Token: 0x040000D2 RID: 210
			LessThan,
			// Token: 0x040000D3 RID: 211
			LessThanEqual,
			// Token: 0x040000D4 RID: 212
			NotEqual
		}
	}
}

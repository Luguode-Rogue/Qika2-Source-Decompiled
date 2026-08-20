using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200003A RID: 58
	public class RelationTextWidget : TextWidget
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0000AB2D File Offset: 0x00008D2D
		public RelationTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000AB40 File Offset: 0x00008D40
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._isVisualsDirty)
			{
				base.Text = ((this.Amount > 0) ? ("+" + this.Amount.ToString()) : this.Amount.ToString());
				if (this.Amount > 0)
				{
					base.Brush.FontColor = this.PositiveColor;
				}
				else if (this.Amount < 0)
				{
					base.Brush.FontColor = this.NegativeColor;
				}
				else
				{
					base.Brush.FontColor = this.ZeroColor;
				}
				this._isVisualsDirty = false;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000357 RID: 855 RVA: 0x0000ABE6 File Offset: 0x00008DE6
		// (set) Token: 0x06000358 RID: 856 RVA: 0x0000ABEE File Offset: 0x00008DEE
		[Editor(false)]
		public int Amount
		{
			get
			{
				return this._amount;
			}
			set
			{
				if (this._amount != value)
				{
					this._amount = value;
					base.OnPropertyChanged(value, "Amount");
					this._isVisualsDirty = true;
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000359 RID: 857 RVA: 0x0000AC13 File Offset: 0x00008E13
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000AC1B File Offset: 0x00008E1B
		[Editor(false)]
		public Color ZeroColor
		{
			get
			{
				return this._zeroColor;
			}
			set
			{
				if (value != this._zeroColor)
				{
					this._zeroColor = value;
					base.OnPropertyChanged(value, "ZeroColor");
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600035B RID: 859 RVA: 0x0000AC3E File Offset: 0x00008E3E
		// (set) Token: 0x0600035C RID: 860 RVA: 0x0000AC46 File Offset: 0x00008E46
		[Editor(false)]
		public Color PositiveColor
		{
			get
			{
				return this._positiveColor;
			}
			set
			{
				if (value != this._positiveColor)
				{
					this._positiveColor = value;
					base.OnPropertyChanged(value, "PositiveColor");
				}
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000AC69 File Offset: 0x00008E69
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0000AC71 File Offset: 0x00008E71
		[Editor(false)]
		public Color NegativeColor
		{
			get
			{
				return this._negativeColor;
			}
			set
			{
				if (value != this._negativeColor)
				{
					this._negativeColor = value;
					base.OnPropertyChanged(value, "NegativeColor");
				}
			}
		}

		// Token: 0x04000157 RID: 343
		private bool _isVisualsDirty = true;

		// Token: 0x04000158 RID: 344
		private int _amount;

		// Token: 0x04000159 RID: 345
		private Color _zeroColor;

		// Token: 0x0400015A RID: 346
		private Color _positiveColor;

		// Token: 0x0400015B RID: 347
		private Color _negativeColor;
	}
}

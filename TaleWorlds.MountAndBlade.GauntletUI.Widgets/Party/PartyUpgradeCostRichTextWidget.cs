using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Party
{
	// Token: 0x0200006D RID: 109
	public class PartyUpgradeCostRichTextWidget : RichTextWidget
	{
		// Token: 0x060005F9 RID: 1529 RVA: 0x00011C18 File Offset: 0x0000FE18
		public PartyUpgradeCostRichTextWidget(UIContext context) : base(context)
		{
			this.NormalColor = new Color(1f, 1f, 1f, 1f);
			this.InsufficientColor = new Color(0.753f, 0.071f, 0.098f, 1f);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x00011C71 File Offset: 0x0000FE71
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (this._requiresRefresh)
			{
				base.Brush.FontColor = (this.IsSufficient ? this.NormalColor : this.InsufficientColor);
				this._requiresRefresh = false;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00011CAA File Offset: 0x0000FEAA
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x00011CB2 File Offset: 0x0000FEB2
		[Editor(false)]
		public bool IsSufficient
		{
			get
			{
				return this._isSufficient;
			}
			set
			{
				if (value != this._isSufficient)
				{
					this._isSufficient = value;
					base.OnPropertyChanged(value, "IsSufficient");
					this._requiresRefresh = true;
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00011CD7 File Offset: 0x0000FED7
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x00011CDF File Offset: 0x0000FEDF
		public Color NormalColor
		{
			get
			{
				return this._normalColor;
			}
			set
			{
				if (value != this._normalColor)
				{
					this._normalColor = value;
					this._requiresRefresh = true;
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00011CFD File Offset: 0x0000FEFD
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x00011D05 File Offset: 0x0000FF05
		public Color InsufficientColor
		{
			get
			{
				return this._insufficientColor;
			}
			set
			{
				if (value != this._insufficientColor)
				{
					this._insufficientColor = value;
					this._requiresRefresh = true;
				}
			}
		}

		// Token: 0x0400028E RID: 654
		private bool _requiresRefresh = true;

		// Token: 0x0400028F RID: 655
		private bool _isSufficient;

		// Token: 0x04000290 RID: 656
		private Color _normalColor;

		// Token: 0x04000291 RID: 657
		private Color _insufficientColor;
	}
}

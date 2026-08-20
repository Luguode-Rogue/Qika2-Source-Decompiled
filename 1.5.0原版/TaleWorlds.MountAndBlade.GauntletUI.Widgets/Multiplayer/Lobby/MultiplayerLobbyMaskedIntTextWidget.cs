using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby
{
	// Token: 0x020000A8 RID: 168
	public class MultiplayerLobbyMaskedIntTextWidget : TextWidget
	{
		// Token: 0x060008E5 RID: 2277 RVA: 0x0001998F File Offset: 0x00017B8F
		public MultiplayerLobbyMaskedIntTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060008E6 RID: 2278 RVA: 0x00019998 File Offset: 0x00017B98
		private void IntValueUpdated()
		{
			if (this.IntValue == this.MaskedIntValue)
			{
				base.Text = this.MaskText;
				return;
			}
			base.IntText = this.IntValue;
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x060008E7 RID: 2279 RVA: 0x000199C1 File Offset: 0x00017BC1
		// (set) Token: 0x060008E8 RID: 2280 RVA: 0x000199C9 File Offset: 0x00017BC9
		[Editor(false)]
		public int IntValue
		{
			get
			{
				return this._intValue;
			}
			set
			{
				if (this._intValue != value)
				{
					this._intValue = value;
					base.OnPropertyChanged(value, "IntValue");
					this.IntValueUpdated();
				}
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x060008E9 RID: 2281 RVA: 0x000199ED File Offset: 0x00017BED
		// (set) Token: 0x060008EA RID: 2282 RVA: 0x000199F5 File Offset: 0x00017BF5
		[Editor(false)]
		public int MaskedIntValue
		{
			get
			{
				return this._maskedIntValue;
			}
			set
			{
				if (this._maskedIntValue != value)
				{
					this._maskedIntValue = value;
					base.OnPropertyChanged(value, "MaskedIntValue");
				}
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x060008EB RID: 2283 RVA: 0x00019A13 File Offset: 0x00017C13
		// (set) Token: 0x060008EC RID: 2284 RVA: 0x00019A1B File Offset: 0x00017C1B
		[Editor(false)]
		public string MaskText
		{
			get
			{
				return this._maskText;
			}
			set
			{
				if (this._maskText != value)
				{
					this._maskText = value;
					base.OnPropertyChanged<string>(value, "MaskText");
				}
			}
		}

		// Token: 0x04000406 RID: 1030
		private int _intValue;

		// Token: 0x04000407 RID: 1031
		private int _maskedIntValue;

		// Token: 0x04000408 RID: 1032
		private string _maskText;
	}
}

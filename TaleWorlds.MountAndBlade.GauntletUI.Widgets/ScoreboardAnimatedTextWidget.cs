using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets
{
	// Token: 0x0200003C RID: 60
	public class ScoreboardAnimatedTextWidget : TextWidget
	{
		// Token: 0x0600038C RID: 908 RVA: 0x0000B6BA File Offset: 0x000098BA
		public ScoreboardAnimatedTextWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000B6C3 File Offset: 0x000098C3
		private void HandleValueChanged(int value)
		{
			base.Text = ((!this.ShowZero && value == 0) ? "" : value.ToString());
			base.BrushRenderer.RestartAnimation();
			base.RegisterUpdateBrushes();
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000B6F5 File Offset: 0x000098F5
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0000B6FD File Offset: 0x000098FD
		[Editor(false)]
		public int ValueAsInt
		{
			get
			{
				return this._valueAsInt;
			}
			set
			{
				if (value != this._valueAsInt)
				{
					this._valueAsInt = value;
					base.OnPropertyChanged(value, "ValueAsInt");
					this.HandleValueChanged(value);
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000B722 File Offset: 0x00009922
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0000B72A File Offset: 0x0000992A
		[Editor(false)]
		public bool ShowZero
		{
			get
			{
				return this._showZero;
			}
			set
			{
				if (this._showZero != value)
				{
					this._showZero = value;
					base.OnPropertyChanged(value, "ShowZero");
					this.HandleValueChanged(this._valueAsInt);
				}
			}
		}

		// Token: 0x04000175 RID: 373
		private bool _showZero;

		// Token: 0x04000176 RID: 374
		private int _valueAsInt;
	}
}

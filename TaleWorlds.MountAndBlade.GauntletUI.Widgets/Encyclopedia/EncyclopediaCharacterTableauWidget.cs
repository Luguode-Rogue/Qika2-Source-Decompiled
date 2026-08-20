using System;
using TaleWorlds.GauntletUI;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Encyclopedia
{
	// Token: 0x02000156 RID: 342
	public class EncyclopediaCharacterTableauWidget : CharacterTableauWidget
	{
		// Token: 0x06001248 RID: 4680 RVA: 0x000328DC File Offset: 0x00030ADC
		public EncyclopediaCharacterTableauWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x000328E5 File Offset: 0x00030AE5
		private void UpdateVisual(bool isDead)
		{
			base.Brush.SaturationFactor = (float)(isDead ? -100 : 0);
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x000328FB File Offset: 0x00030AFB
		// (set) Token: 0x0600124B RID: 4683 RVA: 0x00032903 File Offset: 0x00030B03
		[Editor(false)]
		public bool IsDead
		{
			get
			{
				return this._isDead;
			}
			set
			{
				if (this._isDead != value)
				{
					this._isDead = value;
					base.OnPropertyChanged(value, "IsDead");
					this.UpdateVisual(value);
				}
			}
		}

		// Token: 0x04000852 RID: 2130
		private bool _isDead;
	}
}

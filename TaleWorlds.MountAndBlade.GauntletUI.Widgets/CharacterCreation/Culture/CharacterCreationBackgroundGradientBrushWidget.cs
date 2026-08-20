using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.CharacterCreation.Culture
{
	// Token: 0x02000188 RID: 392
	public class CharacterCreationBackgroundGradientBrushWidget : BrushWidget
	{
		// Token: 0x06001469 RID: 5225 RVA: 0x00037A6D File Offset: 0x00035C6D
		public CharacterCreationBackgroundGradientBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x00037A78 File Offset: 0x00035C78
		private void SetCultureBackground(Color cultureColor1)
		{
			foreach (Style style in base.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Color = cultureColor1;
				}
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x00037AE8 File Offset: 0x00035CE8
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x00037AF0 File Offset: 0x00035CF0
		[Editor(false)]
		public Color CultureColor1
		{
			get
			{
				return this._cultureColor1;
			}
			set
			{
				if (this._cultureColor1 != value)
				{
					this._cultureColor1 = value;
					base.OnPropertyChanged(value, "CultureColor1");
					this.SetCultureBackground(value);
				}
			}
		}

		// Token: 0x04000942 RID: 2370
		private Color _cultureColor1;
	}
}

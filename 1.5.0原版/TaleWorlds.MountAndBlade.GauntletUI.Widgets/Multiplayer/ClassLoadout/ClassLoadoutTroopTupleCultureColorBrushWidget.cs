using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000CA RID: 202
	public class ClassLoadoutTroopTupleCultureColorBrushWidget : BrushWidget
	{
		// Token: 0x06000A9B RID: 2715 RVA: 0x0001DCFB File Offset: 0x0001BEFB
		public ClassLoadoutTroopTupleCultureColorBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x0001DD04 File Offset: 0x0001BF04
		private void UpdateColor()
		{
			foreach (Style style in base.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Color = this.CultureColor;
				}
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x0001DD78 File Offset: 0x0001BF78
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x0001DD80 File Offset: 0x0001BF80
		public Color CultureColor
		{
			get
			{
				return this._cultureColor;
			}
			set
			{
				if (value != this._cultureColor)
				{
					this._cultureColor = value;
					base.OnPropertyChanged(value, "CultureColor");
					this.UpdateColor();
				}
			}
		}

		// Token: 0x040004D7 RID: 1239
		private Color _cultureColor;
	}
}

using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000C9 RID: 201
	public class ClassLoadoutAlternativeUsageItemTabButtonWidget : ButtonWidget
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x0001DBB8 File Offset: 0x0001BDB8
		public ClassLoadoutAlternativeUsageItemTabButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0001DBC4 File Offset: 0x0001BDC4
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.UsageType) || this._iconWidget == null)
			{
				return;
			}
			Sprite sprite = base.Context.SpriteData.GetSprite("MPClassLoadout\\UsageIcons\\" + this.UsageType);
			foreach (Style style in this.IconWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Sprite = sprite;
				}
			}
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x0001DC70 File Offset: 0x0001BE70
		protected override void RefreshState()
		{
			base.RefreshState();
			if (base.IsSelected && base.ParentWidget is Container)
			{
				(base.ParentWidget as Container).OnChildSelected(this);
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000A97 RID: 2711 RVA: 0x0001DC9E File Offset: 0x0001BE9E
		// (set) Token: 0x06000A98 RID: 2712 RVA: 0x0001DCA6 File Offset: 0x0001BEA6
		public string UsageType
		{
			get
			{
				return this._usageType;
			}
			set
			{
				if (value != this._usageType)
				{
					this._usageType = value;
					base.OnPropertyChanged<string>(value, "UsageType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x0001DCCF File Offset: 0x0001BECF
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x0001DCD7 File Offset: 0x0001BED7
		public BrushWidget IconWidget
		{
			get
			{
				return this._iconWidget;
			}
			set
			{
				if (value != this._iconWidget)
				{
					this._iconWidget = value;
					base.OnPropertyChanged<BrushWidget>(value, "IconWidget");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x040004D5 RID: 1237
		private string _usageType;

		// Token: 0x040004D6 RID: 1238
		private BrushWidget _iconWidget;
	}
}

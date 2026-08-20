using System;
using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008A RID: 138
	public class MultiplayerFactionBannerWidget : Widget
	{
		// Token: 0x060007B2 RID: 1970 RVA: 0x00016878 File Offset: 0x00014A78
		public MultiplayerFactionBannerWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00016888 File Offset: 0x00014A88
		protected override void OnUpdate(float dt)
		{
			base.OnUpdate(dt);
			if (this._firstFrame)
			{
				this.UpdateBanner();
				this.UpdateIcon();
				this._firstFrame = false;
			}
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000168AC File Offset: 0x00014AAC
		private void UpdateBanner()
		{
			if (this._bannerWidget == null)
			{
				return;
			}
			BrushWidget brushWidget;
			if ((brushWidget = (this.BannerWidget as BrushWidget)) != null)
			{
				using (Dictionary<string, Style>.ValueCollection.Enumerator enumerator = brushWidget.Brush.Styles.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Style style = enumerator.Current;
						StyleLayer[] layers = style.GetLayers();
						for (int i = 0; i < layers.Length; i++)
						{
							layers[i].Color = this.CultureColor1;
						}
					}
					return;
				}
			}
			this.BannerWidget.Color = this.CultureColor1;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00016948 File Offset: 0x00014B48
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.FactionCode) || this._iconWidget == null)
			{
				return;
			}
			this.IconWidget.Sprite = base.Context.SpriteData.GetSprite("StdAssets\\FactionIcons\\LargeIcons\\" + this.FactionCode);
			this.IconWidget.Color = this.CultureColor2;
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x000169A7 File Offset: 0x00014BA7
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x000169AF File Offset: 0x00014BAF
		[DataSourceProperty]
		public Color CultureColor1
		{
			get
			{
				return this._cultureColor1;
			}
			set
			{
				if (value != this._cultureColor1)
				{
					this._cultureColor1 = value;
					base.OnPropertyChanged(value, "CultureColor1");
					this.UpdateBanner();
				}
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x000169D8 File Offset: 0x00014BD8
		// (set) Token: 0x060007B9 RID: 1977 RVA: 0x000169E0 File Offset: 0x00014BE0
		[DataSourceProperty]
		public Color CultureColor2
		{
			get
			{
				return this._cultureColor2;
			}
			set
			{
				if (value != this._cultureColor2)
				{
					this._cultureColor2 = value;
					base.OnPropertyChanged(value, "CultureColor2");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x00016A09 File Offset: 0x00014C09
		// (set) Token: 0x060007BB RID: 1979 RVA: 0x00016A11 File Offset: 0x00014C11
		[DataSourceProperty]
		public string FactionCode
		{
			get
			{
				return this._factionCode;
			}
			set
			{
				if (value != this._factionCode)
				{
					this._factionCode = value;
					base.OnPropertyChanged<string>(value, "FactionCode");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x00016A3A File Offset: 0x00014C3A
		// (set) Token: 0x060007BD RID: 1981 RVA: 0x00016A42 File Offset: 0x00014C42
		[DataSourceProperty]
		public Widget BannerWidget
		{
			get
			{
				return this._bannerWidget;
			}
			set
			{
				if (value != this._bannerWidget)
				{
					this._bannerWidget = value;
					base.OnPropertyChanged<Widget>(value, "BannerWidget");
					this.UpdateBanner();
				}
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00016A66 File Offset: 0x00014C66
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x00016A6E File Offset: 0x00014C6E
		[DataSourceProperty]
		public Widget IconWidget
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
					base.OnPropertyChanged<Widget>(value, "IconWidget");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x0400035E RID: 862
		private bool _firstFrame = true;

		// Token: 0x0400035F RID: 863
		private Color _cultureColor1;

		// Token: 0x04000360 RID: 864
		private Color _cultureColor2;

		// Token: 0x04000361 RID: 865
		private string _factionCode;

		// Token: 0x04000362 RID: 866
		private Widget _bannerWidget;

		// Token: 0x04000363 RID: 867
		private Widget _iconWidget;
	}
}

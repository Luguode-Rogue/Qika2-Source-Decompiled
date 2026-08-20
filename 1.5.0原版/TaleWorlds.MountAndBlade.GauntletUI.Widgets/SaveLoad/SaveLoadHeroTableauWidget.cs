using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.SaveLoad
{
	// Token: 0x0200005B RID: 91
	public class SaveLoadHeroTableauWidget : TextureWidget
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x0000F7A0 File Offset: 0x0000D9A0
		public bool IsVersionCompatible
		{
			get
			{
				bool? textureProviderProperty = base.GetTextureProviderProperty<bool>("IsVersionCompatible");
				bool flag = true;
				return textureProviderProperty.GetValueOrDefault() == flag & textureProviderProperty != null;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0000F7CD File Offset: 0x0000D9CD
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0000F7D5 File Offset: 0x0000D9D5
		[Editor(false)]
		public string HeroVisualCode
		{
			get
			{
				return this._heroVisualCode;
			}
			set
			{
				if (value != this._heroVisualCode)
				{
					this._heroVisualCode = value;
					base.OnPropertyChanged<string>(value, "HeroVisualCode");
					base.SetTextureProviderProperty("HeroVisualCode", value);
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0000F804 File Offset: 0x0000DA04
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0000F80C File Offset: 0x0000DA0C
		[Editor(false)]
		public string BannerCode
		{
			get
			{
				return this._bannerCode;
			}
			set
			{
				if (value != this._bannerCode)
				{
					this._bannerCode = value;
					base.OnPropertyChanged<string>(value, "BannerCode");
					base.SetTextureProviderProperty("BannerCode", value);
				}
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000F83B File Offset: 0x0000DA3B
		public SaveLoadHeroTableauWidget(UIContext context) : base(context)
		{
			base.TextureProviderName = "SaveLoadHeroTableauTextureProvider";
			this._isRenderRequestedPreviousFrame = true;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000F856 File Offset: 0x0000DA56
		protected override void OnMousePressed()
		{
			base.SetTextureProviderProperty("CurrentlyRotating", true);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000F869 File Offset: 0x0000DA69
		protected override void OnMouseReleased(bool isFromInput)
		{
			base.SetTextureProviderProperty("CurrentlyRotating", false);
		}

		// Token: 0x04000221 RID: 545
		private string _heroVisualCode;

		// Token: 0x04000222 RID: 546
		private string _bannerCode;
	}
}

using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x02000090 RID: 144
	public class MultiplayerTroopTypeIconWidget : Widget
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00016E80 File Offset: 0x00015080
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x00016E88 File Offset: 0x00015088
		public float ScaleFactor { get; set; } = 1f;

		// Token: 0x060007E2 RID: 2018 RVA: 0x00016E91 File Offset: 0x00015091
		public MultiplayerTroopTypeIconWidget(UIContext context) : base(context)
		{
			this.BackgroundWidget = this;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00016EAC File Offset: 0x000150AC
		private void UpdateIcon()
		{
			if (this.BackgroundWidget == null || this.ForegroundWidget == null || string.IsNullOrEmpty(this.IconSpriteType))
			{
				return;
			}
			string text = "MPHud\\TroopIcons\\" + this.IconSpriteType;
			string name = text + "_Outline";
			this.ForegroundWidget.Sprite = base.Context.SpriteData.GetSprite(text);
			this.BackgroundWidget.Sprite = base.Context.SpriteData.GetSprite(name);
			if (this.BackgroundWidget.Sprite != null)
			{
				float num = (float)this.BackgroundWidget.Sprite.Width;
				this.BackgroundWidget.SuggestedWidth = num * this.ScaleFactor;
				this.ForegroundWidget.SuggestedWidth = num * this.ScaleFactor;
				float num2 = (float)this.BackgroundWidget.Sprite.Height;
				this.BackgroundWidget.SuggestedHeight = num2 * this.ScaleFactor;
				this.ForegroundWidget.SuggestedHeight = num2 * this.ScaleFactor;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00016FA9 File Offset: 0x000151A9
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00016FB1 File Offset: 0x000151B1
		[DataSourceProperty]
		public Widget BackgroundWidget
		{
			get
			{
				return this._backgroundWidget;
			}
			set
			{
				if (this._backgroundWidget != value)
				{
					this._backgroundWidget = value;
					base.OnPropertyChanged<Widget>(value, "BackgroundWidget");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00016FD5 File Offset: 0x000151D5
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00016FDD File Offset: 0x000151DD
		[DataSourceProperty]
		public Widget ForegroundWidget
		{
			get
			{
				return this._foregroundWidget;
			}
			set
			{
				if (this._foregroundWidget != value)
				{
					this._foregroundWidget = value;
					base.OnPropertyChanged<Widget>(value, "ForegroundWidget");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00017001 File Offset: 0x00015201
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00017009 File Offset: 0x00015209
		[DataSourceProperty]
		public string IconSpriteType
		{
			get
			{
				return this._iconSpriteType;
			}
			set
			{
				if (this._iconSpriteType != value)
				{
					this._iconSpriteType = value;
					base.OnPropertyChanged<string>(value, "IconSpriteType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x04000376 RID: 886
		private Widget _backgroundWidget;

		// Token: 0x04000377 RID: 887
		private Widget _foregroundWidget;

		// Token: 0x04000378 RID: 888
		private string _iconSpriteType;
	}
}

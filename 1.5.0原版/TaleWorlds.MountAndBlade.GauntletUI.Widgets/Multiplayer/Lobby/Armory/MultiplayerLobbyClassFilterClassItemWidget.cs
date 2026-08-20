using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000BB RID: 187
	public class MultiplayerLobbyClassFilterClassItemWidget : ToggleStateButtonWidget
	{
		// Token: 0x060009D8 RID: 2520 RVA: 0x0001BB6A File Offset: 0x00019D6A
		public MultiplayerLobbyClassFilterClassItemWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x0001BB73 File Offset: 0x00019D73
		private void SetFactionColor()
		{
			if (this.FactionColorWidget == null)
			{
				return;
			}
			this.FactionColorWidget.Color = this.CultureColor;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x0001BB90 File Offset: 0x00019D90
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.TroopType) || this._iconWidget == null)
			{
				return;
			}
			Widget iconWidget = this.IconWidget;
			Brush iconBrush = this.IconBrush;
			Sprite sprite;
			if (iconBrush == null)
			{
				sprite = null;
			}
			else
			{
				BrushLayer layer = iconBrush.GetLayer(this.TroopType);
				sprite = ((layer != null) ? layer.Sprite : null);
			}
			iconWidget.Sprite = sprite;
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x0001BBE2 File Offset: 0x00019DE2
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x0001BBEA File Offset: 0x00019DEA
		[Editor(false)]
		public string TroopType
		{
			get
			{
				return this._troopType;
			}
			set
			{
				if (value != this._troopType)
				{
					this._troopType = value;
					base.OnPropertyChanged<string>(value, "TroopType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x0001BC13 File Offset: 0x00019E13
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0001BC1B File Offset: 0x00019E1B
		[Editor(false)]
		public Color CultureColor
		{
			get
			{
				return this._cultureColor;
			}
			set
			{
				if (this._cultureColor != value)
				{
					this._cultureColor = value;
					base.OnPropertyChanged(value, "CultureColor");
					this.SetFactionColor();
				}
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x0001BC44 File Offset: 0x00019E44
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x0001BC4C File Offset: 0x00019E4C
		[Editor(false)]
		public Brush IconBrush
		{
			get
			{
				return this._iconBrush;
			}
			set
			{
				if (this._iconBrush != value)
				{
					this._iconBrush = value;
					base.OnPropertyChanged<Brush>(value, "IconBrush");
				}
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x0001BC6A File Offset: 0x00019E6A
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x0001BC72 File Offset: 0x00019E72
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

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x0001BC96 File Offset: 0x00019E96
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x0001BC9E File Offset: 0x00019E9E
		[Editor(false)]
		public Widget FactionColorWidget
		{
			get
			{
				return this._factionColorWidget;
			}
			set
			{
				if (this._factionColorWidget != value)
				{
					this._factionColorWidget = value;
					base.OnPropertyChanged<Widget>(value, "FactionColorWidget");
					this.SetFactionColor();
				}
			}
		}

		// Token: 0x04000470 RID: 1136
		private string _troopType;

		// Token: 0x04000471 RID: 1137
		private Color _cultureColor;

		// Token: 0x04000472 RID: 1138
		private Brush _iconBrush;

		// Token: 0x04000473 RID: 1139
		private Widget _iconWidget;

		// Token: 0x04000474 RID: 1140
		private Widget _factionColorWidget;
	}
}

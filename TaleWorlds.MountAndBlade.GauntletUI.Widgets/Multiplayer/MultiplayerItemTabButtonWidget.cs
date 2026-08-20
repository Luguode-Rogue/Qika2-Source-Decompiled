using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008C RID: 140
	public class MultiplayerItemTabButtonWidget : ButtonWidget
	{
		// Token: 0x060007C4 RID: 1988 RVA: 0x00016AF8 File Offset: 0x00014CF8
		public MultiplayerItemTabButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x00016B04 File Offset: 0x00014D04
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.ItemType) || this._iconWidget == null)
			{
				return;
			}
			Sprite sprite = base.Context.SpriteData.GetSprite("StdAssets\\ItemIcons\\" + this.ItemType);
			this.IconWidget.Brush.DefaultLayer.Sprite = sprite;
			Sprite sprite2 = base.Context.SpriteData.GetSprite("StdAssets\\ItemIcons\\" + this.ItemType + "_selected");
			this.IconWidget.Brush.GetLayer("Selected").Sprite = sprite2;
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x00016B9F File Offset: 0x00014D9F
		protected override void RefreshState()
		{
			base.RefreshState();
			if (base.IsSelected && base.ParentWidget is Container)
			{
				(base.ParentWidget as Container).OnChildSelected(this);
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x00016BCD File Offset: 0x00014DCD
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00016BD5 File Offset: 0x00014DD5
		[Editor(false)]
		public string ItemType
		{
			get
			{
				return this._itemType;
			}
			set
			{
				if (value != this._itemType)
				{
					this._itemType = value;
					base.OnPropertyChanged<string>(value, "ItemType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x00016BFE File Offset: 0x00014DFE
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x00016C06 File Offset: 0x00014E06
		[Editor(false)]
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

		// Token: 0x04000365 RID: 869
		private const string BaseSpritePath = "StdAssets\\ItemIcons\\";

		// Token: 0x04000366 RID: 870
		private string _itemType;

		// Token: 0x04000367 RID: 871
		private BrushWidget _iconWidget;
	}
}

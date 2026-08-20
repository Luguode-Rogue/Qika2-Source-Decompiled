using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Perks
{
	// Token: 0x02000099 RID: 153
	public class MultiplayerPerkItemToggleWidget : ToggleButtonWidget
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x00017F80 File Offset: 0x00016180
		public MultiplayerPerkItemToggleWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00017F89 File Offset: 0x00016189
		protected override void HandleClick()
		{
			base.HandleClick();
			MultiplayerPerkContainerPanelWidget containerPanel = this.ContainerPanel;
			if (containerPanel == null)
			{
				return;
			}
			containerPanel.PerkSelected(this._isSelectable ? this : null);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00017FB0 File Offset: 0x000161B0
		private void UpdateIcon()
		{
			if (string.IsNullOrEmpty(this.IconType) || this._iconWidget == null)
			{
				return;
			}
			foreach (Style style in this.IconWidget.Brush.Styles)
			{
				StyleLayer[] layers = style.GetLayers();
				for (int i = 0; i < layers.Length; i++)
				{
					layers[i].Sprite = base.Context.SpriteData.GetSprite("General\\Perks\\" + this.IconType);
				}
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00018058 File Offset: 0x00016258
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x00018060 File Offset: 0x00016260
		[DataSourceProperty]
		public string IconType
		{
			get
			{
				return this._iconType;
			}
			set
			{
				if (value != this._iconType)
				{
					this._iconType = value;
					base.OnPropertyChanged<string>(value, "IconType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00018089 File Offset: 0x00016289
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00018091 File Offset: 0x00016291
		[DataSourceProperty]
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

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x000180B5 File Offset: 0x000162B5
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x000180BD File Offset: 0x000162BD
		[DataSourceProperty]
		public bool IsSelectable
		{
			get
			{
				return this._isSelectable;
			}
			set
			{
				if (value != this._isSelectable)
				{
					this._isSelectable = value;
					base.OnPropertyChanged(value, "IsSelectable");
				}
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x000180DB File Offset: 0x000162DB
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x000180E3 File Offset: 0x000162E3
		[DataSourceProperty]
		public MultiplayerPerkContainerPanelWidget ContainerPanel
		{
			get
			{
				return this._containerPanel;
			}
			set
			{
				if (value != this._containerPanel)
				{
					this._containerPanel = value;
					base.OnPropertyChanged<MultiplayerPerkContainerPanelWidget>(value, "ContainerPanel");
				}
			}
		}

		// Token: 0x040003AF RID: 943
		private string _iconType;

		// Token: 0x040003B0 RID: 944
		private BrushWidget _iconWidget;

		// Token: 0x040003B1 RID: 945
		private bool _isSelectable;

		// Token: 0x040003B2 RID: 946
		private MultiplayerPerkContainerPanelWidget _containerPanel;
	}
}

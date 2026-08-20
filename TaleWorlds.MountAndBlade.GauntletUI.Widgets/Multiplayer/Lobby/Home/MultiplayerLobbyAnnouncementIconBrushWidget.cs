using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Home
{
	// Token: 0x020000AF RID: 175
	public class MultiplayerLobbyAnnouncementIconBrushWidget : BrushWidget
	{
		// Token: 0x0600093C RID: 2364 RVA: 0x0001A4C4 File Offset: 0x000186C4
		public MultiplayerLobbyAnnouncementIconBrushWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0001A4D0 File Offset: 0x000186D0
		private void UpdateIcon()
		{
			if (this.AnnouncementType == null)
			{
				return;
			}
			Brush iconBrush = this.IconBrush;
			Sprite sprite;
			if (iconBrush == null)
			{
				sprite = null;
			}
			else
			{
				BrushLayer layer = iconBrush.GetLayer(this.AnnouncementType);
				sprite = ((layer != null) ? layer.Sprite : null);
			}
			Sprite sprite2 = sprite;
			if (base.Brush != null)
			{
				base.Brush.Sprite = sprite2;
				foreach (BrushLayer brushLayer in base.Brush.Layers)
				{
					brushLayer.Sprite = sprite2;
				}
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x0001A568 File Offset: 0x00018768
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x0001A570 File Offset: 0x00018770
		public string AnnouncementType
		{
			get
			{
				return this._announcementType;
			}
			set
			{
				if (value != this._announcementType)
				{
					this._announcementType = value;
					base.OnPropertyChanged<string>(value, "AnnouncementType");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x0001A599 File Offset: 0x00018799
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x0001A5A1 File Offset: 0x000187A1
		public Brush IconBrush
		{
			get
			{
				return this._iconBrush;
			}
			set
			{
				if (value != this._iconBrush)
				{
					this._iconBrush = value;
					base.OnPropertyChanged<Brush>(value, "IconBrush");
					this.UpdateIcon();
				}
			}
		}

		// Token: 0x0400042E RID: 1070
		private string _announcementType;

		// Token: 0x0400042F RID: 1071
		private Brush _iconBrush;
	}
}

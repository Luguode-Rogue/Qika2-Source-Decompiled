using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer
{
	// Token: 0x0200008B RID: 139
	public class MultiplayerIntermissionNextMapImageWidget : Widget
	{
		// Token: 0x060007C0 RID: 1984 RVA: 0x00016A92 File Offset: 0x00014C92
		public MultiplayerIntermissionNextMapImageWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00016A9B File Offset: 0x00014C9B
		private void UpdateMapImage()
		{
			if (string.IsNullOrEmpty(this.MapID))
			{
				return;
			}
			base.Sprite = base.Context.SpriteData.GetSprite(this.MapID);
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00016AC7 File Offset: 0x00014CC7
		// (set) Token: 0x060007C3 RID: 1987 RVA: 0x00016ACF File Offset: 0x00014CCF
		[DataSourceProperty]
		public string MapID
		{
			get
			{
				return this._mapID;
			}
			set
			{
				if (value != this._mapID)
				{
					this._mapID = value;
					base.OnPropertyChanged<string>(value, "MapID");
					this.UpdateMapImage();
				}
			}
		}

		// Token: 0x04000364 RID: 868
		private string _mapID;
	}
}

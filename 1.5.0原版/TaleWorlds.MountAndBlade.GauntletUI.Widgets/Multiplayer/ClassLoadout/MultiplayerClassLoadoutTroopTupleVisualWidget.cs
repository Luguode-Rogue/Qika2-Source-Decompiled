using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.ClassLoadout
{
	// Token: 0x020000D0 RID: 208
	public class MultiplayerClassLoadoutTroopTupleVisualWidget : Widget
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x0001E52D File Offset: 0x0001C72D
		public MultiplayerClassLoadoutTroopTupleVisualWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x0001E538 File Offset: 0x0001C738
		protected override void OnLateUpdate(float dt)
		{
			base.OnLateUpdate(dt);
			if (!this._initialized)
			{
				base.Sprite = base.Context.SpriteData.GetSprite("MPClassLoadout\\TroopTupleImages\\" + this.TroopTypeCode + "1");
				base.Sprite = base.Sprite;
				base.SuggestedWidth = (float)base.Sprite.Width;
				base.SuggestedHeight = (float)base.Sprite.Height;
				this._initialized = true;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x0001E5B6 File Offset: 0x0001C7B6
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x0001E5BE File Offset: 0x0001C7BE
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
				}
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x0001E5E1 File Offset: 0x0001C7E1
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0001E5E9 File Offset: 0x0001C7E9
		public string TroopTypeCode
		{
			get
			{
				return this._troopTypeCode;
			}
			set
			{
				if (value != this._troopTypeCode)
				{
					this._troopTypeCode = value;
					base.OnPropertyChanged<string>(value, "TroopTypeCode");
				}
			}
		}

		// Token: 0x040004E8 RID: 1256
		private bool _initialized;

		// Token: 0x040004E9 RID: 1257
		private string _factionCode;

		// Token: 0x040004EA RID: 1258
		private string _troopTypeCode;
	}
}

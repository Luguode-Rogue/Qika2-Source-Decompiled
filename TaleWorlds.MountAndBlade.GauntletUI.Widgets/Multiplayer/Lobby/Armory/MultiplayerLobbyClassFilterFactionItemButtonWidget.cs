using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Armory
{
	// Token: 0x020000BC RID: 188
	public class MultiplayerLobbyClassFilterFactionItemButtonWidget : ButtonWidget
	{
		// Token: 0x060009E5 RID: 2533 RVA: 0x0001BCC2 File Offset: 0x00019EC2
		public MultiplayerLobbyClassFilterFactionItemButtonWidget(UIContext context) : base(context)
		{
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x0001BCD8 File Offset: 0x00019ED8
		private void OnCultureChanged()
		{
			if (this.Culture == null)
			{
				return;
			}
			string name = this.BaseBrushName + "." + this.Culture[0].ToString().ToUpper() + this.Culture.Substring(1).ToLower();
			base.Brush = base.Context.BrushFactory.GetBrush(name);
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x0001BD40 File Offset: 0x00019F40
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x0001BD48 File Offset: 0x00019F48
		[Editor(false)]
		public string BaseBrushName
		{
			get
			{
				return this._baseBrushName;
			}
			set
			{
				if (value != this._baseBrushName)
				{
					this._baseBrushName = value;
					base.OnPropertyChanged<string>(value, "BaseBrushName");
					this.OnCultureChanged();
				}
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0001BD71 File Offset: 0x00019F71
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x0001BD79 File Offset: 0x00019F79
		[Editor(false)]
		public string Culture
		{
			get
			{
				return this._culture;
			}
			set
			{
				if (this._culture != value)
				{
					this._culture = value;
					base.OnPropertyChanged<string>(value, "Culture");
					this.OnCultureChanged();
				}
			}
		}

		// Token: 0x04000475 RID: 1141
		private string _baseBrushName = "MPLobby.ClassFilter.FactionButton";

		// Token: 0x04000476 RID: 1142
		private string _culture;
	}
}

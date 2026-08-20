using System;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;

namespace TaleWorlds.MountAndBlade.GauntletUI.Widgets.Multiplayer.Lobby.Matchmaking
{
	// Token: 0x020000AD RID: 173
	public class MultiplayerLobbyMatchmakingRegionConnectionQualityTextWidget : TextWidget
	{
		// Token: 0x06000925 RID: 2341 RVA: 0x0001A179 File Offset: 0x00018379
		public MultiplayerLobbyMatchmakingRegionConnectionQualityTextWidget(UIContext context) : base(context)
		{
			base.AddState("PoorQuality");
			base.AddState("AverageQuality");
			base.AddState("GoodQuality");
			this.ConnectionQualityLevelUpdated();
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0001A1AC File Offset: 0x000183AC
		private void ConnectionQualityLevelUpdated()
		{
			switch (this.ConnectionQualityLevel)
			{
			case 0:
				this.SetState("PoorQuality");
				return;
			case 1:
				this.SetState("AverageQuality");
				return;
			case 2:
				this.SetState("GoodQuality");
				return;
			default:
				this.SetState("Default");
				return;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000927 RID: 2343 RVA: 0x0001A203 File Offset: 0x00018403
		// (set) Token: 0x06000928 RID: 2344 RVA: 0x0001A20B File Offset: 0x0001840B
		[Editor(false)]
		public int ConnectionQualityLevel
		{
			get
			{
				return this._connectionQualityLevel;
			}
			set
			{
				if (this._connectionQualityLevel != value)
				{
					this._connectionQualityLevel = value;
					base.OnPropertyChanged(value, "ConnectionQualityLevel");
					this.ConnectionQualityLevelUpdated();
				}
			}
		}

		// Token: 0x04000420 RID: 1056
		private int _connectionQualityLevel;
	}
}

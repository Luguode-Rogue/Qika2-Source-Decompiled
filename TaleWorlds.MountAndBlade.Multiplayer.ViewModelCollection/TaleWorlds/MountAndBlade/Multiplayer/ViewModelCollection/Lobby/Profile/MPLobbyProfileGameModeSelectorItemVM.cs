using System;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Profile
{
	// Token: 0x02000039 RID: 57
	public class MPLobbyProfileGameModeSelectorItemVM : SelectorItemVM
	{
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001220E File Offset: 0x0001040E
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x00012216 File Offset: 0x00010416
		public string GameModeCode { get; private set; }

		// Token: 0x06000548 RID: 1352 RVA: 0x0001221F File Offset: 0x0001041F
		public MPLobbyProfileGameModeSelectorItemVM(string gameModeCode, TextObject gameModeName) : base(gameModeName)
		{
			this.GameModeCode = gameModeCode;
		}
	}
}

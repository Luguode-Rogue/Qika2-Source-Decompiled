using System;
using TaleWorlds.MountAndBlade.Diamond;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002E3 RID: 739
	public abstract class MultiplayerGameMode
	{
		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x000A6367 File Offset: 0x000A4567
		// (set) Token: 0x06002B0C RID: 11020 RVA: 0x000A636F File Offset: 0x000A456F
		public string Name { get; private set; }

		// Token: 0x06002B0D RID: 11021 RVA: 0x000A6378 File Offset: 0x000A4578
		protected MultiplayerGameMode(string name)
		{
			this.Name = name;
		}

		// Token: 0x06002B0E RID: 11022
		public abstract void JoinCustomGame(JoinGameData joinGameData);

		// Token: 0x06002B0F RID: 11023
		public abstract void StartMultiplayerGame(string scene);
	}
}

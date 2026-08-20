using System;
using System.Collections.Generic;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200031E RID: 798
	public class MultiplayerGameTypeInfo
	{
		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002D9C RID: 11676 RVA: 0x000B19E0 File Offset: 0x000AFBE0
		// (set) Token: 0x06002D9D RID: 11677 RVA: 0x000B19E8 File Offset: 0x000AFBE8
		public string GameModule { get; private set; }

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002D9E RID: 11678 RVA: 0x000B19F1 File Offset: 0x000AFBF1
		// (set) Token: 0x06002D9F RID: 11679 RVA: 0x000B19F9 File Offset: 0x000AFBF9
		public string GameType { get; private set; }

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x000B1A02 File Offset: 0x000AFC02
		// (set) Token: 0x06002DA1 RID: 11681 RVA: 0x000B1A0A File Offset: 0x000AFC0A
		public List<string> Scenes { get; private set; }

		// Token: 0x06002DA2 RID: 11682 RVA: 0x000B1A13 File Offset: 0x000AFC13
		public MultiplayerGameTypeInfo(string gameModule, string gameType)
		{
			this.GameModule = gameModule;
			this.GameType = gameType;
			this.Scenes = new List<string>();
		}
	}
}

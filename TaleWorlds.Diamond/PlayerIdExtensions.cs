using System;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000024 RID: 36
	public static class PlayerIdExtensions
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x0000334F File Offset: 0x0000154F
		public static PeerId ConvertToPeerId(this PlayerId playerId)
		{
			return new PeerId(playerId.ToByteArray());
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0000335D File Offset: 0x0000155D
		public static PlayerId ConvertToPlayerId(this PeerId peerId)
		{
			return new PlayerId(peerId.ToByteArray());
		}
	}
}

using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200031B RID: 795
	public static class RoundStateExtensions
	{
		// Token: 0x06002D94 RID: 11668 RVA: 0x000B1748 File Offset: 0x000AF948
		public static bool StateHasVisualTimer(this MultiplayerRoundState roundState)
		{
			return roundState - MultiplayerRoundState.Preparation <= 1;
		}
	}
}

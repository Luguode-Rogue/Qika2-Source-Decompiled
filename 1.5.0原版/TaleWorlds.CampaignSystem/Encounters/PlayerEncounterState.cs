using System;

namespace TaleWorlds.CampaignSystem.Encounters
{
	// Token: 0x020002FF RID: 767
	public enum PlayerEncounterState
	{
		// Token: 0x04000C45 RID: 3141
		Begin,
		// Token: 0x04000C46 RID: 3142
		Wait,
		// Token: 0x04000C47 RID: 3143
		PrepareResults,
		// Token: 0x04000C48 RID: 3144
		ApplyResults,
		// Token: 0x04000C49 RID: 3145
		PlayerVictory,
		// Token: 0x04000C4A RID: 3146
		PlayerTotalDefeat,
		// Token: 0x04000C4B RID: 3147
		CaptureHeroes,
		// Token: 0x04000C4C RID: 3148
		FreeHeroes,
		// Token: 0x04000C4D RID: 3149
		LootParty,
		// Token: 0x04000C4E RID: 3150
		LootInventory,
		// Token: 0x04000C4F RID: 3151
		LootShips,
		// Token: 0x04000C50 RID: 3152
		End
	}
}

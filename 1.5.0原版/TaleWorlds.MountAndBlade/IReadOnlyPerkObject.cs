using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000317 RID: 791
	public interface IReadOnlyPerkObject
	{
		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06002D44 RID: 11588
		TextObject Name { get; }

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06002D45 RID: 11589
		TextObject Description { get; }

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06002D46 RID: 11590
		List<string> GameModes { get; }

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06002D47 RID: 11591
		int PerkListIndex { get; }

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06002D48 RID: 11592
		string IconId { get; }

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06002D49 RID: 11593
		string HeroIdleAnimOverride { get; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06002D4A RID: 11594
		string HeroMountIdleAnimOverride { get; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06002D4B RID: 11595
		string TroopIdleAnimOverride { get; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06002D4C RID: 11596
		string TroopMountIdleAnimOverride { get; }

		// Token: 0x06002D4D RID: 11597
		int GetExtraTroopCount(bool isWarmup);

		// Token: 0x06002D4E RID: 11598
		List<ValueTuple<EquipmentIndex, EquipmentElement>> GetAlternativeEquipments(bool isWarmup, bool isPlayer, List<ValueTuple<EquipmentIndex, EquipmentElement>> alternativeEquipments, bool getAllEquipments = false);

		// Token: 0x06002D4F RID: 11599
		float GetDrivenPropertyBonusOnSpawn(bool isWarmup, bool isPlayer, DrivenProperty drivenProperty, float baseValue);

		// Token: 0x06002D50 RID: 11600
		float GetHitpoints(bool isWarmup, bool isPlayer);

		// Token: 0x06002D51 RID: 11601
		MPPerkObject Clone(MissionPeer peer);
	}
}

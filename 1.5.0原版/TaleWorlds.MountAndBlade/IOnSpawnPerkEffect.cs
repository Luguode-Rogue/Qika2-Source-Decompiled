using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000311 RID: 785
	public interface IOnSpawnPerkEffect
	{
		// Token: 0x06002D0E RID: 11534
		int GetExtraTroopCount();

		// Token: 0x06002D0F RID: 11535
		List<ValueTuple<EquipmentIndex, EquipmentElement>> GetAlternativeEquipments(bool isPlayer, List<ValueTuple<EquipmentIndex, EquipmentElement>> alternativeEquipments, bool getAll = false);

		// Token: 0x06002D10 RID: 11536
		float GetDrivenPropertyBonusOnSpawn(bool isPlayer, DrivenProperty drivenProperty, float baseValue);

		// Token: 0x06002D11 RID: 11537
		float GetHitpoints(bool isPlayer);
	}
}

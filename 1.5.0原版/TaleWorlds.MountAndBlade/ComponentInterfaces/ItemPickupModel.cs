using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade.ComponentInterfaces
{
	// Token: 0x020003FE RID: 1022
	public abstract class ItemPickupModel : MBGameModel<ItemPickupModel>
	{
		// Token: 0x06003808 RID: 14344
		public abstract float GetItemScoreForAgent(SpawnedItemEntity item, Agent agent);

		// Token: 0x06003809 RID: 14345
		public abstract bool IsItemAvailableForAgent(SpawnedItemEntity item, Agent agent, EquipmentIndex slotToPickUp);

		// Token: 0x0600380A RID: 14346
		public abstract bool IsAgentEquipmentSuitableForPickUpAvailability(Agent agent);
	}
}

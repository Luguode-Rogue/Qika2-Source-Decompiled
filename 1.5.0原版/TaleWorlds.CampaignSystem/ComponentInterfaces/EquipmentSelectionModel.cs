using System;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.ComponentInterfaces
{
	// Token: 0x02000201 RID: 513
	public abstract class EquipmentSelectionModel : MBGameModel<EquipmentSelectionModel>
	{
		// Token: 0x06002009 RID: 8201
		public abstract Equipment GetEquipmentForHeroComeOfAge(Hero hero, Equipment.EquipmentType equipmentType);

		// Token: 0x0600200A RID: 8202
		public abstract Equipment GetEquipmentForHeroReachesTeenAge(Hero hero);

		// Token: 0x0600200B RID: 8203
		public abstract Equipment GetEquipmentForInitialChildrenGeneration(Hero hero);

		// Token: 0x0600200C RID: 8204
		public abstract Equipment GetEquipmentForDeliveredOffspring(Hero hero);

		// Token: 0x0600200D RID: 8205
		public abstract ValueTuple<Equipment, Equipment> GetEquipmentsForChangingRuler(Hero newRuler, Hero oldRuler, Equipment.EquipmentType equipmentType);

		// Token: 0x0600200E RID: 8206
		public abstract Equipment GetEquipmentForCompanionWhenTurningToLord(Hero companionHero, Equipment.EquipmentType equipmentType);
	}
}

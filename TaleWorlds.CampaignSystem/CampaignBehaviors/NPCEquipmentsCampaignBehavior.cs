using System;
using Helpers;
using TaleWorlds.Core;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x02000440 RID: 1088
	public class NPCEquipmentsCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x0600460C RID: 17932 RVA: 0x001549FF File Offset: 0x00152BFF
		public override void RegisterEvents()
		{
			CampaignEvents.RulingClanChanged.AddNonSerializedListener(this, new Action<Kingdom, Clan>(this.OnRulingClanChanged));
		}

		// Token: 0x0600460D RID: 17933 RVA: 0x00154A18 File Offset: 0x00152C18
		public override void SyncData(IDataStore dataStore)
		{
		}

		// Token: 0x0600460E RID: 17934 RVA: 0x00154A1C File Offset: 0x00152C1C
		private void OnRulingClanChanged(Kingdom kingdom, Clan oldRulingClan)
		{
			Hero leader = kingdom.Leader;
			Hero hero = (oldRulingClan != null) ? oldRulingClan.Leader : null;
			ValueTuple<Equipment, Equipment> equipmentsForChangingRuler = Campaign.Current.Models.EquipmentSelectionModel.GetEquipmentsForChangingRuler(leader, hero, Equipment.EquipmentType.Civilian);
			ValueTuple<Equipment, Equipment> equipmentsForChangingRuler2 = Campaign.Current.Models.EquipmentSelectionModel.GetEquipmentsForChangingRuler(leader, hero, Equipment.EquipmentType.Battle);
			if (leader != Hero.MainHero)
			{
				EquipmentHelper.AssignHeroEquipmentFromEquipment(leader, equipmentsForChangingRuler2.Item1);
				EquipmentHelper.AssignHeroEquipmentFromEquipment(leader, equipmentsForChangingRuler.Item1);
			}
			if (hero != null && hero.IsActive && hero != Hero.MainHero)
			{
				EquipmentHelper.AssignHeroEquipmentFromEquipment(hero, equipmentsForChangingRuler2.Item2);
				EquipmentHelper.AssignHeroEquipmentFromEquipment(hero, equipmentsForChangingRuler.Item2);
			}
		}
	}
}

using System;
using TaleWorlds.CampaignSystem.Actions;

namespace TaleWorlds.CampaignSystem.CampaignBehaviors
{
	// Token: 0x020003F4 RID: 1012
	public class CampaignFactionManagerBehaviour : CampaignBehaviorBase
	{
		// Token: 0x06003D9B RID: 15771 RVA: 0x00101BF8 File Offset: 0x000FFDF8
		public override void RegisterEvents()
		{
			CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnNewGameCreated));
			CampaignEvents.OnGameLoadedEvent.AddNonSerializedListener(this, new Action<CampaignGameStarter>(this.OnGameLoaded));
			CampaignEvents.KingdomCreatedEvent.AddNonSerializedListener(this, new Action<Kingdom>(this.OnKingdomCreated));
			CampaignEvents.OnClanCreatedEvent.AddNonSerializedListener(this, new Action<Clan, bool>(this.OnClanCreated));
			CampaignEvents.OnClanChangedKingdomEvent.AddNonSerializedListener(this, new Action<Clan, Kingdom, Kingdom, ChangeKingdomAction.ChangeKingdomActionDetail, bool>(this.OnClanChangedKingdomEvent));
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x00101C78 File Offset: 0x000FFE78
		private void OnClanChangedKingdomEvent(Clan clan, Kingdom oldKingdom, Kingdom newKingdom, ChangeKingdomAction.ChangeKingdomActionDetail detail, bool arg5)
		{
			CampaignFactionManagerBehaviour.RefreshFactionsAtWarWith();
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x00101C7F File Offset: 0x000FFE7F
		private void OnNewGameCreated(CampaignGameStarter obj)
		{
			CampaignFactionManagerBehaviour.RefreshFactionsAtWarWith();
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x00101C86 File Offset: 0x000FFE86
		private void OnGameLoaded(CampaignGameStarter obj)
		{
			CampaignFactionManagerBehaviour.RefreshFactionsAtWarWith();
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x00101C8D File Offset: 0x000FFE8D
		private void OnClanCreated(Clan obj, bool isCompanion)
		{
			CampaignFactionManagerBehaviour.RefreshFactionsAtWarWith();
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x00101C94 File Offset: 0x000FFE94
		private void OnKingdomCreated(Kingdom obj)
		{
			CampaignFactionManagerBehaviour.RefreshFactionsAtWarWith();
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x00101C9C File Offset: 0x000FFE9C
		private static void RefreshFactionsAtWarWith()
		{
			foreach (Kingdom kingdom in Kingdom.All)
			{
				kingdom.UpdateFactionsAtWarWith();
			}
			foreach (Clan clan in Clan.All)
			{
				clan.UpdateFactionsAtWarWith();
			}
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x00101D2C File Offset: 0x000FFF2C
		public override void SyncData(IDataStore dataStore)
		{
		}
	}
}

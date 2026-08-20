using System;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Inventory
{
	// Token: 0x020000DD RID: 221
	public class FakeInventoryListener : InventoryListener
	{
		// Token: 0x0600150F RID: 5391 RVA: 0x000624EB File Offset: 0x000606EB
		public override int GetGold()
		{
			return 0;
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000624EE File Offset: 0x000606EE
		public override TextObject GetTraderName()
		{
			return TextObject.GetEmpty();
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000624F5 File Offset: 0x000606F5
		public override void SetGold(int gold)
		{
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000624F7 File Offset: 0x000606F7
		public override void OnTransaction()
		{
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000624F9 File Offset: 0x000606F9
		public override PartyBase GetOppositeParty()
		{
			return null;
		}
	}
}

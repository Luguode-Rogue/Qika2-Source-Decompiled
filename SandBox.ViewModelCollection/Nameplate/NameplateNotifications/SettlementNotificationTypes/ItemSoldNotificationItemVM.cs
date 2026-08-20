using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace SandBox.ViewModelCollection.Nameplate.NameplateNotifications.SettlementNotificationTypes
{
	// Token: 0x02000025 RID: 37
	public class ItemSoldNotificationItemVM : SettlementNotificationItemBaseVM
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000EB1C File Offset: 0x0000CD1C
		public ItemRosterElement Item { get; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000EB24 File Offset: 0x0000CD24
		public PartyBase ReceiverParty { get; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0000EB2C File Offset: 0x0000CD2C
		public PartyBase PayerParty { get; }

		// Token: 0x06000362 RID: 866 RVA: 0x0000EB34 File Offset: 0x0000CD34
		public ItemSoldNotificationItemVM(Action<SettlementNotificationItemBaseVM> onRemove, PartyBase receiverParty, PartyBase payerParty, ItemRosterElement item, int number, int createdTick) : base(onRemove, createdTick)
		{
			this.Item = item;
			this.ReceiverParty = receiverParty;
			this.PayerParty = payerParty;
			this._number = number;
			this._heroParty = (receiverParty.IsSettlement ? payerParty : receiverParty);
			base.Text = SandBoxUIHelper.GetItemSoldNotificationText(this.Item, this._number, this._number < 0);
			base.CharacterName = ((this._heroParty.LeaderHero != null) ? this._heroParty.LeaderHero.Name.ToString() : this._heroParty.Name.ToString());
			CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(this._heroParty);
			base.CharacterVisual = new CharacterImageIdentifierVM(SandBoxUIHelper.GetCharacterCode(visualPartyLeader, false));
			base.RelationType = 0;
			base.CreatedTick = createdTick;
			if (this._heroParty.LeaderHero != null)
			{
				base.RelationType = (this._heroParty.LeaderHero.Clan.IsAtWarWith(Hero.MainHero.Clan) ? -1 : 1);
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000EC39 File Offset: 0x0000CE39
		public void AddNewTransaction(int amount)
		{
			this._number += amount;
			if (this._number == 0)
			{
				base.ExecuteRemove();
				return;
			}
			base.Text = SandBoxUIHelper.GetItemSoldNotificationText(this.Item, this._number, this._number < 0);
		}

		// Token: 0x040001BD RID: 445
		private int _number;

		// Token: 0x040001BE RID: 446
		private PartyBase _heroParty;
	}
}

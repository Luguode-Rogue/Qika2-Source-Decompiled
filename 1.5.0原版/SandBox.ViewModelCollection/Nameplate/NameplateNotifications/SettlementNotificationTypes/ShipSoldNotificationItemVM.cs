using System;
using Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace SandBox.ViewModelCollection.Nameplate.NameplateNotifications.SettlementNotificationTypes
{
	// Token: 0x02000028 RID: 40
	public class ShipSoldNotificationItemVM : SettlementNotificationItemBaseVM
	{
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0000F499 File Offset: 0x0000D699
		public Ship Ship { get; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000F4A1 File Offset: 0x0000D6A1
		public PartyBase SettlementParty { get; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600037C RID: 892 RVA: 0x0000F4A9 File Offset: 0x0000D6A9
		public PartyBase HeroParty { get; }

		// Token: 0x0600037D RID: 893 RVA: 0x0000F4B4 File Offset: 0x0000D6B4
		public ShipSoldNotificationItemVM(Action<SettlementNotificationItemBaseVM> onRemove, Ship ship, PartyBase settlementParty, PartyBase heroParty, int amount, int createdTick) : base(onRemove, createdTick)
		{
			this.Ship = ship;
			this.SettlementParty = settlementParty;
			this.HeroParty = heroParty;
			this._amount = amount;
			base.Text = SandBoxUIHelper.GetShipSoldNotificationText(this.Ship, Math.Abs(this._amount), this._amount < 0);
			Hero leaderHero = this.HeroParty.LeaderHero;
			base.CharacterName = (((leaderHero != null) ? leaderHero.Name.ToString() : null) ?? this.HeroParty.Name.ToString());
			CharacterObject visualPartyLeader = PartyBaseHelper.GetVisualPartyLeader(this.HeroParty);
			if (visualPartyLeader != null)
			{
				base.CharacterVisual = new CharacterImageIdentifierVM(SandBoxUIHelper.GetCharacterCode(visualPartyLeader, false));
			}
			else if (this.HeroParty.Owner != null)
			{
				base.CharacterVisual = new CharacterImageIdentifierVM(SandBoxUIHelper.GetCharacterCode(this.HeroParty.Owner.CharacterObject, false));
			}
			base.RelationType = 0;
			base.CreatedTick = createdTick;
			if (this.HeroParty.LeaderHero != null)
			{
				base.RelationType = (this.HeroParty.LeaderHero.Clan.IsAtWarWith(Hero.MainHero.Clan) ? -1 : 1);
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000F5DC File Offset: 0x0000D7DC
		public void AddNewTransaction(int amount)
		{
			this._amount += amount;
			if (this._amount == 0)
			{
				base.ExecuteRemove();
				return;
			}
			base.Text = SandBoxUIHelper.GetShipSoldNotificationText(this.Ship, Math.Abs(this._amount), this._amount < 0);
		}

		// Token: 0x040001C9 RID: 457
		private int _amount;
	}
}

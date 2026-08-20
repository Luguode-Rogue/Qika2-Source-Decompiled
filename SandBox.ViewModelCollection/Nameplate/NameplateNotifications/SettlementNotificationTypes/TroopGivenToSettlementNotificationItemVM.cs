using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;

namespace SandBox.ViewModelCollection.Nameplate.NameplateNotifications.SettlementNotificationTypes
{
	// Token: 0x02000029 RID: 41
	public class TroopGivenToSettlementNotificationItemVM : SettlementNotificationItemBaseVM
	{
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000F62B File Offset: 0x0000D82B
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000F633 File Offset: 0x0000D833
		public Hero GiverHero { get; private set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000F63C File Offset: 0x0000D83C
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0000F644 File Offset: 0x0000D844
		public TroopRoster Troops { get; private set; }

		// Token: 0x06000383 RID: 899 RVA: 0x0000F650 File Offset: 0x0000D850
		public TroopGivenToSettlementNotificationItemVM(Action<SettlementNotificationItemBaseVM> onRemove, Hero giverHero, TroopRoster troops, int createdTick) : base(onRemove, createdTick)
		{
			this.GiverHero = giverHero;
			this.Troops = troops;
			base.Text = SandBoxUIHelper.GetTroopGivenToSettlementNotificationText(this.Troops.TotalManCount);
			base.CharacterName = ((this.GiverHero != null) ? this.GiverHero.Name.ToString() : "null hero");
			base.CharacterVisual = ((this.GiverHero != null) ? new CharacterImageIdentifierVM(SandBoxUIHelper.GetCharacterCode(this.GiverHero.CharacterObject, false)) : new CharacterImageIdentifierVM(null));
			base.RelationType = 0;
			base.CreatedTick = createdTick;
			if (this.GiverHero != null)
			{
				base.RelationType = (this.GiverHero.Clan.IsAtWarWith(Hero.MainHero.Clan) ? -1 : 1);
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000F718 File Offset: 0x0000D918
		public void AddNewAction(TroopRoster newTroops)
		{
			this.Troops.Add(newTroops);
			base.Text = SandBoxUIHelper.GetTroopGivenToSettlementNotificationText(this.Troops.TotalManCount);
		}
	}
}

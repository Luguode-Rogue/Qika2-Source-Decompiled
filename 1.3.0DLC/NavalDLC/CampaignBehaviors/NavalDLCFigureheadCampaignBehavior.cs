using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ObjectSystem;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x0200016B RID: 363
	public class NavalDLCFigureheadCampaignBehavior : CampaignBehaviorBase
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06001816 RID: 6166 RVA: 0x000A4A59 File Offset: 0x000A2C59
		public CampaignTime LastFigureheadLootTime
		{
			get
			{
				return this._lastFigureheadLootTime;
			}
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x000A4A61 File Offset: 0x000A2C61
		public override void SyncData(IDataStore dataStore)
		{
			dataStore.SyncData<CampaignTime>("_lastFigureheadLootTime", ref this._lastFigureheadLootTime);
			dataStore.SyncData<Dictionary<Hero, Figurehead>>("_aiLordSelectedFigureheads", ref this._aiLordSelectedFigureheads);
		}

		// Token: 0x06001818 RID: 6168 RVA: 0x000A4A87 File Offset: 0x000A2C87
		public override void RegisterEvents()
		{
			CampaignEvents.OnShipOwnerChangedEvent.AddNonSerializedListener(this, new Action<Ship, PartyBase, ChangeShipOwnerAction.ShipOwnerChangeDetail>(this.OnShipOwnerChanged));
			CampaignEvents.OnFigureheadUnlockedEvent.AddNonSerializedListener(this, new Action<Figurehead>(this.OnFigureheadUnlocked));
		}

		// Token: 0x06001819 RID: 6169 RVA: 0x000A4AB8 File Offset: 0x000A2CB8
		private void OnFigureheadUnlocked(Figurehead figurehead)
		{
			TextObject textObject = new TextObject("{=jBGi3saG}New figurehead \"{FIGUREHEAD_NAME}\" unlocked!", null);
			textObject.SetTextVariable("FIGUREHEAD_NAME", figurehead.Name);
			MBInformationManager.AddQuickInformation(textObject, 0, null, null, "event:/ui/notification/quest_update");
			InformationManager.DisplayMessage(new InformationMessage(textObject.ToString(), new Color(0f, 1f, 0f, 1f)));
			this._lastFigureheadLootTime = CampaignTime.Now;
		}

		// Token: 0x0600181A RID: 6170 RVA: 0x000A4B23 File Offset: 0x000A2D23
		private MBReadOnlyList<Figurehead> GetAllFigureheads()
		{
			if (this._allFigureheadsCache == null || this._allFigureheadsCache.IsEmpty<Figurehead>())
			{
				this._allFigureheadsCache = MBObjectManager.Instance.GetObjectTypeList<Figurehead>();
			}
			return this._allFigureheadsCache;
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x000A4B50 File Offset: 0x000A2D50
		private void OnShipOwnerChanged(Ship ship, PartyBase oldOwner, ChangeShipOwnerAction.ShipOwnerChangeDetail changeDetail)
		{
			if (ship.CanEquipFigurehead)
			{
				if (ship.Figurehead == null)
				{
					PartyBase owner = ship.Owner;
					if (owner != null && owner.IsMobile && ship.Owner.MobileParty.LeaderHero != null && ship.Owner.MobileParty.ActualClan != Clan.PlayerClan)
					{
						Figurehead figurehead;
						if (this._aiLordSelectedFigureheads.TryGetValue(ship.Owner.MobileParty.LeaderHero, out figurehead))
						{
							ship.ChangeFigurehead(figurehead);
							return;
						}
						List<ValueTuple<Figurehead, float>> list = new List<ValueTuple<Figurehead, float>>();
						foreach (Figurehead figurehead2 in this.GetAllFigureheads())
						{
							if (figurehead2.Culture == ship.Owner.MobileParty.LeaderHero.Culture)
							{
								list.Add(new ValueTuple<Figurehead, float>(figurehead2, 0.2f));
							}
							else
							{
								list.Add(new ValueTuple<Figurehead, float>(figurehead2, 0.1f));
							}
						}
						Figurehead figurehead3 = MBRandom.ChooseWeighted<Figurehead>(list);
						ship.ChangeFigurehead(figurehead3);
						this._aiLordSelectedFigureheads.Add(ship.Owner.MobileParty.LeaderHero, figurehead3);
						return;
					}
				}
				else
				{
					PartyBase owner2 = ship.Owner;
					if (owner2 == null || !owner2.IsSettlement)
					{
						PartyBase owner3 = ship.Owner;
						if (owner3 == null || !owner3.IsMobile || ship.Owner.MobileParty.ActualClan != Clan.PlayerClan)
						{
							return;
						}
						Clan clan;
						if (oldOwner == null)
						{
							clan = null;
						}
						else
						{
							MobileParty mobileParty = oldOwner.MobileParty;
							clan = ((mobileParty != null) ? mobileParty.ActualClan : null);
						}
						if (clan == Clan.PlayerClan)
						{
							return;
						}
					}
					if (changeDetail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByStashing && changeDetail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByUnstashing && changeDetail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByTemporarilyRemovingShipsFromPlayer && changeDetail != ChangeShipOwnerAction.ShipOwnerChangeDetail.ApplyByGivingBackShipsToPlayer)
					{
						ship.ChangeFigurehead(null);
					}
				}
			}
		}

		// Token: 0x04000C4A RID: 3146
		private MBReadOnlyList<Figurehead> _allFigureheadsCache;

		// Token: 0x04000C4B RID: 3147
		private CampaignTime _lastFigureheadLootTime = CampaignTime.Zero;

		// Token: 0x04000C4C RID: 3148
		private Dictionary<Hero, Figurehead> _aiLordSelectedFigureheads = new Dictionary<Hero, Figurehead>();
	}
}

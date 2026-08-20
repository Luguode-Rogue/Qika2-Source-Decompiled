using System;
using System.Collections.Generic;
using Helpers;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Map;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Library;

namespace NavalDLC.CampaignBehaviors
{
	// Token: 0x02000175 RID: 373
	public class NavalStormriderCampaignBehaviour : CampaignBehaviorBase
	{
		// Token: 0x06001889 RID: 6281 RVA: 0x000AB1F0 File Offset: 0x000A93F0
		public override void RegisterEvents()
		{
			CampaignEvents.HourlyTickEvent.AddNonSerializedListener(this, new Action(this.OnHourlyTick));
			CampaignEvents.TickEvent.AddNonSerializedListener(this, new Action<float>(this.TickEvent));
			CampaignEvents.MobilePartyDestroyed.AddNonSerializedListener(this, new Action<MobileParty, PartyBase>(this.OnMobilePartyDestroyed));
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000AB244 File Offset: 0x000A9444
		private void TickEvent(float deltaTime)
		{
			Hero hero = null;
			if ((this._playerLastStormEnterTime == CampaignTime.Never || this._playerLastStormEnterTime.ElapsedDaysUntilNow > 1f) && MobileParty.MainParty.HasPerk(NavalPerks.Shipmaster.Stormrider, out hero, false))
			{
				foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
				{
					if (MobileParty.MainParty.Position.DistanceSquared(storm.CurrentPosition) <= storm.EffectRadius * storm.EffectRadius)
					{
						this._playerLastStormEnterTime = CampaignTime.Now;
						int amount = MathF.Round(NavalPerks.Shipmaster.Stormrider.PrimaryBonus);
						NavalStormriderCampaignBehaviour.AddXpToTroops(MobileParty.MainParty, amount);
					}
				}
			}
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000AB328 File Offset: 0x000A9528
		private void OnHourlyTick()
		{
			foreach (Storm storm in NavalDLCManager.Instance.StormManager.SpawnedStorms)
			{
				LocatableSearchData<MobileParty> locatableSearchData = MobileParty.StartFindingLocatablesAroundPosition(storm.CurrentPosition, storm.EffectRadius);
				MobileParty mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
				while (mobileParty != null)
				{
					if (mobileParty == MobileParty.MainParty)
					{
						mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
					}
					else
					{
						if (mobileParty.IsCurrentlyAtSea && mobileParty.MapEvent == null && (!this._partiesEnteredStorm.ContainsKey(mobileParty) || this._partiesEnteredStorm[mobileParty].ElapsedDaysUntilNow > 1f))
						{
							this.OnPartyEnteredStorm(mobileParty);
						}
						mobileParty = MobileParty.FindNextLocatable(ref locatableSearchData);
					}
				}
			}
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000AB400 File Offset: 0x000A9600
		private void OnPartyEnteredStorm(MobileParty party)
		{
			Hero hero = null;
			if (party.HasPerk(NavalPerks.Shipmaster.Stormrider, out hero, false))
			{
				this._partiesEnteredStorm[party] = CampaignTime.Now;
				int amount = MathF.Round(NavalPerks.Shipmaster.Stormrider.PrimaryBonus);
				NavalStormriderCampaignBehaviour.AddXpToTroops(party, amount);
			}
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x000AB448 File Offset: 0x000A9648
		private static void AddXpToTroops(MobileParty party, int amount)
		{
			TroopRoster memberRoster = party.MemberRoster;
			for (int i = 0; i < memberRoster.Count; i++)
			{
				TroopRosterElement elementCopyAtIndex = memberRoster.GetElementCopyAtIndex(i);
				int val;
				if (!elementCopyAtIndex.Character.IsHero && MobilePartyHelper.CanTroopGainXp(party.Party, elementCopyAtIndex.Character, out val))
				{
					int xpAmount = Math.Min(val, amount);
					memberRoster.AddXpToTroopAtIndex(i, xpAmount);
				}
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x000AB4A9 File Offset: 0x000A96A9
		private void OnMobilePartyDestroyed(MobileParty mobileParty, PartyBase party)
		{
			this._partiesEnteredStorm.Remove(mobileParty);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x000AB4B8 File Offset: 0x000A96B8
		private void DoCleanUp()
		{
			List<MobileParty> list = new List<MobileParty>();
			foreach (KeyValuePair<MobileParty, CampaignTime> keyValuePair in this._partiesEnteredStorm)
			{
				if (keyValuePair.Value.ElapsedDaysUntilNow > 1f)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (MobileParty key in list)
			{
				this._partiesEnteredStorm.Remove(key);
			}
		}

		// Token: 0x06001890 RID: 6288 RVA: 0x000AB574 File Offset: 0x000A9774
		public override void SyncData(IDataStore dataStore)
		{
			this.DoCleanUp();
			dataStore.SyncData<Dictionary<MobileParty, CampaignTime>>("_partiesEnteredStorm", ref this._partiesEnteredStorm);
			dataStore.SyncData<CampaignTime>("_playerLastStormEnterTime", ref this._playerLastStormEnterTime);
		}

		// Token: 0x04000C6C RID: 3180
		private Dictionary<MobileParty, CampaignTime> _partiesEnteredStorm = new Dictionary<MobileParty, CampaignTime>();

		// Token: 0x04000C6D RID: 3181
		private CampaignTime _playerLastStormEnterTime = CampaignTime.Never;
	}
}

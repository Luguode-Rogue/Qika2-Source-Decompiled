using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using TaleWorlds.CampaignSystem.BattleWreckages;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Load;

namespace TaleWorlds.CampaignSystem
{
	// Token: 0x02000060 RID: 96
	public class CampaignObjectManager
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0002887B File Offset: 0x00026A7B
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x00028883 File Offset: 0x00026A83
		[SaveableProperty(80)]
		public MBReadOnlyList<Settlement> Settlements { get; private set; }

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0002888C File Offset: 0x00026A8C
		public MBReadOnlyList<BattleWreckage> Wreckages
		{
			get
			{
				return this._wreckages;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00028894 File Offset: 0x00026A94
		public MBReadOnlyList<MobileParty> MobileParties
		{
			get
			{
				return this._mobileParties;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0002889C File Offset: 0x00026A9C
		public MBReadOnlyList<MobileParty> CaravanParties
		{
			get
			{
				return this._caravanParties;
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x000288A4 File Offset: 0x00026AA4
		public MBReadOnlyList<MobileParty> PatrolParties
		{
			get
			{
				return this._patrolParties;
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x000288AC File Offset: 0x00026AAC
		public MBReadOnlyList<MobileParty> MilitiaParties
		{
			get
			{
				return this._militiaParties;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x000288B4 File Offset: 0x00026AB4
		public MBReadOnlyList<MobileParty> GarrisonParties
		{
			get
			{
				return this._garrisonParties;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x000288BC File Offset: 0x00026ABC
		public MBReadOnlyList<MobileParty> BanditParties
		{
			get
			{
				return this._banditParties;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x000288C4 File Offset: 0x00026AC4
		public MBReadOnlyList<MobileParty> VillagerParties
		{
			get
			{
				return this._villagerParties;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x000288CC File Offset: 0x00026ACC
		public MBReadOnlyList<MobileParty> LordParties
		{
			get
			{
				return this._lordParties;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x000288D4 File Offset: 0x00026AD4
		public MBReadOnlyList<MobileParty> CustomParties
		{
			get
			{
				return this._customParties;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x000288DC File Offset: 0x00026ADC
		public MBReadOnlyList<MobileParty> PartiesWithoutPartyComponent
		{
			get
			{
				return this._partiesWithoutPartyComponent;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x000288E4 File Offset: 0x00026AE4
		public MBReadOnlyList<Hero> AliveHeroes
		{
			get
			{
				return this._aliveHeroes;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x000288EC File Offset: 0x00026AEC
		public MBReadOnlyList<Hero> DeadOrDisabledHeroes
		{
			get
			{
				return this._deadOrDisabledHeroes;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x000288F4 File Offset: 0x00026AF4
		public MBReadOnlyList<Clan> Clans
		{
			get
			{
				return this._clans;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x000288FC File Offset: 0x00026AFC
		public MBReadOnlyList<Kingdom> Kingdoms
		{
			get
			{
				return this._kingdoms;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00028904 File Offset: 0x00026B04
		public MBReadOnlyList<IFaction> Factions
		{
			get
			{
				return this._factions;
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002890C File Offset: 0x00026B0C
		public CampaignObjectManager()
		{
			this._objects = new CampaignObjectManager.ICampaignObjectType[6];
			this._mobileParties = new MBList<MobileParty>();
			this._caravanParties = new MBList<MobileParty>();
			this._patrolParties = new MBList<MobileParty>();
			this._militiaParties = new MBList<MobileParty>();
			this._garrisonParties = new MBList<MobileParty>();
			this._customParties = new MBList<MobileParty>();
			this._banditParties = new MBList<MobileParty>();
			this._villagerParties = new MBList<MobileParty>();
			this._lordParties = new MBList<MobileParty>();
			this._partiesWithoutPartyComponent = new MBList<MobileParty>();
			this._deadOrDisabledHeroes = new MBList<Hero>();
			this._aliveHeroes = new MBList<Hero>();
			this._clans = new MBList<Clan>();
			this._kingdoms = new MBList<Kingdom>();
			this._factions = new MBList<IFaction>();
			this._wreckages = new MBList<BattleWreckage>();
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x000289DC File Offset: 0x00026BDC
		private void InitializeManagerObjectLists()
		{
			this._objects[4] = new CampaignObjectManager.CampaignObjectType<MobileParty>(this._mobileParties);
			this._objects[0] = new CampaignObjectManager.CampaignObjectType<Hero>(this._deadOrDisabledHeroes);
			this._objects[1] = new CampaignObjectManager.CampaignObjectType<Hero>(this._aliveHeroes);
			this._objects[2] = new CampaignObjectManager.CampaignObjectType<Clan>(this._clans);
			this._objects[3] = new CampaignObjectManager.CampaignObjectType<Kingdom>(this._kingdoms);
			this._objects[5] = new CampaignObjectManager.CampaignObjectType<BattleWreckage>(this._wreckages);
			this._objectTypesAndNextIds = new Dictionary<Type, uint>();
			foreach (CampaignObjectManager.ICampaignObjectType campaignObjectType in this._objects)
			{
				uint maxObjectSubId = campaignObjectType.GetMaxObjectSubId();
				uint num;
				if (this._objectTypesAndNextIds.TryGetValue(campaignObjectType.ObjectClass, out num))
				{
					if (num <= maxObjectSubId)
					{
						this._objectTypesAndNextIds[campaignObjectType.ObjectClass] = maxObjectSubId + 1U;
					}
				}
				else
				{
					this._objectTypesAndNextIds.Add(campaignObjectType.ObjectClass, maxObjectSubId + 1U);
				}
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00028ACC File Offset: 0x00026CCC
		[LoadInitializationCallback]
		private void OnLoad(MetaData metaData, ObjectLoadData objectLoadData)
		{
			this._objects = new CampaignObjectManager.ICampaignObjectType[6];
			this._factions = new MBList<IFaction>();
			this._caravanParties = new MBList<MobileParty>();
			this._patrolParties = new MBList<MobileParty>();
			this._militiaParties = new MBList<MobileParty>();
			this._garrisonParties = new MBList<MobileParty>();
			this._customParties = new MBList<MobileParty>();
			this._banditParties = new MBList<MobileParty>();
			this._villagerParties = new MBList<MobileParty>();
			this._lordParties = new MBList<MobileParty>();
			this._partiesWithoutPartyComponent = new MBList<MobileParty>();
			if (MBSaveLoad.IsUpdatingGameVersion && MBSaveLoad.LastLoadedGameVersion < ApplicationVersion.FromString("v1.5.0.113738", 0) && this._wreckages == null)
			{
				this._wreckages = new MBList<BattleWreckage>();
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00028B84 File Offset: 0x00026D84
		internal void PreAfterLoad()
		{
			CampaignObjectManager.ICampaignObjectType[] objects = this._objects;
			for (int i = 0; i < objects.Length; i++)
			{
				objects[i].PreAfterLoad();
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00028BB0 File Offset: 0x00026DB0
		internal void AfterLoad()
		{
			CampaignObjectManager.ICampaignObjectType[] objects = this._objects;
			for (int i = 0; i < objects.Length; i++)
			{
				objects[i].AfterLoad();
			}
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00028BDC File Offset: 0x00026DDC
		internal void InitializeOnLoad()
		{
			this.Settlements = MBObjectManager.Instance.GetObjectTypeList<Settlement>();
			foreach (Clan item in this._clans)
			{
				if (!this._factions.Contains(item))
				{
					this._factions.Add(item);
				}
			}
			foreach (Kingdom item2 in this._kingdoms)
			{
				if (!this._factions.Contains(item2))
				{
					this._factions.Add(item2);
				}
			}
			foreach (MobileParty mobileParty in this._mobileParties)
			{
				mobileParty.UpdatePartyComponentFlags();
				this.AddPartyToAppropriateList(mobileParty);
			}
			this.InitializeManagerObjectLists();
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00028CFC File Offset: 0x00026EFC
		internal void InitializeOnNewGame()
		{
			List<Hero> objectTypeList = MBObjectManager.Instance.GetObjectTypeList<Hero>();
			MBReadOnlyList<MobileParty> objectTypeList2 = MBObjectManager.Instance.GetObjectTypeList<MobileParty>();
			MBReadOnlyList<Clan> objectTypeList3 = MBObjectManager.Instance.GetObjectTypeList<Clan>();
			MBReadOnlyList<Kingdom> objectTypeList4 = MBObjectManager.Instance.GetObjectTypeList<Kingdom>();
			this.Settlements = MBObjectManager.Instance.GetObjectTypeList<Settlement>();
			foreach (Hero hero in objectTypeList)
			{
				if (hero.HeroState == Hero.CharacterStates.Dead || hero.HeroState == Hero.CharacterStates.Disabled)
				{
					if (!this._deadOrDisabledHeroes.Contains(hero))
					{
						this._deadOrDisabledHeroes.Add(hero);
					}
				}
				else if (!this._aliveHeroes.Contains(hero))
				{
					this._aliveHeroes.Add(hero);
				}
			}
			foreach (Clan item in objectTypeList3)
			{
				if (!this._clans.Contains(item))
				{
					this._clans.Add(item);
				}
				if (!this._factions.Contains(item))
				{
					this._factions.Add(item);
				}
			}
			foreach (Kingdom item2 in objectTypeList4)
			{
				if (!this._kingdoms.Contains(item2))
				{
					this._kingdoms.Add(item2);
				}
				if (!this._factions.Contains(item2))
				{
					this._factions.Add(item2);
				}
			}
			foreach (MobileParty mobileParty in objectTypeList2)
			{
				this._mobileParties.Add(mobileParty);
				this.AddPartyToAppropriateList(mobileParty);
			}
			this.InitializeManagerObjectLists();
			this.InitializeCachedData();
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00028F08 File Offset: 0x00027108
		private void InitializeCachedData()
		{
			foreach (Settlement settlement in Settlement.All)
			{
				if (settlement.IsVillage)
				{
					settlement.OwnerClan.OnBoundVillageAdded(settlement.Village);
				}
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00028F6C File Offset: 0x0002716C
		internal void AddMobileParty(MobileParty party)
		{
			party.Id = new MBGUID(14U, Campaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<MobileParty>());
			this._mobileParties.Add(party);
			this.OnItemAdded<MobileParty>(CampaignObjectManager.CampaignObjects.MobileParty, party);
			this.AddPartyToAppropriateList(party);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00028FA5 File Offset: 0x000271A5
		internal void RemoveMobileParty(MobileParty party)
		{
			this._mobileParties.Remove(party);
			this.OnItemRemoved<MobileParty>(CampaignObjectManager.CampaignObjects.MobileParty, party);
			this.RemovePartyFromAppropriateList(party);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00028FC3 File Offset: 0x000271C3
		internal void BeforePartyComponentChanged(MobileParty party)
		{
			this.RemovePartyFromAppropriateList(party);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00028FCC File Offset: 0x000271CC
		internal void AfterPartyComponentChanged(MobileParty party)
		{
			this.AddPartyToAppropriateList(party);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00028FD5 File Offset: 0x000271D5
		internal void AddHero(Hero hero)
		{
			hero.Id = new MBGUID(32U, Campaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<Hero>());
			this.OnHeroAdded(hero);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00028FFA File Offset: 0x000271FA
		internal void UnregisterDeadHero(Hero hero)
		{
			this._deadOrDisabledHeroes.Remove(hero);
			this.OnItemRemoved<Hero>(CampaignObjectManager.CampaignObjects.DeadOrDisabledHeroes, hero);
			CampaignEventDispatcher.Instance.OnHeroUnregistered(hero);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002901C File Offset: 0x0002721C
		private void OnHeroAdded(Hero hero)
		{
			if (hero.HeroState == Hero.CharacterStates.Dead || hero.HeroState == Hero.CharacterStates.Disabled)
			{
				this._deadOrDisabledHeroes.Add(hero);
				this.OnItemAdded<Hero>(CampaignObjectManager.CampaignObjects.DeadOrDisabledHeroes, hero);
				return;
			}
			this._aliveHeroes.Add(hero);
			this.OnItemAdded<Hero>(CampaignObjectManager.CampaignObjects.AliveHeroes, hero);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002905C File Offset: 0x0002725C
		internal void HeroStateChanged(Hero hero, Hero.CharacterStates oldState)
		{
			bool flag = oldState == Hero.CharacterStates.Dead || oldState == Hero.CharacterStates.Disabled;
			bool flag2 = hero.HeroState == Hero.CharacterStates.Dead || hero.HeroState == Hero.CharacterStates.Disabled;
			if (flag != flag2)
			{
				if (flag2)
				{
					if (this._aliveHeroes.Contains(hero))
					{
						this._aliveHeroes.Remove(hero);
					}
				}
				else if (this._deadOrDisabledHeroes.Contains(hero))
				{
					this._deadOrDisabledHeroes.Remove(hero);
				}
				this.OnHeroAdded(hero);
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000290CF File Offset: 0x000272CF
		internal void AddWreckage(BattleWreckage battleWreckage)
		{
			battleWreckage.Id = new MBGUID(33U, Campaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<BattleWreckage>());
			this._wreckages.Add(battleWreckage);
			this.OnItemAdded<BattleWreckage>(CampaignObjectManager.CampaignObjects.Wreckage, battleWreckage);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00029101 File Offset: 0x00027301
		internal void RemoveWreckage(BattleWreckage battleWreckage)
		{
			this._wreckages.Remove(battleWreckage);
			this.OnItemRemoved<BattleWreckage>(CampaignObjectManager.CampaignObjects.Wreckage, battleWreckage);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00029118 File Offset: 0x00027318
		internal void AddClan(Clan clan)
		{
			clan.Id = new MBGUID(18U, Campaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<Clan>());
			this._clans.Add(clan);
			this.OnItemAdded<Clan>(CampaignObjectManager.CampaignObjects.Clans, clan);
			this._factions.Add(clan);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00029156 File Offset: 0x00027356
		internal void RemoveClan(Clan clan)
		{
			if (this._clans.Contains(clan))
			{
				this._clans.Remove(clan);
				this.OnItemRemoved<Clan>(CampaignObjectManager.CampaignObjects.Clans, clan);
			}
			if (this._factions.Contains(clan))
			{
				this._factions.Remove(clan);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00029196 File Offset: 0x00027396
		internal void AddKingdom(Kingdom kingdom)
		{
			kingdom.Id = new MBGUID(20U, Campaign.Current.CampaignObjectManager.GetNextUniqueObjectIdOfType<Kingdom>());
			this._kingdoms.Add(kingdom);
			this.OnItemAdded<Kingdom>(CampaignObjectManager.CampaignObjects.Kingdoms, kingdom);
			this._factions.Add(kingdom);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x000291D4 File Offset: 0x000273D4
		private void AddPartyToAppropriateList(MobileParty party)
		{
			if (party.IsBandit)
			{
				this._banditParties.Add(party);
				return;
			}
			if (party.IsCaravan)
			{
				this._caravanParties.Add(party);
				return;
			}
			if (party.IsPatrolParty)
			{
				this._patrolParties.Add(party);
				return;
			}
			if (party.IsLordParty)
			{
				this._lordParties.Add(party);
				return;
			}
			if (party.IsMilitia)
			{
				this._militiaParties.Add(party);
				return;
			}
			if (party.IsVillager)
			{
				this._villagerParties.Add(party);
				return;
			}
			if (party.IsCustomParty)
			{
				this._customParties.Add(party);
				return;
			}
			if (party.IsGarrison)
			{
				this._garrisonParties.Add(party);
				return;
			}
			this._partiesWithoutPartyComponent.Add(party);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00029298 File Offset: 0x00027498
		private void RemovePartyFromAppropriateList(MobileParty party)
		{
			if (party.IsBandit)
			{
				this._banditParties.Remove(party);
				return;
			}
			if (party.IsCaravan)
			{
				this._caravanParties.Remove(party);
				return;
			}
			if (party.IsPatrolParty)
			{
				this._patrolParties.Remove(party);
				return;
			}
			if (party.IsLordParty)
			{
				this._lordParties.Remove(party);
				return;
			}
			if (party.IsMilitia)
			{
				this._militiaParties.Remove(party);
				return;
			}
			if (party.IsVillager)
			{
				this._villagerParties.Remove(party);
				return;
			}
			if (party.IsCustomParty)
			{
				this._customParties.Remove(party);
				return;
			}
			if (party.IsGarrison)
			{
				this._garrisonParties.Remove(party);
				return;
			}
			this._partiesWithoutPartyComponent.Remove(party);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x00029364 File Offset: 0x00027564
		private void OnItemAdded<T>(CampaignObjectManager.CampaignObjects targetList, T obj) where T : MBObjectBase
		{
			CampaignObjectManager.CampaignObjectType<T> campaignObjectType = (CampaignObjectManager.CampaignObjectType<T>)this._objects[(int)targetList];
			if (campaignObjectType != null)
			{
				campaignObjectType.OnItemAdded(obj);
			}
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x0002938C File Offset: 0x0002758C
		private void OnItemRemoved<T>(CampaignObjectManager.CampaignObjects targetList, T obj) where T : MBObjectBase
		{
			CampaignObjectManager.CampaignObjectType<T> campaignObjectType = (CampaignObjectManager.CampaignObjectType<T>)this._objects[(int)targetList];
			if (campaignObjectType != null)
			{
				campaignObjectType.UnregisterItem(obj);
			}
		}

		// Token: 0x06000975 RID: 2421 RVA: 0x000293B4 File Offset: 0x000275B4
		public T FindFirst<T>(Predicate<T> predicate) where T : MBObjectBase
		{
			foreach (CampaignObjectManager.ICampaignObjectType campaignObjectType in this._objects)
			{
				if (typeof(T) == campaignObjectType.ObjectClass)
				{
					T t = ((CampaignObjectManager.CampaignObjectType<T>)campaignObjectType).FindFirst(predicate);
					if (t != null)
					{
						return t;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06000976 RID: 2422 RVA: 0x00029414 File Offset: 0x00027614
		public MBReadOnlyList<T> FindAll<T>(Predicate<T> predicate) where T : MBObjectBase
		{
			MBList<T> mblist = new MBList<T>();
			foreach (CampaignObjectManager.ICampaignObjectType campaignObjectType in this._objects)
			{
				if (typeof(T) == campaignObjectType.ObjectClass)
				{
					MBReadOnlyList<T> mbreadOnlyList = ((CampaignObjectManager.CampaignObjectType<T>)campaignObjectType).FindAll(predicate);
					if (mbreadOnlyList != null)
					{
						mblist.AddRange(mbreadOnlyList);
					}
				}
			}
			return mblist;
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00029474 File Offset: 0x00027674
		private uint GetNextUniqueObjectIdOfType<T>() where T : MBObjectBase
		{
			uint num;
			if (this._objectTypesAndNextIds.TryGetValue(typeof(T), out num))
			{
				this._objectTypesAndNextIds[typeof(T)] = num + 1U;
			}
			return num;
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x000294B4 File Offset: 0x000276B4
		public T Find<T>(string id) where T : MBObjectBase
		{
			foreach (CampaignObjectManager.ICampaignObjectType campaignObjectType in this._objects)
			{
				if (campaignObjectType != null && typeof(T) == campaignObjectType.ObjectClass)
				{
					T t = ((CampaignObjectManager.CampaignObjectType<T>)campaignObjectType).Find(id);
					if (t != null)
					{
						return t;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00029518 File Offset: 0x00027718
		public string FindNextUniqueStringId<T>(string id) where T : MBObjectBase
		{
			List<CampaignObjectManager.CampaignObjectType<T>> list = new List<CampaignObjectManager.CampaignObjectType<T>>();
			foreach (CampaignObjectManager.ICampaignObjectType campaignObjectType in this._objects)
			{
				if (campaignObjectType != null && typeof(T) == campaignObjectType.ObjectClass)
				{
					list.Add(campaignObjectType as CampaignObjectManager.CampaignObjectType<T>);
				}
			}
			return CampaignObjectManager.CampaignObjectType<T>.FindNextUniqueStringId(list, id);
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x00029571 File Offset: 0x00027771
		internal static void AutoGeneratedStaticCollectObjectsCampaignObjectManager(object o, List<object> collectedObjects)
		{
			((CampaignObjectManager)o).AutoGeneratedInstanceCollectObjects(collectedObjects);
		}

		// Token: 0x0600097B RID: 2427 RVA: 0x00029580 File Offset: 0x00027780
		protected virtual void AutoGeneratedInstanceCollectObjects(List<object> collectedObjects)
		{
			collectedObjects.Add(this._deadOrDisabledHeroes);
			collectedObjects.Add(this._aliveHeroes);
			collectedObjects.Add(this._clans);
			collectedObjects.Add(this._kingdoms);
			collectedObjects.Add(this._mobileParties);
			collectedObjects.Add(this._wreckages);
			collectedObjects.Add(this.Settlements);
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x000295E1 File Offset: 0x000277E1
		internal static object AutoGeneratedGetMemberValueSettlements(object o)
		{
			return ((CampaignObjectManager)o).Settlements;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x000295EE File Offset: 0x000277EE
		internal static object AutoGeneratedGetMemberValue_deadOrDisabledHeroes(object o)
		{
			return ((CampaignObjectManager)o)._deadOrDisabledHeroes;
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x000295FB File Offset: 0x000277FB
		internal static object AutoGeneratedGetMemberValue_aliveHeroes(object o)
		{
			return ((CampaignObjectManager)o)._aliveHeroes;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00029608 File Offset: 0x00027808
		internal static object AutoGeneratedGetMemberValue_clans(object o)
		{
			return ((CampaignObjectManager)o)._clans;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x00029615 File Offset: 0x00027815
		internal static object AutoGeneratedGetMemberValue_kingdoms(object o)
		{
			return ((CampaignObjectManager)o)._kingdoms;
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x00029622 File Offset: 0x00027822
		internal static object AutoGeneratedGetMemberValue_mobileParties(object o)
		{
			return ((CampaignObjectManager)o)._mobileParties;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0002962F File Offset: 0x0002782F
		internal static object AutoGeneratedGetMemberValue_wreckages(object o)
		{
			return ((CampaignObjectManager)o)._wreckages;
		}

		// Token: 0x040002D5 RID: 725
		internal const uint HeroObjectManagerTypeID = 32U;

		// Token: 0x040002D6 RID: 726
		internal const uint MobilePartyObjectManagerTypeID = 14U;

		// Token: 0x040002D7 RID: 727
		internal const uint ClanObjectManagerTypeID = 18U;

		// Token: 0x040002D8 RID: 728
		internal const uint KingdomObjectManagerTypeID = 20U;

		// Token: 0x040002D9 RID: 729
		internal const uint WreckageObjectManagerTypeID = 33U;

		// Token: 0x040002DA RID: 730
		private CampaignObjectManager.ICampaignObjectType[] _objects;

		// Token: 0x040002DB RID: 731
		private Dictionary<Type, uint> _objectTypesAndNextIds;

		// Token: 0x040002DC RID: 732
		[SaveableField(20)]
		private readonly MBList<Hero> _deadOrDisabledHeroes;

		// Token: 0x040002DD RID: 733
		[SaveableField(30)]
		private readonly MBList<Hero> _aliveHeroes;

		// Token: 0x040002DE RID: 734
		[SaveableField(40)]
		private readonly MBList<Clan> _clans;

		// Token: 0x040002DF RID: 735
		[SaveableField(50)]
		private readonly MBList<Kingdom> _kingdoms;

		// Token: 0x040002E0 RID: 736
		private MBList<IFaction> _factions;

		// Token: 0x040002E1 RID: 737
		[SaveableField(71)]
		private MBList<MobileParty> _mobileParties;

		// Token: 0x040002E2 RID: 738
		private MBList<MobileParty> _caravanParties;

		// Token: 0x040002E3 RID: 739
		private MBList<MobileParty> _patrolParties;

		// Token: 0x040002E4 RID: 740
		private MBList<MobileParty> _militiaParties;

		// Token: 0x040002E5 RID: 741
		private MBList<MobileParty> _garrisonParties;

		// Token: 0x040002E6 RID: 742
		private MBList<MobileParty> _banditParties;

		// Token: 0x040002E7 RID: 743
		private MBList<MobileParty> _villagerParties;

		// Token: 0x040002E8 RID: 744
		private MBList<MobileParty> _customParties;

		// Token: 0x040002E9 RID: 745
		private MBList<MobileParty> _lordParties;

		// Token: 0x040002EA RID: 746
		private MBList<MobileParty> _partiesWithoutPartyComponent;

		// Token: 0x040002EC RID: 748
		[SaveableField(81)]
		private MBList<BattleWreckage> _wreckages;

		// Token: 0x02000540 RID: 1344
		private interface ICampaignObjectType : IEnumerable
		{
			// Token: 0x17000F47 RID: 3911
			// (get) Token: 0x06004F4E RID: 20302
			Type ObjectClass { get; }

			// Token: 0x06004F4F RID: 20303
			void PreAfterLoad();

			// Token: 0x06004F50 RID: 20304
			void AfterLoad();

			// Token: 0x06004F51 RID: 20305
			uint GetMaxObjectSubId();
		}

		// Token: 0x02000541 RID: 1345
		private class CampaignObjectType<T> : CampaignObjectManager.ICampaignObjectType, IEnumerable, IEnumerable<!0> where T : MBObjectBase
		{
			// Token: 0x17000F48 RID: 3912
			// (get) Token: 0x06004F52 RID: 20306 RVA: 0x0018C4EE File Offset: 0x0018A6EE
			// (set) Token: 0x06004F53 RID: 20307 RVA: 0x0018C4F6 File Offset: 0x0018A6F6
			public uint MaxCreatedPostfixIndex { get; private set; }

			// Token: 0x06004F54 RID: 20308 RVA: 0x0018C500 File Offset: 0x0018A700
			public CampaignObjectType(IEnumerable<T> registeredObjects)
			{
				this._registeredObjects = registeredObjects;
				foreach (!0 ! in this._registeredObjects)
				{
					ValueTuple<string, uint> idParts = CampaignObjectManager.CampaignObjectType<T>.GetIdParts(!.StringId);
					if (idParts.Item2 > this.MaxCreatedPostfixIndex)
					{
						this.MaxCreatedPostfixIndex = idParts.Item2;
					}
				}
			}

			// Token: 0x17000F49 RID: 3913
			// (get) Token: 0x06004F55 RID: 20309 RVA: 0x0018C57C File Offset: 0x0018A77C
			Type CampaignObjectManager.ICampaignObjectType.ObjectClass
			{
				get
				{
					return typeof(T);
				}
			}

			// Token: 0x06004F56 RID: 20310 RVA: 0x0018C588 File Offset: 0x0018A788
			public void PreAfterLoad()
			{
				foreach (T t in this._registeredObjects.ToList<T>())
				{
					t.PreAfterLoadInternal();
				}
			}

			// Token: 0x06004F57 RID: 20311 RVA: 0x0018C5E4 File Offset: 0x0018A7E4
			public void AfterLoad()
			{
				foreach (T t in this._registeredObjects.ToList<T>())
				{
					t.IsReady = true;
					t.AfterLoadInternal();
				}
			}

			// Token: 0x06004F58 RID: 20312 RVA: 0x0018C64C File Offset: 0x0018A84C
			IEnumerator<T> IEnumerable<!0>.GetEnumerator()
			{
				return this._registeredObjects.GetEnumerator();
			}

			// Token: 0x06004F59 RID: 20313 RVA: 0x0018C659 File Offset: 0x0018A859
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this._registeredObjects.GetEnumerator();
			}

			// Token: 0x06004F5A RID: 20314 RVA: 0x0018C668 File Offset: 0x0018A868
			public uint GetMaxObjectSubId()
			{
				uint num = 0U;
				foreach (T t in this._registeredObjects)
				{
					if (t.Id.SubId > num)
					{
						num = t.Id.SubId;
					}
				}
				return num;
			}

			// Token: 0x06004F5B RID: 20315 RVA: 0x0018C6DC File Offset: 0x0018A8DC
			public void OnItemAdded(T item)
			{
				ValueTuple<string, uint> idParts = CampaignObjectManager.CampaignObjectType<T>.GetIdParts(item.StringId);
				if (idParts.Item2 > this.MaxCreatedPostfixIndex)
				{
					this.MaxCreatedPostfixIndex = idParts.Item2;
				}
				this.RegisterItem(item);
			}

			// Token: 0x06004F5C RID: 20316 RVA: 0x0018C71B File Offset: 0x0018A91B
			private void RegisterItem(T item)
			{
				item.IsReady = true;
			}

			// Token: 0x06004F5D RID: 20317 RVA: 0x0018C729 File Offset: 0x0018A929
			public void UnregisterItem(T item)
			{
				item.IsReady = false;
			}

			// Token: 0x06004F5E RID: 20318 RVA: 0x0018C738 File Offset: 0x0018A938
			public T Find(string id)
			{
				foreach (T t in this._registeredObjects)
				{
					if (t.StringId == id)
					{
						return t;
					}
				}
				return default(T);
			}

			// Token: 0x06004F5F RID: 20319 RVA: 0x0018C7A0 File Offset: 0x0018A9A0
			public T FindFirst(Predicate<T> predicate)
			{
				foreach (T t in this._registeredObjects)
				{
					if (predicate(t))
					{
						return t;
					}
				}
				return default(T);
			}

			// Token: 0x06004F60 RID: 20320 RVA: 0x0018C800 File Offset: 0x0018AA00
			public MBReadOnlyList<T> FindAll(Predicate<T> predicate)
			{
				MBList<T> mblist = new MBList<T>();
				foreach (T t in this._registeredObjects)
				{
					if (predicate == null || predicate(t))
					{
						mblist.Add(t);
					}
				}
				return mblist;
			}

			// Token: 0x06004F61 RID: 20321 RVA: 0x0018C860 File Offset: 0x0018AA60
			public static string FindNextUniqueStringId(List<CampaignObjectManager.CampaignObjectType<T>> lists, string id)
			{
				if (!CampaignObjectManager.CampaignObjectType<T>.Exist(lists, id))
				{
					return id;
				}
				ValueTuple<string, uint> idParts = CampaignObjectManager.CampaignObjectType<T>.GetIdParts(id);
				string item = idParts.Item1;
				uint num = idParts.Item2;
				num = MathF.Max(num, lists.Max((CampaignObjectManager.CampaignObjectType<T> x) => x.MaxCreatedPostfixIndex));
				num += 1U;
				return item + num;
			}

			// Token: 0x06004F62 RID: 20322 RVA: 0x0018C8C8 File Offset: 0x0018AAC8
			[return: TupleElementNames(new string[]
			{
				"str",
				"number"
			})]
			private static ValueTuple<string, uint> GetIdParts(string stringId)
			{
				int num = stringId.Length - 1;
				while (num > 0 && char.IsDigit(stringId[num]))
				{
					num--;
				}
				string item = stringId.Substring(0, num + 1);
				uint item2 = 0U;
				if (num < stringId.Length - 1)
				{
					uint.TryParse(stringId.Substring(num + 1, stringId.Length - num - 1), out item2);
				}
				return new ValueTuple<string, uint>(item, item2);
			}

			// Token: 0x06004F63 RID: 20323 RVA: 0x0018C930 File Offset: 0x0018AB30
			private static bool Exist(List<CampaignObjectManager.CampaignObjectType<T>> lists, string id)
			{
				using (List<CampaignObjectManager.CampaignObjectType<T>>.Enumerator enumerator = lists.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.Find(id) != null)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x040016FD RID: 5885
			private readonly IEnumerable<T> _registeredObjects;
		}

		// Token: 0x02000542 RID: 1346
		private enum CampaignObjects
		{
			// Token: 0x04001700 RID: 5888
			DeadOrDisabledHeroes,
			// Token: 0x04001701 RID: 5889
			AliveHeroes,
			// Token: 0x04001702 RID: 5890
			Clans,
			// Token: 0x04001703 RID: 5891
			Kingdoms,
			// Token: 0x04001704 RID: 5892
			MobileParty,
			// Token: 0x04001705 RID: 5893
			Wreckage,
			// Token: 0x04001706 RID: 5894
			ObjectCount
		}
	}
}

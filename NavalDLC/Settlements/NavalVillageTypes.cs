using System;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace NavalDLC.Settlements
{
	// Token: 0x0200007D RID: 125
	public class NavalVillageTypes
	{
		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0003F38F File Offset: 0x0003D58F
		private static NavalVillageTypes Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalVillageTypes;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x0003F39B File Offset: 0x0003D59B
		public static VillageType WalrusHunter
		{
			get
			{
				return NavalVillageTypes.Instance.VillageTypeWalrusHunter;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0003F3A7 File Offset: 0x0003D5A7
		public static VillageType Whaler
		{
			get
			{
				return NavalVillageTypes.Instance.VillageTypeWhaler;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x0003F3B3 File Offset: 0x0003D5B3
		// (set) Token: 0x060008FE RID: 2302 RVA: 0x0003F3BB File Offset: 0x0003D5BB
		internal VillageType VillageTypeWalrusHunter { get; private set; }

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0003F3C4 File Offset: 0x0003D5C4
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x0003F3CC File Offset: 0x0003D5CC
		internal VillageType VillageTypeWhaler { get; private set; }

		// Token: 0x06000901 RID: 2305 RVA: 0x0003F3D5 File Offset: 0x0003D5D5
		public NavalVillageTypes()
		{
			this.RegisterAll();
			this.InitializeAll();
			this.AddProductions();
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0003F3EF File Offset: 0x0003D5EF
		private VillageType Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<VillageType>(new VillageType(stringId));
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0003F406 File Offset: 0x0003D606
		private void RegisterAll()
		{
			this.VillageTypeWalrusHunter = this.Create("walrus_hunter");
			this.VillageTypeWhaler = this.Create("whaler");
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0003F42A File Offset: 0x0003D62A
		private ItemObject GetItemObject(string objectId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<ItemObject>(new ItemObject(objectId));
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0003F444 File Offset: 0x0003D644
		private void InitializeAll()
		{
			this.VillageTypeWalrusHunter.Initialize(new TextObject("{=Eg7KEtGg}Walrus Tusk Hunters", null), "kitchen_horn", "fisherman_ucon", "fisherman_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("fish"), 5f)
			});
			this.VillageTypeWhaler.Initialize(new TextObject("{=QdCFs5tT}Whalers", null), "bd_barrel_a", "fisherman_ucon", "fisherman_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("fish"), 5f)
			});
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0003F4E4 File Offset: 0x0003D6E4
		private void AddProductions()
		{
			this.VillageTypeWalrusHunter.AddProductions(new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("walrus_tusk"), 1.4f)
			});
			this.VillageTypeWhaler.AddProductions(new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(this.GetItemObject("whale_oil"), 1.8f)
			});
		}
	}
}

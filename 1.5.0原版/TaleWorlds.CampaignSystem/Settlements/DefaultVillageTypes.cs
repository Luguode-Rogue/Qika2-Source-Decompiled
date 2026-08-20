using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace TaleWorlds.CampaignSystem.Settlements
{
	// Token: 0x020003D6 RID: 982
	public class DefaultVillageTypes
	{
		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003AD5 RID: 15061 RVA: 0x000EF87E File Offset: 0x000EDA7E
		private static DefaultVillageTypes Instance
		{
			get
			{
				return Campaign.Current.DefaultVillageTypes;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003AD6 RID: 15062 RVA: 0x000EF88A File Offset: 0x000EDA8A
		// (set) Token: 0x06003AD7 RID: 15063 RVA: 0x000EF892 File Offset: 0x000EDA92
		public IList<ItemObject> ConsumableRawItems { get; private set; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003AD8 RID: 15064 RVA: 0x000EF89B File Offset: 0x000EDA9B
		public static VillageType EuropeHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeEuropeHorseRanch;
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003AD9 RID: 15065 RVA: 0x000EF8A7 File Offset: 0x000EDAA7
		public static VillageType BattanianHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeBattanianHorseRanch;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003ADA RID: 15066 RVA: 0x000EF8B3 File Offset: 0x000EDAB3
		public static VillageType SturgianHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSturgianHorseRanch;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003ADB RID: 15067 RVA: 0x000EF8BF File Offset: 0x000EDABF
		public static VillageType VlandianHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeVlandianHorseRanch;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003ADC RID: 15068 RVA: 0x000EF8CB File Offset: 0x000EDACB
		public static VillageType SteppeHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSteppeHorseRanch;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003ADD RID: 15069 RVA: 0x000EF8D7 File Offset: 0x000EDAD7
		public static VillageType DesertHorseRanch
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeDesertHorseRanch;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003ADE RID: 15070 RVA: 0x000EF8E3 File Offset: 0x000EDAE3
		public static VillageType WheatFarm
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeWheatFarm;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003ADF RID: 15071 RVA: 0x000EF8EF File Offset: 0x000EDAEF
		public static VillageType Lumberjack
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeLumberjack;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06003AE0 RID: 15072 RVA: 0x000EF8FB File Offset: 0x000EDAFB
		public static VillageType ClayMine
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeClayMine;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003AE1 RID: 15073 RVA: 0x000EF907 File Offset: 0x000EDB07
		public static VillageType SaltMine
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSaltMine;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003AE2 RID: 15074 RVA: 0x000EF913 File Offset: 0x000EDB13
		public static VillageType IronMine
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeIronMine;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003AE3 RID: 15075 RVA: 0x000EF91F File Offset: 0x000EDB1F
		public static VillageType Fisherman
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeFisherman;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003AE4 RID: 15076 RVA: 0x000EF92B File Offset: 0x000EDB2B
		public static VillageType CattleRange
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeCattleRange;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003AE5 RID: 15077 RVA: 0x000EF937 File Offset: 0x000EDB37
		public static VillageType SheepFarm
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSheepFarm;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003AE6 RID: 15078 RVA: 0x000EF943 File Offset: 0x000EDB43
		public static VillageType HogFarm
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeHogFarm;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003AE7 RID: 15079 RVA: 0x000EF94F File Offset: 0x000EDB4F
		public static VillageType VineYard
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeVineYard;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003AE8 RID: 15080 RVA: 0x000EF95B File Offset: 0x000EDB5B
		public static VillageType FlaxPlant
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeFlaxPlant;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003AE9 RID: 15081 RVA: 0x000EF967 File Offset: 0x000EDB67
		public static VillageType DateFarm
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeDateFarm;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003AEA RID: 15082 RVA: 0x000EF973 File Offset: 0x000EDB73
		public static VillageType OliveTrees
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeOliveTrees;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06003AEB RID: 15083 RVA: 0x000EF97F File Offset: 0x000EDB7F
		public static VillageType SilkPlant
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSilkPlant;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06003AEC RID: 15084 RVA: 0x000EF98B File Offset: 0x000EDB8B
		public static VillageType SilverMine
		{
			get
			{
				return DefaultVillageTypes.Instance.VillageTypeSilverMine;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06003AED RID: 15085 RVA: 0x000EF997 File Offset: 0x000EDB97
		// (set) Token: 0x06003AEE RID: 15086 RVA: 0x000EF99F File Offset: 0x000EDB9F
		internal VillageType VillageTypeEuropeHorseRanch { get; private set; }

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06003AEF RID: 15087 RVA: 0x000EF9A8 File Offset: 0x000EDBA8
		// (set) Token: 0x06003AF0 RID: 15088 RVA: 0x000EF9B0 File Offset: 0x000EDBB0
		internal VillageType VillageTypeBattanianHorseRanch { get; private set; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06003AF1 RID: 15089 RVA: 0x000EF9B9 File Offset: 0x000EDBB9
		// (set) Token: 0x06003AF2 RID: 15090 RVA: 0x000EF9C1 File Offset: 0x000EDBC1
		internal VillageType VillageTypeSturgianHorseRanch { get; private set; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x000EF9CA File Offset: 0x000EDBCA
		// (set) Token: 0x06003AF4 RID: 15092 RVA: 0x000EF9D2 File Offset: 0x000EDBD2
		internal VillageType VillageTypeVlandianHorseRanch { get; private set; }

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x000EF9DB File Offset: 0x000EDBDB
		// (set) Token: 0x06003AF6 RID: 15094 RVA: 0x000EF9E3 File Offset: 0x000EDBE3
		internal VillageType VillageTypeSteppeHorseRanch { get; private set; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06003AF7 RID: 15095 RVA: 0x000EF9EC File Offset: 0x000EDBEC
		// (set) Token: 0x06003AF8 RID: 15096 RVA: 0x000EF9F4 File Offset: 0x000EDBF4
		internal VillageType VillageTypeDesertHorseRanch { get; private set; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x000EF9FD File Offset: 0x000EDBFD
		// (set) Token: 0x06003AFA RID: 15098 RVA: 0x000EFA05 File Offset: 0x000EDC05
		internal VillageType VillageTypeWheatFarm { get; private set; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06003AFB RID: 15099 RVA: 0x000EFA0E File Offset: 0x000EDC0E
		// (set) Token: 0x06003AFC RID: 15100 RVA: 0x000EFA16 File Offset: 0x000EDC16
		internal VillageType VillageTypeLumberjack { get; private set; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x000EFA1F File Offset: 0x000EDC1F
		// (set) Token: 0x06003AFE RID: 15102 RVA: 0x000EFA27 File Offset: 0x000EDC27
		internal VillageType VillageTypeClayMine { get; private set; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x000EFA30 File Offset: 0x000EDC30
		// (set) Token: 0x06003B00 RID: 15104 RVA: 0x000EFA38 File Offset: 0x000EDC38
		internal VillageType VillageTypeSaltMine { get; private set; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003B01 RID: 15105 RVA: 0x000EFA41 File Offset: 0x000EDC41
		// (set) Token: 0x06003B02 RID: 15106 RVA: 0x000EFA49 File Offset: 0x000EDC49
		internal VillageType VillageTypeIronMine { get; private set; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x000EFA52 File Offset: 0x000EDC52
		// (set) Token: 0x06003B04 RID: 15108 RVA: 0x000EFA5A File Offset: 0x000EDC5A
		internal VillageType VillageTypeFisherman { get; private set; }

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x000EFA63 File Offset: 0x000EDC63
		// (set) Token: 0x06003B06 RID: 15110 RVA: 0x000EFA6B File Offset: 0x000EDC6B
		internal VillageType VillageTypeCattleRange { get; private set; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06003B07 RID: 15111 RVA: 0x000EFA74 File Offset: 0x000EDC74
		// (set) Token: 0x06003B08 RID: 15112 RVA: 0x000EFA7C File Offset: 0x000EDC7C
		internal VillageType VillageTypeSheepFarm { get; private set; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003B09 RID: 15113 RVA: 0x000EFA85 File Offset: 0x000EDC85
		// (set) Token: 0x06003B0A RID: 15114 RVA: 0x000EFA8D File Offset: 0x000EDC8D
		internal VillageType VillageTypeHogFarm { get; private set; }

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003B0B RID: 15115 RVA: 0x000EFA96 File Offset: 0x000EDC96
		// (set) Token: 0x06003B0C RID: 15116 RVA: 0x000EFA9E File Offset: 0x000EDC9E
		internal VillageType VillageTypeTrapper { get; private set; }

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003B0D RID: 15117 RVA: 0x000EFAA7 File Offset: 0x000EDCA7
		// (set) Token: 0x06003B0E RID: 15118 RVA: 0x000EFAAF File Offset: 0x000EDCAF
		internal VillageType VillageTypeVineYard { get; private set; }

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06003B0F RID: 15119 RVA: 0x000EFAB8 File Offset: 0x000EDCB8
		// (set) Token: 0x06003B10 RID: 15120 RVA: 0x000EFAC0 File Offset: 0x000EDCC0
		internal VillageType VillageTypeFlaxPlant { get; private set; }

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06003B11 RID: 15121 RVA: 0x000EFAC9 File Offset: 0x000EDCC9
		// (set) Token: 0x06003B12 RID: 15122 RVA: 0x000EFAD1 File Offset: 0x000EDCD1
		internal VillageType VillageTypeDateFarm { get; private set; }

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06003B13 RID: 15123 RVA: 0x000EFADA File Offset: 0x000EDCDA
		// (set) Token: 0x06003B14 RID: 15124 RVA: 0x000EFAE2 File Offset: 0x000EDCE2
		internal VillageType VillageTypeOliveTrees { get; private set; }

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x000EFAEB File Offset: 0x000EDCEB
		// (set) Token: 0x06003B16 RID: 15126 RVA: 0x000EFAF3 File Offset: 0x000EDCF3
		internal VillageType VillageTypeSilkPlant { get; private set; }

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003B17 RID: 15127 RVA: 0x000EFAFC File Offset: 0x000EDCFC
		// (set) Token: 0x06003B18 RID: 15128 RVA: 0x000EFB04 File Offset: 0x000EDD04
		internal VillageType VillageTypeSilverMine { get; private set; }

		// Token: 0x06003B19 RID: 15129 RVA: 0x000EFB0D File Offset: 0x000EDD0D
		public DefaultVillageTypes()
		{
			this.ConsumableRawItems = new List<ItemObject>();
			this.RegisterAll();
			this.AddProductions();
		}

		// Token: 0x06003B1A RID: 15130 RVA: 0x000EFB2C File Offset: 0x000EDD2C
		private void RegisterAll()
		{
			this.VillageTypeWheatFarm = this.Create("wheat_farm");
			this.VillageTypeEuropeHorseRanch = this.Create("europe_horse_ranch");
			this.VillageTypeSteppeHorseRanch = this.Create("steppe_horse_ranch");
			this.VillageTypeDesertHorseRanch = this.Create("desert_horse_ranch");
			this.VillageTypeBattanianHorseRanch = this.Create("battanian_horse_ranch");
			this.VillageTypeSturgianHorseRanch = this.Create("sturgian_horse_ranch");
			this.VillageTypeVlandianHorseRanch = this.Create("vlandian_horse_ranch");
			this.VillageTypeLumberjack = this.Create("lumberjack");
			this.VillageTypeClayMine = this.Create("clay_mine");
			this.VillageTypeSaltMine = this.Create("salt_mine");
			this.VillageTypeIronMine = this.Create("iron_mine");
			this.VillageTypeFisherman = this.Create("fisherman");
			this.VillageTypeCattleRange = this.Create("cattle_farm");
			this.VillageTypeSheepFarm = this.Create("sheep_farm");
			this.VillageTypeHogFarm = this.Create("swine_farm");
			this.VillageTypeVineYard = this.Create("vineyard");
			this.VillageTypeFlaxPlant = this.Create("flax_plant");
			this.VillageTypeDateFarm = this.Create("date_farm");
			this.VillageTypeOliveTrees = this.Create("olive_trees");
			this.VillageTypeSilkPlant = this.Create("silk_plant");
			this.VillageTypeSilverMine = this.Create("silver_mine");
			this.VillageTypeTrapper = this.Create("trapper");
			this.InitializeAll();
		}

		// Token: 0x06003B1B RID: 15131 RVA: 0x000EFCB5 File Offset: 0x000EDEB5
		private VillageType Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<VillageType>(new VillageType(stringId));
		}

		// Token: 0x06003B1C RID: 15132 RVA: 0x000EFCCC File Offset: 0x000EDECC
		private void InitializeAll()
		{
			this.VillageTypeWheatFarm.Initialize(new TextObject("{=BPPG2XF7}Wheat Farm", null), "wheat_farm", "wheat_farm_ucon", "wheat_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 50f)
			});
			this.VillageTypeEuropeHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "europe_horse_ranch", "ranch_ucon", "europe_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSteppeHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "steppe_horse_ranch", "ranch_ucon", "steppe_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeDesertHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "desert_horse_ranch", "ranch_ucon", "desert_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeBattanianHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "battanian_horse_ranch", "ranch_ucon", "desert_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSturgianHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "sturgian_horse_ranch", "ranch_ucon", "desert_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeVlandianHorseRanch.Initialize(new TextObject("{=eEh752CZ}Horse Farm", null), "vlandian_horse_ranch", "ranch_ucon", "desert_horse_ranch_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeLumberjack.Initialize(new TextObject("{=YYl1W2jU}Forester", null), "lumberjack", "lumberjack_ucon", "lumberjack_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeClayMine.Initialize(new TextObject("{=myuzMhOn}Clay Pits", null), "clay_mine", "clay_mine_ucon", "clay_mine_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSaltMine.Initialize(new TextObject("{=3aOIY6wl}Salt Mine", null), "salt_mine", "salt_mine_ucon", "salt_mine_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeIronMine.Initialize(new TextObject("{=rHcVKSbA}Iron Mine", null), "iron_mine", "iron_mine_ucon", "iron_mine_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeFisherman.Initialize(new TextObject("{=XpREJNHD}Fishers", null), "fisherman", "fisherman_ucon", "fisherman_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeCattleRange.Initialize(new TextObject("{=bW3csuSZ}Cattle Farms", null), "cattle_farm", "ranch_ucon", "cattle_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSheepFarm.Initialize(new TextObject("{=QbKbGu2h}Sheep Farms", null), "sheep_farm", "ranch_ucon", "sheep_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeHogFarm.Initialize(new TextObject("{=vqSHB7mJ}Swine Farm", null), "swine_farm", "swine_farm_ucon", "swine_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeVineYard.Initialize(new TextObject("{=ZtxWTS9V}Vineyard", null), "vineyard", "vineyard_ucon", "vineyard_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeFlaxPlant.Initialize(new TextObject("{=Z8ntYx0Y}Flax Field", null), "flax_plant", "flax_plant_ucon", "flax_plant_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeDateFarm.Initialize(new TextObject("{=2NR2E663}Palm Orchard", null), "date_farm", "date_farm_ucon", "date_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeOliveTrees.Initialize(new TextObject("{=ewrkbwI9}Olive Trees", null), "date_farm", "date_farm_ucon", "date_farm_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSilkPlant.Initialize(new TextObject("{=wTyq7LaM}Silkworm Farm", null), "silk_plant", "silk_plant_ucon", "silk_plant_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeSilverMine.Initialize(new TextObject("{=aJLQz9iZ}Silver Mine", null), "silver_mine", "silver_mine_ucon", "silver_mine_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
			this.VillageTypeTrapper.Initialize(new TextObject("{=RREyouKr}Trapper", null), "trapper", "trapper_ucon", "trapper_burned", new ValueTuple<ItemObject, float>[]
			{
				new ValueTuple<ItemObject, float>(DefaultItems.Grain, 3f)
			});
		}

		// Token: 0x06003B1D RID: 15133 RVA: 0x000F0288 File Offset: 0x000EE488
		private void AddProductions()
		{
			this.AddProductions(this.VillageTypeWheatFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cow", 0.2f),
				new ValueTuple<string, float>("sheep", 0.4f),
				new ValueTuple<string, float>("hog", 0.8f)
			});
			this.AddProductions(this.VillageTypeEuropeHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("empire_horse", 2.1f),
				new ValueTuple<string, float>("t2_empire_horse", 0.5f),
				new ValueTuple<string, float>("t3_empire_horse", 0.07f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f),
				new ValueTuple<string, float>("hunter", 0.2f),
				new ValueTuple<string, float>("charger", 0.2f)
			});
			this.AddProductions(this.VillageTypeSturgianHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sturgia_horse", 2.5f),
				new ValueTuple<string, float>("t2_sturgia_horse", 0.7f),
				new ValueTuple<string, float>("t3_sturgia_horse", 0.1f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f),
				new ValueTuple<string, float>("hunter", 0.2f),
				new ValueTuple<string, float>("charger", 0.2f)
			});
			this.AddProductions(this.VillageTypeVlandianHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("vlandia_horse", 2.1f),
				new ValueTuple<string, float>("t2_vlandia_horse", 0.4f),
				new ValueTuple<string, float>("t3_vlandia_horse", 0.08f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f),
				new ValueTuple<string, float>("hunter", 0.2f),
				new ValueTuple<string, float>("charger", 0.2f)
			});
			this.AddProductions(this.VillageTypeBattanianHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("battania_horse", 2.3f),
				new ValueTuple<string, float>("t2_battania_horse", 0.7f),
				new ValueTuple<string, float>("t3_battania_horse", 0.09f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f),
				new ValueTuple<string, float>("saddle_horse", 0.5f),
				new ValueTuple<string, float>("old_horse", 0.5f),
				new ValueTuple<string, float>("hunter", 0.2f),
				new ValueTuple<string, float>("charger", 0.2f)
			});
			this.AddProductions(this.VillageTypeSteppeHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("khuzait_horse", 1.8f),
				new ValueTuple<string, float>("t2_khuzait_horse", 0.4f),
				new ValueTuple<string, float>("t3_khuzait_horse", 0.05f),
				new ValueTuple<string, float>("sumpter_horse", 0.5f),
				new ValueTuple<string, float>("mule", 0.5f)
			});
			this.AddProductions(this.VillageTypeDesertHorseRanch, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("aserai_horse", 1.7f),
				new ValueTuple<string, float>("t2_aserai_horse", 0.3f),
				new ValueTuple<string, float>("t3_aserai_horse", 0.05f),
				new ValueTuple<string, float>("camel", 0.3f),
				new ValueTuple<string, float>("war_camel", 0.08f),
				new ValueTuple<string, float>("pack_camel", 0.3f),
				new ValueTuple<string, float>("sumpter_horse", 0.4f),
				new ValueTuple<string, float>("mule", 0.5f)
			});
			this.AddProductions(this.VillageTypeCattleRange, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cow", 2f),
				new ValueTuple<string, float>("butter", 4f),
				new ValueTuple<string, float>("cheese", 4f)
			});
			this.AddProductions(this.VillageTypeSheepFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("sheep", 4f),
				new ValueTuple<string, float>("wool", 10f),
				new ValueTuple<string, float>("butter", 2f),
				new ValueTuple<string, float>("cheese", 2f)
			});
			this.AddProductions(this.VillageTypeHogFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("hog", 8f),
				new ValueTuple<string, float>("butter", 2f),
				new ValueTuple<string, float>("cheese", 2f)
			});
			this.AddProductions(this.VillageTypeLumberjack, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("hardwood", 18f)
			});
			this.AddProductions(this.VillageTypeClayMine, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("clay", 10f)
			});
			this.AddProductions(this.VillageTypeSaltMine, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("salt", 15f)
			});
			this.AddProductions(this.VillageTypeIronMine, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("iron", 10f)
			});
			this.AddProductions(this.VillageTypeFisherman, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("fish", 28f)
			});
			this.AddProductions(this.VillageTypeVineYard, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("grape", 11f)
			});
			this.AddProductions(this.VillageTypeFlaxPlant, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("flax", 18f)
			});
			this.AddProductions(this.VillageTypeDateFarm, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("date_fruit", 8f)
			});
			this.AddProductions(this.VillageTypeOliveTrees, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("olives", 12f)
			});
			this.AddProductions(this.VillageTypeSilkPlant, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("cotton", 8f)
			});
			this.AddProductions(this.VillageTypeSilverMine, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("silver", 3f)
			});
			this.AddProductions(this.VillageTypeTrapper, new ValueTuple<string, float>[]
			{
				new ValueTuple<string, float>("fur", 1.4f)
			});
			this.ConsumableRawItems.Add(Game.Current.ObjectManager.GetObject<ItemObject>("grain"));
			this.ConsumableRawItems.Add(Game.Current.ObjectManager.GetObject<ItemObject>("cheese"));
			this.ConsumableRawItems.Add(Game.Current.ObjectManager.GetObject<ItemObject>("butter"));
		}

		// Token: 0x06003B1E RID: 15134 RVA: 0x000F0ADE File Offset: 0x000EECDE
		private void AddProductions(VillageType villageType, ValueTuple<string, float>[] productions)
		{
			villageType.AddProductions(from p in productions
			select new ValueTuple<ItemObject, float>(Game.Current.ObjectManager.GetObject<ItemObject>(p.Item1), p.Item2));
		}
	}
}

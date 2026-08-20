using System;
using System.Collections.Generic;
using NavalDLC.CharacterDevelopment;
using NavalDLC.Map;
using NavalDLC.Settlements;
using NavalDLC.Settlements.Building;
using NavalDLC.Storyline;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Core;

namespace NavalDLC
{
	// Token: 0x02000020 RID: 32
	public class NavalDLCManager : GameHandler
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00009477 File Offset: 0x00007677
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000947F File Offset: 0x0000767F
		public GameModels GameModels { get; private set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00009488 File Offset: 0x00007688
		// (set) Token: 0x0600014C RID: 332 RVA: 0x00009490 File Offset: 0x00007690
		public NavalCulturalFeats NavalCulturalFeats { get; private set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600014D RID: 333 RVA: 0x00009499 File Offset: 0x00007699
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000094A1 File Offset: 0x000076A1
		public NavalBuildingTypes NavalBuildingTypes { get; private set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600014F RID: 335 RVA: 0x000094AA File Offset: 0x000076AA
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000094B2 File Offset: 0x000076B2
		public NavalVillageTypes NavalVillageTypes { get; private set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000094BB File Offset: 0x000076BB
		// (set) Token: 0x06000152 RID: 338 RVA: 0x000094C3 File Offset: 0x000076C3
		public NavalSkills NavalSkills { get; private set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000094CC File Offset: 0x000076CC
		// (set) Token: 0x06000154 RID: 340 RVA: 0x000094D4 File Offset: 0x000076D4
		public NavalSkillEffects NavalSkillEffects { get; private set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000094DD File Offset: 0x000076DD
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000094E5 File Offset: 0x000076E5
		public NavalPerks NavalPerks { get; private set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000094EE File Offset: 0x000076EE
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000094F6 File Offset: 0x000076F6
		public NavalPolicies NavalPolicies { get; private set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000094FF File Offset: 0x000076FF
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00009507 File Offset: 0x00007707
		public NavalStorylineData NavalStorylineData { get; private set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00009510 File Offset: 0x00007710
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00009518 File Offset: 0x00007718
		public NavalDLCEvents NavalDLCEvents { get; private set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00009521 File Offset: 0x00007721
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00009529 File Offset: 0x00007729
		public NavalItemCategories NavalItemCategories { get; private set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00009532 File Offset: 0x00007732
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000953A File Offset: 0x0000773A
		public INavalMapSceneWrapper NavalMapSceneWrapper { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00009543 File Offset: 0x00007743
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000954B File Offset: 0x0000774B
		public Dictionary<Village, List<FishingPartyComponent>> FishingParties { get; private set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00009554 File Offset: 0x00007754
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000955C File Offset: 0x0000775C
		public StormManager StormManager { get; internal set; }

		// Token: 0x06000165 RID: 357 RVA: 0x00009565 File Offset: 0x00007765
		public override void OnAfterSave()
		{
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00009567 File Offset: 0x00007767
		public override void OnBeforeSave()
		{
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00009569 File Offset: 0x00007769
		protected override void OnInitialize()
		{
		}

		// Token: 0x06000168 RID: 360 RVA: 0x0000956B File Offset: 0x0000776B
		protected override void OnTick(float dt)
		{
			INavalMapSceneWrapper navalMapSceneWrapper = this.NavalMapSceneWrapper;
			if (navalMapSceneWrapper == null)
			{
				return;
			}
			navalMapSceneWrapper.Tick(dt);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00009580 File Offset: 0x00007780
		public void OnGameStart(Game game, IGameStarter gameStarter)
		{
			this.GameModels = game.AddGameModelsManager<GameModels>(gameStarter.Models);
			if (game.GameType is Campaign)
			{
				this.NavalDLCEvents = new NavalDLCEvents();
				Campaign.Current.AddCampaignEventReceiver(this.NavalDLCEvents);
				if (Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.NewCampaign || Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.Tutorial)
				{
					Campaign.Current.AddCustomManager<StormManager>();
					this.StormManager = Campaign.Current.GetCustomManager<StormManager>();
					return;
				}
				if (Campaign.Current.CampaignGameLoadingType == Campaign.GameLoadingType.SavedCampaign)
				{
					this.StormManager = Campaign.Current.GetCustomManager<StormManager>();
					this.StormManager.OnAfterLoad();
				}
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00009623 File Offset: 0x00007823
		public void OnGameEnd(Game game)
		{
			this.NavalMapSceneWrapper = null;
			NavalDLCManager.Instance = null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00009634 File Offset: 0x00007834
		public void InitializeNavalGameObjects(Game game)
		{
			Campaign campaign = game.GameType as Campaign;
			if (campaign != null)
			{
				this.NavalBuildingTypes = new NavalBuildingTypes();
				this.NavalCulturalFeats = new NavalCulturalFeats();
				this.NavalItemCategories = new NavalItemCategories();
				this.NavalVillageTypes = new NavalVillageTypes();
				this.NavalStorylineData = new NavalStorylineData();
			}
			this.NavalSkills = new NavalSkills();
			if (campaign != null)
			{
				this.NavalSkillEffects = new NavalSkillEffects();
				this.NavalPerks = new NavalPerks();
				this.NavalPolicies = new NavalPolicies();
				campaign.SkillLevelingManager = new NavalSkillLevellingManager();
				this.FishingParties = new Dictionary<Village, List<FishingPartyComponent>>();
			}
		}

		// Token: 0x04000091 RID: 145
		public static NavalDLCManager Instance;
	}
}

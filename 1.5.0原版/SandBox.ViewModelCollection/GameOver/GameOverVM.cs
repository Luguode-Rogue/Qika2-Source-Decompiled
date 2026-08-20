using System;
using SandBox.ViewModelCollection.Input;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.GameOver
{
	// Token: 0x0200005C RID: 92
	public class GameOverVM : ViewModel
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x00014F6C File Offset: 0x0001316C
		public GameOverVM(GameOverState.GameOverReason reason, Action onClose)
		{
			this._onClose = onClose;
			this._reason = reason;
			this._statsProvider = new GameOverStatsProvider();
			this.Categories = new MBBindingList<GameOverStatCategoryVM>();
			this.IsPositiveGameOver = (this._reason == GameOverState.GameOverReason.Victory);
			this.ClanBanner = new BannerImageIdentifierVM(Hero.MainHero.ClanBanner, true);
			this.ReasonAsString = Enum.GetName(typeof(GameOverState.GameOverReason), this._reason);
			this.RefreshValues();
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x00014FF0 File Offset: 0x000131F0
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.CloseText = (this.IsPositiveGameOver ? new TextObject("{=AdgAJbAP}Return To The Map", null).ToString() : GameTexts.FindText("str_main_menu", null).ToString());
			this.TitleText = GameTexts.FindText("str_game_over_title", this.ReasonAsString).ToString();
			this.StatisticsTitle = GameTexts.FindText("str_statistics", null).ToString();
			this.Categories.Clear();
			foreach (StatCategory category in this._statsProvider.GetGameOverStats())
			{
				this.Categories.Add(new GameOverStatCategoryVM(category, new Action<GameOverStatCategoryVM>(this.OnCategorySelection)));
			}
			this.OnCategorySelection(this.Categories[0]);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000150DC File Offset: 0x000132DC
		private void OnCategorySelection(GameOverStatCategoryVM newCategory)
		{
			if (this._currentCategory != null)
			{
				this._currentCategory.IsSelected = false;
			}
			this._currentCategory = newCategory;
			if (this._currentCategory != null)
			{
				this._currentCategory.IsSelected = true;
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001510D File Offset: 0x0001330D
		public void ExecuteClose()
		{
			Action onClose = this._onClose;
			if (onClose == null)
			{
				return;
			}
			onClose.DynamicInvokeWithLog(Array.Empty<object>());
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x00015125 File Offset: 0x00013325
		public void SetCloseInputKey(HotKey hotKey)
		{
			this.CloseInputKey = InputKeyItemVM.CreateFromHotKey(hotKey, true);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00015134 File Offset: 0x00013334
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM closeInputKey = this.CloseInputKey;
			if (closeInputKey == null)
			{
				return;
			}
			closeInputKey.OnFinalize();
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0001514C File Offset: 0x0001334C
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x00015154 File Offset: 0x00013354
		[DataSourceProperty]
		public string CloseText
		{
			get
			{
				return this._closeText;
			}
			set
			{
				if (value != this._closeText)
				{
					this._closeText = value;
					base.OnPropertyChangedWithValue<string>(value, "CloseText");
				}
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x00015177 File Offset: 0x00013377
		// (set) Token: 0x0600059F RID: 1439 RVA: 0x0001517F File Offset: 0x0001337F
		[DataSourceProperty]
		public string StatisticsTitle
		{
			get
			{
				return this._statisticsTitle;
			}
			set
			{
				if (value != this._statisticsTitle)
				{
					this._statisticsTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "StatisticsTitle");
				}
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x000151A2 File Offset: 0x000133A2
		// (set) Token: 0x060005A1 RID: 1441 RVA: 0x000151AA File Offset: 0x000133AA
		[DataSourceProperty]
		public string ReasonAsString
		{
			get
			{
				return this._reasonAsString;
			}
			set
			{
				if (value != this._reasonAsString)
				{
					this._reasonAsString = value;
					base.OnPropertyChangedWithValue<string>(value, "ReasonAsString");
				}
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x000151CD File Offset: 0x000133CD
		// (set) Token: 0x060005A3 RID: 1443 RVA: 0x000151D5 File Offset: 0x000133D5
		[DataSourceProperty]
		public string TitleText
		{
			get
			{
				return this._titleText;
			}
			set
			{
				if (value != this._titleText)
				{
					this._titleText = value;
					base.OnPropertyChangedWithValue<string>(value, "TitleText");
				}
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x000151F8 File Offset: 0x000133F8
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x00015200 File Offset: 0x00013400
		[DataSourceProperty]
		public BannerImageIdentifierVM ClanBanner
		{
			get
			{
				return this._clanBanner;
			}
			set
			{
				if (value != this._clanBanner)
				{
					this._clanBanner = value;
					base.OnPropertyChangedWithValue<BannerImageIdentifierVM>(value, "ClanBanner");
				}
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001521E File Offset: 0x0001341E
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00015226 File Offset: 0x00013426
		[DataSourceProperty]
		public bool IsPositiveGameOver
		{
			get
			{
				return this._isPositiveGameOver;
			}
			set
			{
				if (value != this._isPositiveGameOver)
				{
					this._isPositiveGameOver = value;
					base.OnPropertyChangedWithValue(value, "IsPositiveGameOver");
				}
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x00015244 File Offset: 0x00013444
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x0001524C File Offset: 0x0001344C
		[DataSourceProperty]
		public InputKeyItemVM CloseInputKey
		{
			get
			{
				return this._closeInputKey;
			}
			set
			{
				if (value != this._closeInputKey)
				{
					this._closeInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CloseInputKey");
				}
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001526A File Offset: 0x0001346A
		// (set) Token: 0x060005AB RID: 1451 RVA: 0x00015272 File Offset: 0x00013472
		[DataSourceProperty]
		public MBBindingList<GameOverStatCategoryVM> Categories
		{
			get
			{
				return this._categories;
			}
			set
			{
				if (value != this._categories)
				{
					this._categories = value;
					base.OnPropertyChangedWithValue<MBBindingList<GameOverStatCategoryVM>>(value, "Categories");
				}
			}
		}

		// Token: 0x040002CD RID: 717
		private readonly Action _onClose;

		// Token: 0x040002CE RID: 718
		private readonly GameOverStatsProvider _statsProvider;

		// Token: 0x040002CF RID: 719
		private readonly GameOverState.GameOverReason _reason;

		// Token: 0x040002D0 RID: 720
		private GameOverStatCategoryVM _currentCategory;

		// Token: 0x040002D1 RID: 721
		private string _closeText;

		// Token: 0x040002D2 RID: 722
		private string _titleText;

		// Token: 0x040002D3 RID: 723
		private string _reasonAsString;

		// Token: 0x040002D4 RID: 724
		private string _statisticsTitle;

		// Token: 0x040002D5 RID: 725
		private bool _isPositiveGameOver;

		// Token: 0x040002D6 RID: 726
		private InputKeyItemVM _closeInputKey;

		// Token: 0x040002D7 RID: 727
		private BannerImageIdentifierVM _clanBanner;

		// Token: 0x040002D8 RID: 728
		private MBBindingList<GameOverStatCategoryVM> _categories;
	}
}

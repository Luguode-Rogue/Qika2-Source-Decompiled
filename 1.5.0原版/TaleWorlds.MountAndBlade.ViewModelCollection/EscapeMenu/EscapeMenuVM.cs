using System;
using System.Collections.Generic;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.EscapeMenu
{
	// Token: 0x02000080 RID: 128
	public class EscapeMenuVM : ViewModel
	{
		// Token: 0x06000AA0 RID: 2720 RVA: 0x00026008 File Offset: 0x00024208
		public EscapeMenuVM(IEnumerable<EscapeMenuItemVM> items, TextObject title = null)
		{
			this._titleObj = title;
			this.MenuItems = new MBBindingList<EscapeMenuItemVM>();
			if (items != null)
			{
				foreach (EscapeMenuItemVM item in items)
				{
					this.MenuItems.Add(item);
				}
			}
			this.Tips = new GameTipsVM(true, true);
			this.RefreshValues();
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00026084 File Offset: 0x00024284
		public override void RefreshValues()
		{
			base.RefreshValues();
			TextObject titleObj = this._titleObj;
			this.Title = (((titleObj != null) ? titleObj.ToString() : null) ?? "");
			this.StartingOptionsTitle = new TextObject("{=*}Starting Options", null).ToString();
			this.MenuItems.ApplyActionOnAllItems(delegate(EscapeMenuItemVM x)
			{
				x.RefreshValues();
			});
			this.Tips.RefreshValues();
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00026104 File Offset: 0x00024304
		public void InitializeCampaignStartingOptionsInfo(string startScenario, uint startSeed)
		{
			TextObject textObject = new TextObject("{=*}Scenario: {SCENARIO}", null);
			textObject.SetTextVariable("SCENARIO", startScenario);
			TextObject textObject2 = new TextObject("{=*}Seed: {SEED}", null);
			textObject2.SetTextVariable("SEED", startSeed.ToString());
			this._startSeed = startSeed;
			this.StartScenarioText = textObject.ToString();
			this.StartSeedText = textObject2.ToString();
			this.ShowCampaignInfo = !string.IsNullOrEmpty(startScenario);
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00026177 File Offset: 0x00024377
		public virtual void Tick(float dt)
		{
			if (this.CopiedTextTimer > 0f)
			{
				this.CopiedTextTimer -= dt;
				return;
			}
			if (!string.IsNullOrEmpty(this.CopiedText))
			{
				this.CopiedText = string.Empty;
			}
		}

		// Token: 0x06000AA4 RID: 2724 RVA: 0x000261B0 File Offset: 0x000243B0
		public void RefreshItems(IEnumerable<EscapeMenuItemVM> items)
		{
			this.MenuItems.Clear();
			foreach (EscapeMenuItemVM item in items)
			{
				this.MenuItems.Add(item);
			}
		}

		// Token: 0x06000AA5 RID: 2725 RVA: 0x00026208 File Offset: 0x00024408
		public void ExecuteCopyGameSeed()
		{
			Input.SetClipboardText(this.StartSeedText);
			this.CopiedText = new TextObject("{=*}Copied", null).ToString();
			this.CopiedTextTimer = 2f;
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00026236 File Offset: 0x00024436
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0002623E File Offset: 0x0002443E
		[DataSourceProperty]
		public bool ShowCampaignInfo
		{
			get
			{
				return this._showCampaignInfo;
			}
			set
			{
				if (value != this._showCampaignInfo)
				{
					this._showCampaignInfo = value;
					base.OnPropertyChangedWithValue(value, "ShowCampaignInfo");
				}
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x0002625C File Offset: 0x0002445C
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00026264 File Offset: 0x00024464
		[DataSourceProperty]
		public float CopiedTextTimer
		{
			get
			{
				return this._copiedTextTimer;
			}
			set
			{
				if (value != this._copiedTextTimer)
				{
					this._copiedTextTimer = value;
					base.OnPropertyChangedWithValue(value, "CopiedTextTimer");
				}
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00026282 File Offset: 0x00024482
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x0002628A File Offset: 0x0002448A
		[DataSourceProperty]
		public string CopiedText
		{
			get
			{
				return this._copiedText;
			}
			set
			{
				if (value != this._copiedText)
				{
					this._copiedText = value;
					base.OnPropertyChangedWithValue<string>(value, "CopiedText");
				}
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x000262AD File Offset: 0x000244AD
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x000262B5 File Offset: 0x000244B5
		[DataSourceProperty]
		public string StartScenarioText
		{
			get
			{
				return this._startScenarioText;
			}
			set
			{
				if (value != this._startScenarioText)
				{
					this._startScenarioText = value;
					base.OnPropertyChangedWithValue<string>(value, "StartScenarioText");
				}
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x000262D8 File Offset: 0x000244D8
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x000262E0 File Offset: 0x000244E0
		[DataSourceProperty]
		public string StartSeedText
		{
			get
			{
				return this._startSeedText;
			}
			set
			{
				if (value != this._startSeedText)
				{
					this._startSeedText = value;
					base.OnPropertyChangedWithValue<string>(value, "StartSeedText");
				}
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00026303 File Offset: 0x00024503
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x0002630B File Offset: 0x0002450B
		[DataSourceProperty]
		public string Title
		{
			get
			{
				return this._title;
			}
			set
			{
				if (value != this._title)
				{
					this._title = value;
					base.OnPropertyChangedWithValue<string>(value, "Title");
				}
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0002632E File Offset: 0x0002452E
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x00026336 File Offset: 0x00024536
		[DataSourceProperty]
		public string StartingOptionsTitle
		{
			get
			{
				return this._startingOptionsTitle;
			}
			set
			{
				if (value != this._startingOptionsTitle)
				{
					this._startingOptionsTitle = value;
					base.OnPropertyChangedWithValue<string>(value, "StartingOptionsTitle");
				}
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00026359 File Offset: 0x00024559
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x00026361 File Offset: 0x00024561
		[DataSourceProperty]
		public MBBindingList<EscapeMenuItemVM> MenuItems
		{
			get
			{
				return this._menuItems;
			}
			set
			{
				if (value != this._menuItems)
				{
					this._menuItems = value;
					base.OnPropertyChangedWithValue<MBBindingList<EscapeMenuItemVM>>(value, "MenuItems");
				}
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0002637F File Offset: 0x0002457F
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x00026387 File Offset: 0x00024587
		[DataSourceProperty]
		public GameTipsVM Tips
		{
			get
			{
				return this._tips;
			}
			set
			{
				if (value != this._tips)
				{
					this._tips = value;
					base.OnPropertyChangedWithValue<GameTipsVM>(value, "Tips");
				}
			}
		}

		// Token: 0x040004E3 RID: 1251
		private const float CopiedTextDisappearTime = 2f;

		// Token: 0x040004E4 RID: 1252
		private readonly TextObject _titleObj;

		// Token: 0x040004E5 RID: 1253
		private uint _startSeed;

		// Token: 0x040004E6 RID: 1254
		private string _title;

		// Token: 0x040004E7 RID: 1255
		private string _startingOptionsTitle;

		// Token: 0x040004E8 RID: 1256
		private MBBindingList<EscapeMenuItemVM> _menuItems;

		// Token: 0x040004E9 RID: 1257
		private GameTipsVM _tips;

		// Token: 0x040004EA RID: 1258
		private bool _showCampaignInfo;

		// Token: 0x040004EB RID: 1259
		private float _copiedTextTimer;

		// Token: 0x040004EC RID: 1260
		private string _copiedText;

		// Token: 0x040004ED RID: 1261
		private string _startScenarioText;

		// Token: 0x040004EE RID: 1262
		private string _startSeedText;
	}
}

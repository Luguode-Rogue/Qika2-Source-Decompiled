using System;
using System.Text;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SandBox.ViewModelCollection.CampaignStartingOptions
{
	// Token: 0x02000060 RID: 96
	public class StartingOptionCategoryVM : ViewModel
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00015984 File Offset: 0x00013B84
		public string CategoryId { get; }

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001598C File Offset: 0x00013B8C
		public StartingOptionCategoryVM(string categoryId, TextObject name)
		{
			this.CategoryId = categoryId;
			this._nameText = name;
			this.Options = new MBBindingList<StartingOptionVM>();
			this.RefreshValues();
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x000159B4 File Offset: 0x00013BB4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameText.ToString();
			this.Options.ApplyActionOnAllItems(delegate(StartingOptionVM x)
			{
				x.RefreshValues();
			});
			this.RefreshDescription();
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00015A08 File Offset: 0x00013C08
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.Options.ApplyActionOnAllItems(delegate(StartingOptionVM x)
			{
				x.OnFinalize();
			});
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00015A3A File Offset: 0x00013C3A
		public void UpdateOptionStates()
		{
			this.Options.ApplyActionOnAllItems(delegate(StartingOptionVM x)
			{
				x.UpdateOptionState();
			});
			this.RefreshDescription();
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x00015A6C File Offset: 0x00013C6C
		public void RefreshDescription()
		{
			this.DescriptionText = this.GetDescription();
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x00015A7C File Offset: 0x00013C7C
		public virtual string GetDescription()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Options.Count; i++)
			{
				StartingOptionVM startingOptionVM = this.Options[i];
				if (StartingOptionCategoryVM.IsOptionRelevant(startingOptionVM))
				{
					int optionType = startingOptionVM.OptionType;
					if (optionType != 0)
					{
						if (optionType == 2)
						{
							StringBuilder builder = stringBuilder;
							TextObject composedDescription = startingOptionVM.GetComposedDescription();
							StartingOptionCategoryVM.AppendEntry(builder, (composedDescription != null) ? composedDescription.ToString() : null, "\n");
						}
					}
					else if (startingOptionVM.ValueAsBoolean)
					{
						StartingOptionCategoryVM.AppendEntry(stringBuilder, startingOptionVM.Name, "\n");
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00015B08 File Offset: 0x00013D08
		protected static bool IsOptionRelevant(StartingOptionVM option)
		{
			return option != null && !option.IsDisabled && !option.IsHidden;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x00015B20 File Offset: 0x00013D20
		protected static void AppendEntry(StringBuilder builder, string text, string separator)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			if (builder.Length > 0)
			{
				builder.Append(separator);
			}
			builder.Append(text);
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00015B44 File Offset: 0x00013D44
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x00015B4C File Offset: 0x00013D4C
		[DataSourceProperty]
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				if (value != this._name)
				{
					this._name = value;
					base.OnPropertyChangedWithValue<string>(value, "Name");
				}
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00015B6F File Offset: 0x00013D6F
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x00015B77 File Offset: 0x00013D77
		[DataSourceProperty]
		public string DescriptionText
		{
			get
			{
				return this._descriptionText;
			}
			set
			{
				if (value != this._descriptionText)
				{
					this._descriptionText = value;
					base.OnPropertyChangedWithValue<string>(value, "DescriptionText");
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00015B9A File Offset: 0x00013D9A
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x00015BA2 File Offset: 0x00013DA2
		[DataSourceProperty]
		public MBBindingList<StartingOptionVM> Options
		{
			get
			{
				return this._options;
			}
			set
			{
				if (value != this._options)
				{
					this._options = value;
					base.OnPropertyChangedWithValue<MBBindingList<StartingOptionVM>>(value, "Options");
				}
			}
		}

		// Token: 0x040002E6 RID: 742
		private readonly TextObject _nameText;

		// Token: 0x040002E7 RID: 743
		private string _name;

		// Token: 0x040002E8 RID: 744
		private string _descriptionText;

		// Token: 0x040002E9 RID: 745
		private MBBindingList<StartingOptionVM> _options;
	}
}

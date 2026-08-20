using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Options;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x0200006E RID: 110
	public class GroupedOptionCategoryVM : ViewModel
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0001CACE File Offset: 0x0001ACCE
		public IEnumerable<GenericOptionDataVM> AllOptions
		{
			get
			{
				return this.BaseOptions.Concat(this.Groups.SelectMany((OptionGroupVM g) => g.Options));
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x0001CB05 File Offset: 0x0001AD05
		public GroupedOptionCategoryVM(OptionsVM options, TextObject name, OptionCategory category, bool isEnabled, bool isResetSupported = false)
		{
			this._category = category;
			this._nameTextObject = name;
			this._options = options;
			this.IsEnabled = isEnabled;
			this.IsResetSupported = isResetSupported;
			this.InitializeOptions();
			this.RefreshValues();
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0001CB40 File Offset: 0x0001AD40
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._nameTextObject.ToString();
			this.BaseOptions.ApplyActionOnAllItems(delegate(GenericOptionDataVM b)
			{
				b.RefreshValues();
			});
			this.Groups.ApplyActionOnAllItems(delegate(OptionGroupVM g)
			{
				g.RefreshValues();
			});
			this.ResetText = new TextObject("{=RVIKFCno}Reset to Defaults", null).ToString();
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0001CBD0 File Offset: 0x0001ADD0
		private void InitializeOptions()
		{
			this.BaseOptions = new MBBindingList<GenericOptionDataVM>();
			this.Groups = new MBBindingList<OptionGroupVM>();
			if (this._category == null)
			{
				return;
			}
			if (this._category.Groups != null)
			{
				foreach (OptionGroup optionGroup in this._category.Groups)
				{
					this.Groups.Add(new OptionGroupVM(optionGroup.GroupName, this._options, optionGroup.Options));
				}
			}
			if (this._category.BaseOptions != null)
			{
				foreach (IOptionData option in this._category.BaseOptions)
				{
					this.BaseOptions.Add(this._options.GetOptionItem(option));
				}
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x0001CCC8 File Offset: 0x0001AEC8
		internal IEnumerable<IOptionData> GetManagedOptions()
		{
			List<IOptionData> managedOptions = new List<IOptionData>();
			this.Groups.ApplyActionOnAllItems(delegate(OptionGroupVM g)
			{
				managedOptions.AppendList(g.GetManagedOptions());
			});
			return managedOptions.AsReadOnly();
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x0001CD08 File Offset: 0x0001AF08
		internal void InitializeDependentConfigs(Action<IOptionData, float> updateDependentConfigs)
		{
			this.Groups.ApplyActionOnAllItems(delegate(OptionGroupVM g)
			{
				g.InitializeDependentConfigs(updateDependentConfigs);
			});
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0001CD3C File Offset: 0x0001AF3C
		internal bool IsChanged()
		{
			if (!this.BaseOptions.Any((GenericOptionDataVM b) => b.IsChanged()))
			{
				return this.Groups.Any((OptionGroupVM g) => g.IsChanged());
			}
			return true;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0001CDA4 File Offset: 0x0001AFA4
		internal void Cancel()
		{
			this.BaseOptions.ApplyActionOnAllItems(delegate(GenericOptionDataVM b)
			{
				b.Cancel();
			});
			this.Groups.ApplyActionOnAllItems(delegate(OptionGroupVM g)
			{
				g.Cancel();
			});
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x0001CE08 File Offset: 0x0001B008
		public void ResetData()
		{
			this.BaseOptions.ApplyActionOnAllItems(delegate(GenericOptionDataVM b)
			{
				b.ResetData();
			});
			foreach (OptionGroupVM optionGroupVM in this.Groups)
			{
				optionGroupVM.Options.ApplyActionOnAllItems(delegate(GenericOptionDataVM o)
				{
					o.ResetData();
				});
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x0001CEA0 File Offset: 0x0001B0A0
		public void ExecuteResetToDefault()
		{
			InformationManager.ShowInquiry(new InquiryData(new TextObject("{=oZc8oEAP}Reset this category to default", null).ToString(), new TextObject("{=CCBcdzGa}This will reset ALL options of this category to their default states. You won't be able to undo this action. {newline} {newline}Are you sure?", null).ToString(), true, true, new TextObject("{=aeouhelq}Yes", null).ToString(), new TextObject("{=8OkPHu4f}No", null).ToString(), new Action(this.ResetToDefault), null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0001CF18 File Offset: 0x0001B118
		private void ResetToDefault()
		{
			this.BaseOptions.ApplyActionOnAllItems(delegate(GenericOptionDataVM b)
			{
				b.ResetToDefault();
			});
			this.Groups.ApplyActionOnAllItems(delegate(OptionGroupVM g)
			{
				g.Options.ApplyActionOnAllItems(delegate(GenericOptionDataVM o)
				{
					o.ResetToDefault();
				});
			});
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0001CF7C File Offset: 0x0001B17C
		public GenericOptionDataVM GetOption(ManagedOptions.ManagedOptionsType optionType)
		{
			return this.AllOptions.FirstOrDefault((GenericOptionDataVM o) => !o.IsNative && (ManagedOptions.ManagedOptionsType)o.GetOptionType() == optionType);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x0001CFB0 File Offset: 0x0001B1B0
		public GenericOptionDataVM GetOption(NativeOptions.NativeOptionsType optionType)
		{
			return this.AllOptions.FirstOrDefault((GenericOptionDataVM o) => o.IsNative && (NativeOptions.NativeOptionsType)o.GetOptionType() == optionType);
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0001CFE1 File Offset: 0x0001B1E1
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x0001CFE9 File Offset: 0x0001B1E9
		[DataSourceProperty]
		public bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				if (value != this._isEnabled)
				{
					this._isEnabled = value;
					base.OnPropertyChangedWithValue(value, "IsEnabled");
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0001D007 File Offset: 0x0001B207
		// (set) Token: 0x06000898 RID: 2200 RVA: 0x0001D00F File Offset: 0x0001B20F
		[DataSourceProperty]
		public bool IsResetSupported
		{
			get
			{
				return this._isResetSupported;
			}
			set
			{
				if (value != this._isResetSupported)
				{
					this._isResetSupported = value;
					base.OnPropertyChangedWithValue(value, "IsResetSupported");
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000899 RID: 2201 RVA: 0x0001D02D File Offset: 0x0001B22D
		// (set) Token: 0x0600089A RID: 2202 RVA: 0x0001D035 File Offset: 0x0001B235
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600089B RID: 2203 RVA: 0x0001D058 File Offset: 0x0001B258
		// (set) Token: 0x0600089C RID: 2204 RVA: 0x0001D060 File Offset: 0x0001B260
		[DataSourceProperty]
		public string ResetText
		{
			get
			{
				return this._resetText;
			}
			set
			{
				if (value != this._resetText)
				{
					this._resetText = value;
					base.OnPropertyChangedWithValue<string>(value, "ResetText");
				}
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0001D083 File Offset: 0x0001B283
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x0001D08B File Offset: 0x0001B28B
		[DataSourceProperty]
		public MBBindingList<OptionGroupVM> Groups
		{
			get
			{
				return this._groups;
			}
			set
			{
				if (value != this._groups)
				{
					this._groups = value;
					base.OnPropertyChangedWithValue<MBBindingList<OptionGroupVM>>(value, "Groups");
				}
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0001D0A9 File Offset: 0x0001B2A9
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0001D0B1 File Offset: 0x0001B2B1
		[DataSourceProperty]
		public MBBindingList<GenericOptionDataVM> BaseOptions
		{
			get
			{
				return this._baseOptions;
			}
			set
			{
				if (value != this._baseOptions)
				{
					this._baseOptions = value;
					base.OnPropertyChangedWithValue<MBBindingList<GenericOptionDataVM>>(value, "BaseOptions");
				}
			}
		}

		// Token: 0x040003D5 RID: 981
		private readonly OptionCategory _category;

		// Token: 0x040003D6 RID: 982
		private readonly TextObject _nameTextObject;

		// Token: 0x040003D7 RID: 983
		protected readonly OptionsVM _options;

		// Token: 0x040003D8 RID: 984
		private bool _isEnabled;

		// Token: 0x040003D9 RID: 985
		private bool _isResetSupported;

		// Token: 0x040003DA RID: 986
		private string _name;

		// Token: 0x040003DB RID: 987
		private string _resetText;

		// Token: 0x040003DC RID: 988
		private MBBindingList<GenericOptionDataVM> _baseOptions;

		// Token: 0x040003DD RID: 989
		private MBBindingList<OptionGroupVM> _groups;
	}
}

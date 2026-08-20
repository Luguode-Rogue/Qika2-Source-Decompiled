using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000072 RID: 114
	public class OptionGroupVM : ViewModel
	{
		// Token: 0x060008DA RID: 2266 RVA: 0x0001D664 File Offset: 0x0001B864
		public OptionGroupVM(TextObject groupName, OptionsVM optionsBase, IEnumerable<IOptionData> optionsList)
		{
			this._groupName = groupName;
			this.Options = new MBBindingList<GenericOptionDataVM>();
			foreach (IOptionData option in optionsList)
			{
				this.Options.Add(optionsBase.GetOptionItem(option));
			}
			this.RefreshValues();
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0001D6D8 File Offset: 0x0001B8D8
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.Name = this._groupName.ToString();
			this.Options.ApplyActionOnAllItems(delegate(GenericOptionDataVM x)
			{
				x.RefreshValues();
			});
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001D728 File Offset: 0x0001B928
		internal List<IOptionData> GetManagedOptions()
		{
			List<IOptionData> list = new List<IOptionData>();
			foreach (GenericOptionDataVM genericOptionDataVM in this.Options)
			{
				if (!genericOptionDataVM.IsNative)
				{
					list.Add(genericOptionDataVM.GetOptionData());
				}
			}
			return list;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0001D78C File Offset: 0x0001B98C
		internal bool IsChanged()
		{
			return this.Options.Any((GenericOptionDataVM o) => o.IsChanged());
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001D7B8 File Offset: 0x0001B9B8
		internal void Cancel()
		{
			this.Options.ApplyActionOnAllItems(delegate(GenericOptionDataVM o)
			{
				o.Cancel();
			});
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001D7E4 File Offset: 0x0001B9E4
		internal void InitializeDependentConfigs(Action<IOptionData, float> updateDependentConfigs)
		{
			this.Options.ApplyActionOnAllItems(delegate(GenericOptionDataVM o)
			{
				updateDependentConfigs(o.GetOptionData(), o.GetOptionData().GetValue(false));
			});
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0001D815 File Offset: 0x0001BA15
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x0001D81D File Offset: 0x0001BA1D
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

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x0001D840 File Offset: 0x0001BA40
		// (set) Token: 0x060008E3 RID: 2275 RVA: 0x0001D848 File Offset: 0x0001BA48
		[DataSourceProperty]
		public MBBindingList<GenericOptionDataVM> Options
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
					base.OnPropertyChangedWithValue<MBBindingList<GenericOptionDataVM>>(value, "Options");
				}
			}
		}

		// Token: 0x040003F7 RID: 1015
		private readonly TextObject _groupName;

		// Token: 0x040003F8 RID: 1016
		private const string ControllerIdentificationModifier = "_controller";

		// Token: 0x040003F9 RID: 1017
		private string _name;

		// Token: 0x040003FA RID: 1018
		private MBBindingList<GenericOptionDataVM> _options;
	}
}

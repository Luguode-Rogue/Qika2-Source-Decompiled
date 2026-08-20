using System;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Roster;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.CampaignSystem.ViewModelCollection.WeaponCrafting.Refinement
{
	// Token: 0x0200011A RID: 282
	public class RefinementActionItemVM : ViewModel
	{
		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x06001989 RID: 6537 RVA: 0x000613B4 File Offset: 0x0005F5B4
		public Crafting.RefiningFormula RefineFormula { get; }

		// Token: 0x0600198A RID: 6538 RVA: 0x000613BC File Offset: 0x0005F5BC
		public RefinementActionItemVM(Crafting.RefiningFormula refineFormula, Action<RefinementActionItemVM> onSelect)
		{
			this._onSelect = onSelect;
			this.RefineFormula = refineFormula;
			this.InputMaterials = new MBBindingList<CraftingResourceItemVM>();
			this.OutputMaterials = new MBBindingList<CraftingResourceItemVM>();
			SmithingModel smithingModel = Campaign.Current.Models.SmithingModel;
			if (this.RefineFormula.Input1Count > 0)
			{
				this.InputMaterials.Add(new CraftingResourceItemVM(this.RefineFormula.Input1, this.RefineFormula.Input1Count, 0));
			}
			if (this.RefineFormula.Input2Count > 0)
			{
				this.InputMaterials.Add(new CraftingResourceItemVM(this.RefineFormula.Input2, this.RefineFormula.Input2Count, 0));
			}
			if (this.RefineFormula.OutputCount > 0)
			{
				this.OutputMaterials.Add(new CraftingResourceItemVM(this.RefineFormula.Output, this.RefineFormula.OutputCount, 0));
			}
			if (this.RefineFormula.Output2Count > 0)
			{
				this.OutputMaterials.Add(new CraftingResourceItemVM(this.RefineFormula.Output2, this.RefineFormula.Output2Count, 0));
			}
			this.RefreshDynamicProperties();
			this.RefreshValues();
		}

		// Token: 0x0600198B RID: 6539 RVA: 0x000614E4 File Offset: 0x0005F6E4
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.InputMaterials.ApplyActionOnAllItems(delegate(CraftingResourceItemVM m)
			{
				m.RefreshValues();
			});
			this.OutputMaterials.ApplyActionOnAllItems(delegate(CraftingResourceItemVM m)
			{
				m.RefreshValues();
			});
		}

		// Token: 0x0600198C RID: 6540 RVA: 0x0006154B File Offset: 0x0005F74B
		public void RefreshDynamicProperties()
		{
			this.IsEnabled = this.UpdateInputAvailabilities();
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0006155C File Offset: 0x0005F75C
		private bool UpdateInputAvailabilities()
		{
			bool result = true;
			ItemRoster itemRoster = MobileParty.MainParty.ItemRoster;
			foreach (CraftingResourceItemVM craftingResourceItemVM in this.InputMaterials)
			{
				if (itemRoster.GetItemNumber(craftingResourceItemVM.ResourceItem) < craftingResourceItemVM.ResourceAmount)
				{
					result = false;
					craftingResourceItemVM.IsResourceAvailable = false;
				}
				else
				{
					craftingResourceItemVM.IsResourceAvailable = true;
				}
			}
			return result;
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x000615D8 File Offset: 0x0005F7D8
		public void ExecuteSelectAction()
		{
			this._onSelect(this);
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600198F RID: 6543 RVA: 0x000615E6 File Offset: 0x0005F7E6
		// (set) Token: 0x06001990 RID: 6544 RVA: 0x000615EE File Offset: 0x0005F7EE
		[DataSourceProperty]
		public MBBindingList<CraftingResourceItemVM> InputMaterials
		{
			get
			{
				return this._inputMaterials;
			}
			set
			{
				if (value != this._inputMaterials)
				{
					this._inputMaterials = value;
					base.OnPropertyChangedWithValue<MBBindingList<CraftingResourceItemVM>>(value, "InputMaterials");
				}
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x06001991 RID: 6545 RVA: 0x0006160C File Offset: 0x0005F80C
		// (set) Token: 0x06001992 RID: 6546 RVA: 0x00061614 File Offset: 0x0005F814
		[DataSourceProperty]
		public MBBindingList<CraftingResourceItemVM> OutputMaterials
		{
			get
			{
				return this._outputMaterials;
			}
			set
			{
				if (value != this._outputMaterials)
				{
					this._outputMaterials = value;
					base.OnPropertyChangedWithValue<MBBindingList<CraftingResourceItemVM>>(value, "OutputMaterials");
				}
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06001993 RID: 6547 RVA: 0x00061632 File Offset: 0x0005F832
		// (set) Token: 0x06001994 RID: 6548 RVA: 0x0006163A File Offset: 0x0005F83A
		[DataSourceProperty]
		public bool IsSelected
		{
			get
			{
				return this._isSelected;
			}
			set
			{
				if (value != this._isSelected)
				{
					this._isSelected = value;
					base.OnPropertyChangedWithValue(value, "IsSelected");
				}
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06001995 RID: 6549 RVA: 0x00061658 File Offset: 0x0005F858
		// (set) Token: 0x06001996 RID: 6550 RVA: 0x00061660 File Offset: 0x0005F860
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

		// Token: 0x04000BB1 RID: 2993
		private readonly Action<RefinementActionItemVM> _onSelect;

		// Token: 0x04000BB3 RID: 2995
		private MBBindingList<CraftingResourceItemVM> _inputMaterials;

		// Token: 0x04000BB4 RID: 2996
		private MBBindingList<CraftingResourceItemVM> _outputMaterials;

		// Token: 0x04000BB5 RID: 2997
		private bool _isSelected;

		// Token: 0x04000BB6 RID: 2998
		private bool _isEnabled;
	}
}

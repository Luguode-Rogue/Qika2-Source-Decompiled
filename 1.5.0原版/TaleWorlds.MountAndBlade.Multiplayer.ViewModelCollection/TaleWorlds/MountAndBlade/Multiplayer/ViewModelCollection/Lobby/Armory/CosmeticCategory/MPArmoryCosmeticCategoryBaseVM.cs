using System;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Diamond.Cosmetics;
using TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticItem;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.Lobby.Armory.CosmeticCategory
{
	// Token: 0x02000082 RID: 130
	public abstract class MPArmoryCosmeticCategoryBaseVM : ViewModel
	{
		// Token: 0x06000CFA RID: 3322 RVA: 0x0002822C File Offset: 0x0002642C
		public MPArmoryCosmeticCategoryBaseVM(CosmeticsManager.CosmeticType cosmeticType)
		{
			this.AvailableCosmetics = new MBBindingList<MPArmoryCosmeticItemBaseVM>();
			this.CosmeticType = cosmeticType;
			this.CosmeticTypeName = cosmeticType.ToString();
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x00028259 File Offset: 0x00026459
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.AvailableCosmetics.ApplyActionOnAllItems(delegate(MPArmoryCosmeticItemBaseVM c)
			{
				c.RefreshValues();
			});
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0002828B File Offset: 0x0002648B
		public override void OnFinalize()
		{
			base.OnFinalize();
			this.AvailableCosmetics.ApplyActionOnAllItems(delegate(MPArmoryCosmeticItemBaseVM c)
			{
				c.OnFinalize();
			});
		}

		// Token: 0x06000CFD RID: 3325
		protected abstract void ExecuteSelectCategory();

		// Token: 0x06000CFE RID: 3326 RVA: 0x000282BD File Offset: 0x000264BD
		public void Sort(MPArmoryCosmeticsVM.CosmeticItemComparer comparer)
		{
			this.AvailableCosmetics.Sort(comparer);
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x000282CB File Offset: 0x000264CB
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x000282D3 File Offset: 0x000264D3
		[DataSourceProperty]
		public string CosmeticTypeName
		{
			get
			{
				return this._cosmeticTypeName;
			}
			set
			{
				if (value != this._cosmeticTypeName)
				{
					this._cosmeticTypeName = value;
					base.OnPropertyChangedWithValue<string>(value, "CosmeticTypeName");
				}
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D01 RID: 3329 RVA: 0x000282F6 File Offset: 0x000264F6
		// (set) Token: 0x06000D02 RID: 3330 RVA: 0x000282FE File Offset: 0x000264FE
		[DataSourceProperty]
		public string CosmeticCategoryName
		{
			get
			{
				return this._cosmeticCategoryName;
			}
			set
			{
				if (value != this._cosmeticCategoryName)
				{
					this._cosmeticCategoryName = value;
					base.OnPropertyChangedWithValue<string>(value, "CosmeticCategoryName");
				}
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D03 RID: 3331 RVA: 0x00028321 File Offset: 0x00026521
		// (set) Token: 0x06000D04 RID: 3332 RVA: 0x00028329 File Offset: 0x00026529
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

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00028347 File Offset: 0x00026547
		// (set) Token: 0x06000D06 RID: 3334 RVA: 0x0002834F File Offset: 0x0002654F
		[DataSourceProperty]
		public MBBindingList<MPArmoryCosmeticItemBaseVM> AvailableCosmetics
		{
			get
			{
				return this._availableCosmetics;
			}
			set
			{
				if (value != this._availableCosmetics)
				{
					this._availableCosmetics = value;
					base.OnPropertyChangedWithValue<MBBindingList<MPArmoryCosmeticItemBaseVM>>(value, "AvailableCosmetics");
				}
			}
		}

		// Token: 0x040005E0 RID: 1504
		public readonly CosmeticsManager.CosmeticType CosmeticType;

		// Token: 0x040005E1 RID: 1505
		private string _cosmeticTypeName;

		// Token: 0x040005E2 RID: 1506
		private string _cosmeticCategoryName;

		// Token: 0x040005E3 RID: 1507
		private bool _isSelected;

		// Token: 0x040005E4 RID: 1508
		private MBBindingList<MPArmoryCosmeticItemBaseVM> _availableCosmetics;
	}
}

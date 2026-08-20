using System;
using System.Collections.Generic;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Multiplayer.Admin.Internal
{
	// Token: 0x02000078 RID: 120
	internal class AdminPanelMultiSelectionOption : AdminPanelOption<IAdminPanelMultiSelectionItem>, IAdminPanelMultiSelectionOption, IAdminPanelOption<IAdminPanelMultiSelectionItem>, IAdminPanelOption
	{
		// Token: 0x060003B7 RID: 951 RVA: 0x0001009D File Offset: 0x0000E29D
		public AdminPanelMultiSelectionOption(string uniqueId) : base(uniqueId)
		{
			this._availableOptions = new MBList<IAdminPanelMultiSelectionItem>();
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x000100B1 File Offset: 0x0000E2B1
		protected override bool AreEqualValues(IAdminPanelMultiSelectionItem first, IAdminPanelMultiSelectionItem second)
		{
			return first == second;
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000100B8 File Offset: 0x0000E2B8
		protected override IAdminPanelMultiSelectionItem GetOptionValue(MultiplayerOptions.OptionType optionType, MultiplayerOptions.MultiplayerOptionsAccessMode accessMode = MultiplayerOptions.MultiplayerOptionsAccessMode.DefaultMapOptions)
		{
			string strValue = optionType.GetStrValue(accessMode);
			for (int i = 0; i < this._availableOptions.Count; i++)
			{
				if (this._availableOptions[i].Value == strValue)
				{
					return this._availableOptions[i];
				}
			}
			return null;
		}

		// Token: 0x060003BA RID: 954 RVA: 0x0001010A File Offset: 0x0000E30A
		protected override void OnValueChanged(IAdminPanelMultiSelectionItem previousValue, IAdminPanelMultiSelectionItem newValue)
		{
			this._selectedOption = newValue;
			base.OnValueChanged(previousValue, newValue);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001011B File Offset: 0x0000E31B
		protected override bool OnGetCanRevertToDefaultValue()
		{
			return this._availableOptions.Contains(base.DefaultValue);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00010130 File Offset: 0x0000E330
		public virtual AdminPanelMultiSelectionOption BuildAvailableOptions(MBReadOnlyList<IAdminPanelMultiSelectionItem> options)
		{
			this._availableOptions.Clear();
			if (options != null && options.Count > 0)
			{
				for (int i = 0; i < options.Count; i++)
				{
					this._availableOptions.Add(options[i]);
				}
			}
			this.OnRefresh();
			return this;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00010180 File Offset: 0x0000E380
		public virtual AdminPanelMultiSelectionOption BuildAvailableOptions(MultiplayerOptions.OptionType optionType, bool buildDefaultValue = true)
		{
			this._availableOptions.Clear();
			string strValue = optionType.GetStrValue(MultiplayerOptions.MultiplayerOptionsAccessMode.DefaultMapOptions);
			List<string> multiplayerOptionsList = MultiplayerOptions.Instance.GetMultiplayerOptionsList(optionType);
			if (multiplayerOptionsList != null && multiplayerOptionsList.Count > 0)
			{
				for (int i = 0; i < multiplayerOptionsList.Count; i++)
				{
					AdminPanelMultiSelectionItem adminPanelMultiSelectionItem = new AdminPanelMultiSelectionItem(multiplayerOptionsList[i], null, false, false, true);
					this._availableOptions.Add(adminPanelMultiSelectionItem);
					if (buildDefaultValue && adminPanelMultiSelectionItem.Value == strValue)
					{
						base.BuildDefaultValue(adminPanelMultiSelectionItem);
						base.BuildInitialValue(adminPanelMultiSelectionItem);
					}
				}
			}
			this.OnRefresh();
			return this;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x0001020E File Offset: 0x0000E40E
		public MBReadOnlyList<IAdminPanelMultiSelectionItem> GetAvailableOptions()
		{
			return this._availableOptions;
		}

		// Token: 0x0400011B RID: 283
		protected IAdminPanelMultiSelectionItem _selectedOption;

		// Token: 0x0400011C RID: 284
		protected MBList<IAdminPanelMultiSelectionItem> _availableOptions;
	}
}

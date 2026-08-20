using System;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Multiplayer.Admin;

namespace TaleWorlds.MountAndBlade.Multiplayer.ViewModelCollection.AdminPanel
{
	// Token: 0x020000B2 RID: 178
	public class MultiplayerAdminPanelVM : ViewModel
	{
		// Token: 0x060010AF RID: 4271 RVA: 0x00033CB4 File Offset: 0x00031EB4
		public MultiplayerAdminPanelVM(Action<bool> onEscapeMenuToggled, MBReadOnlyList<IAdminPanelOptionProvider> optionProviders, Func<IAdminPanelOption, MultiplayerAdminPanelOptionBaseVM> onGetOptionViewModel, Func<IAdminPanelAction, MultiplayerAdminPanelOptionBaseVM> onGetActionViewModel)
		{
			this._onEscapeMenuToggled = onEscapeMenuToggled;
			this._optionProviders = optionProviders;
			this._onCreateOptionViewModel = onGetOptionViewModel;
			this._onCreateActionViewModel = onGetActionViewModel;
			this.OptionGroups = new MBBindingList<MultiplayerAdminPanelOptionGroupVM>();
			this.InitializeOptions();
			this.InitializeCallbacks();
			this.RefreshValues();
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x00033D04 File Offset: 0x00031F04
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.TitleText = new TextObject("{=xILeUbY3}Admin Panel", null).ToString();
			this.CancelText = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			this.ApplyText = new TextObject("{=WZQnNSwV}Apply Changes", null).ToString();
			this.StartMissionText = new TextObject("{=kwo09aDm}Apply and Start Mission", null).ToString();
			this.ApplyDisabledHint = new HintViewModel(new TextObject("{=TrY4VS1R}Please select valid values for options.", null), null);
			this.OptionGroups.ApplyActionOnAllItems(delegate(MultiplayerAdminPanelOptionGroupVM o)
			{
				o.RefreshValues();
			});
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x00033DB0 File Offset: 0x00031FB0
		public override void OnFinalize()
		{
			base.OnFinalize();
			if (this._optionProviders != null)
			{
				for (int i = 0; i < this._optionProviders.Count; i++)
				{
					this._optionProviders[i].OnFinalize();
				}
			}
			this.FinalizeCallbacks();
			this.OptionGroups.ApplyActionOnAllItems(delegate(MultiplayerAdminPanelOptionGroupVM o)
			{
				o.OnFinalize();
			});
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x00033E24 File Offset: 0x00032024
		public void OnTick(float dt)
		{
			if (this._optionProviders != null)
			{
				for (int i = 0; i < this._optionProviders.Count; i++)
				{
					this._optionProviders[i].OnTick(dt);
				}
			}
			if (this._areOptionValuesDirty)
			{
				this.UpdateOptionValues();
				this._areOptionValuesDirty = false;
			}
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x00033E76 File Offset: 0x00032076
		private void InitializeCallbacks()
		{
			MultiplayerAdminPanelOptionBaseVM.OnOptionRefreshed += this.OnOptionChanged;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x00033E89 File Offset: 0x00032089
		private void FinalizeCallbacks()
		{
			MultiplayerAdminPanelOptionBaseVM.OnOptionRefreshed -= this.OnOptionChanged;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x00033E9C File Offset: 0x0003209C
		private void InitializeOptions()
		{
			this.OptionGroups.Clear();
			if (this._optionProviders != null)
			{
				foreach (IAdminPanelOptionProvider adminPanelOptionProvider in this._optionProviders)
				{
					foreach (IAdminPanelOptionGroup optionGroup in adminPanelOptionProvider.GetOptionGroups())
					{
						MultiplayerAdminPanelOptionGroupVM item = new MultiplayerAdminPanelOptionGroupVM(optionGroup, this._onCreateOptionViewModel, this._onCreateActionViewModel);
						this.OptionGroups.Add(item);
					}
				}
			}
			this.UpdateOptionValues();
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x00033F58 File Offset: 0x00032158
		private void OnOptionChanged(MultiplayerAdminPanelOptionBaseVM option)
		{
			this._areOptionValuesDirty = true;
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x00033F64 File Offset: 0x00032164
		private void UpdateOptionValues()
		{
			bool isApplyDisabled = false;
			foreach (MultiplayerAdminPanelOptionGroupVM multiplayerAdminPanelOptionGroupVM in this.OptionGroups)
			{
				foreach (MultiplayerAdminPanelOptionBaseVM multiplayerAdminPanelOptionBaseVM in multiplayerAdminPanelOptionGroupVM.Options)
				{
					multiplayerAdminPanelOptionBaseVM.UpdateValues();
					if (multiplayerAdminPanelOptionBaseVM.IsRequired && multiplayerAdminPanelOptionBaseVM.IsDisabled)
					{
						isApplyDisabled = true;
					}
				}
			}
			this.IsApplyDisabled = isApplyDisabled;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x00034000 File Offset: 0x00032200
		public void ExecuteApplyChanges()
		{
			if (this._optionProviders == null)
			{
				return;
			}
			foreach (IAdminPanelOptionProvider adminPanelOptionProvider in this._optionProviders)
			{
				adminPanelOptionProvider.ApplyOptions();
			}
			this._areOptionValuesDirty = true;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x00034060 File Offset: 0x00032260
		public void ExecuteCancel()
		{
			this._onEscapeMenuToggled(false);
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060010BA RID: 4282 RVA: 0x0003406E File Offset: 0x0003226E
		// (set) Token: 0x060010BB RID: 4283 RVA: 0x00034076 File Offset: 0x00032276
		[DataSourceProperty]
		public bool IsApplyDisabled
		{
			get
			{
				return this._isApplyDisabled;
			}
			set
			{
				if (value != this._isApplyDisabled)
				{
					this._isApplyDisabled = value;
					base.OnPropertyChangedWithValue(value, "IsApplyDisabled");
				}
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060010BC RID: 4284 RVA: 0x00034094 File Offset: 0x00032294
		// (set) Token: 0x060010BD RID: 4285 RVA: 0x0003409C File Offset: 0x0003229C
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

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x000340BF File Offset: 0x000322BF
		// (set) Token: 0x060010BF RID: 4287 RVA: 0x000340C7 File Offset: 0x000322C7
		[DataSourceProperty]
		public string CancelText
		{
			get
			{
				return this._cancelText;
			}
			set
			{
				if (value != this._cancelText)
				{
					this._cancelText = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelText");
				}
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x000340EA File Offset: 0x000322EA
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x000340F2 File Offset: 0x000322F2
		[DataSourceProperty]
		public string ApplyText
		{
			get
			{
				return this._applyText;
			}
			set
			{
				if (value != this._applyText)
				{
					this._applyText = value;
					base.OnPropertyChangedWithValue<string>(value, "ApplyText");
				}
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x00034115 File Offset: 0x00032315
		// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0003411D File Offset: 0x0003231D
		[DataSourceProperty]
		public string StartMissionText
		{
			get
			{
				return this._startMissionText;
			}
			set
			{
				if (value != this._startMissionText)
				{
					this._startMissionText = value;
					base.OnPropertyChangedWithValue<string>(value, "StartMissionText");
				}
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x00034140 File Offset: 0x00032340
		// (set) Token: 0x060010C5 RID: 4293 RVA: 0x00034148 File Offset: 0x00032348
		[DataSourceProperty]
		public HintViewModel ApplyDisabledHint
		{
			get
			{
				return this._applyDisabledHint;
			}
			set
			{
				if (value != this._applyDisabledHint)
				{
					this._applyDisabledHint = value;
					base.OnPropertyChangedWithValue<HintViewModel>(value, "ApplyDisabledHint");
				}
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x00034166 File Offset: 0x00032366
		// (set) Token: 0x060010C7 RID: 4295 RVA: 0x0003416E File Offset: 0x0003236E
		[DataSourceProperty]
		public MBBindingList<MultiplayerAdminPanelOptionGroupVM> OptionGroups
		{
			get
			{
				return this._optionGroups;
			}
			set
			{
				if (value != this._optionGroups)
				{
					this._optionGroups = value;
					base.OnPropertyChangedWithValue<MBBindingList<MultiplayerAdminPanelOptionGroupVM>>(value, "OptionGroups");
				}
			}
		}

		// Token: 0x040007C5 RID: 1989
		private readonly Action<bool> _onEscapeMenuToggled;

		// Token: 0x040007C6 RID: 1990
		private readonly MBReadOnlyList<IAdminPanelOptionProvider> _optionProviders;

		// Token: 0x040007C7 RID: 1991
		private readonly Func<IAdminPanelOption, MultiplayerAdminPanelOptionBaseVM> _onCreateOptionViewModel;

		// Token: 0x040007C8 RID: 1992
		private readonly Func<IAdminPanelAction, MultiplayerAdminPanelOptionBaseVM> _onCreateActionViewModel;

		// Token: 0x040007C9 RID: 1993
		private bool _areOptionValuesDirty;

		// Token: 0x040007CA RID: 1994
		private bool _isApplyDisabled;

		// Token: 0x040007CB RID: 1995
		private string _titleText;

		// Token: 0x040007CC RID: 1996
		private string _cancelText;

		// Token: 0x040007CD RID: 1997
		private string _applyText;

		// Token: 0x040007CE RID: 1998
		private string _startMissionText;

		// Token: 0x040007CF RID: 1999
		private HintViewModel _applyDisabledHint;

		// Token: 0x040007D0 RID: 2000
		private MBBindingList<MultiplayerAdminPanelOptionGroupVM> _optionGroups;
	}
}

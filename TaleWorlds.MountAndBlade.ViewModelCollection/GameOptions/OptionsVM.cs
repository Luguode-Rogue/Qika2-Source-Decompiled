using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade.Options;
using TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GameKeys;
using TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions.GamepadOptions;
using TaleWorlds.MountAndBlade.ViewModelCollection.Input;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.GameOptions
{
	// Token: 0x02000073 RID: 115
	public class OptionsVM : ViewModel
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x0001D866 File Offset: 0x0001BA66
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x0001D86E File Offset: 0x0001BA6E
		public OptionsVM.OptionsMode CurrentOptionsMode { get; private set; }

		// Token: 0x060008E6 RID: 2278 RVA: 0x0001D878 File Offset: 0x0001BA78
		public OptionsVM(bool autoHandleClose, OptionsVM.OptionsMode optionsMode, Action<KeyOptionVM> onKeybindRequest, Action onBrightnessExecute = null, Action onExposureExecute = null)
		{
			this._onKeybindRequest = onKeybindRequest;
			this._autoHandleClose = autoHandleClose;
			this.CurrentOptionsMode = optionsMode;
			this._onBrightnessExecute = onBrightnessExecute;
			this._onExposureExecute = onExposureExecute;
			this._groupedCategories = new List<GroupedOptionCategoryVM>();
			NativeOptions.RefreshOptionsData();
			bool isMultiplayer = this.CurrentOptionsMode == OptionsVM.OptionsMode.Multiplayer;
			bool isMainMenu = this.CurrentOptionsMode == OptionsVM.OptionsMode.MainMenu;
			this._gameplayOptionCategory = new GroupedOptionCategoryVM(this, new TextObject("{=2zcrC0h1}Gameplay", null), OptionsProvider.GetGameplayOptionCategory(isMainMenu, isMultiplayer), true, true);
			this._audioOptionCategory = new GroupedOptionCategoryVM(this, new TextObject("{=xebFLnH2}Audio", null), OptionsProvider.GetAudioOptionCategory(isMultiplayer), true, false);
			this._videoOptionCategory = new GroupedOptionCategoryVM(this, new TextObject("{=gamevideo}Video", null), OptionsProvider.GetVideoOptionCategory(isMainMenu, new Action(this.OnBrightnessClick), new Action(this.OnExposureClick), new Action(this.ExecuteBenchmark)), true, false);
			bool isEnabled = true;
			this._performanceOptionCategory = new GroupedOptionCategoryVM(this, new TextObject("{=fM9E7frB}Performance", null), OptionsProvider.GetPerformanceOptionCategory(isMultiplayer), isEnabled, false);
			this._groupedCategories.Add(this._videoOptionCategory);
			this._groupedCategories.Add(this._audioOptionCategory);
			this._groupedCategories.Add(this._gameplayOptionCategory);
			this._performanceManagedOptions = this._performanceOptionCategory.GetManagedOptions();
			this._gameKeyCategory = new GameKeyOptionCategoryVM(this._onKeybindRequest, OptionsProvider.GetGameKeyCategoriesList(this.CurrentOptionsMode == OptionsVM.OptionsMode.Multiplayer), OptionsProvider.GetHiddenGameKeys(ModuleHelper.IsModuleActive("NavalDLC")));
			TextObject name = new TextObject("{=SQpGQzTI}Controller", null);
			this._gamepadCategory = new GamepadOptionCategoryVM(this, name, OptionsProvider.GetControllerOptionCategory(), true, true);
			this._categories = new List<ViewModel>();
			this._categories.Add(this._videoOptionCategory);
			this._categories.Add(this._performanceOptionCategory);
			this._categories.Add(this._audioOptionCategory);
			this._categories.Add(this._gameplayOptionCategory);
			this._categories.Add(this._gameKeyCategory);
			this._categories.Add(this._gamepadCategory);
			this.SetSelectedCategory(0);
			if (onBrightnessExecute == null)
			{
				this.BrightnessPopUp = new BrightnessOptionVM(null);
			}
			if (onExposureExecute == null)
			{
				this.ExposurePopUp = new ExposureOptionVM(null);
			}
			if (Game.Current != null && this._autoHandleClose)
			{
				Game.Current.GameStateManager.RegisterActiveStateDisableRequest(this);
			}
			this._refreshRateOption = this.VideoOptions.GetOption(NativeOptions.NativeOptionsType.RefreshRate);
			this._resolutionOption = this.VideoOptions.GetOption(NativeOptions.NativeOptionsType.ScreenResolution);
			this._monitorOption = this.VideoOptions.GetOption(NativeOptions.NativeOptionsType.SelectedMonitor);
			this._displayModeOption = this.VideoOptions.GetOption(NativeOptions.NativeOptionsType.DisplayMode);
			this._overallOption = (this.PerformanceOptions.GetOption(NativeOptions.NativeOptionsType.OverAll) as StringOptionDataVM);
			this._dlssOption = this.PerformanceOptions.GetOption(NativeOptions.NativeOptionsType.DLSS);
			this._dynamicResolutionOptions = new List<GenericOptionDataVM>
			{
				this.PerformanceOptions.GetOption(NativeOptions.NativeOptionsType.DynamicResolution),
				this.PerformanceOptions.GetOption(NativeOptions.NativeOptionsType.DynamicResolutionTarget)
			};
			this.IsConsole = true;
			GroupedOptionCategoryVM performanceOptionCategory = this._performanceOptionCategory;
			if (performanceOptionCategory != null)
			{
				performanceOptionCategory.InitializeDependentConfigs(new Action<IOptionData, float>(this.UpdateDependentConfigs));
			}
			this.IsConsole = false;
			this.RefreshValues();
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Combine(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
			this._isInitialized = true;
		}

		// Token: 0x060008E7 RID: 2279 RVA: 0x0001DBDC File Offset: 0x0001BDDC
		public OptionsVM(OptionsVM.OptionsMode optionsMode, Action onClose, Action<KeyOptionVM> onKeybindRequest, Action onBrightnessExecute = null, Action onExposureExecute = null) : this(false, optionsMode, onKeybindRequest, null, null)
		{
			this._onClose = onClose;
			this._onBrightnessExecute = onBrightnessExecute;
			this._onExposureExecute = onExposureExecute;
		}

		// Token: 0x060008E8 RID: 2280 RVA: 0x0001DC00 File Offset: 0x0001BE00
		public override void RefreshValues()
		{
			base.RefreshValues();
			this.OptionsLbl = new TextObject("{=NqarFr4P}Options", null).ToString();
			this.CancelLbl = new TextObject("{=3CpNUnVl}Cancel", null).ToString();
			this.DoneLbl = new TextObject("{=WiNRdfsm}Done", null).ToString();
			this.ResetLbl = new TextObject("{=mAxXKaXp}Reset", null).ToString();
			this.VideoMemoryUsageName = Module.CurrentModule.GlobalTextManager.FindText("str_gpu_memory_usage", null).ToString();
			this.GameKeyOptionGroups.RefreshValues();
			this.GamepadOptions.RefreshValues();
			BrightnessOptionVM brightnessPopUp = this.BrightnessPopUp;
			if (brightnessPopUp != null)
			{
				brightnessPopUp.RefreshValues();
			}
			ExposureOptionVM exposurePopUp = this.ExposurePopUp;
			if (exposurePopUp != null)
			{
				exposurePopUp.RefreshValues();
			}
			this.UpdateVideoMemoryUsage();
			this._categories.ForEach(delegate(ViewModel g)
			{
				g.RefreshValues();
			});
		}

		// Token: 0x060008E9 RID: 2281 RVA: 0x0001DCF3 File Offset: 0x0001BEF3
		public void ExecuteCloseOptions()
		{
			if (this._onClose != null)
			{
				this._onClose();
			}
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0001DD08 File Offset: 0x0001BF08
		protected void OnBrightnessClick()
		{
			if (this._onBrightnessExecute == null)
			{
				this.BrightnessPopUp.Visible = true;
				return;
			}
			this._onBrightnessExecute();
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0001DD2A File Offset: 0x0001BF2A
		protected void OnExposureClick()
		{
			if (this._onExposureExecute == null)
			{
				this.ExposurePopUp.Visible = true;
				return;
			}
			this._onExposureExecute();
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0001DD4C File Offset: 0x0001BF4C
		public ViewModel GetActiveCategory()
		{
			if (this.CategoryIndex >= 0 && this.CategoryIndex < this._categories.Count)
			{
				return this._categories[this.CategoryIndex];
			}
			return null;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0001DD7D File Offset: 0x0001BF7D
		public int GetIndexOfCategory(ViewModel categoryVM)
		{
			return this._categories.IndexOf(categoryVM);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0001DD8C File Offset: 0x0001BF8C
		public float GetConfig(IOptionData data)
		{
			if (!data.IsNative())
			{
				return ManagedOptions.GetConfig((ManagedOptions.ManagedOptionsType)data.GetOptionType());
			}
			NativeOptions.NativeOptionsType nativeOptionsType = (NativeOptions.NativeOptionsType)data.GetOptionType();
			if (nativeOptionsType == NativeOptions.NativeOptionsType.OverAll)
			{
				return (float)NativeConfig.AutoGFXQuality;
			}
			return NativeOptions.GetConfig(nativeOptionsType);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001DDD0 File Offset: 0x0001BFD0
		public void SetConfig(IOptionData data, float val)
		{
			if (!this._isInitialized)
			{
				return;
			}
			this.UpdateDependentConfigs(data, val);
			this.UpdateEnabledStates();
			NativeOptions.ConfigQuality autoGFXQuality = NativeConfig.AutoGFXQuality;
			NativeOptions.ConfigQuality configQuality = this.IsManagedOptionsConflictWithOverallSettings((int)autoGFXQuality) ? NativeOptions.ConfigQuality.GFXCustom : autoGFXQuality;
			if (data.IsNative())
			{
				NativeOptions.NativeOptionsType nativeOptionsType = (NativeOptions.NativeOptionsType)data.GetOptionType();
				if (nativeOptionsType == NativeOptions.NativeOptionsType.OverAll)
				{
					if (MathF.Abs(val - (float)this._overallConfigCount) <= 0.01f)
					{
						goto IL_1AE;
					}
					Utilities.SetGraphicsPreset((int)val);
					foreach (GenericOptionDataVM genericOptionDataVM in this.VideoOptions.AllOptions)
					{
						if (!genericOptionDataVM.IsAction)
						{
							float num = genericOptionDataVM.IsNative ? this.GetDefaultOptionForOverallNativeSettings((NativeOptions.NativeOptionsType)genericOptionDataVM.GetOptionType(), (int)val) : this.GetDefaultOptionForOverallManagedSettings((ManagedOptions.ManagedOptionsType)genericOptionDataVM.GetOptionType(), (int)val);
							if (num >= 0f)
							{
								genericOptionDataVM.SetValue(num);
								genericOptionDataVM.UpdateValue();
							}
						}
					}
					using (IEnumerator<GenericOptionDataVM> enumerator = this.PerformanceOptions.AllOptions.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GenericOptionDataVM genericOptionDataVM2 = enumerator.Current;
							float num2 = genericOptionDataVM2.IsNative ? this.GetDefaultOptionForOverallNativeSettings((NativeOptions.NativeOptionsType)genericOptionDataVM2.GetOptionType(), (int)val) : this.GetDefaultOptionForOverallManagedSettings((ManagedOptions.ManagedOptionsType)genericOptionDataVM2.GetOptionType(), (int)val);
							if (num2 >= 0f)
							{
								genericOptionDataVM2.SetValue(num2);
								genericOptionDataVM2.UpdateValue();
							}
						}
						goto IL_1AE;
					}
				}
				if (this._overallOption != null && (this._overallOption.Selector.SelectedIndex != this._overallConfigCount || configQuality != NativeOptions.ConfigQuality.GFXCustom) && OptionsProvider.GetDefaultNativeOptions().ContainsKey(nativeOptionsType))
				{
					this._overallOption.Selector.SelectedIndex = (int)configQuality;
				}
				IL_1AE:
				if (!this._isCancelling && (nativeOptionsType == NativeOptions.NativeOptionsType.SelectedAdapter || nativeOptionsType == NativeOptions.NativeOptionsType.SoundDevice))
				{
					InformationManager.ShowInquiry(new InquiryData(Module.CurrentModule.GlobalTextManager.FindText("str_option_restart_required", null).ToString(), Module.CurrentModule.GlobalTextManager.FindText("str_option_restart_required_desc", null).ToString(), true, false, Module.CurrentModule.GlobalTextManager.FindText("str_ok", null).ToString(), string.Empty, null, null, "", 0f, null, null, null), false, false);
				}
				this.UpdateVideoMemoryUsage();
				return;
			}
			ManagedOptions.ManagedOptionsType key = (ManagedOptions.ManagedOptionsType)data.GetOptionType();
			if (this._overallOption != null && (this._overallOption.Selector.SelectedIndex != this._overallConfigCount || configQuality != NativeOptions.ConfigQuality.GFXCustom) && OptionsProvider.GetDefaultManagedOptions().ContainsKey(key))
			{
				this._overallOption.Selector.SelectedIndex = (int)configQuality;
			}
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0001E080 File Offset: 0x0001C280
		private void UpdateEnabledStates()
		{
			foreach (GenericOptionDataVM genericOptionDataVM in this._groupedCategories.SelectMany((GroupedOptionCategoryVM c) => c.AllOptions))
			{
				genericOptionDataVM.UpdateEnableState();
			}
			foreach (GenericOptionDataVM genericOptionDataVM2 in this._performanceOptionCategory.AllOptions)
			{
				genericOptionDataVM2.UpdateEnableState();
			}
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0001E12C File Offset: 0x0001C32C
		private void UpdateDependentConfigs(IOptionData data, float val)
		{
			if (data.IsNative())
			{
				NativeOptions.NativeOptionsType nativeOptionsType = (NativeOptions.NativeOptionsType)data.GetOptionType();
				if (nativeOptionsType == NativeOptions.NativeOptionsType.SelectedMonitor || nativeOptionsType == NativeOptions.NativeOptionsType.DLSS)
				{
					NativeOptions.RefreshOptionsData();
					this._resolutionOption.UpdateData(false);
					this._refreshRateOption.UpdateData(false);
				}
				if (nativeOptionsType == NativeOptions.NativeOptionsType.ScreenResolution || nativeOptionsType == NativeOptions.NativeOptionsType.SelectedMonitor)
				{
					NativeOptions.RefreshOptionsData();
					this._refreshRateOption.UpdateData(false);
					if (NativeOptions.GetIsDLSSAvailable())
					{
						GenericOptionDataVM dlssOption = this._dlssOption;
						if (dlssOption == null)
						{
							return;
						}
						dlssOption.UpdateData(false);
					}
				}
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
		private bool IsManagedOptionsConflictWithOverallSettings(int overallSettingsOption)
		{
			return this._performanceManagedOptions.Any((IOptionData o) => (float)((int)o.GetValue(false)) != this.GetDefaultOptionForOverallManagedSettings((ManagedOptions.ManagedOptionsType)o.GetOptionType(), overallSettingsOption));
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0001E1E0 File Offset: 0x0001C3E0
		private float GetDefaultOptionForOverallNativeSettings(NativeOptions.NativeOptionsType option, int overallSettingsOption)
		{
			if (overallSettingsOption >= this._overallConfigCount || overallSettingsOption < 0)
			{
				return -1f;
			}
			float[] array;
			if (OptionsProvider.GetDefaultNativeOptions().TryGetValue(option, out array))
			{
				return array[overallSettingsOption];
			}
			return -1f;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0001E218 File Offset: 0x0001C418
		private float GetDefaultOptionForOverallManagedSettings(ManagedOptions.ManagedOptionsType option, int overallSettingsOption)
		{
			if (overallSettingsOption >= this._overallConfigCount || overallSettingsOption < 0)
			{
				return -1f;
			}
			float[] array;
			if (OptionsProvider.GetDefaultManagedOptions().TryGetValue(option, out array))
			{
				return array[overallSettingsOption];
			}
			return -1f;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x0001E250 File Offset: 0x0001C450
		private bool IsCategoryAvailable(ViewModel category)
		{
			GameKeyOptionCategoryVM gameKeyOptionCategoryVM;
			if ((gameKeyOptionCategoryVM = (category as GameKeyOptionCategoryVM)) != null)
			{
				return gameKeyOptionCategoryVM.IsEnabled;
			}
			GamepadOptionCategoryVM gamepadOptionCategoryVM;
			if ((gamepadOptionCategoryVM = (category as GamepadOptionCategoryVM)) != null)
			{
				return gamepadOptionCategoryVM.IsEnabled;
			}
			GroupedOptionCategoryVM groupedOptionCategoryVM;
			return (groupedOptionCategoryVM = (category as GroupedOptionCategoryVM)) == null || groupedOptionCategoryVM.IsEnabled;
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0001E291 File Offset: 0x0001C491
		private int GetPreviousAvailableCategoryIndex(int currentCategoryIndex)
		{
			if (--currentCategoryIndex < 0)
			{
				currentCategoryIndex = this._categories.Count - 1;
			}
			if (!this.IsCategoryAvailable(this._categories[currentCategoryIndex]))
			{
				return this.GetPreviousAvailableCategoryIndex(currentCategoryIndex);
			}
			return currentCategoryIndex;
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0001E2C8 File Offset: 0x0001C4C8
		public void SelectPreviousCategory()
		{
			int previousAvailableCategoryIndex = this.GetPreviousAvailableCategoryIndex(this.CategoryIndex);
			this.SetSelectedCategory(previousAvailableCategoryIndex);
		}

		// Token: 0x060008F8 RID: 2296 RVA: 0x0001E2E9 File Offset: 0x0001C4E9
		private int GetNextAvailableCategoryIndex(int currentCategoryIndex)
		{
			if (++currentCategoryIndex >= this._categories.Count)
			{
				currentCategoryIndex = 0;
			}
			if (!this.IsCategoryAvailable(this._categories[currentCategoryIndex]))
			{
				return this.GetNextAvailableCategoryIndex(currentCategoryIndex);
			}
			return currentCategoryIndex;
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0001E320 File Offset: 0x0001C520
		public void SelectNextCategory()
		{
			int nextAvailableCategoryIndex = this.GetNextAvailableCategoryIndex(this.CategoryIndex);
			this.SetSelectedCategory(nextAvailableCategoryIndex);
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0001E341 File Offset: 0x0001C541
		private void SetSelectedCategory(int index)
		{
			this.CategoryIndex = index;
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x0001E34A File Offset: 0x0001C54A
		private void OnGamepadActiveStateChanged()
		{
			if (!this.IsCategoryAvailable(this._categories[this.CategoryIndex]))
			{
				if (this.GetNextAvailableCategoryIndex(this.CategoryIndex) > this.CategoryIndex)
				{
					this.SelectNextCategory();
					return;
				}
				this.SelectPreviousCategory();
			}
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0001E388 File Offset: 0x0001C588
		public override void OnFinalize()
		{
			base.OnFinalize();
			InputKeyItemVM doneInputKey = this.DoneInputKey;
			if (doneInputKey != null)
			{
				doneInputKey.OnFinalize();
			}
			InputKeyItemVM cancelInputKey = this.CancelInputKey;
			if (cancelInputKey != null)
			{
				cancelInputKey.OnFinalize();
			}
			InputKeyItemVM previousTabInputKey = this.PreviousTabInputKey;
			if (previousTabInputKey != null)
			{
				previousTabInputKey.OnFinalize();
			}
			InputKeyItemVM nextTabInputKey = this.NextTabInputKey;
			if (nextTabInputKey != null)
			{
				nextTabInputKey.OnFinalize();
			}
			InputKeyItemVM resetInputKey = this.ResetInputKey;
			if (resetInputKey != null)
			{
				resetInputKey.OnFinalize();
			}
			GamepadOptionCategoryVM gamepadOptions = this.GamepadOptions;
			if (gamepadOptions != null)
			{
				gamepadOptions.OnFinalize();
			}
			GameKeyOptionCategoryVM gameKeyOptionGroups = this.GameKeyOptionGroups;
			if (gameKeyOptionGroups != null)
			{
				gameKeyOptionGroups.OnFinalize();
			}
			ExposureOptionVM exposurePopUp = this.ExposurePopUp;
			if (exposurePopUp != null)
			{
				exposurePopUp.OnFinalize();
			}
			BrightnessOptionVM brightnessPopUp = this.BrightnessPopUp;
			if (brightnessPopUp != null)
			{
				brightnessPopUp.OnFinalize();
			}
			Input.OnGamepadActiveStateChanged = (Action)Delegate.Remove(Input.OnGamepadActiveStateChanged, new Action(this.OnGamepadActiveStateChanged));
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001E454 File Offset: 0x0001C654
		protected void HandleCancel(bool autoHandleClose)
		{
			this._isCancelling = true;
			this._groupedCategories.ForEach(delegate(GroupedOptionCategoryVM c)
			{
				c.Cancel();
			});
			this._gameKeyCategory.Cancel();
			this._performanceOptionCategory.Cancel();
			this.CloseScreen(autoHandleClose);
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0001E4AF File Offset: 0x0001C6AF
		private void CloseScreen(bool autoHandleClose)
		{
			this.ExecuteCloseOptions();
			if (autoHandleClose)
			{
				if (Game.Current != null)
				{
					Game.Current.GameStateManager.UnregisterActiveStateDisableRequest(this);
				}
				ScreenManager.PopScreen();
			}
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0001E4D8 File Offset: 0x0001C6D8
		public void ExecuteCancel()
		{
			if (this.IsOptionsChanged())
			{
				string text = new TextObject("{=peUP9ZZj}Are you sure? You made some changes and they will be lost.", null).ToString();
				InformationManager.ShowInquiry(new InquiryData("", text, true, true, new TextObject("{=aeouhelq}Yes", null).ToString(), new TextObject("{=8OkPHu4f}No", null).ToString(), delegate()
				{
					this.HandleCancel(this._autoHandleClose);
				}, null, "", 0f, null, null, null), false, false);
				return;
			}
			this.HandleCancel(this._autoHandleClose);
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0001E55C File Offset: 0x0001C75C
		protected void OnDone()
		{
			this.ApplyChangedOptions();
			GenericOptionDataVM monitorOption = this._monitorOption;
			if (monitorOption == null || !monitorOption.IsChanged())
			{
				GenericOptionDataVM resolutionOption = this._resolutionOption;
				if (resolutionOption == null || !resolutionOption.IsChanged())
				{
					GenericOptionDataVM refreshRateOption = this._refreshRateOption;
					if (refreshRateOption == null || !refreshRateOption.IsChanged())
					{
						GenericOptionDataVM displayModeOption = this._displayModeOption;
						if (displayModeOption == null || !displayModeOption.IsChanged())
						{
							this.CloseScreen(this._autoHandleClose);
							return;
						}
					}
				}
			}
			InformationManager.ShowInquiry(new InquiryData(new TextObject("{=lCZMJt2k}Video Options Have Been Changed", null).ToString(), new TextObject("{=pK4EyTZC}Do you want to keep these settings?", null).ToString(), true, true, Module.CurrentModule.GlobalTextManager.FindText("str_ok", null).ToString(), new TextObject("{=3CpNUnVl}Cancel", null).ToString(), delegate()
			{
				GenericOptionDataVM monitorOption2 = this._monitorOption;
				if (monitorOption2 != null)
				{
					monitorOption2.ApplyValue();
				}
				GenericOptionDataVM resolutionOption2 = this._resolutionOption;
				if (resolutionOption2 != null)
				{
					resolutionOption2.ApplyValue();
				}
				GenericOptionDataVM refreshRateOption2 = this._refreshRateOption;
				if (refreshRateOption2 != null)
				{
					refreshRateOption2.ApplyValue();
				}
				GenericOptionDataVM displayModeOption2 = this._displayModeOption;
				if (displayModeOption2 != null)
				{
					displayModeOption2.ApplyValue();
				}
				this.CloseScreen(this._autoHandleClose);
			}, delegate()
			{
				GenericOptionDataVM monitorOption2 = this._monitorOption;
				if (monitorOption2 != null)
				{
					monitorOption2.Cancel();
				}
				GenericOptionDataVM resolutionOption2 = this._resolutionOption;
				if (resolutionOption2 != null)
				{
					resolutionOption2.Cancel();
				}
				GenericOptionDataVM refreshRateOption2 = this._refreshRateOption;
				if (refreshRateOption2 != null)
				{
					refreshRateOption2.Cancel();
				}
				GenericOptionDataVM displayModeOption2 = this._displayModeOption;
				if (displayModeOption2 != null)
				{
					displayModeOption2.Cancel();
				}
				NativeOptions.ApplyConfigChanges(true);
			}, "", 10f, delegate()
			{
				GenericOptionDataVM monitorOption2 = this._monitorOption;
				if (monitorOption2 != null)
				{
					monitorOption2.Cancel();
				}
				GenericOptionDataVM resolutionOption2 = this._resolutionOption;
				if (resolutionOption2 != null)
				{
					resolutionOption2.Cancel();
				}
				GenericOptionDataVM refreshRateOption2 = this._refreshRateOption;
				if (refreshRateOption2 != null)
				{
					refreshRateOption2.Cancel();
				}
				GenericOptionDataVM displayModeOption2 = this._displayModeOption;
				if (displayModeOption2 != null)
				{
					displayModeOption2.Cancel();
				}
				NativeOptions.ApplyConfigChanges(true);
			}, null, null), false, false);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001E658 File Offset: 0x0001C858
		private void ApplyChangedOptions()
		{
			int trail_amount = 0;
			int texture_budget = 0;
			int hdr = 0;
			int dof_mode = 0;
			int motion_blur = 0;
			int ssr = 0;
			int num = 0;
			int texture_filtering = 0;
			int sharpen_amount = 0;
			int dynamic_resolution_target = 0;
			IEnumerable<GenericOptionDataVM> enumerable = this._groupedCategories.SelectMany((GroupedOptionCategoryVM c) => c.AllOptions);
			foreach (GenericOptionDataVM genericOptionDataVM in enumerable)
			{
				genericOptionDataVM.UpdateValue();
				if (genericOptionDataVM.IsNative && !genericOptionDataVM.GetOptionData().IsAction())
				{
					NativeOptions.NativeOptionsType nativeOptionsType = (NativeOptions.NativeOptionsType)genericOptionDataVM.GetOptionType();
					if (nativeOptionsType <= NativeOptions.NativeOptionsType.TextureQuality)
					{
						if (nativeOptionsType <= NativeOptions.NativeOptionsType.SelectedMonitor)
						{
							if (nativeOptionsType == NativeOptions.NativeOptionsType.TrailAmount)
							{
								trail_amount = (genericOptionDataVM.IsChanged() ? 1 : 0);
								continue;
							}
							if (nativeOptionsType - NativeOptions.NativeOptionsType.DisplayMode > 1)
							{
								continue;
							}
						}
						else if (nativeOptionsType - NativeOptions.NativeOptionsType.ScreenResolution > 1)
						{
							if (nativeOptionsType == NativeOptions.NativeOptionsType.TextureBudget)
							{
								texture_budget = (genericOptionDataVM.IsChanged() ? 1 : 0);
								continue;
							}
							if (nativeOptionsType != NativeOptions.NativeOptionsType.TextureQuality)
							{
								continue;
							}
							texture_budget = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						}
					}
					else if (nativeOptionsType <= NativeOptions.NativeOptionsType.SSR)
					{
						if (nativeOptionsType == NativeOptions.NativeOptionsType.TextureFiltering)
						{
							texture_filtering = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						}
						if (nativeOptionsType == NativeOptions.NativeOptionsType.DepthOfField)
						{
							dof_mode = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						}
						if (nativeOptionsType != NativeOptions.NativeOptionsType.SSR)
						{
							continue;
						}
						ssr = (genericOptionDataVM.IsChanged() ? 1 : 0);
						continue;
					}
					else
					{
						switch (nativeOptionsType)
						{
						case NativeOptions.NativeOptionsType.Bloom:
							hdr = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						case NativeOptions.NativeOptionsType.FilmGrain:
							continue;
						case NativeOptions.NativeOptionsType.MotionBlur:
							motion_blur = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						case NativeOptions.NativeOptionsType.SharpenAmount:
							sharpen_amount = (genericOptionDataVM.IsChanged() ? 1 : 0);
							continue;
						default:
							if (nativeOptionsType != NativeOptions.NativeOptionsType.DynamicResolution)
							{
								if (nativeOptionsType != NativeOptions.NativeOptionsType.DynamicResolutionTarget)
								{
									continue;
								}
								dynamic_resolution_target = (genericOptionDataVM.IsChanged() ? 1 : 0);
								continue;
							}
							break;
						}
					}
					num = ((num == 1 || genericOptionDataVM.IsChanged()) ? 1 : 0);
				}
			}
			NativeOptions.Apply(texture_budget, sharpen_amount, hdr, dof_mode, motion_blur, ssr, num, texture_filtering, trail_amount, dynamic_resolution_target);
			SaveResult saveResult = NativeOptions.SaveConfig();
			SaveResult saveResult2 = ManagedOptions.SaveConfig();
			if (saveResult != SaveResult.Success || saveResult2 != SaveResult.Success)
			{
				SaveResult saveResult3 = (saveResult != SaveResult.Success) ? saveResult : saveResult2;
				InformationManager.ShowInquiry(new InquiryData(new TextObject("{=oZrVNUOk}Error", null).ToString(), Module.CurrentModule.GlobalTextManager.FindText("str_config_save_result", saveResult3.ToString()).ToString(), true, false, Module.CurrentModule.GlobalTextManager.FindText("str_ok", null).ToString(), null, null, null, "", 0f, null, null, null), false, false);
			}
			this.GameKeyOptionGroups.ApplyValues();
			HotKeyManager.MarkForSave();
			enumerable = enumerable.Concat(this._performanceOptionCategory.AllOptions);
			enumerable = from x in enumerable
			where x != this._monitorOption && x != this._resolutionOption && x != this._refreshRateOption && x != this._displayModeOption
			select x;
			foreach (GenericOptionDataVM genericOptionDataVM2 in enumerable)
			{
				genericOptionDataVM2.ApplyValue();
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0001E9A8 File Offset: 0x0001CBA8
		protected void ExecuteBenchmark()
		{
			GameStateManager.StateActivateCommand = "state_string.benchmark_start";
			bool flag;
			CommandLineFunctionality.CallFunction("benchmark.cpu_benchmark", "", out flag);
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0001E9D4 File Offset: 0x0001CBD4
		public void ExecuteDone()
		{
			bool flag = false;
			int currentEstimatedGPUMemoryCostMB = Utilities.GetCurrentEstimatedGPUMemoryCostMB();
			int gpumemoryMB = Utilities.GetGPUMemoryMB();
			if (!flag && gpumemoryMB <= currentEstimatedGPUMemoryCostMB)
			{
				InformationManager.ShowInquiry(new InquiryData(Module.CurrentModule.GlobalTextManager.FindText("str_gpu_memory_caution_title", null).ToString(), Module.CurrentModule.GlobalTextManager.FindText("str_gpu_memory_caution_text", null).ToString(), true, false, Module.CurrentModule.GlobalTextManager.FindText("str_ok", null).ToString(), null, delegate()
				{
					this.OnDone();
				}, null, "", 0f, null, null, null), false, false);
				return;
			}
			this.OnDone();
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0001EA74 File Offset: 0x0001CC74
		protected void ExecuteReset()
		{
			InformationManager.ShowInquiry(new InquiryData("", new TextObject("{=cDzWYQrz}Reset to default settings?", null).ToString(), true, true, new TextObject("{=oHaWR73d}Ok", null).ToString(), new TextObject("{=3CpNUnVl}Cancel", null).ToString(), new Action(this.OnResetToDefaults), null, "", 0f, null, null, null), false, false);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0001EAE0 File Offset: 0x0001CCE0
		public bool IsOptionsChanged()
		{
			return (this._groupedCategories.Any((GroupedOptionCategoryVM c) => c.IsChanged()) || this.GameKeyOptionGroups.IsChanged()) | this._performanceOptionCategory.IsChanged();
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0001EB33 File Offset: 0x0001CD33
		private void OnResetToDefaults()
		{
			this._groupedCategories.ForEach(delegate(GroupedOptionCategoryVM g)
			{
				g.ResetData();
			});
			this._performanceOptionCategory.ResetData();
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x0001EB6C File Offset: 0x0001CD6C
		private void UpdateVideoMemoryUsage()
		{
			int currentEstimatedGPUMemoryCostMB = Utilities.GetCurrentEstimatedGPUMemoryCostMB();
			int gpumemoryMB = Utilities.GetGPUMemoryMB();
			this.VideoMemoryUsageNormalized = (float)currentEstimatedGPUMemoryCostMB / (float)gpumemoryMB;
			TextObject textObject = Module.CurrentModule.GlobalTextManager.FindText("str_gpu_memory_usage_value_text", null);
			textObject.SetTextVariable("ESTIMATED", currentEstimatedGPUMemoryCostMB);
			textObject.SetTextVariable("TOTAL", gpumemoryMB);
			this.VideoMemoryUsageText = textObject.ToString();
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0001EBCC File Offset: 0x0001CDCC
		internal GenericOptionDataVM GetOptionItem(IOptionData option)
		{
			bool flag = Input.ControllerType.IsPlaystation();
			MBTextManager.SetTextVariable("IS_PLAYSTATION", flag ? 1 : 0);
			if (!option.IsAction())
			{
				string text = option.IsNative() ? ((NativeOptions.NativeOptionsType)option.GetOptionType()).ToString() : ((ManagedOptions.ManagedOptionsType)option.GetOptionType()).ToString();
				TextObject name = Module.CurrentModule.GlobalTextManager.FindText("str_options_type", text);
				TextObject textObject = Module.CurrentModule.GlobalTextManager.FindText("str_options_description", text);
				textObject.SetTextVariable("newline", "\n");
				if (option is IBooleanOptionData)
				{
					return new BooleanOptionDataVM(this, option as IBooleanOptionData, name, textObject)
					{
						ImageIDs = new string[]
						{
							text + "_0",
							text + "_1"
						}
					};
				}
				if (option is INumericOptionData)
				{
					return new NumericOptionDataVM(this, option as INumericOptionData, name, textObject);
				}
				if (option is ISelectionOptionData)
				{
					ISelectionOptionData selectionOptionData = option as ISelectionOptionData;
					StringOptionDataVM stringOptionDataVM = new StringOptionDataVM(this, selectionOptionData, name, textObject);
					string[] array = new string[selectionOptionData.GetSelectableOptionsLimit()];
					for (int i = 0; i < array.Length; i++)
					{
						array[i] = text + "_" + i;
					}
					stringOptionDataVM.ImageIDs = array;
					return stringOptionDataVM;
				}
				ActionOptionData actionOptionData;
				if ((actionOptionData = (option as ActionOptionData)) != null)
				{
					TextObject optionActionName = Module.CurrentModule.GlobalTextManager.FindText("str_options_type_action", text);
					return new ActionOptionDataVM(actionOptionData.OnAction, this, actionOptionData, name, optionActionName, textObject);
				}
				Debug.FailedAssert("Given option data does not match with any option type!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\GameOptions\\OptionsVM.cs", "GetOptionItem", 897);
				return null;
			}
			else
			{
				ActionOptionData actionOptionData2;
				if ((actionOptionData2 = (option as ActionOptionData)) != null)
				{
					string variation = option.GetOptionType() as string;
					TextObject optionActionName2 = Module.CurrentModule.GlobalTextManager.FindText("str_options_type_action", variation);
					TextObject name2 = Module.CurrentModule.GlobalTextManager.FindText("str_options_type", variation);
					TextObject textObject2 = Module.CurrentModule.GlobalTextManager.FindText("str_options_description", variation);
					textObject2.SetTextVariable("newline", "\n");
					return new ActionOptionDataVM(actionOptionData2.OnAction, this, actionOptionData2, name2, optionActionName2, textObject2);
				}
				Debug.FailedAssert("Given option data does not match with any option type!", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade.ViewModelCollection\\GameOptions\\OptionsVM.cs", "GetOptionItem", 920);
				return null;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000909 RID: 2313 RVA: 0x0001EE2B File Offset: 0x0001D02B
		// (set) Token: 0x0600090A RID: 2314 RVA: 0x0001EE33 File Offset: 0x0001D033
		[DataSourceProperty]
		public int CategoryIndex
		{
			get
			{
				return this._categoryIndex;
			}
			set
			{
				if (value != this._categoryIndex)
				{
					this._categoryIndex = value;
					base.OnPropertyChangedWithValue(value, "CategoryIndex");
				}
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x0001EE51 File Offset: 0x0001D051
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x0001EE59 File Offset: 0x0001D059
		[DataSourceProperty]
		public string OptionsLbl
		{
			get
			{
				return this._optionsLbl;
			}
			set
			{
				if (value != this._optionsLbl)
				{
					this._optionsLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "OptionsLbl");
				}
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0001EE7C File Offset: 0x0001D07C
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x0001EE84 File Offset: 0x0001D084
		[DataSourceProperty]
		public string CancelLbl
		{
			get
			{
				return this._cancelLbl;
			}
			set
			{
				if (value != this._cancelLbl)
				{
					this._cancelLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "CancelLbl");
				}
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001EEA7 File Offset: 0x0001D0A7
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0001EEAF File Offset: 0x0001D0AF
		[DataSourceProperty]
		public string DoneLbl
		{
			get
			{
				return this._doneLbl;
			}
			set
			{
				if (value != this._doneLbl)
				{
					this._doneLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "DoneLbl");
				}
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x0001EED2 File Offset: 0x0001D0D2
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0001EEDA File Offset: 0x0001D0DA
		[DataSourceProperty]
		public string ResetLbl
		{
			get
			{
				return this._resetLbl;
			}
			set
			{
				if (value != this._resetLbl)
				{
					this._resetLbl = value;
					base.OnPropertyChangedWithValue<string>(value, "ResetLbl");
				}
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x0001EEFD File Offset: 0x0001D0FD
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x0001EF05 File Offset: 0x0001D105
		[DataSourceProperty]
		public bool IsConsole
		{
			get
			{
				return this._isConsole;
			}
			set
			{
				if (value != this._isConsole)
				{
					this._isConsole = value;
					base.OnPropertyChangedWithValue(value, "IsConsole");
				}
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x0001EF23 File Offset: 0x0001D123
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x0001EF2B File Offset: 0x0001D12B
		public bool IsDevelopmentMode
		{
			get
			{
				return this._isDevelopmentMode;
			}
			set
			{
				if (value != this._isDevelopmentMode)
				{
					this._isDevelopmentMode = value;
					base.OnPropertyChangedWithValue(value, "IsDevelopmentMode");
				}
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x0001EF49 File Offset: 0x0001D149
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x0001EF51 File Offset: 0x0001D151
		[DataSourceProperty]
		public string VideoMemoryUsageName
		{
			get
			{
				return this._videoMemoryUsageName;
			}
			set
			{
				if (this._videoMemoryUsageName != value)
				{
					this._videoMemoryUsageName = value;
					base.OnPropertyChangedWithValue<string>(value, "VideoMemoryUsageName");
				}
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x0001EF74 File Offset: 0x0001D174
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x0001EF7C File Offset: 0x0001D17C
		[DataSourceProperty]
		public string VideoMemoryUsageText
		{
			get
			{
				return this._videoMemoryUsageText;
			}
			set
			{
				if (this._videoMemoryUsageText != value)
				{
					this._videoMemoryUsageText = value;
					base.OnPropertyChangedWithValue<string>(value, "VideoMemoryUsageText");
				}
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x0001EF9F File Offset: 0x0001D19F
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x0001EFA7 File Offset: 0x0001D1A7
		[DataSourceProperty]
		public float VideoMemoryUsageNormalized
		{
			get
			{
				return this._videoMemoryUsageNormalized;
			}
			set
			{
				if (this._videoMemoryUsageNormalized != value)
				{
					this._videoMemoryUsageNormalized = value;
					base.OnPropertyChangedWithValue(value, "VideoMemoryUsageNormalized");
				}
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x0001EFC5 File Offset: 0x0001D1C5
		[DataSourceProperty]
		public GameKeyOptionCategoryVM GameKeyOptionGroups
		{
			get
			{
				return this._gameKeyCategory;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600091E RID: 2334 RVA: 0x0001EFCD File Offset: 0x0001D1CD
		[DataSourceProperty]
		public GamepadOptionCategoryVM GamepadOptions
		{
			get
			{
				return this._gamepadCategory;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001EFD5 File Offset: 0x0001D1D5
		[DataSourceProperty]
		public GroupedOptionCategoryVM PerformanceOptions
		{
			get
			{
				return this._performanceOptionCategory;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0001EFDD File Offset: 0x0001D1DD
		[DataSourceProperty]
		public GroupedOptionCategoryVM AudioOptions
		{
			get
			{
				return this._audioOptionCategory;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0001EFE5 File Offset: 0x0001D1E5
		[DataSourceProperty]
		public GroupedOptionCategoryVM GameplayOptions
		{
			get
			{
				return this._gameplayOptionCategory;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0001EFED File Offset: 0x0001D1ED
		[DataSourceProperty]
		public GroupedOptionCategoryVM VideoOptions
		{
			get
			{
				return this._videoOptionCategory;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000923 RID: 2339 RVA: 0x0001EFF5 File Offset: 0x0001D1F5
		// (set) Token: 0x06000924 RID: 2340 RVA: 0x0001EFFD File Offset: 0x0001D1FD
		[DataSourceProperty]
		public BrightnessOptionVM BrightnessPopUp
		{
			get
			{
				return this._brightnessPopUp;
			}
			set
			{
				if (value != this._brightnessPopUp)
				{
					this._brightnessPopUp = value;
					base.OnPropertyChangedWithValue<BrightnessOptionVM>(value, "BrightnessPopUp");
				}
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000925 RID: 2341 RVA: 0x0001F01B File Offset: 0x0001D21B
		// (set) Token: 0x06000926 RID: 2342 RVA: 0x0001F023 File Offset: 0x0001D223
		[DataSourceProperty]
		public ExposureOptionVM ExposurePopUp
		{
			get
			{
				return this._exposurePopUp;
			}
			set
			{
				if (value != this._exposurePopUp)
				{
					this._exposurePopUp = value;
					base.OnPropertyChangedWithValue<ExposureOptionVM>(value, "ExposurePopUp");
				}
			}
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0001F041 File Offset: 0x0001D241
		public void SetDoneInputKey(HotKey hotkey)
		{
			this.DoneInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x0001F050 File Offset: 0x0001D250
		public void SetCancelInputKey(HotKey hotkey)
		{
			this.CancelInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0001F05F File Offset: 0x0001D25F
		public void SetPreviousTabInputKey(HotKey hotkey)
		{
			this.PreviousTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0001F06E File Offset: 0x0001D26E
		public void SetNextTabInputKey(HotKey hotkey)
		{
			this.NextTabInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0001F07D File Offset: 0x0001D27D
		public void SetResetInputKey(HotKey hotkey)
		{
			this.ResetInputKey = InputKeyItemVM.CreateFromHotKey(hotkey, true);
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0001F08C File Offset: 0x0001D28C
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x0001F094 File Offset: 0x0001D294
		public InputKeyItemVM DoneInputKey
		{
			get
			{
				return this._doneInputKey;
			}
			set
			{
				if (value != this._doneInputKey)
				{
					this._doneInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "DoneInputKey");
				}
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x0001F0B2 File Offset: 0x0001D2B2
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x0001F0BA File Offset: 0x0001D2BA
		public InputKeyItemVM CancelInputKey
		{
			get
			{
				return this._cancelInputKey;
			}
			set
			{
				if (value != this._cancelInputKey)
				{
					this._cancelInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "CancelInputKey");
				}
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0001F0D8 File Offset: 0x0001D2D8
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x0001F0E0 File Offset: 0x0001D2E0
		[DataSourceProperty]
		public InputKeyItemVM PreviousTabInputKey
		{
			get
			{
				return this._previousTabInputKey;
			}
			set
			{
				if (value != this._previousTabInputKey)
				{
					this._previousTabInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "PreviousTabInputKey");
				}
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x0001F0FE File Offset: 0x0001D2FE
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x0001F106 File Offset: 0x0001D306
		[DataSourceProperty]
		public InputKeyItemVM NextTabInputKey
		{
			get
			{
				return this._nextTabInputKey;
			}
			set
			{
				if (value != this._nextTabInputKey)
				{
					this._nextTabInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "NextTabInputKey");
				}
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0001F124 File Offset: 0x0001D324
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x0001F12C File Offset: 0x0001D32C
		[DataSourceProperty]
		public InputKeyItemVM ResetInputKey
		{
			get
			{
				return this._resetInputKey;
			}
			set
			{
				if (value != this._resetInputKey)
				{
					this._resetInputKey = value;
					base.OnPropertyChangedWithValue<InputKeyItemVM>(value, "ResetInputKey");
				}
			}
		}

		// Token: 0x040003FC RID: 1020
		private readonly Action _onClose;

		// Token: 0x040003FD RID: 1021
		private readonly Action _onBrightnessExecute;

		// Token: 0x040003FE RID: 1022
		private readonly Action _onExposureExecute;

		// Token: 0x040003FF RID: 1023
		private readonly StringOptionDataVM _overallOption;

		// Token: 0x04000400 RID: 1024
		private readonly GenericOptionDataVM _dlssOption;

		// Token: 0x04000401 RID: 1025
		private readonly List<GenericOptionDataVM> _dynamicResolutionOptions = new List<GenericOptionDataVM>();

		// Token: 0x04000402 RID: 1026
		private readonly GenericOptionDataVM _refreshRateOption;

		// Token: 0x04000403 RID: 1027
		private readonly GenericOptionDataVM _resolutionOption;

		// Token: 0x04000404 RID: 1028
		private readonly GenericOptionDataVM _monitorOption;

		// Token: 0x04000405 RID: 1029
		private readonly GenericOptionDataVM _displayModeOption;

		// Token: 0x04000406 RID: 1030
		private readonly bool _autoHandleClose;

		// Token: 0x04000407 RID: 1031
		protected readonly GroupedOptionCategoryVM _gameplayOptionCategory;

		// Token: 0x04000408 RID: 1032
		private readonly GroupedOptionCategoryVM _audioOptionCategory;

		// Token: 0x04000409 RID: 1033
		private readonly GroupedOptionCategoryVM _videoOptionCategory;

		// Token: 0x0400040A RID: 1034
		protected readonly GameKeyOptionCategoryVM _gameKeyCategory;

		// Token: 0x0400040B RID: 1035
		private readonly GamepadOptionCategoryVM _gamepadCategory;

		// Token: 0x0400040C RID: 1036
		private bool _isInitialized;

		// Token: 0x0400040D RID: 1037
		private Action<KeyOptionVM> _onKeybindRequest;

		// Token: 0x0400040E RID: 1038
		protected readonly GroupedOptionCategoryVM _performanceOptionCategory;

		// Token: 0x0400040F RID: 1039
		private readonly int _overallConfigCount = NativeSelectionOptionData.GetOptionsLimit(NativeOptions.NativeOptionsType.OverAll) - 1;

		// Token: 0x04000410 RID: 1040
		private bool _isCancelling;

		// Token: 0x04000411 RID: 1041
		private readonly IEnumerable<IOptionData> _performanceManagedOptions;

		// Token: 0x04000412 RID: 1042
		protected readonly List<GroupedOptionCategoryVM> _groupedCategories;

		// Token: 0x04000413 RID: 1043
		private readonly List<ViewModel> _categories;

		// Token: 0x04000414 RID: 1044
		private int _categoryIndex;

		// Token: 0x04000415 RID: 1045
		private string _optionsLbl;

		// Token: 0x04000416 RID: 1046
		private string _cancelLbl;

		// Token: 0x04000417 RID: 1047
		private string _doneLbl;

		// Token: 0x04000418 RID: 1048
		private string _resetLbl;

		// Token: 0x04000419 RID: 1049
		private bool _isDevelopmentMode;

		// Token: 0x0400041A RID: 1050
		private bool _isConsole;

		// Token: 0x0400041B RID: 1051
		private float _videoMemoryUsageNormalized;

		// Token: 0x0400041C RID: 1052
		private string _videoMemoryUsageName;

		// Token: 0x0400041D RID: 1053
		private string _videoMemoryUsageText;

		// Token: 0x0400041E RID: 1054
		private BrightnessOptionVM _brightnessPopUp;

		// Token: 0x0400041F RID: 1055
		private ExposureOptionVM _exposurePopUp;

		// Token: 0x04000420 RID: 1056
		private InputKeyItemVM _doneInputKey;

		// Token: 0x04000421 RID: 1057
		private InputKeyItemVM _cancelInputKey;

		// Token: 0x04000422 RID: 1058
		private InputKeyItemVM _previousTabInputKey;

		// Token: 0x04000423 RID: 1059
		private InputKeyItemVM _nextTabInputKey;

		// Token: 0x04000424 RID: 1060
		private InputKeyItemVM _resetInputKey;

		// Token: 0x02000100 RID: 256
		public enum OptionsDataType
		{
			// Token: 0x040006A6 RID: 1702
			None = -1,
			// Token: 0x040006A7 RID: 1703
			BooleanOption,
			// Token: 0x040006A8 RID: 1704
			NumericOption,
			// Token: 0x040006A9 RID: 1705
			MultipleSelectionOption = 3,
			// Token: 0x040006AA RID: 1706
			InputOption,
			// Token: 0x040006AB RID: 1707
			ActionOption
		}

		// Token: 0x02000101 RID: 257
		public enum OptionsMode
		{
			// Token: 0x040006AD RID: 1709
			MainMenu,
			// Token: 0x040006AE RID: 1710
			Singleplayer,
			// Token: 0x040006AF RID: 1711
			Multiplayer
		}
	}
}

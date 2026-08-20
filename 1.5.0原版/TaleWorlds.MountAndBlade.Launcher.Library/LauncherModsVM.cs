using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade.Launcher.Library.UserDatas;

namespace TaleWorlds.MountAndBlade.Launcher.Library
{
	// Token: 0x0200000F RID: 15
	public class LauncherModsVM : ViewModel
	{
		// Token: 0x06000079 RID: 121 RVA: 0x00003674 File Offset: 0x00001874
		public LauncherModsVM(UserDataManager userDataManager)
		{
			this._userDataManager = userDataManager;
			this._userData = this._userDataManager.UserData;
			this._modulesCache = ModuleHelper.GetModulesForLauncher();
			this._dllManager = new LauncherModsDLLManager(this._userData, this._modulesCache.SelectMany((ModuleInfo m) => m.SubModules).ToList<SubModuleInfo>());
			this.Modules = new MBBindingList<LauncherModuleVM>();
			this.IsDisabled = true;
			this.NameCategoryText = "Name";
			this.VersionCategoryText = "Version";
			if (this._dllManager.ShouldUpdateSaveData)
			{
				this._userDataManager.SaveUserData();
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000372A File Offset: 0x0000192A
		public void Refresh(bool isDisabled, bool isMultiplayer)
		{
			this.Modules.Clear();
			this.IsDisabled = isDisabled;
			this.LoadSubModules(isMultiplayer);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003748 File Offset: 0x00001948
		private void LoadSubModules(bool isMultiplayer)
		{
			this.Modules.Clear();
			UserGameTypeData userGameTypeData = isMultiplayer ? this._userData.MultiplayerData : this._userData.SingleplayerData;
			List<ModuleInfo> unorderedModList = new List<ModuleInfo>();
			using (List<UserModData>.Enumerator enumerator = userGameTypeData.ModDatas.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					UserModData mod = enumerator.Current;
					ModuleInfo moduleInfo = this._modulesCache.Find((ModuleInfo m) => m.Id == mod.Id);
					if (moduleInfo != null && !unorderedModList.Contains(moduleInfo) && this.IsVisible(isMultiplayer, moduleInfo))
					{
						unorderedModList.Add(moduleInfo);
					}
				}
			}
			foreach (ModuleInfo moduleInfo2 in this._modulesCache)
			{
				if (!unorderedModList.Contains(moduleInfo2) && this.IsVisible(isMultiplayer, moduleInfo2))
				{
					unorderedModList.Add(moduleInfo2);
				}
			}
			foreach (ModuleInfo moduleInfo3 in MBMath.TopologySort<ModuleInfo>(unorderedModList, (ModuleInfo module) => ModuleHelper.GetDependentModulesOf(unorderedModList, module)))
			{
				UserModData userModData = this._userData.GetUserModData(isMultiplayer, moduleInfo3.Id);
				bool flag;
				if (this._userDataManager.HasUserData() && userModData != null)
				{
					flag = (moduleInfo3.IsRequiredOfficial || userModData.IsSelected || userModData.IsUpdatedToBeDefault(moduleInfo3));
				}
				else
				{
					flag = (moduleInfo3.IsRequiredOfficial || moduleInfo3.IsDefault);
				}
				moduleInfo3.IsSelected = (moduleInfo3.IsNative || (flag && this.AreAllDependenciesOfModulePresent(moduleInfo3)));
				LauncherModuleVM item = new LauncherModuleVM(moduleInfo3, new Action<LauncherModuleVM, int, string>(this.ChangeLoadingOrderOf), new Action<LauncherModuleVM>(this.ChangeIsSelectedOf), new Func<ModuleInfo, bool>(this.AreAllDependenciesOfModulePresent), new Func<SubModuleInfo, LauncherDLLData>(this.GetSubModuleVerifyData));
				this.Modules.Add(item);
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003994 File Offset: 0x00001B94
		private bool IsVisible(bool isMultiplayer, ModuleInfo moduleInfo)
		{
			return moduleInfo.IsNative || (isMultiplayer && moduleInfo.HasMultiplayerCategory) || (!isMultiplayer && moduleInfo.Category == ModuleCategory.Singleplayer);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000039BC File Offset: 0x00001BBC
		private void ChangeLoadingOrderOf(LauncherModuleVM targetModule, int insertIndex, string tag)
		{
			if (insertIndex >= this.Modules.IndexOf(targetModule))
			{
				insertIndex--;
			}
			insertIndex = (int)MathF.Clamp((float)insertIndex, 0f, (float)(this.Modules.Count - 1));
			int index = this.Modules.IndexOf(targetModule);
			this.Modules.RemoveAt(index);
			this.Modules.Insert(insertIndex, targetModule);
			IEnumerable<ModuleInfo> modulesTemp = from m in this.Modules.ToList<LauncherModuleVM>()
			select m.Info;
			this.Modules.Clear();
			foreach (ModuleInfo moduleInfo in MBMath.TopologySort<ModuleInfo>(modulesTemp, (ModuleInfo module) => ModuleHelper.GetDependentModulesOf(modulesTemp, module)))
			{
				this.Modules.Add(new LauncherModuleVM(moduleInfo, new Action<LauncherModuleVM, int, string>(this.ChangeLoadingOrderOf), new Action<LauncherModuleVM>(this.ChangeIsSelectedOf), new Func<ModuleInfo, bool>(this.AreAllDependenciesOfModulePresent), new Func<SubModuleInfo, LauncherDLLData>(this.GetSubModuleVerifyData)));
			}
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003AF4 File Offset: 0x00001CF4
		private void ChangeIsSelectedOf(LauncherModuleVM targetModule)
		{
			if (!this.AreAllDependenciesOfModulePresent(targetModule.Info))
			{
				return;
			}
			targetModule.IsSelected = !targetModule.IsSelected;
			if (targetModule.IsSelected)
			{
				using (IEnumerator<LauncherModuleVM> enumerator = this.Modules.GetEnumerator())
				{
					Func<DependedModule, bool> <>9__1;
					while (enumerator.MoveNext())
					{
						LauncherModuleVM module = enumerator.Current;
						module.IsSelected = (module.IsSelected || targetModule.Info.DependedModules.Any((DependedModule d) => d.ModuleId == module.Info.Id && !d.IsOptional));
						IEnumerable<DependedModule> incompatibleModules = module.Info.IncompatibleModules;
						Func<DependedModule, bool> predicate;
						if ((predicate = <>9__1) == null)
						{
							predicate = (<>9__1 = ((DependedModule i) => i.ModuleId == targetModule.Info.Id));
						}
						if (incompatibleModules.Any(predicate))
						{
							module.IsSelected = false;
						}
					}
					return;
				}
			}
			Func<DependedModule, bool> <>9__2;
			foreach (LauncherModuleVM launcherModuleVM in this.Modules)
			{
				LauncherModuleVM launcherModuleVM2 = launcherModuleVM;
				bool isSelected = launcherModuleVM2.IsSelected;
				IEnumerable<DependedModule> dependedModules = launcherModuleVM.Info.DependedModules;
				Func<DependedModule, bool> predicate2;
				if ((predicate2 = <>9__2) == null)
				{
					predicate2 = (<>9__2 = ((DependedModule d) => d.ModuleId == targetModule.Info.Id && !d.IsOptional));
				}
				launcherModuleVM2.IsSelected = (isSelected & !dependedModules.Any(predicate2));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003C8C File Offset: 0x00001E8C
		public string ModuleListCode
		{
			get
			{
				string str = "_MODULES_";
				IEnumerable<ModuleInfo> modulesTemp = from m in this.Modules.ToList<LauncherModuleVM>()
				select m.Info;
				IList<ModuleInfo> list = MBMath.TopologySort<ModuleInfo>(modulesTemp, (ModuleInfo module) => ModuleHelper.GetDependentModulesOf(modulesTemp, module));
				for (int i = 0; i < list.Count; i++)
				{
					ModuleInfo moduleInfo = list[i];
					if (moduleInfo.IsSelected)
					{
						str = str + "*" + moduleInfo.Id;
					}
				}
				return str + "*_MODULES_";
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003D34 File Offset: 0x00001F34
		private bool AreAllDependenciesOfModulePresent(ModuleInfo info)
		{
			using (List<DependedModule>.Enumerator enumerator = info.DependedModules.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					DependedModule dependentModule = enumerator.Current;
					if (!dependentModule.IsOptional && !this._modulesCache.Any((ModuleInfo m) => m.Id == dependentModule.ModuleId))
					{
						return false;
					}
				}
			}
			for (int i = 0; i < info.IncompatibleModules.Count; i++)
			{
				DependedModule module = info.IncompatibleModules[i];
				LauncherModuleVM launcherModuleVM = this._modules.FirstOrDefault((LauncherModuleVM m) => m.Info.Id == module.ModuleId);
				if (launcherModuleVM != null && launcherModuleVM.IsSelected)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003E10 File Offset: 0x00002010
		private LauncherDLLData GetSubModuleVerifyData(SubModuleInfo subModule)
		{
			return this._dllManager.GetSubModuleVerifyData(subModule);
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00003E1E File Offset: 0x0000201E
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00003E26 File Offset: 0x00002026
		[DataSourceProperty]
		public bool IsDisabled
		{
			get
			{
				return this._isDisabledOnMultiplayer;
			}
			set
			{
				if (value != this._isDisabledOnMultiplayer)
				{
					this._isDisabledOnMultiplayer = value;
					base.OnPropertyChangedWithValue(value, "IsDisabled");
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00003E44 File Offset: 0x00002044
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00003E4C File Offset: 0x0000204C
		[DataSourceProperty]
		public string NameCategoryText
		{
			get
			{
				return this._nameCategoryText;
			}
			set
			{
				if (value != this._nameCategoryText)
				{
					this._nameCategoryText = value;
					base.OnPropertyChangedWithValue<string>(value, "NameCategoryText");
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00003E6F File Offset: 0x0000206F
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00003E77 File Offset: 0x00002077
		[DataSourceProperty]
		public string VersionCategoryText
		{
			get
			{
				return this._versionCategoryText;
			}
			set
			{
				if (value != this._versionCategoryText)
				{
					this._versionCategoryText = value;
					base.OnPropertyChangedWithValue<string>(value, "VersionCategoryText");
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003E9A File Offset: 0x0000209A
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00003EA2 File Offset: 0x000020A2
		[DataSourceProperty]
		public MBBindingList<LauncherModuleVM> Modules
		{
			get
			{
				return this._modules;
			}
			set
			{
				if (value != this._modules)
				{
					this._modules = value;
					base.OnPropertyChangedWithValue<MBBindingList<LauncherModuleVM>>(value, "Modules");
				}
			}
		}

		// Token: 0x04000041 RID: 65
		private UserData _userData;

		// Token: 0x04000042 RID: 66
		private List<ModuleInfo> _modulesCache;

		// Token: 0x04000043 RID: 67
		private UserDataManager _userDataManager;

		// Token: 0x04000044 RID: 68
		private LauncherModsDLLManager _dllManager;

		// Token: 0x04000045 RID: 69
		private MBBindingList<LauncherModuleVM> _modules;

		// Token: 0x04000046 RID: 70
		private bool _isDisabledOnMultiplayer;

		// Token: 0x04000047 RID: 71
		private string _nameCategoryText;

		// Token: 0x04000048 RID: 72
		private string _versionCategoryText;
	}
}

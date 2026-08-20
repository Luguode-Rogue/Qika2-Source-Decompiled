using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using TaleWorlds.AchievementSystem;
using TaleWorlds.ActivitySystem;
using TaleWorlds.Avatar.PlayerServices;
using TaleWorlds.Core;
using TaleWorlds.Diamond.ClientApplication;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Engine.Options;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.ObjectSystem;
using TaleWorlds.PlatformService;
using TaleWorlds.SaveSystem;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002DA RID: 730
	public sealed class Module : DotNetObject, IGameStateManagerOwner
	{
		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06002A79 RID: 10873 RVA: 0x000A217A File Offset: 0x000A037A
		// (set) Token: 0x06002A7A RID: 10874 RVA: 0x000A2181 File Offset: 0x000A0381
		public static Module CurrentModule { get; private set; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06002A7B RID: 10875 RVA: 0x000A2189 File Offset: 0x000A0389
		// (set) Token: 0x06002A7C RID: 10876 RVA: 0x000A2191 File Offset: 0x000A0391
		public GameStateManager GlobalGameStateManager { get; private set; }

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06002A7D RID: 10877 RVA: 0x000A219A File Offset: 0x000A039A
		public bool MultiplayerRequested
		{
			get
			{
				return this.StartupInfo.StartupType == GameStartupType.Multiplayer || PlatformServices.SessionInvitationType == SessionInvitationType.Multiplayer || PlatformServices.IsPlatformRequestedMultiplayer;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x000A21B9 File Offset: 0x000A03B9
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x000A21C1 File Offset: 0x000A03C1
		public bool ReturnToEditorState { get; private set; }

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x000A21CA File Offset: 0x000A03CA
		// (set) Token: 0x06002A81 RID: 10881 RVA: 0x000A21D2 File Offset: 0x000A03D2
		public bool LoadingFinished { get; private set; }

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06002A82 RID: 10882 RVA: 0x000A21DB File Offset: 0x000A03DB
		// (set) Token: 0x06002A83 RID: 10883 RVA: 0x000A21E3 File Offset: 0x000A03E3
		public GameTextManager GlobalTextManager { get; private set; }

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x000A21EC File Offset: 0x000A03EC
		// (set) Token: 0x06002A85 RID: 10885 RVA: 0x000A21F4 File Offset: 0x000A03F4
		public bool IsOnlyCoreContentEnabled { get; private set; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x000A21FD File Offset: 0x000A03FD
		// (set) Token: 0x06002A87 RID: 10887 RVA: 0x000A2205 File Offset: 0x000A0405
		public JobManager JobManager { get; private set; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06002A88 RID: 10888 RVA: 0x000A220E File Offset: 0x000A040E
		// (set) Token: 0x06002A89 RID: 10889 RVA: 0x000A2216 File Offset: 0x000A0416
		public GameStartupInfo StartupInfo { get; private set; }

		// Token: 0x06002A8A RID: 10890 RVA: 0x000A2220 File Offset: 0x000A0420
		private Module()
		{
			MBDebug.Print("Creating module...", 0, Debug.DebugColor.White, 17592186044416UL);
			this.StartupInfo = new GameStartupInfo();
			this._testContext = new TestContext();
			this._subModuleBases = new Dictionary<SubModuleInfo, MBSubModuleBase>();
			this.GlobalGameStateManager = new GameStateManager(this, GameStateManager.GameStateManagerType.Global);
			GameStateManager.Current = this.GlobalGameStateManager;
			this.GlobalTextManager = new GameTextManager();
			this.JobManager = new JobManager();
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000A22A4 File Offset: 0x000A04A4
		public MBReadOnlyList<MBSubModuleBase> CollectSubModules()
		{
			MBList<MBSubModuleBase> mblist = new MBList<MBSubModuleBase>();
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetAllModules())
			{
				if (moduleInfo.IsActive)
				{
					foreach (SubModuleInfo subModuleInfo in moduleInfo.SubModules)
					{
						MBSubModuleBase subModuleBase = this.GetSubModuleBase(subModuleInfo);
						if (subModuleBase != null)
						{
							mblist.Add(subModuleBase);
						}
					}
				}
			}
			return mblist;
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000A2350 File Offset: 0x000A0550
		internal static void CreateModule()
		{
			Module.CurrentModule = new Module();
			Utilities.SetLoadingScreenPercentage(0.4f);
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x000A2368 File Offset: 0x000A0568
		private AssemblyLoader.AssemblyLoadResult AddSubModule(SubModuleInfo subModuleInfo, Assembly subModuleAssembly)
		{
			ConstructorInfo constructor = subModuleAssembly.GetType(subModuleInfo.SubModuleClassTypeName).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, new Type[0], null);
			Dictionary<string, Type> types;
			AssemblyLoader.AssemblyLoadResult assemblyLoadResult = this.CollectModuleAssemblyTypes(subModuleInfo, subModuleAssembly, out types);
			if (assemblyLoadResult == AssemblyLoader.AssemblyLoadResult.Success)
			{
				Managed.AddTypes(types);
				MBSubModuleBase value = (MBSubModuleBase)constructor.Invoke(new object[0]);
				this._subModuleBases.Add(subModuleInfo, value);
			}
			return assemblyLoadResult;
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x000A23C8 File Offset: 0x000A05C8
		private AssemblyLoader.AssemblyLoadResult CollectModuleAssemblyTypes(SubModuleInfo subModule, Assembly moduleAssembly, out Dictionary<string, Type> types)
		{
			AssemblyLoader.AssemblyLoadResult result;
			try
			{
				types = new Dictionary<string, Type>();
				foreach (Type type in moduleAssembly.GetTypes())
				{
					if (typeof(ManagedObject).IsAssignableFrom(type) || typeof(DotNetObject).IsAssignableFrom(type))
					{
						types.Add(type.Name, type);
					}
				}
				result = AssemblyLoader.AssemblyLoadResult.Success;
			}
			catch (Exception ex)
			{
				MBDebug.Print("Error while getting types and loading" + ex.Message + "\nException: " + ex.GetType().Name, 0, Debug.DebugColor.White, 17592186044416UL);
				ReflectionTypeLoadException ex2;
				if ((ex2 = (ex as ReflectionTypeLoadException)) != null)
				{
					string text = "";
					foreach (Exception ex3 in ex2.LoaderExceptions)
					{
						MBDebug.Print("Loader Exceptions: " + ex3.Message, 0, Debug.DebugColor.White, 17592186044416UL);
						text = text + ex3.Message + Environment.NewLine;
					}
					Debug.SetCrashReportCustomString(text);
					foreach (Type type2 in ex2.Types)
					{
						if (type2 != null)
						{
							MBDebug.Print("Loaded Types: " + type2.FullName, 0, Debug.DebugColor.White, 17592186044416UL);
						}
					}
				}
				if (ex.InnerException != null)
				{
					MBDebug.Print("Inner excetion: " + ex.StackTrace, 0, Debug.DebugColor.White, 17592186044416UL);
				}
				types = null;
				result = AssemblyLoader.AssemblyLoadResult.CriticalError;
			}
			return result;
		}

		// Token: 0x06002A8F RID: 10895 RVA: 0x000A256C File Offset: 0x000A076C
		private void InitializeSubModuleBases()
		{
			Managed.AddConstructorDelegateOfClass<SpawnedItemEntity>();
			foreach (KeyValuePair<SubModuleInfo, MBSubModuleBase> keyValuePair in this._subModuleBases)
			{
				try
				{
					keyValuePair.Value.OnSubModuleLoad();
				}
				catch (Exception ex)
				{
					string text = (keyValuePair.Key != null) ? (keyValuePair.Key.Name + " (" + keyValuePair.Key.DLLName + ")") : "<unknown submodule>";
					string text2 = string.Concat(new string[]
					{
						"OnSubModuleLoad failed for ",
						text,
						": ",
						ex.GetType().Name,
						": ",
						ex.Message
					});
					if (ex.InnerException != null)
					{
						text2 = string.Concat(new string[]
						{
							text2,
							"\nInner: ",
							ex.InnerException.GetType().Name,
							": ",
							ex.InnerException.Message
						});
					}
					MBDebug.Print(text2, 0, Debug.DebugColor.White, 17592186044416UL);
					Debug.SetCrashReportCustomString(text2);
					throw new Exception();
				}
			}
		}

		// Token: 0x06002A90 RID: 10896 RVA: 0x000A26DC File Offset: 0x000A08DC
		private void OnNewModuleLoaded()
		{
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnNewModuleLoad();
			}
		}

		// Token: 0x06002A91 RID: 10897 RVA: 0x000A2734 File Offset: 0x000A0934
		private MBSubModuleBase GetSubModuleBase(SubModuleInfo subModuleInfo)
		{
			MBSubModuleBase result;
			if (this._subModuleBases.TryGetValue(subModuleInfo, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x000A2754 File Offset: 0x000A0954
		private void FinalizeSubModulesBases()
		{
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnSubModuleUnloaded();
			}
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x000A27AC File Offset: 0x000A09AC
		[MBCallback(null, false)]
		internal void LoadSingleModule(string modulePath)
		{
			List<ModuleInfo> list = new List<ModuleInfo>();
			list.Add(ModuleHelper.InitializeSingleModule(modulePath));
			LocalizedTextManager.AddLocalizationXml(modulePath);
			this.LoadSubModules(list, true);
			BannerManager.ResetAndLoad();
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x000A27E0 File Offset: 0x000A09E0
		[MBCallback(null, false)]
		internal void Initialize()
		{
			MBDebug.Print("Module Initialize begin...", 0, Debug.DebugColor.White, 17592186044416UL);
			TWParallel.InitializeAndSetImplementation(new NativeParallelDriver());
			MBSaveLoad.SetSaveDriver(new AsyncFileSaveDriver());
			this.ProcessApplicationArguments();
			this.SetWindowTitle();
			this._initialStateOptions = new List<InitialStateOption>();
			this.FillMultiplayerGameTypes();
			if (!GameNetwork.IsDedicatedServer && !MBDebug.TestModeEnabled)
			{
				MBDebug.Print("Loading platform services...", 0, Debug.DebugColor.White, 17592186044416UL);
				this.LoadPlatformServices();
			}
			string[] platformModulePaths = null;
			ModuleHelper.InitializeModules(Utilities.GetModulesNames(), platformModulePaths);
			this.LoadLocalizationXmls();
			this.GlobalTextManager.LoadDefaultTexts();
			this.IsOnlyCoreContentEnabled = Utilities.IsOnlyCoreContentEnabled();
			NativeConfig.OnConfigChanged();
			List<ModuleInfo> modules = ModuleHelper.GetModules(null);
			this.LoadSubModules(modules, false);
			MBDebug.Print("Adding trace listener...", 0, Debug.DebugColor.White, 17592186044416UL);
			MBDebug.Print("MBModuleBase Initialize begin...", 0, Debug.DebugColor.White, 17592186044416UL);
			MBDebug.Print("MBModuleBase Initialize end...", 0, Debug.DebugColor.White, 17592186044416UL);
			GameNetwork.FindGameNetworkMessages();
			GameNetwork.FindSynchedMissionObjectTypes();
			HasTableauCache.CollectTableauCacheTypes();
			MBDebug.Print("Module Initialize end...", 0, Debug.DebugColor.White, 17592186044416UL);
			MBDebug.TestModeEnabled = Utilities.CommandLineArgumentExists("/runTest");
			this.FindMissions();
			NativeOptions.ReadRGLConfigFiles();
			BannerlordConfig.Initialize();
			EngineController.ConfigChange += this.OnConfigChanged;
			EngineController.OnConstrainedStateChanged += this.OnConstrainedStateChange;
			ScreenManager.FocusGained += this.OnFocusGained;
			ScreenManager.PlatformTextRequested += this.OnPlatformTextRequested;
			PlatformServices.Instance.OnTextEnteredFromPlatform += this.OnTextEnteredFromPlatform;
			PlatformServices.Instance.OnTextCanceledFromPlatform += this.OnTextCanceledFromPlatform;
			SaveManager.InitializeGlobalDefinitionContext();
			this.EnsureAsyncJobsAreFinished();
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x000A299C File Offset: 0x000A0B9C
		private bool OnPlatformTextRequested(string initialText, string descriptionText, int maxLength, int keyboardTypeEnum)
		{
			IPlatformServices instance = PlatformServices.Instance;
			return instance != null && instance.ShowGamepadTextInput(descriptionText, initialText, (uint)maxLength, keyboardTypeEnum == 2);
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000A29B8 File Offset: 0x000A0BB8
		private void LoadLocalizationXmls()
		{
			List<string> list = new List<string>();
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetModules(null))
			{
				list.Add(moduleInfo.FolderPath);
			}
			LocalizedTextManager.LoadLocalizationXmls(list.ToArray());
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000A2A24 File Offset: 0x000A0C24
		private void SetWindowTitle()
		{
			string applicationName = Utilities.GetApplicationName();
			string text;
			if (this.StartupInfo.StartupType == GameStartupType.Singleplayer)
			{
				text = applicationName + " - Singleplayer";
			}
			else if (this.StartupInfo.StartupType == GameStartupType.Multiplayer)
			{
				text = applicationName + " - Multiplayer";
			}
			else if (this.StartupInfo.StartupType == GameStartupType.GameServer)
			{
				text = string.Concat(new object[]
				{
					"[",
					Utilities.GetCurrentProcessID(),
					"] ",
					applicationName,
					" Dedicated Server Port:",
					this.StartupInfo.ServerPort
				});
			}
			else
			{
				text = applicationName;
			}
			text = Utilities.ProcessWindowTitle(text);
			Utilities.SetWindowTitle(text);
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000A2AD6 File Offset: 0x000A0CD6
		private void EnsureAsyncJobsAreFinished()
		{
			if (!GameNetwork.IsDedicatedServer)
			{
				while (!MBMusicManager.IsCreationCompleted())
				{
					Thread.Sleep(1);
				}
			}
			if (!GameNetwork.IsDedicatedServer && !MBDebug.TestModeEnabled)
			{
				while (!AchievementManager.AchievementService.IsInitializationCompleted())
				{
					Thread.Sleep(1);
				}
			}
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x000A2B10 File Offset: 0x000A0D10
		private void ProcessApplicationArguments()
		{
			this.StartupInfo.StartupType = GameStartupType.None;
			string[] array = Utilities.GetFullCommandLineString().Split(new char[]
			{
				' '
			});
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].ToLowerInvariant();
				if (text == "/dedicatedmatchmakingserver".ToLower())
				{
					int serverPort = Convert.ToInt32(array[i + 1]);
					string serverRegion = array[i + 2];
					sbyte serverPriority = Convert.ToSByte(array[i + 3]);
					string text2 = array[i + 4];
					i += 4;
					this.StartupInfo.StartupType = GameStartupType.GameServer;
					this.StartupInfo.DedicatedServerType = DedicatedServerType.Matchmaker;
					this.StartupInfo.ServerPort = serverPort;
					this.StartupInfo.ServerRegion = serverRegion;
					this.StartupInfo.ServerPriority = serverPriority;
					this.StartupInfo.ServerGameMode = text2.Trim();
				}
				else if (text == "/dedicatedcustomserver".ToLower())
				{
					int serverPort2 = Convert.ToInt32(array[i + 1]);
					string serverRegion2 = array[i + 2];
					int permission = Convert.ToInt32(array[i + 3]);
					i += 3;
					this.StartupInfo.StartupType = GameStartupType.GameServer;
					this.StartupInfo.DedicatedServerType = DedicatedServerType.Custom;
					this.StartupInfo.ServerPort = serverPort2;
					this.StartupInfo.ServerRegion = serverRegion2;
					this.StartupInfo.Permission = permission;
				}
				else if (text == "/dedicatedcommunityserver".ToLower())
				{
					int serverPort3 = Convert.ToInt32(array[i + 1]);
					i++;
					this.StartupInfo.StartupType = GameStartupType.GameServer;
					this.StartupInfo.DedicatedServerType = DedicatedServerType.Community;
					this.StartupInfo.ServerPort = serverPort3;
				}
				else if (text == "/dedicatedcustomserverconfigfile".ToLower())
				{
					string customGameServerConfigFile = array[i + 1];
					i++;
					this.StartupInfo.CustomGameServerConfigFile = customGameServerConfigFile;
				}
				else if (text == "/dedicatedcustomservernameoverride".ToLower())
				{
					string customGameServerNameOverride = array[i + 1];
					i++;
					this.StartupInfo.CustomGameServerNameOverride = customGameServerNameOverride;
				}
				else if (text == "/dedicatedcustomserverpasswordoverride".ToLower())
				{
					string customGameServerPasswordOverride = array[i + 1];
					i++;
					this.StartupInfo.CustomGameServerPasswordOverride = customGameServerPasswordOverride;
				}
				else if (text == "/dedicatedcustomserverauthtoken".ToLower())
				{
					string customGameServerAuthToken = array[i + 1];
					i++;
					this.StartupInfo.CustomGameServerAuthToken = customGameServerAuthToken;
				}
				else if (text == "/dedicatedcustomserverDontAllowOptionalModules".ToLower())
				{
					this.StartupInfo.CustomGameServerAllowsOptionalModules = false;
				}
				else if (text == "/playerHostedDedicatedServer".ToLower())
				{
					this.StartupInfo.PlayerHostedDedicatedServer = true;
				}
				else if (text == "/singleplatform")
				{
					this.StartupInfo.IsSinglePlatformServer = true;
				}
				else if (text == "/customserverhost")
				{
					string customServerHostIP = array[i + 1];
					i++;
					this.StartupInfo.CustomServerHostIP = customServerHostIP;
				}
				else if (text == "/singleplayer".ToLower())
				{
					this.StartupInfo.StartupType = GameStartupType.Singleplayer;
				}
				else if (text == "/multiplayer".ToLower())
				{
					this.StartupInfo.StartupType = GameStartupType.Multiplayer;
				}
				else if (text == "/clientConfigurationCategory".ToLower())
				{
					ClientApplicationConfiguration.SetDefaultConfigurationCategory(array[i + 1]);
					i++;
				}
				else if (text == "/overridenusername".ToLower())
				{
					string overridenUserName = array[i + 1];
					this.StartupInfo.OverridenUserName = overridenUserName;
					i++;
				}
				else if (text.StartsWith("-PlatformInterface".ToLowerInvariant()))
				{
					this.StartupInfo.PlatformInterface = text.Split(new char[]
					{
						'='
					})[1];
				}
				else if (text.StartsWith("-epicuserid".ToLowerInvariant()))
				{
					this.StartupInfo.EpicUserId = text.Split(new char[]
					{
						'='
					})[1];
				}
				else if (text.StartsWith("-epicusername".ToLowerInvariant()))
				{
					this.StartupInfo.EpicUserName = text.Split(new char[]
					{
						'='
					})[1];
				}
				else if (text == "/continuegame".ToLower())
				{
					this.StartupInfo.IsContinueGame = true;
				}
				else if (text == "/serverbandwidthlimitmbps".ToLower())
				{
					double serverBandwidthLimitInMbps = Convert.ToDouble(array[i + 1]);
					this.StartupInfo.ServerBandwidthLimitInMbps = serverBandwidthLimitInMbps;
					i++;
				}
				else if (text == "/tickrate".ToLower())
				{
					int serverTickRate = Convert.ToInt32(array[i + 1]);
					this.StartupInfo.ServerTickRate = serverTickRate;
					i++;
				}
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000A2FB4 File Offset: 0x000A11B4
		internal void OnApplicationTick(float dt)
		{
			bool isOnlyCoreContentEnabled = this.IsOnlyCoreContentEnabled;
			this.IsOnlyCoreContentEnabled = Utilities.IsOnlyCoreContentEnabled();
			if (isOnlyCoreContentEnabled != this.IsOnlyCoreContentEnabled && isOnlyCoreContentEnabled)
			{
				InitialState initialState;
				if ((initialState = (GameStateManager.Current.ActiveState as InitialState)) != null)
				{
					Utilities.DisableCoreGame();
					InformationManager.ShowInquiry(new InquiryData(new TextObject("{=CaSafuAH}Content Download Complete", null).ToString(), new TextObject("{=1nKa4pQX}Rest of the game content has been downloaded.", null).ToString(), true, false, new TextObject("{=yS7PvrTD}OK", null).ToString(), null, delegate()
					{
						initialState.RefreshContentState();
					}, null, "", 0f, null, null, null), false, false);
				}
				else
				{
					InformationManager.ShowInquiry(new InquiryData(new TextObject("{=CaSafuAH}Content Download Complete", null).ToString(), new TextObject("{=BFhMw4bl}Rest of the game content has been downloaded. Do you want to return to the main menu?", null).ToString(), true, true, new TextObject("{=aeouhelq}Yes", null).ToString(), new TextObject("{=8OkPHu4f}No", null).ToString(), new Action(this.OnConfirmReturnToMainMenu), null, "", 0f, null, null, null), false, false);
					this._enableCoreContentOnReturnToRoot = true;
				}
			}
			if (this._synchronizationContext == null)
			{
				this._synchronizationContext = new SingleThreadedSynchronizationContext();
				SynchronizationContext.SetSynchronizationContext(this._synchronizationContext);
			}
			this._testContext.OnApplicationTick(dt);
			if (!GameNetwork.MultiplayerDisabled)
			{
				this.OnNetworkTick(dt);
			}
			if (GameStateManager.Current == null)
			{
				GameStateManager.Current = this.GlobalGameStateManager;
			}
			if (GameStateManager.Current == this.GlobalGameStateManager)
			{
				if (this.LoadingFinished && this.GlobalGameStateManager.ActiveState == null)
				{
					if (this.ReturnToEditorState)
					{
						this.ReturnToEditorState = false;
						this.SetEditorScreenAsRootScreen();
					}
					else
					{
						this.SetInitialModuleScreenAsRootScreen();
					}
				}
				this.GlobalGameStateManager.OnTick(dt);
			}
			Utilities.RunJobs();
			IPlatformServices instance = PlatformServices.Instance;
			if (instance != null)
			{
				instance.Tick(dt);
			}
			this._synchronizationContext.Tick();
			if (GameManagerBase.Current != null)
			{
				GameManagerBase.Current.OnTick(dt);
			}
			foreach (MBSubModuleBase mbsubModuleBase in this.CollectSubModules())
			{
				mbsubModuleBase.OnApplicationTick(dt);
			}
			this.JobManager.OnTick(dt);
			AvatarServices.UpdateAvatarServices(dt);
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000A31F4 File Offset: 0x000A13F4
		private void OnConfirmReturnToMainMenu()
		{
			MBGameManager.EndGame();
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x000A31FC File Offset: 0x000A13FC
		private void OnNetworkTick(float dt)
		{
			foreach (MBSubModuleBase mbsubModuleBase in this.CollectSubModules())
			{
				mbsubModuleBase.OnNetworkTick(dt);
			}
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000A3250 File Offset: 0x000A1450
		[MBCallback(null, false)]
		internal void RunTest(string commandLine)
		{
			MBDebug.Print(" TEST MODE ENABLED. Command line string: " + commandLine, 0, Debug.DebugColor.White, 17592186044416UL);
			this._testContext.RunTestAux(commandLine);
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000A327A File Offset: 0x000A147A
		[MBCallback(null, true)]
		internal void TickTest(float dt)
		{
			this._testContext.TickTest(dt);
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x000A3288 File Offset: 0x000A1488
		[MBCallback(null, false)]
		internal void OnDumpCreated()
		{
			if (TestCommonBase.BaseInstance != null)
			{
				TestCommonBase.BaseInstance.ToggleTimeoutTimer();
				TestCommonBase.BaseInstance.StartTimeoutTimer();
			}
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x000A32A5 File Offset: 0x000A14A5
		[MBCallback(null, false)]
		internal void OnDumpCreationStarted()
		{
			if (TestCommonBase.BaseInstance != null)
			{
				TestCommonBase.BaseInstance.ToggleTimeoutTimer();
			}
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000A32B8 File Offset: 0x000A14B8
		public static void GetMetaMeshPackageMapping(Dictionary<string, string> metaMeshPackageMappings)
		{
			foreach (ItemObject itemObject in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
			{
				if (itemObject.HasArmorComponent)
				{
					string value = ((itemObject.Culture != null) ? itemObject.Culture.StringId : "shared") + "_armor";
					metaMeshPackageMappings[itemObject.MultiMeshName] = value;
					metaMeshPackageMappings[itemObject.MultiMeshName + "_converted"] = value;
					metaMeshPackageMappings[itemObject.MultiMeshName + "_converted_slim"] = value;
					metaMeshPackageMappings[itemObject.MultiMeshName + "_slim"] = value;
				}
				if (itemObject.WeaponComponent != null)
				{
					string value2 = ((itemObject.Culture != null) ? itemObject.Culture.StringId : "shared") + "_weapon";
					metaMeshPackageMappings[itemObject.MultiMeshName] = value2;
					if (itemObject.HolsterMeshName != null)
					{
						metaMeshPackageMappings[itemObject.HolsterMeshName] = value2;
					}
					if (itemObject.HolsterWithWeaponMeshName != null)
					{
						metaMeshPackageMappings[itemObject.HolsterWithWeaponMeshName] = value2;
					}
				}
				if (itemObject.HasHorseComponent)
				{
					string value3 = "horses";
					metaMeshPackageMappings[itemObject.MultiMeshName] = value3;
				}
				if (itemObject.IsFood)
				{
					string value4 = "food";
					metaMeshPackageMappings[itemObject.MultiMeshName] = value4;
				}
			}
			foreach (CraftingPiece craftingPiece in Game.Current.ObjectManager.GetObjectTypeList<CraftingPiece>())
			{
				string value5 = ((craftingPiece.Culture != null) ? craftingPiece.Culture.StringId : "shared") + "_crafting";
				metaMeshPackageMappings[craftingPiece.MeshName] = value5;
			}
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000A34C8 File Offset: 0x000A16C8
		public static void GetItemMeshNames(HashSet<string> itemMeshNames)
		{
			foreach (ItemObject itemObject in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
			{
				if (!itemObject.IsCraftedWeapon)
				{
					itemMeshNames.Add(itemObject.MultiMeshName);
				}
				if (itemObject.PrimaryWeapon != null)
				{
					if (itemObject.FlyingMeshName != null && !itemObject.FlyingMeshName.IsEmpty<char>())
					{
						itemMeshNames.Add(itemObject.FlyingMeshName);
					}
					if (itemObject.HolsterMeshName != null && !itemObject.HolsterMeshName.IsEmpty<char>())
					{
						itemMeshNames.Add(itemObject.HolsterMeshName);
					}
					if (itemObject.HolsterWithWeaponMeshName != null && !itemObject.HolsterWithWeaponMeshName.IsEmpty<char>())
					{
						itemMeshNames.Add(itemObject.HolsterWithWeaponMeshName);
					}
				}
				if (itemObject.HasHorseComponent)
				{
					foreach (KeyValuePair<string, bool> keyValuePair in itemObject.HorseComponent.AdditionalMeshesNameList)
					{
						if (keyValuePair.Key != null && !keyValuePair.Key.IsEmpty<char>())
						{
							itemMeshNames.Add(keyValuePair.Key);
						}
					}
				}
			}
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000A3614 File Offset: 0x000A1814
		[MBCallback(null, false)]
		internal string GetMetaMeshPackageMapping()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Module.GetMetaMeshPackageMapping(dictionary);
			string text = "";
			foreach (string text2 in dictionary.Keys)
			{
				text = string.Concat(new string[]
				{
					text,
					text2,
					"|",
					dictionary[text2],
					","
				});
			}
			return text;
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000A36A4 File Offset: 0x000A18A4
		[MBCallback(null, false)]
		internal string GetItemMeshNames()
		{
			HashSet<string> hashSet = new HashSet<string>();
			Module.GetItemMeshNames(hashSet);
			foreach (CraftingPiece craftingPiece in MBObjectManager.Instance.GetObjectTypeList<CraftingPiece>())
			{
				hashSet.Add(craftingPiece.MeshName);
				if (craftingPiece.BladeData != null)
				{
					hashSet.Add(craftingPiece.BladeData.HolsterMeshName);
				}
			}
			foreach (BannerIconGroup bannerIconGroup in BannerManager.Instance.BannerIconGroups)
			{
				foreach (KeyValuePair<int, BannerIconData> keyValuePair in bannerIconGroup.AllIcons)
				{
					if (keyValuePair.Value.MaterialName != "")
					{
						hashSet.Add(keyValuePair.Value.MaterialName + keyValuePair.Value.TextureIndex);
					}
				}
			}
			string text = "";
			foreach (string text2 in hashSet)
			{
				if (text2 != null && !text2.IsEmpty<char>())
				{
					text = text + text2 + "#";
				}
			}
			return text;
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x000A3850 File Offset: 0x000A1A50
		[CommandLineFunctionality.CommandLineArgumentFunction("get_item_mesh_names", "module")]
		public static string GetCraftedItemMeshNames(List<string> arguments)
		{
			HashSet<string> hashSet = new HashSet<string>();
			foreach (CraftingPiece craftingPiece in MBObjectManager.Instance.GetObjectTypeList<CraftingPiece>())
			{
				hashSet.Add(craftingPiece.MeshName);
				if (craftingPiece.BladeData != null)
				{
					hashSet.Add(craftingPiece.BladeData.HolsterMeshName);
				}
			}
			string text = "";
			foreach (string text2 in hashSet)
			{
				if (text2 != null && !text2.IsEmpty<char>())
				{
					text = text + text2 + "#";
				}
			}
			return text;
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000A3928 File Offset: 0x000A1B28
		[MBCallback(null, false)]
		internal string GetHorseMaterialNames()
		{
			HashSet<string> hashSet = new HashSet<string>();
			string text = "";
			foreach (ItemObject itemObject in Game.Current.ObjectManager.GetObjectTypeList<ItemObject>())
			{
				if (itemObject.HasHorseComponent && itemObject.HorseComponent.HorseMaterialNames != null && itemObject.HorseComponent.HorseMaterialNames.Count > 0)
				{
					foreach (HorseComponent.MaterialProperty materialProperty in itemObject.HorseComponent.HorseMaterialNames)
					{
						hashSet.Add(materialProperty.Name);
					}
				}
			}
			foreach (string text2 in hashSet)
			{
				if (text2 != null && !text2.IsEmpty<char>())
				{
					text = text + text2 + "#";
				}
			}
			return text;
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x000A3A58 File Offset: 0x000A1C58
		public void SetInitialModuleScreenAsRootScreen()
		{
			if (GameStateManager.Current != this.GlobalGameStateManager)
			{
				GameStateManager.Current = this.GlobalGameStateManager;
			}
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnBeforeInitialModuleScreenSetAsRoot();
			}
			if (!GameNetwork.IsDedicatedServer)
			{
				string text = ModuleHelper.GetModuleFullPath("Native") + "Videos/TWLogo_and_Partners.ivf";
				string text2 = ModuleHelper.GetModuleFullPath("Native") + "Videos/TWLogo_and_Partners.ogg";
				if (!this._splashScreenPlayed && File.Exists(text) && (text2 == "" || File.Exists(text2)) && !Debugger.IsAttached)
				{
					VideoPlaybackState videoPlaybackState = this.GlobalGameStateManager.CreateState<VideoPlaybackState>();
					videoPlaybackState.SetStartingParameters(text, text2, string.Empty, 30f, true);
					videoPlaybackState.SetOnVideoFinisedDelegate(delegate
					{
						this.OnInitialModuleScreenActivated(true);
					});
					this.GlobalGameStateManager.CleanAndPushState(videoPlaybackState, 0);
					this._splashScreenPlayed = true;
					return;
				}
				this.OnInitialModuleScreenActivated(false);
			}
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000A3B74 File Offset: 0x000A1D74
		private void OnInitialModuleScreenActivated(bool isFromSplashScreenVideo)
		{
			Utilities.EnableGlobalLoadingWindow();
			LoadingWindow.EnableGlobalLoadingWindow();
			if (!this.StartupInfo.IsContinueGame)
			{
				this.StartupInfo.IsContinueGame = (PlatformServices.IsPlatformRequestedContinueGame && !this.IsOnlyCoreContentEnabled);
			}
			if (this._enableCoreContentOnReturnToRoot)
			{
				Utilities.DisableCoreGame();
				this._enableCoreContentOnReturnToRoot = false;
			}
			if (this.IsOnlyCoreContentEnabled && PlatformServices.SessionInvitationType == SessionInvitationType.Multiplayer)
			{
				PlatformServices.OnSessionInvitationHandled();
			}
			if (this.IsOnlyCoreContentEnabled && PlatformServices.IsPlatformRequestedMultiplayer)
			{
				PlatformServices.OnPlatformMultiplayerRequestHandled();
			}
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetModules((ModuleInfo x) => !x.IsActive))
			{
				this.ActivateModule(moduleInfo.Id);
			}
			if (this.IsOnlyCoreContentEnabled || !this.MultiplayerRequested)
			{
				this.GlobalGameStateManager.CleanAndPushState(this.GlobalGameStateManager.CreateState<InitialState>(), 0);
			}
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnInitialState();
			}
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000A3CC8 File Offset: 0x000A1EC8
		private void OnSignInStateUpdated(bool isLoggedIn, TextObject message)
		{
			if (!isLoggedIn && !(this.GlobalGameStateManager.ActiveState is ProfileSelectionState))
			{
				this.GlobalGameStateManager.CleanAndPushState(this.GlobalGameStateManager.CreateState<ProfileSelectionState>(), 0);
			}
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x000A3CF8 File Offset: 0x000A1EF8
		[MBCallback(null, false)]
		internal bool SetEditorScreenAsRootScreen()
		{
			if (GameStateManager.Current != this.GlobalGameStateManager)
			{
				GameStateManager.Current = this.GlobalGameStateManager;
			}
			if (!(this.GlobalGameStateManager.ActiveState is EditorState))
			{
				this.GlobalGameStateManager.CleanAndPushState(GameStateManager.Current.CreateState<EditorState>(), 0);
				return true;
			}
			return false;
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x000A3D48 File Offset: 0x000A1F48
		private bool CheckAssemblyForMissionMethods(Assembly assembly)
		{
			Assembly assembly2 = Assembly.GetAssembly(typeof(MissionMethod));
			if (assembly == assembly2)
			{
				return true;
			}
			AssemblyName[] referencedAssemblies = assembly.GetReferencedAssemblies();
			for (int i = 0; i < referencedAssemblies.Length; i++)
			{
				if (referencedAssemblies[i].FullName == assembly2.FullName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000A3DA0 File Offset: 0x000A1FA0
		private void FindMissions()
		{
			MBDebug.Print("Searching Mission Methods", 0, Debug.DebugColor.White, 17592186044416UL);
			this._missionInfos = new List<MissionInfo>();
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			List<Type> list = new List<Type>();
			foreach (Assembly assembly in assemblies)
			{
				if (this.CheckAssemblyForMissionMethods(assembly))
				{
					foreach (Type type in assembly.GetTypesSafe(null))
					{
						object[] customAttributesSafe = type.GetCustomAttributesSafe(typeof(MissionManager), true);
						if (customAttributesSafe != null && customAttributesSafe.Length != 0)
						{
							list.Add(type);
						}
					}
				}
			}
			MBDebug.Print("Found " + list.Count + " mission managers", 0, Debug.DebugColor.White, 17592186044416UL);
			foreach (Type type2 in list)
			{
				foreach (MethodInfo methodInfo in type2.GetMethods(BindingFlags.Static | BindingFlags.Public))
				{
					object[] customAttributesSafe2 = methodInfo.GetCustomAttributesSafe(typeof(MissionMethod), true);
					if (customAttributesSafe2 != null && customAttributesSafe2.Length != 0)
					{
						MissionMethod missionMethod = customAttributesSafe2[0] as MissionMethod;
						MissionInfo missionInfo = new MissionInfo();
						missionInfo.Creator = methodInfo;
						missionInfo.Manager = type2;
						missionInfo.UsableByEditor = missionMethod.UsableByEditor;
						missionInfo.Name = methodInfo.Name;
						if (missionInfo.Name.StartsWith("Open"))
						{
							missionInfo.Name = missionInfo.Name.Substring(4);
						}
						if (missionInfo.Name.EndsWith("Mission"))
						{
							missionInfo.Name = missionInfo.Name.Substring(0, missionInfo.Name.Length - 7);
						}
						MissionInfo missionInfo2 = missionInfo;
						missionInfo2.Name = missionInfo2.Name + "[" + type2.Name + "]";
						this._missionInfos.Add(missionInfo);
					}
				}
			}
			MBDebug.Print("Found " + this._missionInfos.Count + " missions", 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000A4028 File Offset: 0x000A2228
		[MBCallback(null, false)]
		internal string GetMissionControllerClassNames()
		{
			string text = "";
			for (int i = 0; i < this._missionInfos.Count; i++)
			{
				MissionInfo missionInfo = this._missionInfos[i];
				if (missionInfo.UsableByEditor)
				{
					text += missionInfo.Name;
					if (i + 1 != this._missionInfos.Count)
					{
						text += " ";
					}
				}
			}
			return text;
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000A4090 File Offset: 0x000A2290
		private void LoadPlatformServices()
		{
			IPlatformServices platformServices = null;
			Assembly assembly = null;
			string fullModulePath = EngineApplicationInterface.IUtil.GetFullModulePath("Native");
			PlatformInitParams platformInitParams = new PlatformInitParams();
			if (ApplicationPlatform.CurrentPlatform == Platform.WindowsSteam)
			{
				assembly = AssemblyLoader.LoadFrom(ManagedDllFolder.Name + "TaleWorlds.PlatformService.Steam.dll", true);
			}
			else if (ApplicationPlatform.CurrentPlatform == Platform.WindowsEpic)
			{
				assembly = AssemblyLoader.LoadFrom(ManagedDllFolder.Name + "TaleWorlds.PlatformService.Epic.dll", true);
				platformInitParams.Add("PlatformInterface", this.StartupInfo.PlatformInterface);
				platformInitParams.Add("EpicUserId", this.StartupInfo.EpicUserId);
				platformInitParams.Add("EpicUserName", this.StartupInfo.EpicUserName);
			}
			else if (ApplicationPlatform.CurrentPlatform == Platform.WindowsGOG)
			{
				assembly = AssemblyLoader.LoadFrom(ManagedDllFolder.Name + "TaleWorlds.PlatformService.GOG.dll", true);
				platformInitParams.Add("AchievementDataXmlPath", Path.Combine(fullModulePath, "ModuleData", "AchievementData", "gog_achievement_data.xml"));
			}
			else if (ApplicationPlatform.CurrentPlatform == Platform.GDKDesktop || ApplicationPlatform.CurrentPlatform == Platform.Durango)
			{
				assembly = AssemblyLoader.LoadFrom(ManagedDllFolder.Name + "TaleWorlds.PlatformService.GDK.dll", true);
			}
			else if (ApplicationPlatform.CurrentPlatform == Platform.Orbis)
			{
				assembly = AssemblyLoader.LoadFrom(ManagedDllFolder.Name + "TaleWorlds.PlatformService.PS.dll", true);
				platformInitParams.Add("AchievementDataXmlPath", Path.Combine(fullModulePath, "ModuleData", "AchievementData", "ps_achievement_data.xml"));
			}
			else if (ApplicationPlatform.CurrentPlatform == Platform.WindowsNoPlatform)
			{
				string userName = "TestUser" + DateTime.Now.Ticks % 10000L;
				if (!string.IsNullOrEmpty(this.StartupInfo.OverridenUserName))
				{
					userName = this.StartupInfo.OverridenUserName;
				}
				platformServices = new TestPlatformServices(userName);
			}
			if (assembly != null)
			{
				List<Type> typesSafe = assembly.GetTypesSafe(null);
				Type type = null;
				foreach (Type type2 in typesSafe)
				{
					if (type2.GetInterfaces().Contains(typeof(IPlatformServices)))
					{
						type = type2;
						break;
					}
				}
				platformServices = (IPlatformServices)type.GetConstructor(new Type[]
				{
					typeof(PlatformInitParams)
				}).Invoke(new object[]
				{
					platformInitParams
				});
			}
			if (platformServices != null)
			{
				PlatformServices.Setup(platformServices);
				PlatformServices.OnSessionInvitationAccepted = (Action<SessionInvitationType>)Delegate.Combine(PlatformServices.OnSessionInvitationAccepted, new Action<SessionInvitationType>(this.OnSessionInvitationAccepted));
				PlatformServices.OnPlatformRequestedMultiplayer = (Action)Delegate.Combine(PlatformServices.OnPlatformRequestedMultiplayer, new Action(this.OnPlatformRequestedMultiplayer));
				BannerlordFriendListService bannerlordFriendListService = new BannerlordFriendListService();
				ClanFriendListService clanFriendListService = new ClanFriendListService();
				RecentPlayersFriendListService recentPlayersFriendListService = new RecentPlayersFriendListService();
				PlatformServices.Initialize(new IFriendListService[]
				{
					bannerlordFriendListService,
					clanFriendListService,
					recentPlayersFriendListService
				});
				AchievementManager.AchievementService = platformServices.GetAchievementService();
				ActivityManager.ActivityService = platformServices.GetActivityService();
			}
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000A4374 File Offset: 0x000A2574
		private void OnSessionInvitationAccepted(SessionInvitationType targetGameType)
		{
			if (targetGameType == SessionInvitationType.Multiplayer)
			{
				if (this.IsOnlyCoreContentEnabled)
				{
					PlatformServices.OnSessionInvitationHandled();
					return;
				}
				this.JobManager.AddJob(new OnSessionInvitationAcceptedJob(targetGameType));
			}
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000A4399 File Offset: 0x000A2599
		private void OnPlatformRequestedMultiplayer()
		{
			if (this.IsOnlyCoreContentEnabled)
			{
				PlatformServices.OnPlatformMultiplayerRequestHandled();
				return;
			}
			this.JobManager.AddJob(new OnPlatformRequestedMultiplayerJob());
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000A43BC File Offset: 0x000A25BC
		private void LoadSubModules(List<ModuleInfo> modules, bool loadNewModules)
		{
			MBDebug.Print("Loading submodules...", 0, Debug.DebugColor.White, 17592186044416UL);
			foreach (ModuleInfo moduleInfo in modules)
			{
				XmlResource.GetMbprojxmls(moduleInfo.Id);
				XmlResource.GetXmlListAndApply(moduleInfo.Id);
			}
			List<SubModuleInfo> list = new List<SubModuleInfo>();
			new List<ModuleInfo>();
			foreach (ModuleInfo moduleInfo2 in modules)
			{
				foreach (SubModuleInfo subModuleInfo in moduleInfo2.SubModules)
				{
					if (this.CheckIfSubmoduleCanBeLoadable(subModuleInfo) && !this._subModuleBases.ContainsKey(subModuleInfo))
					{
						string path = Path.Combine(moduleInfo2.FolderPath, "bin", Common.ConfigName);
						string text = Path.Combine(path, subModuleInfo.DLLName);
						string text2 = ManagedDllFolder.Name + subModuleInfo.DLLName;
						MBList<ValueTuple<string, AssemblyLoader.AssemblyLoadResult>> mblist = new MBList<ValueTuple<string, AssemblyLoader.AssemblyLoadResult>>();
						foreach (string text3 in subModuleInfo.Assemblies)
						{
							string text4 = Path.Combine(path, text3);
							string text5 = ManagedDllFolder.Name + text3;
							AssemblyLoader.AssemblyLoadResult assemblyLoadResult;
							AssemblyLoader.LoadFrom(File.Exists(text4) ? text4 : text5, out assemblyLoadResult, true);
							if (assemblyLoadResult != AssemblyLoader.AssemblyLoadResult.Success)
							{
								mblist.Add(new ValueTuple<string, AssemblyLoader.AssemblyLoadResult>(text3, assemblyLoadResult));
							}
						}
						string text6 = File.Exists(text) ? text : (File.Exists(text2) ? text2 : string.Empty);
						AssemblyLoader.AssemblyLoadResult assemblyLoadResult2 = AssemblyLoader.AssemblyLoadResult.Success;
						if (!string.IsNullOrEmpty(text6))
						{
							Assembly subModuleAssembly = AssemblyLoader.LoadFrom(text6, out assemblyLoadResult2, true);
							if (assemblyLoadResult2 != AssemblyLoader.AssemblyLoadResult.CriticalError)
							{
								assemblyLoadResult2 = this.AddSubModule(subModuleInfo, subModuleAssembly);
								if (assemblyLoadResult2 == AssemblyLoader.AssemblyLoadResult.Success && loadNewModules)
								{
									list.Add(subModuleInfo);
								}
							}
							if (assemblyLoadResult2 != AssemblyLoader.AssemblyLoadResult.Success)
							{
								this.HandleSubmoduleLoadError(moduleInfo2, subModuleInfo, assemblyLoadResult2, mblist);
							}
							else if (mblist.Count > 0)
							{
								this.HandleSubmoduleLoadError(moduleInfo2, null, AssemblyLoader.AssemblyLoadResult.LoadedWithErrors, mblist);
							}
						}
						else
						{
							string lpText = "Cannot find: " + text;
							string lpCaption = "Error";
							Debug.ShowMessageBox(lpText, lpCaption, 4U);
						}
					}
				}
			}
			if (loadNewModules)
			{
				foreach (SubModuleInfo key in list)
				{
					MBSubModuleBase mbsubModuleBase = null;
					if (this._subModuleBases.TryGetValue(key, out mbsubModuleBase))
					{
						mbsubModuleBase.OnSubModuleLoad();
					}
				}
				this.OnNewModuleLoaded();
				return;
			}
			this.InitializeSubModuleBases();
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000A46D8 File Offset: 0x000A28D8
		private void HandleSubmoduleLoadError(ModuleInfo module, SubModuleInfo subModule, AssemblyLoader.AssemblyLoadResult result, MBList<ValueTuple<string, AssemblyLoader.AssemblyLoadResult>> assemblyLoadResults)
		{
			Debug.Print(module.Id + " could not be loaded correctly.", 0, Debug.DebugColor.White, 17592186044416UL);
			string lpCaption = "Error while loading " + module.Name;
			string assemblyLoadResultsMessage = this.GetAssemblyLoadResultsMessage(module, subModule, result, assemblyLoadResults);
			if (result == AssemblyLoader.AssemblyLoadResult.CriticalError)
			{
				Debug.Print(assemblyLoadResultsMessage, 0, Debug.DebugColor.White, 17592186044416UL);
				if (!module.IsOfficial)
				{
					Debug.ShowMessageBox(assemblyLoadResultsMessage, lpCaption, 256U);
				}
				throw new Exception();
			}
			if (result == AssemblyLoader.AssemblyLoadResult.LoadedWithErrors)
			{
				Debug.Print(assemblyLoadResultsMessage, 0, Debug.DebugColor.White, 17592186044416UL);
				if (!module.IsOfficial)
				{
					Debug.ShowMessageBox(assemblyLoadResultsMessage, lpCaption, 256U);
				}
			}
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000A4780 File Offset: 0x000A2980
		private string GetAssemblyLoadResultsMessage(ModuleInfo module, SubModuleInfo subModule, AssemblyLoader.AssemblyLoadResult result, MBList<ValueTuple<string, AssemblyLoader.AssemblyLoadResult>> assemblyLoadResults)
		{
			string str = (subModule != null) ? string.Concat(new string[]
			{
				"\"",
				module.Name,
				".",
				subModule.Name,
				"\" submodule"
			}) : ("\"" + module.Name + "\" module");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(str + " could not be loaded correctly due to a dependency conflict. This may cause the game to experience stability issues.");
			return stringBuilder.ToString();
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x000A47FC File Offset: 0x000A29FC
		public Type GetSubModuleType(string name)
		{
			foreach (KeyValuePair<SubModuleInfo, MBSubModuleBase> keyValuePair in this._subModuleBases)
			{
				if (keyValuePair.Key.SubModuleClassTypeName == name)
				{
					return keyValuePair.Value.GetType();
				}
			}
			return null;
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x000A4870 File Offset: 0x000A2A70
		public bool CheckIfSubmoduleCanBeLoadable(SubModuleInfo subModuleInfo)
		{
			if (subModuleInfo.Tags.Count > 0)
			{
				foreach (Tuple<SubModuleInfo.SubModuleTags, string> tuple in subModuleInfo.Tags)
				{
					if (!this.GetSubModuleValiditiy(tuple.Item1, tuple.Item2))
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x000A48E8 File Offset: 0x000A2AE8
		private bool GetSubModuleValiditiy(SubModuleInfo.SubModuleTags tag, string value)
		{
			switch (tag)
			{
			case SubModuleInfo.SubModuleTags.RejectedPlatform:
			{
				Platform platform;
				if (Enum.TryParse<Platform>(value, out platform))
				{
					return ApplicationPlatform.CurrentPlatform != platform;
				}
				break;
			}
			case SubModuleInfo.SubModuleTags.ExclusivePlatform:
			{
				Platform platform;
				if (Enum.TryParse<Platform>(value, out platform))
				{
					return ApplicationPlatform.CurrentPlatform == platform;
				}
				break;
			}
			case SubModuleInfo.SubModuleTags.DedicatedServerType:
			{
				string a = value.ToLower();
				if (a == "none")
				{
					return this.StartupInfo.DedicatedServerType == DedicatedServerType.None;
				}
				if (a == "both" || a == "all")
				{
					return this.StartupInfo.DedicatedServerType != DedicatedServerType.None;
				}
				if (a == "custom")
				{
					return this.StartupInfo.DedicatedServerType == DedicatedServerType.Custom;
				}
				if (a == "matchmaker")
				{
					return this.StartupInfo.DedicatedServerType == DedicatedServerType.Matchmaker;
				}
				if (a == "community")
				{
					return this.StartupInfo.DedicatedServerType == DedicatedServerType.Community;
				}
				break;
			}
			case SubModuleInfo.SubModuleTags.IsNoRenderModeElement:
				return value.Equals("false");
			case SubModuleInfo.SubModuleTags.DependantRuntimeLibrary:
			{
				Runtime runtime;
				if (Enum.TryParse<Runtime>(value, out runtime))
				{
					return ApplicationPlatform.CurrentRuntimeLibrary == runtime;
				}
				break;
			}
			case SubModuleInfo.SubModuleTags.PlayerHostedDedicatedServer:
			{
				string text = value.ToLower();
				if (this.StartupInfo.PlayerHostedDedicatedServer)
				{
					return text.Equals("true");
				}
				return text.Equals("false");
			}
			}
			return true;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x000A4A40 File Offset: 0x000A2C40
		[MBCallback(null, false)]
		internal static void MBThrowException()
		{
			Debug.FailedAssert("MBThrowException", "C:\\BuildAgent\\work\\mb3\\Source\\Bannerlord\\TaleWorlds.MountAndBlade\\Module.cs", "MBThrowException", 1631);
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x000A4A5B File Offset: 0x000A2C5B
		[MBCallback(null, false)]
		internal void OnEnterEditMode(bool isFirstTime)
		{
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x000A4A5F File Offset: 0x000A2C5F
		[MBCallback(null, false)]
		internal static Module GetInstance()
		{
			return Module.CurrentModule;
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x000A4A66 File Offset: 0x000A2C66
		[MBCallback(null, false)]
		internal static string GetGameStatus()
		{
			if (TestCommonBase.BaseInstance != null)
			{
				return TestCommonBase.BaseInstance.GetGameStatus();
			}
			return "";
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x000A4A80 File Offset: 0x000A2C80
		private void FinalizeModule()
		{
			if (Game.Current != null)
			{
				Game.Current.OnFinalize();
			}
			if (TestCommonBase.BaseInstance != null)
			{
				TestCommonBase.BaseInstance.OnFinalize();
			}
			this._testContext.FinalizeContext();
			MBInformationManager.Clear();
			InformationManager.Clear();
			ScreenManager.OnFinalize();
			BannerlordConfig.Save();
			this.FinalizeSubModulesBases();
			IPlatformServices instance = PlatformServices.Instance;
			if (instance != null)
			{
				instance.Terminate();
			}
			Common.MemoryCleanupGC(false);
			GC.WaitForPendingFinalizers();
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x000A4AF0 File Offset: 0x000A2CF0
		internal static void FinalizeCurrentModule()
		{
			Module.CurrentModule.FinalizeModule();
			Module.CurrentModule = null;
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x000A4B02 File Offset: 0x000A2D02
		[MBCallback(null, false)]
		internal void SetLoadingFinished()
		{
			this.LoadingFinished = true;
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x000A4B0B File Offset: 0x000A2D0B
		[MBCallback(null, false)]
		internal void OnCloseSceneEditorPresentation()
		{
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x000A4B18 File Offset: 0x000A2D18
		[MBCallback(null, false)]
		internal void OnSceneEditorModeOver()
		{
			GameStateManager.Current.PopState(0);
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x000A4B28 File Offset: 0x000A2D28
		private void OnConfigChanged()
		{
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnConfigChanged();
			}
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000A4B80 File Offset: 0x000A2D80
		private void OnConstrainedStateChange(bool isConstrained)
		{
			if (!isConstrained)
			{
				PlatformServices.Instance.OnFocusGained();
			}
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000A4B8F File Offset: 0x000A2D8F
		private void OnFocusGained()
		{
			PlatformServices.Instance.OnFocusGained();
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000A4B9B File Offset: 0x000A2D9B
		private void OnTextEnteredFromPlatform(string text)
		{
			ScreenManager.OnOnscreenKeyboardDone(text);
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000A4BA3 File Offset: 0x000A2DA3
		private void OnTextCanceledFromPlatform()
		{
			ScreenManager.OnOnscreenKeyboardCanceled();
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000A4BAA File Offset: 0x000A2DAA
		[MBCallback(null, false)]
		internal void OnSkinsXMLHasChanged()
		{
			if (this.SkinsXMLHasChanged != null)
			{
				this.SkinsXMLHasChanged();
			}
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06002AC6 RID: 10950 RVA: 0x000A4BC0 File Offset: 0x000A2DC0
		// (remove) Token: 0x06002AC7 RID: 10951 RVA: 0x000A4BF8 File Offset: 0x000A2DF8
		public event Action SkinsXMLHasChanged;

		// Token: 0x06002AC8 RID: 10952 RVA: 0x000A4C2D File Offset: 0x000A2E2D
		[MBCallback(null, false)]
		internal void OnImguiProfilerTick()
		{
			if (this.ImguiProfilerTick != null)
			{
				this.ImguiProfilerTick();
			}
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x000A4C44 File Offset: 0x000A2E44
		[MBCallback(null, false)]
		internal static string CreateProcessedSkinsXMLForNative(out string baseSkinsXmlPath)
		{
			List<string> list;
			XmlNode mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_skins", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			baseSkinsXmlPath = list[0];
			return stringWriter.ToString();
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x000A4C80 File Offset: 0x000A2E80
		[MBCallback(null, false)]
		internal static string CreateProcessedItemHolstersXMLForNative(out string baseItemHolstersPath)
		{
			List<string> list;
			XmlNode mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_item_holsters", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			baseItemHolstersPath = list[0];
			return stringWriter.ToString();
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x000A4CBC File Offset: 0x000A2EBC
		[MBCallback(null, true)]
		internal static string CreateProcessedActionSetsXMLForNative()
		{
			List<string> list;
			XmlDocument xmlDocument = MBObjectManager.GetMergedXmlForNative("soln_action_sets", out list);
			Dictionary<string, XElement> dictionary = new Dictionary<string, XElement>();
			XDocument xdocument = MBObjectManager.ToXDocument(xmlDocument);
			IEnumerable<XElement> source = xdocument.Descendants("action_set");
			for (int i = 0; i < source.Count<XElement>(); i++)
			{
				XElement xelement = source.ElementAt(i);
				string key = xelement.FirstAttribute.ToString();
				if (dictionary.ContainsKey(key))
				{
					dictionary[key].Add(xelement.Descendants());
					xelement.Remove();
					i--;
				}
				else
				{
					dictionary.Add(key, xelement);
				}
			}
			xmlDocument = MBObjectManager.ToXmlDocument(xdocument);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			xmlDocument.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x000A4D7C File Offset: 0x000A2F7C
		[MBCallback(null, true)]
		internal static string CreateProcessedActionTypesXMLForNative()
		{
			List<string> list;
			XmlDocument mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_action_types", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x000A4DB0 File Offset: 0x000A2FB0
		[MBCallback(null, true)]
		internal static string CreateProcessedAnimationsXMLForNative(out string animationsXmlPaths)
		{
			List<string> list;
			XmlNode mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_animations", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			animationsXmlPaths = "";
			for (int i = 0; i < list.Count; i++)
			{
				animationsXmlPaths += list[i];
				if (i != list.Count - 1)
				{
					animationsXmlPaths += "\n";
				}
			}
			return stringWriter.ToString();
		}

		// Token: 0x06002ACE RID: 10958 RVA: 0x000A4E24 File Offset: 0x000A3024
		[MBCallback(null, true)]
		internal static string CreateProcessedVoiceDefinitionsXMLForNative()
		{
			List<string> list;
			XmlDocument xmlDocument = MBObjectManager.GetMergedXmlForNative("soln_voice_definitions", out list);
			XDocument xdocument = MBObjectManager.ToXDocument(xmlDocument);
			XElement xelement = xdocument.Descendants("voice_type_declarations").First<XElement>();
			for (int i = 1; i < xdocument.Descendants("voice_type_declarations").Count<XElement>(); i++)
			{
				xelement.Add(xdocument.Descendants("voice_type_declarations").ElementAt(i).Descendants());
				xdocument.Descendants("voice_type_declarations").ElementAt(i).Remove();
				i--;
			}
			for (int j = 0; j < xdocument.Descendants("voice_definition").Count<XElement>(); j++)
			{
				for (int k = j + 1; k < xdocument.Descendants("voice_definition").Count<XElement>(); k++)
				{
					if (xdocument.Descendants("voice_definition").ElementAt(j).FirstAttribute.ToString() == xdocument.Descendants("voice_definition").ElementAt(k).FirstAttribute.ToString())
					{
						xdocument.Descendants("voice_definition").ElementAt(j).Add(xdocument.Descendants("voice_definition").ElementAt(k).Descendants());
						xdocument.Descendants("voice_definition").ElementAt(k).Remove();
						k--;
					}
				}
			}
			xmlDocument = MBObjectManager.ToXmlDocument(xdocument);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			xmlDocument.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x06002ACF RID: 10959 RVA: 0x000A4FE0 File Offset: 0x000A31E0
		[MBCallback(null, true)]
		internal static string CreateProcessedSoundEventDataXMLForNative()
		{
			List<string> list;
			XmlDocument mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_sound_event_data", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x000A5014 File Offset: 0x000A3214
		[MBCallback(null, true)]
		internal static string CreateProcessedSoundParamsXMLForNative()
		{
			List<string> list;
			XmlDocument mergedXmlForNative = MBObjectManager.GetMergedXmlForNative("soln_sound_parameter_data", out list);
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			mergedXmlForNative.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x000A5048 File Offset: 0x000A3248
		[MBCallback(null, false)]
		internal static string CreateProcessedModuleDataXMLForNative(string xmlType)
		{
			List<string> list;
			XmlDocument xmlDocument = MBObjectManager.GetMergedXmlForNative("soln_" + xmlType, out list);
			if (xmlType == "full_movement_sets")
			{
				XDocument xdocument = MBObjectManager.ToXDocument(xmlDocument);
				for (int i = 0; i < xdocument.Descendants("full_movement_set").Count<XElement>(); i++)
				{
					for (int j = i + 1; j < xdocument.Descendants("full_movement_set").Count<XElement>(); j++)
					{
						if (xdocument.Descendants("full_movement_set").ElementAt(i).FirstAttribute.ToString() == xdocument.Descendants("full_movement_set").ElementAt(j).FirstAttribute.ToString())
						{
							xdocument.Descendants("full_movement_set").ElementAt(i).Add(xdocument.Descendants("full_movement_set").ElementAt(j).Descendants());
							xdocument.Descendants("full_movement_set").ElementAt(j).Remove();
							j--;
						}
					}
				}
				xmlDocument = MBObjectManager.ToXmlDocument(xdocument);
			}
			StringWriter stringWriter = new StringWriter();
			XmlTextWriter w = new XmlTextWriter(stringWriter);
			xmlDocument.WriteTo(w);
			return stringWriter.ToString();
		}

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06002AD2 RID: 10962 RVA: 0x000A5198 File Offset: 0x000A3398
		// (remove) Token: 0x06002AD3 RID: 10963 RVA: 0x000A51D0 File Offset: 0x000A33D0
		public event Action ImguiProfilerTick;

		// Token: 0x06002AD4 RID: 10964 RVA: 0x000A5205 File Offset: 0x000A3405
		public void ClearStateOptions()
		{
			this._initialStateOptions.Clear();
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x000A5212 File Offset: 0x000A3412
		public void AddInitialStateOption(InitialStateOption initialStateOption)
		{
			this._initialStateOptions.Add(initialStateOption);
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x000A5220 File Offset: 0x000A3420
		public void OverrideInitialStateOption(string id, InitialStateOption newInitialStateOption)
		{
			for (int i = 0; i < this._initialStateOptions.Count; i++)
			{
				if (this._initialStateOptions[i].Id == id)
				{
					this._initialStateOptions[i] = newInitialStateOption;
					return;
				}
			}
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x000A526A File Offset: 0x000A346A
		public IEnumerable<InitialStateOption> GetInitialStateOptions()
		{
			return from s in this._initialStateOptions
			orderby s.OrderIndex
			select s;
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x000A5298 File Offset: 0x000A3498
		public InitialStateOption GetInitialStateOptionWithId(string id)
		{
			foreach (InitialStateOption initialStateOption in this._initialStateOptions)
			{
				if (initialStateOption.Id == id)
				{
					return initialStateOption;
				}
			}
			return null;
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x000A52FC File Offset: 0x000A34FC
		public void ExecuteInitialStateOptionWithId(string id)
		{
			InitialStateOption initialStateOptionWithId = this.GetInitialStateOptionWithId(id);
			if (initialStateOptionWithId != null)
			{
				initialStateOptionWithId.DoAction();
			}
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x000A531A File Offset: 0x000A351A
		public void SetCanLoadModules(bool canLoadModules)
		{
			EngineApplicationInterface.IUtil.SetCanLoadModules(canLoadModules);
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000A5327 File Offset: 0x000A3527
		void IGameStateManagerOwner.OnStateStackEmpty()
		{
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000A5329 File Offset: 0x000A3529
		void IGameStateManagerOwner.OnStateChanged(GameState oldState)
		{
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x000A532B File Offset: 0x000A352B
		public void SetEditorMissionTester(IEditorMissionTester editorMissionTester)
		{
			this._editorMissionTester = editorMissionTester;
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x000A5334 File Offset: 0x000A3534
		[MBCallback(null, false)]
		internal void StartMissionForEditor(string missionName, string sceneName, string levels)
		{
			if (this._editorMissionTester != null)
			{
				this._editorMissionTester.StartMissionForEditor(missionName, sceneName, levels);
			}
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x000A534C File Offset: 0x000A354C
		[MBCallback(null, false)]
		internal void StartMissionForReplayEditor(string missionName, string sceneName, string levels, string fileName, bool record, float startTime, float endTime)
		{
			if (this._editorMissionTester != null)
			{
				this._editorMissionTester.StartMissionForReplayEditor(missionName, sceneName, levels, fileName, record, startTime, endTime);
			}
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x000A536C File Offset: 0x000A356C
		public void StartMissionForEditorAux(string missionName, string sceneName, string levels, bool forReplay, string replayFileName, bool isRecord)
		{
			GameStateManager.Current = Game.Current.GameStateManager;
			this.ReturnToEditorState = true;
			MissionInfo missionInfo = this._missionInfos.Find((MissionInfo mi) => mi.Name == missionName);
			if (missionInfo == null)
			{
				missionInfo = this._missionInfos.Find((MissionInfo mi) => mi.Name.Contains(missionName));
			}
			if (forReplay)
			{
				missionInfo.Creator.Invoke(null, new object[]
				{
					replayFileName,
					isRecord
				});
				return;
			}
			missionInfo.Creator.Invoke(null, new object[]
			{
				sceneName,
				levels
			});
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x000A5411 File Offset: 0x000A3611
		private void FillMultiplayerGameTypes()
		{
			this._multiplayerGameModesWithNames = new Dictionary<string, MultiplayerGameMode>();
			this._multiplayerGameTypes = new MBList<MultiplayerGameTypeInfo>();
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x000A542C File Offset: 0x000A362C
		public MultiplayerGameMode GetMultiplayerGameMode(string gameType)
		{
			MultiplayerGameMode result;
			if (this._multiplayerGameModesWithNames.TryGetValue(gameType, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x000A544C File Offset: 0x000A364C
		public void AddMultiplayerGameMode(MultiplayerGameMode multiplayerGameMode)
		{
			this._multiplayerGameModesWithNames.Add(multiplayerGameMode.Name, multiplayerGameMode);
			this._multiplayerGameTypes.Add(new MultiplayerGameTypeInfo("Native", multiplayerGameMode.Name));
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x000A547B File Offset: 0x000A367B
		public MBReadOnlyList<MultiplayerGameTypeInfo> GetMultiplayerGameTypes()
		{
			return this._multiplayerGameTypes;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x000A5484 File Offset: 0x000A3684
		public bool StartMultiplayerGame(string multiplayerGameType, string scene)
		{
			MultiplayerGameMode multiplayerGameMode;
			if (this._multiplayerGameModesWithNames.TryGetValue(multiplayerGameType, out multiplayerGameMode))
			{
				multiplayerGameMode.StartMultiplayerGame(scene);
				return true;
			}
			return false;
		}

		// Token: 0x06002AE6 RID: 10982 RVA: 0x000A54AC File Offset: 0x000A36AC
		public async void ShutDownWithDelay(string reason, int seconds)
		{
			if (!this._isShuttingDown)
			{
				this._isShuttingDown = true;
				for (int i = 0; i < seconds; i++)
				{
					int num = seconds - i;
					string text = string.Concat(new object[]
					{
						"Shutting down in ",
						num,
						" seconds with reason '",
						reason,
						"'"
					});
					Debug.Print(text, 0, Debug.DebugColor.White, 17592186044416UL);
					Console.WriteLine(text);
					await Task.Delay(1000);
				}
				if (Game.Current != null)
				{
					Debug.Print("Active game exist during ShutDownWithDelay", 0, Debug.DebugColor.White, 17592186044416UL);
					MBGameManager.EndGame();
				}
				Utilities.QuitGame();
			}
		}

		// Token: 0x06002AE7 RID: 10983 RVA: 0x000A54F8 File Offset: 0x000A36F8
		public void DeactiveModule(string moduleId)
		{
			ModuleInfo moduleInfo = ModuleHelper.GetModuleInfo(moduleId);
			if (moduleInfo != null && moduleInfo.IsActive && !moduleInfo.IsNative)
			{
				Debug.Print("Deactivating Module: " + moduleId, 0, Debug.DebugColor.Green, 17592186044416UL);
				ModuleHelper.OnModuleDeactivated(moduleId);
				foreach (SubModuleInfo key in moduleInfo.SubModules)
				{
					MBSubModuleBase mbsubModuleBase;
					if (this._subModuleBases.TryGetValue(key, out mbsubModuleBase))
					{
						mbsubModuleBase.OnSubModuleDeactivated();
					}
				}
			}
		}

		// Token: 0x06002AE8 RID: 10984 RVA: 0x000A5598 File Offset: 0x000A3798
		public void ActivateModule(string moduleId)
		{
			ModuleInfo moduleInfo = ModuleHelper.GetModuleInfo(moduleId);
			if (moduleInfo != null && !moduleInfo.IsActive)
			{
				Debug.Print("Activating Module: " + moduleId, 0, Debug.DebugColor.Green, 17592186044416UL);
				ModuleHelper.OnModuleActivated(moduleId);
				foreach (SubModuleInfo key in moduleInfo.SubModules)
				{
					MBSubModuleBase mbsubModuleBase;
					if (this._subModuleBases.TryGetValue(key, out mbsubModuleBase))
					{
						mbsubModuleBase.OnSubModuleActivated();
					}
				}
			}
		}

		// Token: 0x06002AE9 RID: 10985 RVA: 0x000A5630 File Offset: 0x000A3830
		internal void OnBeforeGameStart(MBGameManager mbGameManager)
		{
			List<string> list = new List<string>();
			foreach (MBSubModuleBase mbsubModuleBase in this._subModuleBases.Values)
			{
				mbsubModuleBase.OnBeforeGameStart(mbGameManager, list);
			}
			foreach (string moduleId in list)
			{
				ModuleInfo moduleInfo = ModuleHelper.GetModuleInfo(moduleId);
				if (moduleInfo != null && moduleInfo.IsActive)
				{
					this.DeactiveModule(moduleId);
				}
			}
			MBList<ModuleInfo> mblist = new MBList<ModuleInfo>();
			foreach (ModuleInfo moduleInfo2 in ModuleHelper.GetActiveModules())
			{
				foreach (DependedModule dependedModule in moduleInfo2.DependedModules)
				{
					foreach (string text in list)
					{
						ModuleInfo moduleInfo3 = ModuleHelper.GetModuleInfo(text);
						if (moduleInfo3 != null && moduleInfo2 != moduleInfo3 && dependedModule.ModuleId == text)
						{
							mblist.Add(moduleInfo3);
						}
					}
				}
			}
			if (mblist.Any((ModuleInfo x) => !x.IsOfficial))
			{
				string.Join("\n", from x in mblist
				where !x.IsOfficial
				select x.Name);
			}
			InformationManager.ClearAllMessages();
		}

		// Token: 0x06002AEA RID: 10986 RVA: 0x000A584C File Offset: 0x000A3A4C
		internal void OnGameEnd()
		{
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetModules((ModuleInfo x) => !x.IsActive))
			{
				this.ActivateModule(moduleInfo.Id);
			}
		}

		// Token: 0x0400104B RID: 4171
		private bool _enableCoreContentOnReturnToRoot;

		// Token: 0x04001050 RID: 4176
		private List<MissionInfo> _missionInfos;

		// Token: 0x04001051 RID: 4177
		private TestContext _testContext;

		// Token: 0x04001054 RID: 4180
		private SingleThreadedSynchronizationContext _synchronizationContext;

		// Token: 0x04001055 RID: 4181
		private readonly Dictionary<SubModuleInfo, MBSubModuleBase> _subModuleBases;

		// Token: 0x04001056 RID: 4182
		private bool _splashScreenPlayed;

		// Token: 0x04001059 RID: 4185
		private List<InitialStateOption> _initialStateOptions;

		// Token: 0x0400105A RID: 4186
		private IEditorMissionTester _editorMissionTester;

		// Token: 0x0400105B RID: 4187
		private Dictionary<string, MultiplayerGameMode> _multiplayerGameModesWithNames;

		// Token: 0x0400105C RID: 4188
		private MBList<MultiplayerGameTypeInfo> _multiplayerGameTypes = new MBList<MultiplayerGameTypeInfo>();

		// Token: 0x0400105D RID: 4189
		private bool _isShuttingDown;

		// Token: 0x020005C3 RID: 1475
		public enum XmlInformationType
		{
			// Token: 0x04001F50 RID: 8016
			Parameters,
			// Token: 0x04001F51 RID: 8017
			MbObjectType
		}

		// Token: 0x020005C4 RID: 1476
		private enum StartupType
		{
			// Token: 0x04001F53 RID: 8019
			None,
			// Token: 0x04001F54 RID: 8020
			TestMode,
			// Token: 0x04001F55 RID: 8021
			GameServer,
			// Token: 0x04001F56 RID: 8022
			Singleplayer,
			// Token: 0x04001F57 RID: 8023
			Multiplayer,
			// Token: 0x04001F58 RID: 8024
			Count
		}
	}
}

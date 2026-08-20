using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.ObjectSystem;
using TaleWorlds.PlatformService;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001CC RID: 460
	public abstract class MBGameManager : GameManagerBase
	{
		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x00060755 File Offset: 0x0005E955
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x0006075D File Offset: 0x0005E95D
		public bool IsEnding { get; private set; }

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x00060766 File Offset: 0x0005E966
		public new static MBGameManager Current
		{
			get
			{
				return (MBGameManager)GameManagerBase.Current;
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x00060772 File Offset: 0x0005E972
		// (set) Token: 0x06001BBE RID: 7102 RVA: 0x0006077A File Offset: 0x0005E97A
		public bool IsLoaded { get; protected set; }

		// Token: 0x06001BBF RID: 7103 RVA: 0x00060783 File Offset: 0x0005E983
		protected MBGameManager()
		{
			this.IsEnding = false;
			NativeConfig.OnConfigChanged();
		}

		// Token: 0x06001BC0 RID: 7104 RVA: 0x000607A2 File Offset: 0x0005E9A2
		protected static void StartNewGame()
		{
			MBAPI.IMBGame.StartNew();
		}

		// Token: 0x06001BC1 RID: 7105 RVA: 0x000607AE File Offset: 0x0005E9AE
		protected static void LoadModuleData(bool isLoadGame)
		{
			MBAPI.IMBGame.LoadModuleData(isLoadGame);
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000607BC File Offset: 0x0005E9BC
		public static void StartNewGame(MBGameManager gameLoader)
		{
			Module.CurrentModule.OnBeforeGameStart(gameLoader);
			GameLoadingState gameLoadingState = GameStateManager.Current.CreateState<GameLoadingState>();
			gameLoadingState.SetLoadingParameters(gameLoader);
			GameStateManager.Current.CleanAndPushState(gameLoadingState, 0);
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000607F4 File Offset: 0x0005E9F4
		public override void BeginGameStart(Game game)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.BeginGameStart(game);
			}
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x0006084C File Offset: 0x0005EA4C
		public override void OnNewCampaignStart(Game game, object starterObject)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnCampaignStart(game, starterObject);
			}
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000608A4 File Offset: 0x0005EAA4
		public override void InitializeSubModuleGameObjects(Game game)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.InitializeSubModuleGameObjects(game);
			}
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000608FC File Offset: 0x0005EAFC
		public override void RegisterSubModuleObjects(bool isSavedCampaign)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.RegisterSubModuleObjects(isSavedCampaign);
			}
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00060954 File Offset: 0x0005EB54
		public override void RegisterSubModuleTypes()
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.RegisterSubModuleTypes();
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000609A8 File Offset: 0x0005EBA8
		public override void AfterRegisterSubModuleObjects(bool isSavedCampaign)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.AfterRegisterSubModuleObjects(isSavedCampaign);
			}
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00060A00 File Offset: 0x0005EC00
		public override void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.InitializeGameStarter(game, starterObject);
			}
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00060A58 File Offset: 0x0005EC58
		public override void OnGameInitializationFinished(Game game)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnGameInitializationFinished(game);
			}
			foreach (SkeletonScale skeletonScale in Game.Current.ObjectManager.GetObjectTypeList<SkeletonScale>())
			{
				sbyte[] array = new sbyte[skeletonScale.BoneNames.Count];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = Skeleton.GetBoneIndexFromName(skeletonScale.SkeletonModel, skeletonScale.BoneNames[i]);
				}
				skeletonScale.SetBoneIndices(array);
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x00060B38 File Offset: 0x0005ED38
		public override void OnAfterGameInitializationFinished(Game game, object initializerObject)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnAfterGameInitializationFinished(game, initializerObject);
			}
		}

		// Token: 0x06001BCC RID: 7116 RVA: 0x00060B90 File Offset: 0x0005ED90
		public override void OnGameLoaded(Game game, object initializerObject)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnGameLoaded(game, initializerObject);
			}
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x00060BE8 File Offset: 0x0005EDE8
		public override void OnAfterGameLoaded(Game game)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnAfterGameLoaded(game);
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x00060C40 File Offset: 0x0005EE40
		public override void OnNewGameCreated(Game game, object initializerObject)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnNewGameCreated(game, initializerObject);
			}
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x00060C98 File Offset: 0x0005EE98
		public override void OnGameStart(Game game, IGameStarter gameStarter)
		{
			Game.Current.MonsterMissionDataCreator = new MonsterMissionDataCreator();
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnGameStart(game, gameStarter);
			}
			Game.Current.AddGameModelsManager<MissionGameModels>(gameStarter.Models);
			Monster.GetBoneIndexWithId = new Func<string, string, sbyte>(MBActionSet.GetBoneIndexWithId);
			Monster.GetBoneHasParentBone = new Func<string, sbyte, bool>(MBActionSet.GetBoneHasParentBone);
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x00060D30 File Offset: 0x0005EF30
		public override void OnGameEnd(Game game)
		{
			foreach (MBSubModuleBase mbsubModuleBase in Module.CurrentModule.CollectSubModules())
			{
				mbsubModuleBase.OnGameEnd(game);
			}
			Module.CurrentModule.OnGameEnd();
			MissionGameModels.Clear();
			base.OnGameEnd(game);
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x00060D9C File Offset: 0x0005EF9C
		public static async void EndGame()
		{
			for (;;)
			{
				MBGameManager mbgameManager = MBGameManager.Current;
				if (mbgameManager == null || mbgameManager.IsLoaded)
				{
					break;
				}
				await Task.Delay(100);
			}
			MBGameManager mbgameManager2 = MBGameManager.Current;
			if (mbgameManager2 == null || mbgameManager2.CheckAndSetEnding())
			{
				if (Game.Current.GameStateManager != null)
				{
					while (Mission.Current != null && !(Game.Current.GameStateManager.ActiveState is MissionState))
					{
						Game.Current.GameStateManager.PopState(0);
					}
					if (Game.Current.GameStateManager.ActiveState is MissionState)
					{
						((MissionState)Game.Current.GameStateManager.ActiveState).CurrentMission.EndMission();
						while (Mission.Current != null)
						{
							await Task.Delay(1);
						}
					}
					else
					{
						Game.Current.GameStateManager.CleanStates(0);
					}
				}
			}
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x00060DCD File Offset: 0x0005EFCD
		public override void OnLoadFinished()
		{
			this.IsLoaded = true;
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x00060DD8 File Offset: 0x0005EFD8
		public bool CheckAndSetEnding()
		{
			object lockObject = this._lockObject;
			bool result;
			lock (lockObject)
			{
				if (this.IsEnding)
				{
					result = false;
				}
				else
				{
					this.IsEnding = true;
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x00060E28 File Offset: 0x0005F028
		public virtual void OnSessionInvitationAccepted(SessionInvitationType targetGameType)
		{
			if (targetGameType != SessionInvitationType.None)
			{
				MBGameManager.EndGame();
			}
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x00060E32 File Offset: 0x0005F032
		public virtual void OnPlatformRequestedMultiplayer()
		{
			MBGameManager.EndGame();
		}

		// Token: 0x06001BD6 RID: 7126 RVA: 0x00060E39 File Offset: 0x0005F039
		protected List<MbObjectXmlInformation> GetXmlInformationFromModule()
		{
			return XmlResource.XmlInformationList;
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x00060E40 File Offset: 0x0005F040
		public override float ApplicationTime
		{
			get
			{
				return MBCommon.GetApplicationTime();
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x00060E47 File Offset: 0x0005F047
		public override bool CheatMode
		{
			get
			{
				return NativeConfig.CheatMode;
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x00060E4E File Offset: 0x0005F04E
		public override bool IsDevelopmentMode
		{
			get
			{
				return NativeConfig.IsDevelopmentMode;
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x00060E55 File Offset: 0x0005F055
		public override bool IsEditModeOn
		{
			get
			{
				return MBEditor.IsEditModeOn;
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001BDB RID: 7131 RVA: 0x00060E5C File Offset: 0x0005F05C
		public override UnitSpawnPrioritizations UnitSpawnPrioritization
		{
			get
			{
				return (UnitSpawnPrioritizations)BannerlordConfig.UnitSpawnPrioritization;
			}
		}

		// Token: 0x0400091F RID: 2335
		private readonly object _lockObject = new object();
	}
}

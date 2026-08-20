using System;
using System.Collections.Generic;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001E0 RID: 480
	public abstract class MBSubModuleBase
	{
		// Token: 0x06001C6C RID: 7276 RVA: 0x00061D42 File Offset: 0x0005FF42
		protected internal virtual void OnSubModuleLoad()
		{
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x00061D44 File Offset: 0x0005FF44
		protected internal virtual void OnSubModuleUnloaded()
		{
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x00061D46 File Offset: 0x0005FF46
		protected internal virtual void OnBeforeInitialModuleScreenSetAsRoot()
		{
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x00061D48 File Offset: 0x0005FF48
		protected internal virtual void RegisterSubModuleTypes()
		{
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x00061D4A File Offset: 0x0005FF4A
		protected internal virtual void OnNewModuleLoad()
		{
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x00061D4C File Offset: 0x0005FF4C
		public virtual void OnConfigChanged()
		{
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x00061D4E File Offset: 0x0005FF4E
		protected internal virtual void OnBeforeGameStart(MBGameManager mbGameManager, List<string> disabledModules)
		{
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x00061D50 File Offset: 0x0005FF50
		protected internal virtual void OnGameStart(Game game, IGameStarter gameStarterObject)
		{
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x00061D52 File Offset: 0x0005FF52
		protected internal virtual void OnApplicationTick(float dt)
		{
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x00061D54 File Offset: 0x0005FF54
		protected internal virtual void AfterAsyncTickTick(float dt)
		{
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x00061D56 File Offset: 0x0005FF56
		protected internal virtual void InitializeGameStarter(Game game, IGameStarter starterObject)
		{
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x00061D58 File Offset: 0x0005FF58
		public virtual void OnGameLoaded(Game game, object initializerObject)
		{
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x00061D5A File Offset: 0x0005FF5A
		public virtual void OnAfterGameLoaded(Game game)
		{
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x00061D5C File Offset: 0x0005FF5C
		public virtual void OnNewGameCreated(Game game, object initializerObject)
		{
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x00061D5E File Offset: 0x0005FF5E
		public virtual void BeginGameStart(Game game)
		{
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x00061D60 File Offset: 0x0005FF60
		public virtual void OnCampaignStart(Game game, object starterObject)
		{
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x00061D62 File Offset: 0x0005FF62
		public virtual void RegisterSubModuleObjects(bool isSavedCampaign)
		{
		}

		// Token: 0x06001C7D RID: 7293 RVA: 0x00061D64 File Offset: 0x0005FF64
		public virtual void AfterRegisterSubModuleObjects(bool isSavedCampaign)
		{
		}

		// Token: 0x06001C7E RID: 7294 RVA: 0x00061D66 File Offset: 0x0005FF66
		public virtual void OnMultiplayerGameStart(Game game, object starterObject)
		{
		}

		// Token: 0x06001C7F RID: 7295 RVA: 0x00061D68 File Offset: 0x0005FF68
		public virtual void OnGameInitializationFinished(Game game)
		{
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x00061D6A File Offset: 0x0005FF6A
		public virtual void OnAfterGameInitializationFinished(Game game, object starterObject)
		{
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x00061D6C File Offset: 0x0005FF6C
		public virtual bool DoLoading(Game game)
		{
			return true;
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x00061D6F File Offset: 0x0005FF6F
		public virtual void OnGameEnd(Game game)
		{
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x00061D71 File Offset: 0x0005FF71
		public virtual void OnMissionBehaviorInitialize(Mission mission)
		{
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x00061D73 File Offset: 0x0005FF73
		public virtual void OnBeforeMissionBehaviorInitialize(Mission mission)
		{
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x00061D75 File Offset: 0x0005FF75
		public virtual void OnInitialState()
		{
		}

		// Token: 0x06001C86 RID: 7302 RVA: 0x00061D77 File Offset: 0x0005FF77
		protected internal virtual void OnNetworkTick(float dt)
		{
		}

		// Token: 0x06001C87 RID: 7303 RVA: 0x00061D79 File Offset: 0x0005FF79
		public virtual void OnSubModuleActivated()
		{
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00061D7B File Offset: 0x0005FF7B
		public virtual void OnSubModuleDeactivated()
		{
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00061D7D File Offset: 0x0005FF7D
		public virtual void InitializeSubModuleGameObjects(Game game)
		{
		}
	}
}

using System;
using Helpers;
using TaleWorlds.CampaignSystem.Conversation;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Incidents;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.ObjectSystem;

namespace TaleWorlds.CampaignSystem.GameState
{
	// Token: 0x020003B0 RID: 944
	public class MapState : GameState
	{
		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x060036F9 RID: 14073 RVA: 0x000DF255 File Offset: 0x000DD455
		// (set) Token: 0x060036FA RID: 14074 RVA: 0x000DF25D File Offset: 0x000DD45D
		public Incident NextIncident
		{
			get
			{
				return this._nextIncident;
			}
			set
			{
				this._nextIncident = value;
			}
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x060036FB RID: 14075 RVA: 0x000DF266 File Offset: 0x000DD466
		// (set) Token: 0x060036FC RID: 14076 RVA: 0x000DF26E File Offset: 0x000DD46E
		public MenuContext MenuContext
		{
			get
			{
				return this._menuContext;
			}
			private set
			{
				this._menuContext = value;
			}
		}

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x060036FD RID: 14077 RVA: 0x000DF277 File Offset: 0x000DD477
		// (set) Token: 0x060036FE RID: 14078 RVA: 0x000DF288 File Offset: 0x000DD488
		public string GameMenuId
		{
			get
			{
				return Campaign.Current.MapStateData.GameMenuId;
			}
			set
			{
				Campaign.Current.MapStateData.GameMenuId = value;
			}
		}

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x060036FF RID: 14079 RVA: 0x000DF29A File Offset: 0x000DD49A
		public bool AtMenu
		{
			get
			{
				return this.MenuContext != null;
			}
		}

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06003700 RID: 14080 RVA: 0x000DF2A5 File Offset: 0x000DD4A5
		public bool MapConversationActive
		{
			get
			{
				return this._mapConversationActive;
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06003701 RID: 14081 RVA: 0x000DF2AD File Offset: 0x000DD4AD
		// (set) Token: 0x06003702 RID: 14082 RVA: 0x000DF2B5 File Offset: 0x000DD4B5
		public IMapStateHandler Handler
		{
			get
			{
				return this._handler;
			}
			set
			{
				this._handler = value;
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06003703 RID: 14083 RVA: 0x000DF2BE File Offset: 0x000DD4BE
		public bool IsSimulationActive
		{
			get
			{
				return this._battleSimulation != null;
			}
		}

		// Token: 0x06003704 RID: 14084 RVA: 0x000DF2C9 File Offset: 0x000DD4C9
		protected override void OnIdleTick(float dt)
		{
			base.OnIdleTick(dt);
			IMapStateHandler handler = this.Handler;
			if (handler == null)
			{
				return;
			}
			handler.OnIdleTick(dt);
		}

		// Token: 0x06003705 RID: 14085 RVA: 0x000DF2E3 File Offset: 0x000DD4E3
		private void RefreshHandler()
		{
			IMapStateHandler handler = this.Handler;
			if (handler == null)
			{
				return;
			}
			handler.OnRefreshState();
		}

		// Token: 0x06003706 RID: 14086 RVA: 0x000DF2F5 File Offset: 0x000DD4F5
		public void OnJoinArmy()
		{
			this.RefreshHandler();
		}

		// Token: 0x06003707 RID: 14087 RVA: 0x000DF2FD File Offset: 0x000DD4FD
		public void OnLeaveArmy()
		{
			this.RefreshHandler();
		}

		// Token: 0x06003708 RID: 14088 RVA: 0x000DF305 File Offset: 0x000DD505
		public void OnDispersePlayerLeadedArmy()
		{
			this.RefreshHandler();
		}

		// Token: 0x06003709 RID: 14089 RVA: 0x000DF30D File Offset: 0x000DD50D
		public void OnArmyCreated(MobileParty mobileParty)
		{
			this.RefreshHandler();
		}

		// Token: 0x0600370A RID: 14090 RVA: 0x000DF315 File Offset: 0x000DD515
		public void StartIncident(Incident incident)
		{
			IMapStateHandler handler = this.Handler;
			if (handler == null)
			{
				return;
			}
			handler.OnIncidentStarted(incident);
		}

		// Token: 0x0600370B RID: 14091 RVA: 0x000DF328 File Offset: 0x000DD528
		public void OnMainPartyEncounter()
		{
			IMapStateHandler handler = this.Handler;
			if (handler == null)
			{
				return;
			}
			handler.OnMainPartyEncounter();
		}

		// Token: 0x0600370C RID: 14092 RVA: 0x000DF33C File Offset: 0x000DD53C
		public void ProcessTravel(CampaignVec2 moveTargetPoint)
		{
			MobileParty.MainParty.ForceAiNoPathMode = false;
			NavigationHelper.EmbarkDisembarkData embarkDisembarkData = NavigationHelper.EmbarkDisembarkData.Invalid;
			if (MobileParty.MainParty.HasNavalNavigationCapability)
			{
				Vec2 direction = (moveTargetPoint.ToVec2() - MobileParty.MainParty.Position.ToVec2()).Normalized();
				embarkDisembarkData = NavigationHelper.GetEmbarkAndDisembarkDataForPlayer(MobileParty.MainParty.Position, direction, moveTargetPoint, moveTargetPoint.IsOnLand);
				if (embarkDisembarkData.IsTargetingTheDeadZone)
				{
					moveTargetPoint = (MobileParty.MainParty.IsTransitionInProgress ? embarkDisembarkData.TransitionEndPosition : embarkDisembarkData.TransitionStartPosition);
				}
			}
			MobileParty.NavigationType navigationType;
			if (NavigationHelper.CanPlayerNavigateToPosition(moveTargetPoint, out navigationType))
			{
				MobileParty.MainParty.SetMoveGoToPoint(moveTargetPoint, navigationType);
			}
			if (MobileParty.MainParty.HasNavalNavigationCapability && !embarkDisembarkData.IsTargetingTheDeadZone && navigationType == MobileParty.NavigationType.Naval && MobileParty.MainParty.IsCurrentlyAtSea && MobileParty.MainParty.IsTransitionInProgress)
			{
				MobileParty.MainParty.CancelNavigationTransition();
			}
		}

		// Token: 0x0600370D RID: 14093 RVA: 0x000DF41C File Offset: 0x000DD61C
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
			if (Campaign.Current.SaveHandler.IsSaving)
			{
				Campaign.Current.SaveHandler.SaveTick();
				return;
			}
			if (this._battleSimulation != null)
			{
				this._battleSimulation.Tick(dt);
			}
			else if (this.AtMenu)
			{
				this.OnMenuModeTick(dt);
			}
			this.OnMapModeTick(dt);
			if (!Campaign.Current.SaveHandler.IsSaving)
			{
				Campaign.Current.SaveHandler.CampaignTick();
			}
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x000DF49D File Offset: 0x000DD69D
		private void OnMenuModeTick(float dt)
		{
			this.MenuContext.OnTick(dt);
			IMapStateHandler handler = this.Handler;
			if (handler == null)
			{
				return;
			}
			handler.OnMenuModeTick(dt);
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x000DF4BC File Offset: 0x000DD6BC
		private void OnMapModeTick(float dt)
		{
			if (this._closeScreenNextFrame)
			{
				Game.Current.GameStateManager.CleanStates(0);
				return;
			}
			if (this.Handler != null)
			{
				this.Handler.BeforeTick(dt);
			}
			if (Campaign.Current != null && base.GameStateManager.ActiveState == this)
			{
				Campaign.Current.RealTick(dt);
				IMapStateHandler handler = this.Handler;
				if (handler != null)
				{
					handler.Tick(dt);
				}
				IMapStateHandler handler2 = this.Handler;
				if (handler2 != null)
				{
					handler2.AfterTick(dt);
				}
				Campaign.Current.Tick();
				IMapStateHandler handler3 = this.Handler;
				if (handler3 == null)
				{
					return;
				}
				handler3.AfterWaitTick(dt);
			}
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000DF558 File Offset: 0x000DD758
		public void OnLoadingFinished()
		{
			if (!string.IsNullOrEmpty(this.GameMenuId))
			{
				this.EnterMenuMode();
			}
			this.RefreshHandler();
			if (Campaign.Current.CurrentMenuContext != null && Campaign.Current.CurrentMenuContext.GameMenu != null && Campaign.Current.CurrentMenuContext.GameMenu.IsWaitMenu)
			{
				Campaign.Current.CurrentMenuContext.GameMenu.StartWait();
			}
			Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnGameLoadFinished();
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000DF5E0 File Offset: 0x000DD7E0
		public void OnMapConversationStarts(ConversationCharacterData playerCharacterData, ConversationCharacterData conversationPartnerData)
		{
			this._mapConversationActive = true;
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnMapConversationStarts(playerCharacterData, conversationPartnerData);
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x000DF5FC File Offset: 0x000DD7FC
		public void OnMapConversationOver()
		{
			IMapStateHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnMapConversationOver();
			}
			this._mapConversationActive = false;
			if (Game.Current.GameStateManager.ActiveState is MapState)
			{
				MenuContext menuContext = this.MenuContext;
				if (menuContext != null)
				{
					menuContext.Refresh();
				}
			}
			this.RefreshHandler();
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x000DF64E File Offset: 0x000DD84E
		internal void OnSignalPeriodicEvents()
		{
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnSignalPeriodicEvents();
		}

		// Token: 0x06003714 RID: 14100 RVA: 0x000DF660 File Offset: 0x000DD860
		internal void OnHourlyTick()
		{
			IMapStateHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnHourlyTick();
			}
			MenuContext menuContext = this.MenuContext;
			if (menuContext == null)
			{
				return;
			}
			menuContext.OnHourlyTick();
		}

		// Token: 0x06003715 RID: 14101 RVA: 0x000DF683 File Offset: 0x000DD883
		protected override void OnActivate()
		{
			base.OnActivate();
			if (!Campaign.Current.ConversationManager.IsConversationFlowActive)
			{
				MenuContext menuContext = this.MenuContext;
				if (menuContext != null)
				{
					menuContext.Refresh();
				}
			}
			this.RefreshHandler();
		}

		// Token: 0x06003716 RID: 14102 RVA: 0x000DF6B3 File Offset: 0x000DD8B3
		public void EnterMenuMode()
		{
			this.MenuContext = MBObjectManager.Instance.CreateObject<MenuContext>();
			IMapStateHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnEnteringMenuMode(this.MenuContext);
			}
			this.MenuContext.Refresh();
		}

		// Token: 0x06003717 RID: 14103 RVA: 0x000DF6E7 File Offset: 0x000DD8E7
		public void ExitMenuMode()
		{
			IMapStateHandler handler = this._handler;
			if (handler != null)
			{
				handler.OnExitingMenuMode();
			}
			this.MenuContext.Destroy();
			MBObjectManager.Instance.UnregisterObject(this.MenuContext);
			this.MenuContext = null;
			this.GameMenuId = null;
		}

		// Token: 0x06003718 RID: 14104 RVA: 0x000DF723 File Offset: 0x000DD923
		public void StartBattleSimulation()
		{
			this._battleSimulation = PlayerEncounter.Current.BattleSimulation;
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnBattleSimulationStarted(this._battleSimulation);
		}

		// Token: 0x06003719 RID: 14105 RVA: 0x000DF74B File Offset: 0x000DD94B
		public void EndBattleSimulation()
		{
			this._battleSimulation = null;
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnBattleSimulationEnded();
		}

		// Token: 0x0600371A RID: 14106 RVA: 0x000DF764 File Offset: 0x000DD964
		public void OnPlayerSiegeActivated()
		{
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnPlayerSiegeActivated();
		}

		// Token: 0x0600371B RID: 14107 RVA: 0x000DF776 File Offset: 0x000DD976
		public void OnPlayerSiegeDeactivated()
		{
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnPlayerSiegeDeactivated();
		}

		// Token: 0x0600371C RID: 14108 RVA: 0x000DF788 File Offset: 0x000DD988
		public void OnSiegeEngineClick(MatrixFrame siegeEngineFrame)
		{
			IMapStateHandler handler = this._handler;
			if (handler == null)
			{
				return;
			}
			handler.OnSiegeEngineClick(siegeEngineFrame);
		}

		// Token: 0x04000F69 RID: 3945
		private Incident _nextIncident;

		// Token: 0x04000F6A RID: 3946
		private MenuContext _menuContext;

		// Token: 0x04000F6B RID: 3947
		private bool _mapConversationActive;

		// Token: 0x04000F6C RID: 3948
		private bool _closeScreenNextFrame;

		// Token: 0x04000F6D RID: 3949
		private IMapStateHandler _handler;

		// Token: 0x04000F6E RID: 3950
		private BattleSimulation _battleSimulation;
	}
}

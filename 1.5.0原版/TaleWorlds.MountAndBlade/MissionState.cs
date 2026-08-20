using System;
using System.Collections.Generic;
using System.Linq;
using NetworkMessages.FromClient;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.Source.Missions.Handlers;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000244 RID: 580
	public class MissionState : GameState
	{
		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060021A6 RID: 8614 RVA: 0x00076C80 File Offset: 0x00074E80
		// (set) Token: 0x060021A7 RID: 8615 RVA: 0x00076C88 File Offset: 0x00074E88
		public IMissionSystemHandler Handler { get; set; }

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x00076C91 File Offset: 0x00074E91
		// (set) Token: 0x060021A9 RID: 8617 RVA: 0x00076C98 File Offset: 0x00074E98
		public static MissionState Current { get; private set; }

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x00076CA0 File Offset: 0x00074EA0
		// (set) Token: 0x060021AB RID: 8619 RVA: 0x00076CA8 File Offset: 0x00074EA8
		public Mission CurrentMission { get; private set; }

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x00076CB1 File Offset: 0x00074EB1
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x00076CB9 File Offset: 0x00074EB9
		public string MissionName { get; private set; }

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x00076CC2 File Offset: 0x00074EC2
		// (set) Token: 0x060021AF RID: 8623 RVA: 0x00076CCA File Offset: 0x00074ECA
		public bool FirstMissionTickAfterLoading { get; private set; }

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x00076CD3 File Offset: 0x00074ED3
		// (set) Token: 0x060021B1 RID: 8625 RVA: 0x00076CDB File Offset: 0x00074EDB
		public bool Paused { get; set; }

		// Token: 0x060021B2 RID: 8626 RVA: 0x00076CE4 File Offset: 0x00074EE4
		protected override void OnInitialize()
		{
			base.OnInitialize();
			MissionState.Current = this;
			this.FirstMissionTickAfterLoading = true;
			LoadingWindow.EnableGlobalLoadingWindow();
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x00076CFE File Offset: 0x00074EFE
		protected override void OnFinalize()
		{
			base.OnFinalize();
			this.CurrentMission.OnMissionStateFinalize(this.CurrentMission.NeedsMemoryCleanup);
			this.CurrentMission = null;
			MissionState.Current = null;
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x00076D29 File Offset: 0x00074F29
		protected override void OnActivate()
		{
			base.OnActivate();
			this.CurrentMission.OnMissionStateActivate();
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x00076D3C File Offset: 0x00074F3C
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this.CurrentMission.OnMissionStateDeactivate();
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x00076D4F File Offset: 0x00074F4F
		protected override void OnIdleTick(float dt)
		{
			base.OnIdleTick(dt);
			if (this.CurrentMission != null && this.CurrentMission.CurrentState == Mission.State.Continuing)
			{
				this.CurrentMission.IdleTick(dt);
			}
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x00076D7C File Offset: 0x00074F7C
		protected override void OnTick(float realDt)
		{
			base.OnTick(realDt);
			if (this._isDelayedDisconnecting && this.CurrentMission != null && this.CurrentMission.CurrentState == Mission.State.Continuing)
			{
				BannerlordNetwork.EndMultiplayerLobbyMission();
			}
			if (this.CurrentMission == null)
			{
				return;
			}
			if (this.CurrentMission.CurrentState == Mission.State.NewlyCreated || this.CurrentMission.CurrentState == Mission.State.Initializing)
			{
				if (this.CurrentMission.CurrentState == Mission.State.NewlyCreated)
				{
					this.CurrentMission.ClearUnreferencedResources(this.CurrentMission.NeedsMemoryCleanup);
				}
				this.TickLoading(realDt);
			}
			else if (this.CurrentMission.CurrentState == Mission.State.Continuing || this.CurrentMission.MissionEnded)
			{
				if (this.MissionReplayStartTime != 0f)
				{
					this.CurrentMission.SkipForwardMissionReplay(this.MissionReplayStartTime, 0.033f);
					this.MissionReplayStartTime = 0f;
				}
				bool flag = false;
				if (this.MissionEndTime != 0f && this.CurrentMission.CurrentTime > this.MissionEndTime)
				{
					this.CurrentMission.EndMission();
					flag = true;
				}
				if (!flag && (this.Handler == null || this.Handler.RenderIsReady()))
				{
					this.TickMission(realDt);
				}
				if (flag && MBEditor._isEditorMissionOn)
				{
					MBEditor.LeaveEditMissionMode();
					this.TickMission(realDt);
				}
			}
			if (this.CurrentMission.CurrentState == Mission.State.Over)
			{
				if (MBGameManager.Current.IsEnding)
				{
					Game.Current.GameStateManager.CleanStates(0);
					return;
				}
				Game.Current.GameStateManager.PopState(0);
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x00076EF4 File Offset: 0x000750F4
		private void TickMission(float realDt)
		{
			if (this.FirstMissionTickAfterLoading && this.CurrentMission != null && this.CurrentMission.CurrentState == Mission.State.Continuing && GameNetwork.IsClient)
			{
				int currentBattleIndex = GameNetwork.GetNetworkComponent<BaseNetworkComponentData>().CurrentBattleIndex;
				MBDebug.Print(string.Format("Client: I finished loading battle with index: {0}. Sending confirmation to server.", currentBattleIndex), 0, Debug.DebugColor.White, 17179869184UL);
				GameNetwork.BeginModuleEventAsClient();
				GameNetwork.WriteMessage(new FinishedLoading(currentBattleIndex));
				GameNetwork.EndModuleEventAsClient();
				GameNetwork.SyncRelevantGameOptionsToServer();
			}
			IMissionSystemHandler handler = this.Handler;
			if (handler != null)
			{
				handler.BeforeMissionTick(this.CurrentMission, realDt);
			}
			this.CurrentMission.PauseAITick = false;
			if (GameNetwork.IsSessionActive && this.CurrentMission.ClearSceneTimerElapsedTime < 0f)
			{
				this.CurrentMission.PauseAITick = true;
			}
			float num = realDt;
			if (this.Paused || MBCommon.IsPaused)
			{
				num = 0f;
			}
			else if (this.CurrentMission.FixedDeltaTimeMode)
			{
				num = this.CurrentMission.FixedDeltaTime;
			}
			if (!GameNetwork.IsSessionActive)
			{
				this.CurrentMission.UpdateSceneTimeSpeed();
				float timeSpeed = this.CurrentMission.Scene.TimeSpeed;
				num *= timeSpeed;
			}
			if (this.CurrentMission.ClearSceneTimerElapsedTime < -0.3f && !GameNetwork.IsClientOrReplay)
			{
				this.CurrentMission.ClearAgentActions();
			}
			if (this.CurrentMission.CurrentState == Mission.State.Continuing || this.CurrentMission.MissionEnded)
			{
				if (this.CurrentMission.IsFastForward)
				{
					float num2 = num * 9f;
					while (num2 > 1E-06f)
					{
						if (num2 > 0.1f)
						{
							this.TickMissionAux(0.1f, 0.1f, false, false);
							if (this.CurrentMission.CurrentState == Mission.State.Over)
							{
								break;
							}
							num2 -= 0.1f;
						}
						else
						{
							if (num2 > 0.0033333334f)
							{
								this.TickMissionAux(num2, num2, false, false);
							}
							num2 = 0f;
						}
					}
					if (this.CurrentMission.CurrentState != Mission.State.Over)
					{
						this.TickMissionAux(num, realDt, true, false);
					}
				}
				else
				{
					this.TickMissionAux(num, realDt, true, true);
				}
			}
			if (this.Handler != null)
			{
				this.Handler.AfterMissionTick(this.CurrentMission, realDt);
			}
			this.FirstMissionTickAfterLoading = false;
			this._missionTickCount++;
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x0007710F File Offset: 0x0007530F
		private void TickMissionAux(float dt, float realDt, bool updateCamera, bool asyncAITick)
		{
			this.CurrentMission.Tick(dt);
			if (this._missionTickCount > 2)
			{
				this.CurrentMission.OnTick(dt, realDt, updateCamera, asyncAITick);
			}
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x00077138 File Offset: 0x00075338
		private void TickLoading(float realDt)
		{
			this._tickCountBeforeLoad++;
			if (!this._missionInitializing && this._tickCountBeforeLoad > 0)
			{
				this.LoadMission();
				Utilities.SetLoadingScreenPercentage(0.01f);
				return;
			}
			if (this._missionInitializing && this.CurrentMission.IsLoadingFinished)
			{
				this.FinishMissionLoading();
			}
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x00077190 File Offset: 0x00075390
		private void LoadMission()
		{
			foreach (MissionBehavior missionBehavior in this.CurrentMission.MissionBehaviors)
			{
				missionBehavior.OnMissionScreenPreLoad();
			}
			Utilities.ClearOldResourcesAndObjects();
			this._missionInitializing = true;
			this.CurrentMission.Initialize();
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000771FC File Offset: 0x000753FC
		private void CreateMission(MissionInitializerRecord rec, bool needsMemoryCleanup)
		{
			this.CurrentMission = new Mission(rec, this, needsMemoryCleanup);
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x0007720C File Offset: 0x0007540C
		protected Mission HandleOpenNew(string missionName, MissionInitializerRecord rec, InitializeMissionBehaviorsDelegate handler, bool addDefaultMissionBehaviors, bool needsMemoryCleanup)
		{
			this.MissionName = missionName;
			this.CreateMission(rec, needsMemoryCleanup);
			IEnumerable<MissionBehavior> enumerable = handler(this.CurrentMission);
			enumerable = from behavior in enumerable
			where behavior != null
			select behavior;
			if (addDefaultMissionBehaviors)
			{
				enumerable = MissionState.AddDefaultMissionBehaviorsTo(this.CurrentMission, enumerable);
			}
			foreach (MissionBehavior missionBehavior in enumerable)
			{
				missionBehavior.OnAfterMissionCreated();
			}
			this.AddBehaviorsToMission(enumerable);
			if (this.Handler != null)
			{
				enumerable = new MissionBehavior[0];
				enumerable = this.Handler.OnAddBehaviors(enumerable, this.CurrentMission, missionName, addDefaultMissionBehaviors);
				this.AddBehaviorsToMission(enumerable);
			}
			if (GameNetwork.IsDedicatedServer)
			{
				GameNetwork.SetServerFrameRate((double)Module.CurrentModule.StartupInfo.ServerTickRate);
			}
			return this.CurrentMission;
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000772FC File Offset: 0x000754FC
		private void AddBehaviorsToMission(IEnumerable<MissionBehavior> behaviors)
		{
			MissionLogic[] logicBehaviors = (from behavior in behaviors.OfType<MissionLogic>()
			where !(behavior is MissionNetwork)
			select behavior).ToArray<MissionLogic>();
			MissionBehavior[] otherBehaviors = (from behavior in behaviors
			where behavior != null && !(behavior is MissionNetwork) && !(behavior is MissionLogic)
			select behavior).ToArray<MissionBehavior>();
			MissionNetwork[] networkBehaviors = behaviors.OfType<MissionNetwork>().ToArray<MissionNetwork>();
			this.CurrentMission.InitializeStartingBehaviors(logicBehaviors, otherBehaviors, networkBehaviors);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x0007737E File Offset: 0x0007557E
		protected static bool IsRecordingActive()
		{
			if (GameNetwork.IsServer)
			{
				return MultiplayerOptions.OptionType.EnableMissionRecording.GetBoolValue(MultiplayerOptions.MultiplayerOptionsAccessMode.CurrentMapOptions);
			}
			return MissionState.RecordMission && Game.Current.GameType.IsCoreOnlyGameMode;
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000773A8 File Offset: 0x000755A8
		public static Mission OpenNew(string missionName, MissionInitializerRecord rec, InitializeMissionBehaviorsDelegate handler, bool addDefaultMissionBehaviors = true, bool needsMemoryCleanup = true)
		{
			Debug.Print(string.Concat(new string[]
			{
				"Opening new mission ",
				missionName,
				" ",
				rec.SceneLevels,
				".\n"
			}), 0, Debug.DebugColor.White, 17592186044416UL);
			if (!GameNetwork.IsClientOrReplay && !GameNetwork.IsServer)
			{
				MBCommon.CurrentGameType = (MissionState.IsRecordingActive() ? MBCommon.GameType.SingleRecord : MBCommon.GameType.Single);
			}
			Game.Current.OnMissionIsStarting(missionName, rec);
			MissionState missionState = Game.Current.GameStateManager.CreateState<MissionState>();
			Mission result = missionState.HandleOpenNew(missionName, rec, handler, addDefaultMissionBehaviors, needsMemoryCleanup);
			Game.Current.GameStateManager.PushState(missionState, 0);
			return result;
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x00077450 File Offset: 0x00075650
		private static IEnumerable<MissionBehavior> AddDefaultMissionBehaviorsTo(Mission mission, IEnumerable<MissionBehavior> behaviors)
		{
			List<MissionBehavior> list = new List<MissionBehavior>();
			if (GameNetwork.IsSessionActive || GameNetwork.IsReplay)
			{
				list.Add(new MissionNetworkComponent());
			}
			if (MissionState.IsRecordingActive() && !GameNetwork.IsReplay)
			{
				list.Add(new RecordMissionLogic());
			}
			list.Add(new BasicMissionHandler());
			list.Add(new CasualtyHandler());
			list.Add(new AgentCommonAILogic());
			return list.Concat(behaviors);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000774C0 File Offset: 0x000756C0
		private void FinishMissionLoading()
		{
			this._missionInitializing = false;
			this.CurrentMission.Scene.SetOwnerThread();
			Utilities.SetLoadingScreenPercentage(0.4f);
			for (int i = 0; i < 2; i++)
			{
				this.CurrentMission.Tick(0.001f);
			}
			Utilities.SetLoadingScreenPercentage(0.42f);
			IMissionSystemHandler handler = this.Handler;
			if (handler != null)
			{
				handler.OnMissionAfterStarting(this.CurrentMission);
			}
			Utilities.SetLoadingScreenPercentage(0.48f);
			this.CurrentMission.AfterStart();
			Utilities.SetLoadingScreenPercentage(0.56f);
			IMissionSystemHandler handler2 = this.Handler;
			if (handler2 != null)
			{
				handler2.OnMissionLoadingFinished(this.CurrentMission);
			}
			Utilities.SetLoadingScreenPercentage(0.6f);
			this.CurrentMission.AfterMissionLoadingFinished();
			Utilities.SetLoadingScreenPercentage(0.62f);
			this.CurrentMission.Scene.ResumeLoadingRenderings();
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x00077590 File Offset: 0x00075790
		public void BeginDelayedDisconnectFromMission()
		{
			this._isDelayedDisconnecting = true;
		}

		// Token: 0x04000CEA RID: 3306
		private const int MissionFastForwardSpeedMultiplier = 10;

		// Token: 0x04000CEB RID: 3307
		private bool _missionInitializing;

		// Token: 0x04000CEC RID: 3308
		private int _tickCountBeforeLoad;

		// Token: 0x04000CED RID: 3309
		public static bool RecordMission;

		// Token: 0x04000CEF RID: 3311
		public float MissionReplayStartTime;

		// Token: 0x04000CF0 RID: 3312
		public float MissionEndTime;

		// Token: 0x04000CF6 RID: 3318
		private bool _isDelayedDisconnecting;

		// Token: 0x04000CF7 RID: 3319
		private int _missionTickCount;
	}
}

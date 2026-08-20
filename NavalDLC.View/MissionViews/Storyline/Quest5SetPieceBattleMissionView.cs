using System;
using System.Collections.Generic;
using NavalDLC.Storyline.MissionControllers;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace NavalDLC.View.MissionViews.Storyline
{
	// Token: 0x0200002C RID: 44
	public class Quest5SetPieceBattleMissionView : MissionView
	{
		// Token: 0x0600011A RID: 282 RVA: 0x000083E4 File Offset: 0x000065E4
		public Quest5SetPieceBattleMissionView()
		{
			this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.None;
			this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.None;
			this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.None;
			this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.None;
			this._purigCutsceneCameraChangeState = Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.None;
			this._purigCutsceneCameraChangeTimer = null;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x0000843D File Offset: 0x0000663D
		public virtual void PassMissionStateOnTick(Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState currentState)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000843F File Offset: 0x0000663F
		protected virtual void SetPlayerMovementEnabled(bool isPlayerMovementEnabled)
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008441 File Offset: 0x00006641
		public override void AfterStart()
		{
			base.AfterStart();
			this._quest5SetPieceBattleMissionController = base.Mission.GetMissionBehavior<Quest5SetPieceBattleMissionController>();
			this.LastHitCheckpoint = this._quest5SetPieceBattleMissionController.LastHitCheckpoint;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x0000846C File Offset: 0x0000666C
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			MissionItemContourControllerView missionBehavior = base.Mission.GetMissionBehavior<MissionItemContourControllerView>();
			if (missionBehavior != null)
			{
				for (int i = 0; i < this._barrelEntities.Count; i++)
				{
					missionBehavior.RemoveAdditionalContourEntity(this._barrelEntities[i]);
				}
			}
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000084B8 File Offset: 0x000066B8
		public override void OnMissionTick(float dt)
		{
			base.OnMissionTick(dt);
			this.PassMissionStateOnTick(this._quest5SetPieceBattleMissionController.State);
			this.HandleAllowedSwimRadiusCheck();
			this.HandleApproachPlayerShipLocationCheck();
			this.HandleEscapeShipStuckCheck();
			this.HandlePurigCutsceneCameraChange();
			if (!this._isBarrelListInitialized)
			{
				this.InitializeBarrelList();
			}
			if (!this._isPlayerShipRotationCorrectedAtTheStartOfTheMission && this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
			{
				this.ChangeMainAgentRotation(this._quest5SetPieceBattleMissionController.CalculateMissionStartDirection());
				this._isPlayerShipRotationCorrectedAtTheStartOfTheMission = true;
			}
			if (this._state == Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.None && (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeOut || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeOut || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeOut || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeOut))
			{
				this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.FadeOut;
				this.SetPlayerMovementEnabled(false);
			}
			Quest5SetPieceBattleMissionController quest5SetPieceBattleMissionController = this._quest5SetPieceBattleMissionController;
			if (quest5SetPieceBattleMissionController != null && quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.End)
			{
				if (this._missionEndTimer == null)
				{
					this._missionEndTimer = new MissionTimer(1.75f);
				}
				else
				{
					this._missionEndTimer.Check(false);
				}
			}
			switch (this._state)
			{
			case Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.None:
				break;
			case Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.FadeOut:
				ScreenFadeController.BeginFadeOutAndIn(1f, 1f, 1f);
				this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.Initialize;
				return;
			case Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.Initialize:
				if (ScreenFadeController.IsFadedOut)
				{
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerPhase1InitializeShipInteriorPhase();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerPhase1InitializeGoBackToShipPhase();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerInitializePhase2();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerInitializePhase3();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerInitializePhase4();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeOut)
					{
						this._quest5SetPieceBattleMissionController.TriggerInitializeBossFight();
						return;
					}
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeIn || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeIn || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn || this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn)
					{
						if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn)
						{
							Vec3 mainAgentDirection;
							this._quest5SetPieceBattleMissionController.GetIntendedMainAgentDirectionForPhase1InteriorTeleport(out mainAgentDirection);
							this.ChangeMainAgentRotation(mainAgentDirection);
						}
						else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn)
						{
							Vec3 mainAgentDirection2;
							this._quest5SetPieceBattleMissionController.GetIntendedMainAgentDirectionForPhase1EscapeShipTeleport(out mainAgentDirection2);
							this.ChangeMainAgentRotation(mainAgentDirection2);
						}
						else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn)
						{
							this._purigCutsceneCameraChangeState = Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.WaitingForCountDown;
						}
						this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.FadeIn;
						return;
					}
				}
				break;
			case Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.FadeIn:
				if (!this._isMainAgentRotatedBeforeBossFight && this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn)
				{
					this._isMainAgentRotatedBeforeBossFight = true;
					Vec3 mainAgentDirection3;
					this._quest5SetPieceBattleMissionController.GetIntendedMainAgentDirectionForBossFight(out mainAgentDirection3);
					this.ChangeMainAgentRotation(mainAgentDirection3);
				}
				if (!ScreenFadeController.IsFadeActive)
				{
					if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToShipInteriorFadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase1GoToShipInteriorTransition();
					}
					else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoBackToShipFadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase1InitializeGoBackToShipTransition();
					}
					else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1ToPhase2FadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase1ToPhase2Transition();
					}
					else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2ToPhase3FadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase2ToPhase3Transition();
					}
					else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase3ToPhase4FadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase3ToPhase4Transition();
					}
					else if (this._quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase4ToBossFightFadeIn)
					{
						this._quest5SetPieceBattleMissionController.CompletePhase4ToBossFightTransition();
					}
					this.SetPlayerMovementEnabled(true);
					this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.End;
					return;
				}
				break;
			case Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.End:
				this._state = Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState.None;
				break;
			default:
				return;
			}
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00008888 File Offset: 0x00006A88
		private void HandleAllowedSwimRadiusCheck()
		{
			if (this._allowedSwimRadiusCheckState != Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.End)
			{
				switch (this._allowedSwimRadiusCheckState)
				{
				case Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.None:
				{
					Quest5SetPieceBattleMissionController quest5SetPieceBattleMissionController = this._quest5SetPieceBattleMissionController;
					if (quest5SetPieceBattleMissionController != null && quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
					{
						this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.CheckDistance;
						return;
					}
					break;
				}
				case Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.CheckDistance:
					if (this._quest5SetPieceBattleMissionController.State >= Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.InitializePhase2Part1)
					{
						this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.End;
						return;
					}
					if (this._quest5SetPieceBattleMissionController.ShouldTeleportPlayerBetweenTargetPositionAndHidingSpot())
					{
						this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.FadeOut;
						return;
					}
					break;
				case Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.FadeOut:
					ScreenFadeController.BeginFadeOutAndIn(0.25f, 0.25f, 0.25f);
					this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.TeleportPlayer;
					this.SetPlayerMovementEnabled(false);
					return;
				case Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.TeleportPlayer:
					if (ScreenFadeController.IsFadedOut)
					{
						Vec3 mainAgentDirection;
						this._quest5SetPieceBattleMissionController.TeleportPlayerBetweenTargetPositionAndHidingSpot(out mainAgentDirection);
						this.ChangeMainAgentRotation(mainAgentDirection);
						MBInformationManager.AddQuickInformation(this._restrictionNotificationText, 0, null, null, "");
						this._allowedSwimRadiusCheckState = Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState.CheckDistance;
						this.SetPlayerMovementEnabled(true);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000121 RID: 289 RVA: 0x0000896C File Offset: 0x00006B6C
		private void HandleApproachPlayerShipLocationCheck()
		{
			if (this._approachPlayerShipLocationCheckState != Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.End)
			{
				switch (this._approachPlayerShipLocationCheckState)
				{
				case Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.None:
				{
					Quest5SetPieceBattleMissionController quest5SetPieceBattleMissionController = this._quest5SetPieceBattleMissionController;
					if (quest5SetPieceBattleMissionController != null && quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
					{
						this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.CheckDistance;
						return;
					}
					break;
				}
				case Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.CheckDistance:
					if (this._quest5SetPieceBattleMissionController.State != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase1GoToEnemyShip)
					{
						this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.End;
						return;
					}
					if (this._quest5SetPieceBattleMissionController.ShouldTeleportPlayerShipToStartingPosition())
					{
						this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.FadeOut;
						return;
					}
					break;
				case Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.FadeOut:
					ScreenFadeController.BeginFadeOutAndIn(0.25f, 0.25f, 0.25f);
					this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.TeleportPlayerShip;
					this.SetPlayerMovementEnabled(false);
					return;
				case Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.TeleportPlayerShip:
					if (ScreenFadeController.IsFadedOut)
					{
						Vec3 mainAgentDirection;
						this._quest5SetPieceBattleMissionController.TeleportPlayerShipToStartingPosition(out mainAgentDirection);
						this.ChangeMainAgentRotation(mainAgentDirection);
						MBInformationManager.AddQuickInformation(this._restrictionNotificationText, 0, null, null, "");
						this._approachPlayerShipLocationCheckState = Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState.CheckDistance;
						this.SetPlayerMovementEnabled(true);
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00008A50 File Offset: 0x00006C50
		private void HandlePurigCutsceneCameraChange()
		{
			switch (this._purigCutsceneCameraChangeState)
			{
			case Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.WaitingForCountDown:
			{
				if (this._purigCutsceneCameraChangeTimer == null)
				{
					this.InitializePurigShipCutsceneCamera();
					this._quest5SetPieceBattleMissionController.OnPurigCutsceneStarted();
					return;
				}
				if (this._purigCutsceneCameraChangeTimer != null && this._purigCutsceneCameraChangeTimer.Check(false))
				{
					this._purigCutsceneCameraChangeTimer = null;
					this._purigCutsceneCameraChangeState = Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.FadeOut;
					this.SetPlayerMovementEnabled(false);
				}
				MatrixFrame frame;
				this.GetCameraFrame(out frame);
				this.PurigShipCutsceneCamera.Frame = frame;
				base.MissionScreen.CustomCamera = this.PurigShipCutsceneCamera;
				return;
			}
			case Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.FadeOut:
			{
				ScreenFadeController.BeginFadeOutAndIn(0.5f, 0.5f, 0.5f);
				this._purigCutsceneCameraChangeState = Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.ChangeBackToDefaultCamera;
				MatrixFrame frame2;
				this.GetCameraFrame(out frame2);
				this.PurigShipCutsceneCamera.Frame = frame2;
				base.MissionScreen.CustomCamera = this.PurigShipCutsceneCamera;
				return;
			}
			case Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.ChangeBackToDefaultCamera:
			{
				if (ScreenFadeController.IsFadedOut)
				{
					base.MissionScreen.CustomCamera = null;
					this._purigCutsceneCameraChangeState = Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState.End;
					this._quest5SetPieceBattleMissionController.OnPurigShipCutsceneEnded();
					this.SetPlayerMovementEnabled(true);
					return;
				}
				MatrixFrame frame3;
				this.GetCameraFrame(out frame3);
				this.PurigShipCutsceneCamera.Frame = frame3;
				base.MissionScreen.CustomCamera = this.PurigShipCutsceneCamera;
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00008B78 File Offset: 0x00006D78
		private void InitializePurigShipCutsceneCamera()
		{
			GameEntity gameEntity = Mission.Current.Scene.FindEntityWithTag("purig_ship_cutscene_cam_tag");
			if (gameEntity != null && this._quest5SetPieceBattleMissionController.Phase4PurigShip != null)
			{
				Vec3 invalid = Vec3.Invalid;
				this.PurigShipCutsceneCamera = Camera.CreateCamera();
				gameEntity.GetCameraParamsFromCameraScript(this.PurigShipCutsceneCamera, ref invalid);
				this.PurigShipCutsceneCamera.SetFovVertical(this.PurigShipCutsceneCamera.GetFovVertical(), Screen.AspectRatio, this.PurigShipCutsceneCamera.Near, this.PurigShipCutsceneCamera.Far);
				MatrixFrame frame;
				this.GetCameraFrame(out frame);
				this.PurigShipCutsceneCamera.Frame = frame;
				base.MissionScreen.CustomCamera = this.PurigShipCutsceneCamera;
				this._purigCutsceneCameraChangeTimer = new MissionTimer(6f);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00008C3B File Offset: 0x00006E3B
		private void GetCameraFrame(out MatrixFrame cameraFrame)
		{
			cameraFrame = this.PurigShipCutsceneCamera.Frame;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00008C50 File Offset: 0x00006E50
		private void ChangeMainAgentRotation(Vec3 mainAgentDirection)
		{
			Agent main = Agent.Main;
			Vec2 vec = mainAgentDirection.AsVec2;
			vec = vec.Normalized();
			main.SetMovementDirection(vec);
			base.MissionScreen.CameraBearing = mainAgentDirection.RotationZ;
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00008C8C File Offset: 0x00006E8C
		private void HandleEscapeShipStuckCheck()
		{
			if (this._escapeShipStuckCheckState != Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.End)
			{
				switch (this._escapeShipStuckCheckState)
				{
				case Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.None:
				{
					Quest5SetPieceBattleMissionController quest5SetPieceBattleMissionController = this._quest5SetPieceBattleMissionController;
					if (quest5SetPieceBattleMissionController != null && quest5SetPieceBattleMissionController.State == Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
					{
						this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.CheckForStuck;
						return;
					}
					break;
				}
				case Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.CheckForStuck:
					if (this._quest5SetPieceBattleMissionController.State != Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState.Phase2InProgress)
					{
						this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.End;
						return;
					}
					if (this._quest5SetPieceBattleMissionController.IsEscapeShipStuck)
					{
						this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.FadeOut;
						this.SetPlayerMovementEnabled(false);
						return;
					}
					break;
				case Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.FadeOut:
					ScreenFadeController.BeginFadeOutAndIn(0.25f, 0.25f, 0.25f);
					this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.TeleportEscapeShip;
					return;
				case Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.TeleportEscapeShip:
					if (ScreenFadeController.IsFadedOut)
					{
						this._quest5SetPieceBattleMissionController.HandleEscapeShipStuck();
						this.SetPlayerMovementEnabled(true);
						this._escapeShipStuckCheckState = Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState.CheckForStuck;
					}
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00008D54 File Offset: 0x00006F54
		private void InitializeBarrelList()
		{
			MissionItemContourControllerView missionBehavior = base.Mission.GetMissionBehavior<MissionItemContourControllerView>();
			if (missionBehavior != null)
			{
				foreach (GameEntity gameEntity in Mission.Current.Scene.FindEntitiesWithTag("dromon_javelin_barrel"))
				{
					this._barrelEntities.Add(gameEntity.WeakEntity);
				}
				for (int i = 0; i < this._barrelEntities.Count; i++)
				{
					missionBehavior.AddAdditionalContourEntity(this._barrelEntities[i]);
				}
				if (!this._barrelEntities.IsEmpty<WeakGameEntity>())
				{
					this._isBarrelListInitialized = true;
				}
			}
		}

		// Token: 0x0400006D RID: 109
		private const string PurigShipCutsceneCamTag = "purig_ship_cutscene_cam_tag";

		// Token: 0x0400006E RID: 110
		private const string BarrelTag = "dromon_javelin_barrel";

		// Token: 0x0400006F RID: 111
		private TextObject _restrictionNotificationText = new TextObject("{=GHuQ4xKj}The realm's borders hold firm. You are returned.", null);

		// Token: 0x04000070 RID: 112
		private Quest5SetPieceBattleMissionView.Quest5SetPieceBattleMissionViewState _state;

		// Token: 0x04000071 RID: 113
		private Quest5SetPieceBattleMissionController _quest5SetPieceBattleMissionController;

		// Token: 0x04000072 RID: 114
		private Quest5SetPieceBattleMissionView.ApproachPlayerShipLocationCheckState _approachPlayerShipLocationCheckState;

		// Token: 0x04000073 RID: 115
		private Quest5SetPieceBattleMissionView.AllowedSwimRadiusCheckState _allowedSwimRadiusCheckState;

		// Token: 0x04000074 RID: 116
		private Quest5SetPieceBattleMissionView.EscapeShipStuckCheckState _escapeShipStuckCheckState;

		// Token: 0x04000075 RID: 117
		private Quest5SetPieceBattleMissionView.PurigCutsceneCameraChangeState _purigCutsceneCameraChangeState;

		// Token: 0x04000076 RID: 118
		private MissionTimer _purigCutsceneCameraChangeTimer;

		// Token: 0x04000077 RID: 119
		private MissionTimer _missionEndTimer;

		// Token: 0x04000078 RID: 120
		private bool _isPlayerShipRotationCorrectedAtTheStartOfTheMission;

		// Token: 0x04000079 RID: 121
		private bool _isMainAgentRotatedBeforeBossFight;

		// Token: 0x0400007A RID: 122
		private bool _isBarrelListInitialized;

		// Token: 0x0400007B RID: 123
		public Camera PurigShipCutsceneCamera;

		// Token: 0x0400007C RID: 124
		public Quest5SetPieceBattleMissionController.Quest5SetPieceBattleMissionState LastHitCheckpoint;

		// Token: 0x0400007D RID: 125
		private List<WeakGameEntity> _barrelEntities = new List<WeakGameEntity>();

		// Token: 0x0200004C RID: 76
		public enum Quest5SetPieceBattleMissionViewState
		{
			// Token: 0x0400010B RID: 267
			None,
			// Token: 0x0400010C RID: 268
			FadeOut,
			// Token: 0x0400010D RID: 269
			Initialize,
			// Token: 0x0400010E RID: 270
			FadeIn,
			// Token: 0x0400010F RID: 271
			End
		}

		// Token: 0x0200004D RID: 77
		private enum ApproachPlayerShipLocationCheckState
		{
			// Token: 0x04000111 RID: 273
			None,
			// Token: 0x04000112 RID: 274
			CheckDistance,
			// Token: 0x04000113 RID: 275
			FadeOut,
			// Token: 0x04000114 RID: 276
			TeleportPlayerShip,
			// Token: 0x04000115 RID: 277
			End
		}

		// Token: 0x0200004E RID: 78
		private enum AllowedSwimRadiusCheckState
		{
			// Token: 0x04000117 RID: 279
			None,
			// Token: 0x04000118 RID: 280
			CheckDistance,
			// Token: 0x04000119 RID: 281
			FadeOut,
			// Token: 0x0400011A RID: 282
			TeleportPlayer,
			// Token: 0x0400011B RID: 283
			End
		}

		// Token: 0x0200004F RID: 79
		private enum EscapeShipStuckCheckState
		{
			// Token: 0x0400011D RID: 285
			None,
			// Token: 0x0400011E RID: 286
			CheckForStuck,
			// Token: 0x0400011F RID: 287
			FadeOut,
			// Token: 0x04000120 RID: 288
			TeleportEscapeShip,
			// Token: 0x04000121 RID: 289
			End
		}

		// Token: 0x02000050 RID: 80
		private enum PurigCutsceneCameraChangeState
		{
			// Token: 0x04000123 RID: 291
			None,
			// Token: 0x04000124 RID: 292
			WaitingForCountDown,
			// Token: 0x04000125 RID: 293
			FadeOut,
			// Token: 0x04000126 RID: 294
			ChangeBackToDefaultCamera,
			// Token: 0x04000127 RID: 295
			End
		}
	}
}

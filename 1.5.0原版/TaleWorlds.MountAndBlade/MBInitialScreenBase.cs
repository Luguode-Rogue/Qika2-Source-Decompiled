using System;
using System.Collections.Generic;
using System.IO;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038D RID: 909
	public class MBInitialScreenBase : ScreenBase, IGameStateListener
	{
		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x000D8622 File Offset: 0x000D6822
		// (set) Token: 0x0600345F RID: 13407 RVA: 0x000D862A File Offset: 0x000D682A
		private protected InitialState _state { protected get; private set; }

		// Token: 0x06003460 RID: 13408 RVA: 0x000D8633 File Offset: 0x000D6833
		public MBInitialScreenBase(InitialState state)
		{
			this._state = state;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000D864D File Offset: 0x000D684D
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000D864F File Offset: 0x000D684F
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x000D8651 File Offset: 0x000D6851
		void IGameStateListener.OnInitialize()
		{
			this._state.OnInitialMenuOptionInvoked += this.OnExecutedInitialStateOption;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x000D866A File Offset: 0x000D686A
		void IGameStateListener.OnFinalize()
		{
			this._state.OnInitialMenuOptionInvoked -= this.OnExecutedInitialStateOption;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x000D8683 File Offset: 0x000D6883
		private void OnExecutedInitialStateOption(InitialStateOption target)
		{
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x000D8685 File Offset: 0x000D6885
		protected override void OnInitialize()
		{
			base.OnInitialize();
			this._camera = Camera.CreateCamera();
			Common.MemoryCleanupGC(false);
			if (Game.Current != null)
			{
				Game.Current.Destroy();
			}
			MBMusicManager.Initialize();
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x000D86B4 File Offset: 0x000D68B4
		protected override void OnFinalize()
		{
			this._camera = null;
			this._videoPlayerView.SetEnable(false);
			this._videoPlayerView.FinalizePlayer();
			base.OnFinalize();
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x000D86DC File Offset: 0x000D68DC
		protected sealed override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (this._videoPlayerView == null)
			{
				Console.WriteLine("InitialScreen::OnFrameTick scene view null");
			}
			LoadingWindow.DisableGlobalLoadingWindow();
			if (Input.IsKeyDown(InputKey.LeftControl) && Input.IsKeyReleased(InputKey.E))
			{
				MBInitialScreenBase.OnEditModeEnterPress();
			}
			if (ScreenManager.TopScreen == this)
			{
				this.OnInitialScreenTick(dt);
			}
			Vec2 screenResolution = MBWindowManager.GetScreenResolution();
			if (this._screenResUsedForVideo != screenResolution)
			{
				this.RefreshVideoAspect(screenResolution);
				this._screenResUsedForVideo = screenResolution;
			}
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x000D8755 File Offset: 0x000D6955
		protected virtual void OnInitialScreenTick(float dt)
		{
			if (this._videoPlayerView == null || !this._isPlayingVideo)
			{
				this.RefreshScene();
			}
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x000D8773 File Offset: 0x000D6973
		protected override void OnActivate()
		{
			base.OnActivate();
			if (Utilities.renderingActive)
			{
				this.RefreshScene();
				Utilities.DisableGlobalLoadingWindow();
			}
			if (NativeConfig.DoLocalizationCheckAtStartup)
			{
				LocalizedTextManager.CheckValidity(new List<string>());
			}
			Module.CurrentModule.SetCanLoadModules(true);
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x000D87AC File Offset: 0x000D69AC
		private void RefreshScene()
		{
			this._isPlayingVideo = false;
			if (this._videoPlayerView != null)
			{
				this._videoPlayerView.StopVideo();
				this._videoPlayerView.FinalizePlayer();
				this._videoPlayerView = null;
			}
			this._videoPlayerView = VideoPlayerView.CreateVideoPlayerView();
			List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
			foreach (ModuleInfo moduleInfo in ModuleHelper.GetActiveModules())
			{
				string path = Path.Combine(moduleInfo.FolderPath, "Videos", "initial_menu").ToString();
				if (Directory.Exists(path))
				{
					string searchPattern = "*_pc.ivf";
					foreach (string path2 in Directory.GetDirectories(path))
					{
						string[] files = Directory.GetFiles(path2, "*.ogg");
						bool flag = files.Length != 0;
						string[] files2 = Directory.GetFiles(path2, searchPattern);
						bool flag2 = files2.Length != 0;
						if (flag && flag2)
						{
							list.Add(new KeyValuePair<string, string>(files2[0], files[0]));
						}
					}
				}
			}
			float framerate = 30f;
			string text = string.Empty;
			string text2 = string.Empty;
			if (list.Count > 0)
			{
				int count = list.Count;
				int index = new Random(DateTime.Now.Second).Next(count);
				text = list[index].Key;
				text2 = list[index].Value;
				this._videoPlayerView.PlayVideo(text, text2, framerate, true);
				this._isPlayingVideo = true;
			}
			Vec2 screenResolution = MBWindowManager.GetScreenResolution();
			this.RefreshVideoAspect(screenResolution);
			Debug.Print(string.Format("Initial Screen: Video is playing after refresh: {0} {1}::{2}", this._isPlayingVideo, text, text2), 0, Debug.DebugColor.White, 17592186044416UL);
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x000D897C File Offset: 0x000D6B7C
		private void RefreshVideoAspect(Vec2 screenRes)
		{
			float num = screenRes.x / screenRes.y;
			if (num > 1.7777778f)
			{
				float num2 = 1f - 1.7777778f / num;
				this._videoPlayerView.SetOffset(new Vec2(num2 * 0.5f, 0f));
				this._videoPlayerView.SetScale(new Vec2(1f - num2, 1f));
				return;
			}
			if (num < 1.7777778f)
			{
				float num3 = screenRes.y / screenRes.x;
				float num4 = 1f - 0.5625f / num3;
				this._videoPlayerView.SetOffset(new Vec2(0f, num4 * 0.5f));
				this._videoPlayerView.SetScale(new Vec2(1f, 1f - num4));
			}
		}

		// Token: 0x0600346D RID: 13421 RVA: 0x000D8A42 File Offset: 0x000D6C42
		private void OnSceneEditorWindowOpen()
		{
			GameStateManager.Current.CleanAndPushState(GameStateManager.Current.CreateState<EditorState>(), 0);
		}

		// Token: 0x0600346E RID: 13422 RVA: 0x000D8A59 File Offset: 0x000D6C59
		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			this._videoPlayerView.StopVideo();
			Module.CurrentModule.SetCanLoadModules(false);
		}

		// Token: 0x0600346F RID: 13423 RVA: 0x000D8A77 File Offset: 0x000D6C77
		protected override void OnPause()
		{
			LoadingWindow.DisableGlobalLoadingWindow();
			this._videoPlayerView.StopVideo();
			base.OnPause();
		}

		// Token: 0x06003470 RID: 13424 RVA: 0x000D8A8F File Offset: 0x000D6C8F
		protected override void OnResume()
		{
			base.OnResume();
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000D8A97 File Offset: 0x000D6C97
		public static void DoExitButtonAction()
		{
			MBAPI.IMBScreen.OnExitButtonClick();
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000D8AA3 File Offset: 0x000D6CA3
		public bool StartedRendering()
		{
			return true;
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000D8AA6 File Offset: 0x000D6CA6
		public static void OnEditModeEnterPress()
		{
			MBAPI.IMBScreen.OnEditModeEnterPress();
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000D8AB2 File Offset: 0x000D6CB2
		public static void OnEditModeEnterRelease()
		{
			MBAPI.IMBScreen.OnEditModeEnterRelease();
		}

		// Token: 0x0400161D RID: 5661
		private Camera _camera;

		// Token: 0x0400161E RID: 5662
		protected VideoPlayerView _videoPlayerView;

		// Token: 0x0400161F RID: 5663
		private Vec2 _screenResUsedForVideo = Vec2.Zero;

		// Token: 0x04001621 RID: 5665
		private bool _isPlayingVideo;
	}
}

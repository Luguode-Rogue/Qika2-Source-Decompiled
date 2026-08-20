using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.PlatformService;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200038E RID: 910
	public class MBProfileSelectionScreenBase : ScreenBase, IGameStateListener
	{
		// Token: 0x06003475 RID: 13429 RVA: 0x000D8ABE File Offset: 0x000D6CBE
		public MBProfileSelectionScreenBase(ProfileSelectionState state)
		{
			this._state = state;
		}

		// Token: 0x06003476 RID: 13430 RVA: 0x000D8ACD File Offset: 0x000D6CCD
		protected sealed override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (ScreenManager.TopScreen == this)
			{
				this.OnProfileSelectionTick(dt);
			}
		}

		// Token: 0x06003477 RID: 13431 RVA: 0x000D8AE5 File Offset: 0x000D6CE5
		protected virtual void OnProfileSelectionTick(float dt)
		{
		}

		// Token: 0x06003478 RID: 13432 RVA: 0x000D8AE7 File Offset: 0x000D6CE7
		protected void OnActivateProfileSelection()
		{
			PlatformServices.Instance.LoginUser();
		}

		// Token: 0x06003479 RID: 13433 RVA: 0x000D8AF3 File Offset: 0x000D6CF3
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x000D8AF5 File Offset: 0x000D6CF5
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000D8AF7 File Offset: 0x000D6CF7
		void IGameStateListener.OnFinalize()
		{
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x000D8AF9 File Offset: 0x000D6CF9
		void IGameStateListener.OnInitialize()
		{
			Utilities.DisableGlobalLoadingWindow();
			LoadingWindow.DisableGlobalLoadingWindow();
		}

		// Token: 0x04001622 RID: 5666
		private ProfileSelectionState _state;
	}
}

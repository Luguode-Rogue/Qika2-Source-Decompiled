using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.ScreenSystem;

namespace TaleWorlds.MountAndBlade.View.Screens
{
	// Token: 0x02000054 RID: 84
	[GameStateScreen(typeof(GameLoadingState))]
	public class GameLoadingScreen : ScreenBase, IGameStateListener
	{
		// Token: 0x060002B5 RID: 693 RVA: 0x00011FA6 File Offset: 0x000101A6
		public GameLoadingScreen(GameLoadingState gameLoadingState)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00011FAE File Offset: 0x000101AE
		protected override void OnActivate()
		{
			base.OnActivate();
			LoadingWindow.EnableGlobalLoadingWindow();
			Utilities.SetScreenTextRenderingState(false);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x00011FC1 File Offset: 0x000101C1
		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			Utilities.SetScreenTextRenderingState(true);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x00011FD0 File Offset: 0x000101D0
		void IGameStateListener.OnActivate()
		{
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x00011FD2 File Offset: 0x000101D2
		void IGameStateListener.OnDeactivate()
		{
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00011FD4 File Offset: 0x000101D4
		void IGameStateListener.OnInitialize()
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00011FD6 File Offset: 0x000101D6
		void IGameStateListener.OnFinalize()
		{
		}
	}
}

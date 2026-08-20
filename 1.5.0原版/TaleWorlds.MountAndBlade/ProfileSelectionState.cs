using System;
using TaleWorlds.Core;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000247 RID: 583
	public class ProfileSelectionState : GameState
	{
		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000775A1 File Offset: 0x000757A1
		// (set) Token: 0x060021D1 RID: 8657 RVA: 0x000775A9 File Offset: 0x000757A9
		public bool IsDirectPlayPossible { get; private set; } = true;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060021D2 RID: 8658 RVA: 0x000775B4 File Offset: 0x000757B4
		// (remove) Token: 0x060021D3 RID: 8659 RVA: 0x000775EC File Offset: 0x000757EC
		public event ProfileSelectionState.OnProfileSelectionEvent OnProfileSelection;

		// Token: 0x060021D4 RID: 8660 RVA: 0x00077621 File Offset: 0x00075821
		public void OnProfileSelected()
		{
			NativeOptions.ReadRGLConfigFiles();
			BannerlordConfig.Initialize();
			ProfileSelectionState.OnProfileSelectionEvent onProfileSelection = this.OnProfileSelection;
			if (onProfileSelection != null)
			{
				onProfileSelection();
			}
			this.StartGame();
		}

		// Token: 0x060021D5 RID: 8661 RVA: 0x00077644 File Offset: 0x00075844
		public void StartGame()
		{
			Module.CurrentModule.SetInitialModuleScreenAsRootScreen();
		}

		// Token: 0x0200053E RID: 1342
		// (Invoke) Token: 0x06003CE0 RID: 15584
		public delegate void OnProfileSelectionEvent();
	}
}

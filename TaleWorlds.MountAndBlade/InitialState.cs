using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000242 RID: 578
	public class InitialState : GameState
	{
		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x0600218E RID: 8590 RVA: 0x00076A70 File Offset: 0x00074C70
		public override bool IsMusicMenuState
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600218F RID: 8591 RVA: 0x00076A74 File Offset: 0x00074C74
		// (remove) Token: 0x06002190 RID: 8592 RVA: 0x00076AAC File Offset: 0x00074CAC
		public event OnInitialMenuOptionInvokedDelegate OnInitialMenuOptionInvoked;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06002191 RID: 8593 RVA: 0x00076AE4 File Offset: 0x00074CE4
		// (remove) Token: 0x06002192 RID: 8594 RVA: 0x00076B1C File Offset: 0x00074D1C
		public event OnGameContentUpdatedDelegate OnGameContentUpdated;

		// Token: 0x06002193 RID: 8595 RVA: 0x00076B51 File Offset: 0x00074D51
		protected override void OnActivate()
		{
			base.OnActivate();
			MBMusicManager mbmusicManager = MBMusicManager.Current;
			if (mbmusicManager == null)
			{
				return;
			}
			mbmusicManager.UnpauseMusicManagerSystem();
		}

		// Token: 0x06002194 RID: 8596 RVA: 0x00076B68 File Offset: 0x00074D68
		protected override void OnTick(float dt)
		{
			base.OnTick(dt);
		}

		// Token: 0x06002195 RID: 8597 RVA: 0x00076B71 File Offset: 0x00074D71
		public void OnExecutedInitialStateOption(InitialStateOption target)
		{
			OnInitialMenuOptionInvokedDelegate onInitialMenuOptionInvoked = this.OnInitialMenuOptionInvoked;
			if (onInitialMenuOptionInvoked == null)
			{
				return;
			}
			onInitialMenuOptionInvoked(target);
		}

		// Token: 0x06002196 RID: 8598 RVA: 0x00076B84 File Offset: 0x00074D84
		public void RefreshContentState()
		{
			OnGameContentUpdatedDelegate onGameContentUpdated = this.OnGameContentUpdated;
			if (onGameContentUpdated == null)
			{
				return;
			}
			onGameContentUpdated();
		}
	}
}

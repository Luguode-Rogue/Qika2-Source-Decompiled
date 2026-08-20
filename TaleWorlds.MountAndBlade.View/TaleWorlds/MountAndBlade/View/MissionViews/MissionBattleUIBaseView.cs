using System;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x0200006C RID: 108
	public abstract class MissionBattleUIBaseView : MissionView
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x0001F4AC File Offset: 0x0001D6AC
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x0001F4B4 File Offset: 0x0001D6B4
		public bool IsViewCreated { get; private set; }

		// Token: 0x06000433 RID: 1075
		protected abstract void OnCreateView();

		// Token: 0x06000434 RID: 1076
		protected abstract void OnDestroyView();

		// Token: 0x06000435 RID: 1077 RVA: 0x0001F4BD File Offset: 0x0001D6BD
		private void OnEnableView()
		{
			this.OnCreateView();
			this.IsViewCreated = true;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x0001F4CC File Offset: 0x0001D6CC
		private void OnDisableView()
		{
			this.OnDestroyView();
			this.IsViewCreated = false;
		}

		// Token: 0x06000437 RID: 1079
		protected abstract override void OnSuspendView();

		// Token: 0x06000438 RID: 1080
		protected abstract override void OnResumeView();

		// Token: 0x06000439 RID: 1081 RVA: 0x0001F4DB File Offset: 0x0001D6DB
		public override void OnMissionScreenInitialize()
		{
			base.OnMissionScreenInitialize();
			if (GameNetwork.IsMultiplayer)
			{
				this.OnEnableView();
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001F4F0 File Offset: 0x0001D6F0
		public override void OnMissionScreenTick(float dt)
		{
			base.OnMissionScreenTick(dt);
			if (!GameNetwork.IsMultiplayer && !MBCommon.IsPaused)
			{
				if (!this.IsViewCreated && !BannerlordConfig.HideBattleUI)
				{
					this.OnEnableView();
					return;
				}
				if (this.IsViewCreated && BannerlordConfig.HideBattleUI)
				{
					this.OnDisableView();
				}
			}
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001F53D File Offset: 0x0001D73D
		public override void OnMissionScreenFinalize()
		{
			base.OnMissionScreenFinalize();
			if (this.IsViewCreated)
			{
				this.OnDisableView();
			}
		}
	}
}

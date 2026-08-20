using System;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.PlatformService;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000251 RID: 593
	internal class OnSessionInvitationAcceptedJob : Job
	{
		// Token: 0x06002203 RID: 8707 RVA: 0x00077A6C File Offset: 0x00075C6C
		public OnSessionInvitationAcceptedJob(SessionInvitationType sessionInvitationType)
		{
			this._sessionInvitationType = sessionInvitationType;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x00077A7C File Offset: 0x00075C7C
		public override void DoJob(float dt)
		{
			base.DoJob(dt);
			if (MBGameManager.Current != null)
			{
				MBGameManager.Current.OnSessionInvitationAccepted(this._sessionInvitationType);
			}
			else if (GameStateManager.Current != null && GameStateManager.Current.ActiveState != null)
			{
				GameStateManager.Current.CleanStates(0);
			}
			base.Finished = true;
		}

		// Token: 0x04000D11 RID: 3345
		private readonly SessionInvitationType _sessionInvitationType;
	}
}

using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200036E RID: 878
	public abstract class UsableMissionObjectComponent
	{
		// Token: 0x060032A8 RID: 12968 RVA: 0x000CF7F8 File Offset: 0x000CD9F8
		protected internal virtual void OnAdded(Scene scene)
		{
		}

		// Token: 0x060032A9 RID: 12969 RVA: 0x000CF7FA File Offset: 0x000CD9FA
		protected internal virtual void OnRemoved()
		{
		}

		// Token: 0x060032AA RID: 12970 RVA: 0x000CF7FC File Offset: 0x000CD9FC
		protected internal virtual void OnFocusGain(Agent userAgent)
		{
		}

		// Token: 0x060032AB RID: 12971 RVA: 0x000CF7FE File Offset: 0x000CD9FE
		protected internal virtual void OnFocusLose(Agent userAgent)
		{
		}

		// Token: 0x060032AC RID: 12972 RVA: 0x000CF800 File Offset: 0x000CDA00
		public virtual bool IsOnTickRequired()
		{
			return false;
		}

		// Token: 0x060032AD RID: 12973 RVA: 0x000CF803 File Offset: 0x000CDA03
		protected internal virtual void OnTick(float dt)
		{
		}

		// Token: 0x060032AE RID: 12974 RVA: 0x000CF805 File Offset: 0x000CDA05
		protected internal virtual void OnEditorTick(float dt)
		{
		}

		// Token: 0x060032AF RID: 12975 RVA: 0x000CF807 File Offset: 0x000CDA07
		protected internal virtual void OnEditorValidate()
		{
		}

		// Token: 0x060032B0 RID: 12976 RVA: 0x000CF809 File Offset: 0x000CDA09
		protected internal virtual void OnUse(Agent userAgent)
		{
		}

		// Token: 0x060032B1 RID: 12977 RVA: 0x000CF80B File Offset: 0x000CDA0B
		protected internal virtual void OnUseStopped(Agent userAgent, bool isSuccessful = true)
		{
		}

		// Token: 0x060032B2 RID: 12978 RVA: 0x000CF80D File Offset: 0x000CDA0D
		protected internal virtual void OnMissionReset()
		{
		}

		// Token: 0x060032B3 RID: 12979 RVA: 0x000CF80F File Offset: 0x000CDA0F
		protected internal virtual void OnMissionObjectDisabled()
		{
		}
	}
}

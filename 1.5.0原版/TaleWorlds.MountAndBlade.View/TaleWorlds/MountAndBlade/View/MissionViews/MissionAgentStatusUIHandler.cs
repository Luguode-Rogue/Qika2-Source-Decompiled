using System;
using TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction;
using TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction.InteractionItems;

namespace TaleWorlds.MountAndBlade.View.MissionViews
{
	// Token: 0x0200006B RID: 107
	public class MissionAgentStatusUIHandler : MissionBattleUIBaseView, IInteractionInterfaceHandler
	{
		// Token: 0x0600042A RID: 1066 RVA: 0x0001F49D File Offset: 0x0001D69D
		public virtual void AddInteractionMessage(MissionInteractionItemBaseVM message)
		{
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0001F49F File Offset: 0x0001D69F
		public virtual void RemoveInteractionMessage(MissionInteractionItemBaseVM message)
		{
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0001F4A1 File Offset: 0x0001D6A1
		public virtual bool HasInteractionMessage(MissionInteractionItemBaseVM message)
		{
			return false;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		protected override void OnCreateView()
		{
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x0001F4A6 File Offset: 0x0001D6A6
		protected override void OnDestroyView()
		{
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001F4A8 File Offset: 0x0001D6A8
		protected override void OnSuspendView()
		{
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001F4AA File Offset: 0x0001D6AA
		protected override void OnResumeView()
		{
		}
	}
}

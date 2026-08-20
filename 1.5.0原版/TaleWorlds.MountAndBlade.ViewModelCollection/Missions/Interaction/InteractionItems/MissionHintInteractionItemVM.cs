using System;
using TaleWorlds.MountAndBlade.Missions.Hints;

namespace TaleWorlds.MountAndBlade.ViewModelCollection.Missions.Interaction.InteractionItems
{
	// Token: 0x02000042 RID: 66
	internal class MissionHintInteractionItemVM : MissionInteractionItemBaseVM
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x0001595D File Offset: 0x00013B5D
		public MissionHintInteractionItemVM(MissionHint hint)
		{
			this.Hint = hint;
			this.RefreshValues();
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00015972 File Offset: 0x00013B72
		public override void RefreshValues()
		{
			base.RefreshValues();
			base.Message = this.Hint.Description.ToString();
		}

		// Token: 0x04000293 RID: 659
		public readonly MissionHint Hint;
	}
}

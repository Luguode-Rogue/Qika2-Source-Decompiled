using System;
using TaleWorlds.MountAndBlade.View;
using TaleWorlds.MountAndBlade.View.MissionViews;

namespace TaleWorlds.MountAndBlade.Multiplayer.GauntletUI.Mission
{
	// Token: 0x02000012 RID: 18
	[OverrideView(typeof(MissionCheatView))]
	public class MissionGauntletMultiplayerCheatView : MissionCheatView
	{
		// Token: 0x060000D8 RID: 216 RVA: 0x00005C31 File Offset: 0x00003E31
		public override bool GetIsCheatsAvailable()
		{
			return false;
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005C34 File Offset: 0x00003E34
		public override void InitializeScreen()
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005C36 File Offset: 0x00003E36
		public override void FinalizeScreen()
		{
		}
	}
}

using System;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001B6 RID: 438
	[ScriptingInterfaceBase]
	internal interface IMBTeam
	{
		// Token: 0x060018FD RID: 6397
		[EngineMethod("is_enemy", false, null, true)]
		bool IsEnemy(UIntPtr missionPointer, int teamIndex, int otherTeamIndex);

		// Token: 0x060018FE RID: 6398
		[EngineMethod("set_is_enemy", false, null, false)]
		void SetIsEnemy(UIntPtr missionPointer, int teamIndex, int otherTeamIndex, bool isEnemy);
	}
}

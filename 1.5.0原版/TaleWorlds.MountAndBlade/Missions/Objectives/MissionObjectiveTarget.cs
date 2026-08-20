using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace TaleWorlds.MountAndBlade.Missions.Objectives
{
	// Token: 0x020003EA RID: 1002
	public abstract class MissionObjectiveTarget
	{
		// Token: 0x0600377A RID: 14202
		public abstract bool IsActive();

		// Token: 0x0600377B RID: 14203
		public abstract TextObject GetName();

		// Token: 0x0600377C RID: 14204
		public abstract Vec3 GetGlobalPosition();
	}
}

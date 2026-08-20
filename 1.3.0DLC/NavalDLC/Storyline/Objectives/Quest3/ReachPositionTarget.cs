using System;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest3
{
	// Token: 0x0200005D RID: 93
	internal class ReachPositionTarget : MissionObjectiveTarget
	{
		// Token: 0x060005C8 RID: 1480 RVA: 0x00022F5D File Offset: 0x0002115D
		internal ReachPositionTarget(Vec3 escapePosition, TextObject name)
		{
			this._name = name;
			this._position = escapePosition;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00022F73 File Offset: 0x00021173
		public override Vec3 GetGlobalPosition()
		{
			return this._position + Vec3.Up * 3f;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00022F8F File Offset: 0x0002118F
		public override TextObject GetName()
		{
			return this._name;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x00022F97 File Offset: 0x00021197
		public override bool IsActive()
		{
			return true;
		}

		// Token: 0x040002C5 RID: 709
		private readonly Vec3 _position;

		// Token: 0x040002C6 RID: 710
		private readonly TextObject _name;
	}
}

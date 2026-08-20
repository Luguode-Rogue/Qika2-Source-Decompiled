using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x02000051 RID: 81
	public class Quest5ReachAlliesObjective : MissionObjective
	{
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x000226F3 File Offset: 0x000208F3
		public override string UniqueId
		{
			get
			{
				return "quest_5_reach_allies_objective";
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x000226FA File Offset: 0x000208FA
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=LBNwZ3HS}Keep Watch", null);
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000576 RID: 1398 RVA: 0x00022707 File Offset: 0x00020907
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=araGPQbp}Keep watch for approaching enemy ships.", null);
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00022714 File Offset: 0x00020914
		public Quest5ReachAlliesObjective(Mission mission, VolumeBox targetVolumeBox) : base(mission)
		{
			this._targetVolumeBox = targetVolumeBox;
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00022724 File Offset: 0x00020924
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00022727 File Offset: 0x00020927
		protected override bool IsCompletionRequirementsMet()
		{
			Agent main = Agent.Main;
			return main != null && main.IsActive() && this._targetVolumeBox.IsPointIn(Agent.Main.Position);
		}

		// Token: 0x040002B0 RID: 688
		private readonly VolumeBox _targetVolumeBox;
	}
}

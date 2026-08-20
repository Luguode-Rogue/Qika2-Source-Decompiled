using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000068 RID: 104
	public class HelpingAnAllyMissionObjective : MissionObjective
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x00023978 File Offset: 0x00021B78
		public HelpingAnAllyMissionObjective(Mission mission) : base(mission)
		{
			this._name = new TextObject("{=J9ruJTIQ}Protect the Merchants", null);
			this._description = new TextObject("{=u2q4PdaI}Defeat all Sea Hounds before they capture the Vlandian merchantman", null);
			this._cachedProgress = default(MissionObjectiveProgressInfo);
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x000239AF File Offset: 0x00021BAF
		public override string UniqueId
		{
			get
			{
				return "HelpingAnAllyMissionObjective";
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x000239B6 File Offset: 0x00021BB6
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x000239BE File Offset: 0x00021BBE
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x000239C6 File Offset: 0x00021BC6
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x000239C9 File Offset: 0x00021BC9
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x000239CC File Offset: 0x00021BCC
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002ED RID: 749
		private readonly TextObject _name;

		// Token: 0x040002EE RID: 750
		private readonly TextObject _description;

		// Token: 0x040002EF RID: 751
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}

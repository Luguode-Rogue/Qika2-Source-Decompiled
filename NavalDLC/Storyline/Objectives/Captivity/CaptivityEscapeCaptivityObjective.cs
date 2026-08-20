using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Captivity
{
	// Token: 0x02000065 RID: 101
	public class CaptivityEscapeCaptivityObjective : MissionObjective
	{
		// Token: 0x060005FB RID: 1531 RVA: 0x00023654 File Offset: 0x00021854
		public CaptivityEscapeCaptivityObjective(Mission mission, NavalStorylineCaptivityMissionController captivityMissionController) : base(mission)
		{
			this._name = new TextObject("{=Kl4fHd5i}Escape Captivity", null);
			this._description = new TextObject("{=3Tvyyz7p}Unchain yourself from the oar bench.", null);
			this._captivityMissionController = captivityMissionController;
			this._cachedProgress.RequiredProgressAmount = 0;
			this._cachedProgress.CurrentProgressAmount = 0;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x000236A9 File Offset: 0x000218A9
		public override string UniqueId
		{
			get
			{
				return "CaptivityEscapeCaptivityObjective";
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x000236B0 File Offset: 0x000218B0
		public override TextObject Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x000236B8 File Offset: 0x000218B8
		public override TextObject Description
		{
			get
			{
				return this._description;
			}
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x000236C0 File Offset: 0x000218C0
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x000236C3 File Offset: 0x000218C3
		protected override bool IsCompletionRequirementsMet()
		{
			return this._captivityMissionController.IsPlayerFree;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x000236D0 File Offset: 0x000218D0
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			return this._cachedProgress;
		}

		// Token: 0x040002DF RID: 735
		private readonly NavalStorylineCaptivityMissionController _captivityMissionController;

		// Token: 0x040002E0 RID: 736
		private readonly TextObject _name;

		// Token: 0x040002E1 RID: 737
		private readonly TextObject _description;

		// Token: 0x040002E2 RID: 738
		private MissionObjectiveProgressInfo _cachedProgress;
	}
}

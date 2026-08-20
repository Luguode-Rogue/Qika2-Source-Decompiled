using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004E RID: 78
	public class Quest5EscapeObjective : MissionObjective
	{
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00022616 File Offset: 0x00020816
		public override string UniqueId
		{
			get
			{
				return "quest_5_escape_objective";
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0002261D File Offset: 0x0002081D
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=BkIpqqTD}Hold Off Sea Hounds", null);
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0002262A File Offset: 0x0002082A
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=ZTiHqbi9}Fight off any Sea Hound pursuers until Gunnar can steer the ship to safety.", null);
			}
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00022637 File Offset: 0x00020837
		public Quest5EscapeObjective(Mission mission, TextObject description) : base(mission)
		{
			this._description = description;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00022647 File Offset: 0x00020847
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0002264A File Offset: 0x0002084A
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}

		// Token: 0x040002AE RID: 686
		private readonly TextObject _description;
	}
}

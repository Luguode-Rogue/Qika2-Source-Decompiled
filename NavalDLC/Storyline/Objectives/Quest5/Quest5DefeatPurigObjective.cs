using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004C RID: 76
	public class Quest5DefeatPurigObjective : MissionObjective
	{
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000555 RID: 1365 RVA: 0x000224F6 File Offset: 0x000206F6
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_purig_objective";
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x000224FD File Offset: 0x000206FD
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=lJ5BA3k4}Defeat Purig - Duel", null);
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0002250A File Offset: 0x0002070A
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=oNBSZp8H}Defeat Purig in a duel.", null);
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00022517 File Offset: 0x00020717
		public Quest5DefeatPurigObjective(Mission mission, Agent purigAgent) : base(mission)
		{
			this._purigAgent = purigAgent;
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00022527 File Offset: 0x00020727
		protected override bool IsActivationRequirementsMet()
		{
			return this._purigAgent != null;
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00022532 File Offset: 0x00020732
		protected override bool IsCompletionRequirementsMet()
		{
			return this._purigAgent == null || !this._purigAgent.IsActive();
		}

		// Token: 0x040002AB RID: 683
		private readonly Agent _purigAgent;
	}
}

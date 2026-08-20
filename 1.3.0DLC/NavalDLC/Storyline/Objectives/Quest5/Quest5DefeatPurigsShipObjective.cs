using System;
using System.Collections.Generic;
using System.Linq;
using NavalDLC.Missions.Objects;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004D RID: 77
	public class Quest5DefeatPurigsShipObjective : MissionObjective
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x0002254C File Offset: 0x0002074C
		public override string UniqueId
		{
			get
			{
				return "quest_5_defeat_purigs_ship_objective";
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00022553 File Offset: 0x00020753
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=CedcuMUS}Defeat Purig's crew", null);
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00022560 File Offset: 0x00020760
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=YDPv1Nsm}Board Purig's ship and defeat his crew.", null);
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002256D File Offset: 0x0002076D
		public Quest5DefeatPurigsShipObjective(Mission mission, List<Agent> purigShipAgents, MissionShip purigsShip) : base(mission)
		{
			base.AddTarget(new Quest5DefeatPurigsShipObjective.DefeatPurigsShipTarget(purigsShip));
			this._purigShipAgents = purigShipAgents;
			this._cachedProgress = default(MissionObjectiveProgressInfo);
			this._cachedProgress.RequiredProgressAmount = this._purigShipAgents.Count;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x000225AB File Offset: 0x000207AB
		public override MissionObjectiveProgressInfo GetCurrentProgress()
		{
			this._cachedProgress.CurrentProgressAmount = this._cachedProgress.RequiredProgressAmount - this._purigShipAgents.Count<Agent>();
			return this._cachedProgress;
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x000225D5 File Offset: 0x000207D5
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x000225D8 File Offset: 0x000207D8
		protected override bool IsCompletionRequirementsMet()
		{
			if (!this._purigShipAgents.IsEmpty<Agent>())
			{
				return !this._purigShipAgents.Any((Agent a) => a.IsActive());
			}
			return true;
		}

		// Token: 0x040002AC RID: 684
		private readonly List<Agent> _purigShipAgents;

		// Token: 0x040002AD RID: 685
		private MissionObjectiveProgressInfo _cachedProgress;

		// Token: 0x020001D9 RID: 473
		private class DefeatPurigsShipTarget : MissionObjectiveTarget
		{
			// Token: 0x06001AC2 RID: 6850 RVA: 0x000B6A2B File Offset: 0x000B4C2B
			public DefeatPurigsShipTarget(MissionShip target)
			{
				this._target = target;
			}

			// Token: 0x06001AC3 RID: 6851 RVA: 0x000B6A3A File Offset: 0x000B4C3A
			public override TextObject GetName()
			{
				return new TextObject("{=ny9Rllh3}Purig's Ship", null);
			}

			// Token: 0x06001AC4 RID: 6852 RVA: 0x000B6A47 File Offset: 0x000B4C47
			public override Vec3 GetGlobalPosition()
			{
				return this._target.GlobalFrame.origin + Vec3.Up;
			}

			// Token: 0x06001AC5 RID: 6853 RVA: 0x000B6A63 File Offset: 0x000B4C63
			public override bool IsActive()
			{
				Agent main = Agent.Main;
				return main != null && main.IsActive() && !this._target.GetIsAgentOnShip(Agent.Main, false);
			}

			// Token: 0x04000DC8 RID: 3528
			private readonly MissionShip _target;
		}
	}
}

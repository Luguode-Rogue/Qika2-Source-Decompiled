using System;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest5
{
	// Token: 0x0200004F RID: 79
	public class Quest5GunnarUsesShipObjective : MissionObjective
	{
		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0002264D File Offset: 0x0002084D
		public override string UniqueId
		{
			get
			{
				return "quest_5_gunnar_uses_ship_objective";
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00022654 File Offset: 0x00020854
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=LBNwZ3HS}Keep Watch", null);
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00022661 File Offset: 0x00020861
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=araGPQbp}Keep watch for approaching enemy ships.", null);
			}
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002266E File Offset: 0x0002086E
		public Quest5GunnarUsesShipObjective(Mission mission) : base(mission)
		{
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00022677 File Offset: 0x00020877
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002267A File Offset: 0x0002087A
		protected override bool IsCompletionRequirementsMet()
		{
			return false;
		}
	}
}

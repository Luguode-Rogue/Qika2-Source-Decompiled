using System;
using NavalDLC.Missions.Objects;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.Missions.Objectives;

namespace NavalDLC.Storyline.Objectives.Quest4
{
	// Token: 0x02000055 RID: 85
	public class BoardFloatingFortressObjective : MissionObjective
	{
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x000228CD File Offset: 0x00020ACD
		public override string UniqueId
		{
			get
			{
				return "naval_storyline_quest_4_board_floating_fortress_objective";
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x000228D4 File Offset: 0x00020AD4
		public override TextObject Name
		{
			get
			{
				return new TextObject("{=UcZmBaYV}Storm the Floating Fortress", null);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x000228E1 File Offset: 0x00020AE1
		public override TextObject Description
		{
			get
			{
				return new TextObject("{=wCiAvXU6}Lead your fleet in to board Crusas’ lashed-together ships", null);
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000228EE File Offset: 0x00020AEE
		public BoardFloatingFortressObjective(Mission mission, MissionShip playerShip, MBList<MissionShip> enemyShips) : base(mission)
		{
			this._playerShip = playerShip;
			this._enemyShips = enemyShips;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00022905 File Offset: 0x00020B05
		protected override bool IsActivationRequirementsMet()
		{
			return true;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00022908 File Offset: 0x00020B08
		protected override bool IsCompletionRequirementsMet()
		{
			foreach (MissionShip item in this._playerShip.GetConnectedShips())
			{
				if (this._enemyShips.Contains(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x040002B6 RID: 694
		private readonly MissionShip _playerShip;

		// Token: 0x040002B7 RID: 695
		private readonly MBList<MissionShip> _enemyShips;
	}
}

using System;
using TaleWorlds.InputSystem;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000370 RID: 880
	public static class DebugSiegeBehavior
	{
		// Token: 0x060032B7 RID: 12983 RVA: 0x000CF82C File Offset: 0x000CDA2C
		public static void SiegeDebug()
		{
			if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtRam"))
			{
				DebugSiegeBehavior.DebugDefendState = DebugSiegeBehavior.DebugStateDefender.DebugDefendersToRam;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtSt"))
			{
				DebugSiegeBehavior.DebugDefendState = DebugSiegeBehavior.DebugStateDefender.DebugDefendersToTower;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtBallistas2"))
			{
				DebugSiegeBehavior.DebugDefendState = DebugSiegeBehavior.DebugStateDefender.DebugDefendersToBallistae;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtMangonels2"))
			{
				DebugSiegeBehavior.DebugDefendState = DebugSiegeBehavior.DebugStateDefender.DebugDefendersToMangonels;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtNone2"))
			{
				DebugSiegeBehavior.DebugDefendState = DebugSiegeBehavior.DebugStateDefender.None;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtBallistas"))
			{
				DebugSiegeBehavior.DebugAttackState = DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToBallistae;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtMangonels"))
			{
				DebugSiegeBehavior.DebugAttackState = DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToMangonels;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtBattlements"))
			{
				DebugSiegeBehavior.DebugAttackState = DebugSiegeBehavior.DebugStateAttacker.DebugAttackersToBattlements;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyAimAtNone"))
			{
				DebugSiegeBehavior.DebugAttackState = DebugSiegeBehavior.DebugStateAttacker.None;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyTargetDebugActive"))
			{
				DebugSiegeBehavior.ToggleTargetDebug = true;
			}
			else if (Input.DebugInput.IsHotKeyPressed("DebugSiegeBehaviorHotkeyTargetDebugDisactive"))
			{
				DebugSiegeBehavior.ToggleTargetDebug = false;
			}
			bool toggleTargetDebug = DebugSiegeBehavior.ToggleTargetDebug;
		}

		// Token: 0x04001573 RID: 5491
		public static bool ToggleTargetDebug;

		// Token: 0x04001574 RID: 5492
		public static DebugSiegeBehavior.DebugStateAttacker DebugAttackState;

		// Token: 0x04001575 RID: 5493
		public static DebugSiegeBehavior.DebugStateDefender DebugDefendState;

		// Token: 0x02000650 RID: 1616
		public enum DebugStateAttacker
		{
			// Token: 0x04002177 RID: 8567
			None,
			// Token: 0x04002178 RID: 8568
			DebugAttackersToBallistae,
			// Token: 0x04002179 RID: 8569
			DebugAttackersToMangonels,
			// Token: 0x0400217A RID: 8570
			DebugAttackersToBattlements
		}

		// Token: 0x02000651 RID: 1617
		public enum DebugStateDefender
		{
			// Token: 0x0400217C RID: 8572
			None,
			// Token: 0x0400217D RID: 8573
			DebugDefendersToBallistae,
			// Token: 0x0400217E RID: 8574
			DebugDefendersToMangonels,
			// Token: 0x0400217F RID: 8575
			DebugDefendersToRam,
			// Token: 0x04002180 RID: 8576
			DebugDefendersToTower
		}
	}
}

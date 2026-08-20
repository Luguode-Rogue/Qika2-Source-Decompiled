using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F1 RID: 497
	public static class CombatSoundContainer
	{
		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x06001CFC RID: 7420 RVA: 0x000636FE File Offset: 0x000618FE
		// (set) Token: 0x06001CFD RID: 7421 RVA: 0x00063705 File Offset: 0x00061905
		public static int SoundCodeMissionCombatBluntHigh { get; private set; }

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x06001CFE RID: 7422 RVA: 0x0006370D File Offset: 0x0006190D
		// (set) Token: 0x06001CFF RID: 7423 RVA: 0x00063714 File Offset: 0x00061914
		public static int SoundCodeMissionCombatBluntLow { get; private set; }

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06001D00 RID: 7424 RVA: 0x0006371C File Offset: 0x0006191C
		// (set) Token: 0x06001D01 RID: 7425 RVA: 0x00063723 File Offset: 0x00061923
		public static int SoundCodeMissionCombatBluntMed { get; private set; }

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06001D02 RID: 7426 RVA: 0x0006372B File Offset: 0x0006192B
		// (set) Token: 0x06001D03 RID: 7427 RVA: 0x00063732 File Offset: 0x00061932
		public static int SoundCodeMissionCombatBoulderHigh { get; private set; }

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001D04 RID: 7428 RVA: 0x0006373A File Offset: 0x0006193A
		// (set) Token: 0x06001D05 RID: 7429 RVA: 0x00063741 File Offset: 0x00061941
		public static int SoundCodeMissionCombatBoulderLow { get; private set; }

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06001D06 RID: 7430 RVA: 0x00063749 File Offset: 0x00061949
		// (set) Token: 0x06001D07 RID: 7431 RVA: 0x00063750 File Offset: 0x00061950
		public static int SoundCodeMissionCombatBoulderMed { get; private set; }

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x06001D08 RID: 7432 RVA: 0x00063758 File Offset: 0x00061958
		// (set) Token: 0x06001D09 RID: 7433 RVA: 0x0006375F File Offset: 0x0006195F
		public static int SoundCodeMissionCombatCutHigh { get; private set; }

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001D0A RID: 7434 RVA: 0x00063767 File Offset: 0x00061967
		// (set) Token: 0x06001D0B RID: 7435 RVA: 0x0006376E File Offset: 0x0006196E
		public static int SoundCodeMissionCombatCutLow { get; private set; }

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001D0C RID: 7436 RVA: 0x00063776 File Offset: 0x00061976
		// (set) Token: 0x06001D0D RID: 7437 RVA: 0x0006377D File Offset: 0x0006197D
		public static int SoundCodeMissionCombatCutMed { get; private set; }

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001D0E RID: 7438 RVA: 0x00063785 File Offset: 0x00061985
		// (set) Token: 0x06001D0F RID: 7439 RVA: 0x0006378C File Offset: 0x0006198C
		public static int SoundCodeMissionCombatMissileHigh { get; private set; }

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06001D10 RID: 7440 RVA: 0x00063794 File Offset: 0x00061994
		// (set) Token: 0x06001D11 RID: 7441 RVA: 0x0006379B File Offset: 0x0006199B
		public static int SoundCodeMissionCombatMissileLow { get; private set; }

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000637A3 File Offset: 0x000619A3
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x000637AA File Offset: 0x000619AA
		public static int SoundCodeMissionCombatMissileMed { get; private set; }

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x000637B2 File Offset: 0x000619B2
		// (set) Token: 0x06001D15 RID: 7445 RVA: 0x000637B9 File Offset: 0x000619B9
		public static int SoundCodeMissionCombatPierceHigh { get; private set; }

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000637C1 File Offset: 0x000619C1
		// (set) Token: 0x06001D17 RID: 7447 RVA: 0x000637C8 File Offset: 0x000619C8
		public static int SoundCodeMissionCombatPierceLow { get; private set; }

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001D18 RID: 7448 RVA: 0x000637D0 File Offset: 0x000619D0
		// (set) Token: 0x06001D19 RID: 7449 RVA: 0x000637D7 File Offset: 0x000619D7
		public static int SoundCodeMissionCombatPierceMed { get; private set; }

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x000637DF File Offset: 0x000619DF
		// (set) Token: 0x06001D1B RID: 7451 RVA: 0x000637E6 File Offset: 0x000619E6
		public static int SoundCodeMissionCombatPunchHigh { get; private set; }

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06001D1C RID: 7452 RVA: 0x000637EE File Offset: 0x000619EE
		// (set) Token: 0x06001D1D RID: 7453 RVA: 0x000637F5 File Offset: 0x000619F5
		public static int SoundCodeMissionCombatPunchLow { get; private set; }

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06001D1E RID: 7454 RVA: 0x000637FD File Offset: 0x000619FD
		// (set) Token: 0x06001D1F RID: 7455 RVA: 0x00063804 File Offset: 0x00061A04
		public static int SoundCodeMissionCombatPunchMed { get; private set; }

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001D20 RID: 7456 RVA: 0x0006380C File Offset: 0x00061A0C
		// (set) Token: 0x06001D21 RID: 7457 RVA: 0x00063813 File Offset: 0x00061A13
		public static int SoundCodeMissionCombatThrowingAxeHigh { get; private set; }

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x0006381B File Offset: 0x00061A1B
		// (set) Token: 0x06001D23 RID: 7459 RVA: 0x00063822 File Offset: 0x00061A22
		public static int SoundCodeMissionCombatThrowingAxeLow { get; private set; }

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x0006382A File Offset: 0x00061A2A
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x00063831 File Offset: 0x00061A31
		public static int SoundCodeMissionCombatThrowingAxeMed { get; private set; }

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x00063839 File Offset: 0x00061A39
		// (set) Token: 0x06001D27 RID: 7463 RVA: 0x00063840 File Offset: 0x00061A40
		public static int SoundCodeMissionCombatThrowingDaggerHigh { get; private set; }

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x00063848 File Offset: 0x00061A48
		// (set) Token: 0x06001D29 RID: 7465 RVA: 0x0006384F File Offset: 0x00061A4F
		public static int SoundCodeMissionCombatThrowingDaggerLow { get; private set; }

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x00063857 File Offset: 0x00061A57
		// (set) Token: 0x06001D2B RID: 7467 RVA: 0x0006385E File Offset: 0x00061A5E
		public static int SoundCodeMissionCombatThrowingDaggerMed { get; private set; }

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001D2C RID: 7468 RVA: 0x00063866 File Offset: 0x00061A66
		// (set) Token: 0x06001D2D RID: 7469 RVA: 0x0006386D File Offset: 0x00061A6D
		public static int SoundCodeMissionCombatThrowingStoneHigh { get; private set; }

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x00063875 File Offset: 0x00061A75
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x0006387C File Offset: 0x00061A7C
		public static int SoundCodeMissionCombatThrowingStoneLow { get; private set; }

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x00063884 File Offset: 0x00061A84
		// (set) Token: 0x06001D31 RID: 7473 RVA: 0x0006388B File Offset: 0x00061A8B
		public static int SoundCodeMissionCombatThrowingStoneMed { get; private set; }

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x00063893 File Offset: 0x00061A93
		// (set) Token: 0x06001D33 RID: 7475 RVA: 0x0006389A File Offset: 0x00061A9A
		public static int SoundCodeMissionCombatChargeDamage { get; private set; }

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x000638A2 File Offset: 0x00061AA2
		// (set) Token: 0x06001D35 RID: 7477 RVA: 0x000638A9 File Offset: 0x00061AA9
		public static int SoundCodeMissionCombatKick { get; private set; }

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001D36 RID: 7478 RVA: 0x000638B1 File Offset: 0x00061AB1
		// (set) Token: 0x06001D37 RID: 7479 RVA: 0x000638B8 File Offset: 0x00061AB8
		public static int SoundCodeMissionCombatPlayerhit { get; private set; }

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001D38 RID: 7480 RVA: 0x000638C0 File Offset: 0x00061AC0
		// (set) Token: 0x06001D39 RID: 7481 RVA: 0x000638C7 File Offset: 0x00061AC7
		public static int SoundCodeMissionCombatWoodShieldBash { get; private set; }

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000638CF File Offset: 0x00061ACF
		// (set) Token: 0x06001D3B RID: 7483 RVA: 0x000638D6 File Offset: 0x00061AD6
		public static int SoundCodeMissionCombatMetalShieldBash { get; private set; }

		// Token: 0x06001D3C RID: 7484 RVA: 0x000638DE File Offset: 0x00061ADE
		static CombatSoundContainer()
		{
			CombatSoundContainer.UpdateMissionCombatSoundCodes();
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x000638E8 File Offset: 0x00061AE8
		private static void UpdateMissionCombatSoundCodes()
		{
			CombatSoundContainer.SoundCodeMissionCombatBluntHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/blunt/high");
			CombatSoundContainer.SoundCodeMissionCombatBluntLow = SoundEvent.GetEventIdFromString("event:/mission/combat/blunt/low");
			CombatSoundContainer.SoundCodeMissionCombatBluntMed = SoundEvent.GetEventIdFromString("event:/mission/combat/blunt/med");
			CombatSoundContainer.SoundCodeMissionCombatBoulderHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/boulder/high");
			CombatSoundContainer.SoundCodeMissionCombatBoulderLow = SoundEvent.GetEventIdFromString("event:/mission/combat/boulder/low");
			CombatSoundContainer.SoundCodeMissionCombatBoulderMed = SoundEvent.GetEventIdFromString("event:/mission/combat/boulder/med");
			CombatSoundContainer.SoundCodeMissionCombatCutHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/cut/high");
			CombatSoundContainer.SoundCodeMissionCombatCutLow = SoundEvent.GetEventIdFromString("event:/mission/combat/cut/low");
			CombatSoundContainer.SoundCodeMissionCombatCutMed = SoundEvent.GetEventIdFromString("event:/mission/combat/cut/med");
			CombatSoundContainer.SoundCodeMissionCombatMissileHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/missile/high");
			CombatSoundContainer.SoundCodeMissionCombatMissileLow = SoundEvent.GetEventIdFromString("event:/mission/combat/missile/low");
			CombatSoundContainer.SoundCodeMissionCombatMissileMed = SoundEvent.GetEventIdFromString("event:/mission/combat/missile/med");
			CombatSoundContainer.SoundCodeMissionCombatPierceHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/pierce/high");
			CombatSoundContainer.SoundCodeMissionCombatPierceLow = SoundEvent.GetEventIdFromString("event:/mission/combat/pierce/low");
			CombatSoundContainer.SoundCodeMissionCombatPierceMed = SoundEvent.GetEventIdFromString("event:/mission/combat/pierce/med");
			CombatSoundContainer.SoundCodeMissionCombatPunchHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/punch/high");
			CombatSoundContainer.SoundCodeMissionCombatPunchLow = SoundEvent.GetEventIdFromString("event:/mission/combat/punch/low");
			CombatSoundContainer.SoundCodeMissionCombatPunchMed = SoundEvent.GetEventIdFromString("event:/mission/combat/punch/med");
			CombatSoundContainer.SoundCodeMissionCombatThrowingAxeHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/high");
			CombatSoundContainer.SoundCodeMissionCombatThrowingAxeLow = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/low");
			CombatSoundContainer.SoundCodeMissionCombatThrowingAxeMed = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/med");
			CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/high");
			CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerLow = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/low");
			CombatSoundContainer.SoundCodeMissionCombatThrowingDaggerMed = SoundEvent.GetEventIdFromString("event:/mission/combat/throwing/med");
			CombatSoundContainer.SoundCodeMissionCombatThrowingStoneHigh = SoundEvent.GetEventIdFromString("event:/mission/combat/throwingstone/high");
			CombatSoundContainer.SoundCodeMissionCombatThrowingStoneLow = SoundEvent.GetEventIdFromString("event:/mission/combat/throwingstone/low");
			CombatSoundContainer.SoundCodeMissionCombatThrowingStoneMed = SoundEvent.GetEventIdFromString("event:/mission/combat/throwingstone/med");
			CombatSoundContainer.SoundCodeMissionCombatChargeDamage = SoundEvent.GetEventIdFromString("event:/mission/combat/charge/damage");
			CombatSoundContainer.SoundCodeMissionCombatKick = SoundEvent.GetEventIdFromString("event:/mission/combat/kick");
			CombatSoundContainer.SoundCodeMissionCombatPlayerhit = SoundEvent.GetEventIdFromString("event:/mission/combat/playerHit");
			CombatSoundContainer.SoundCodeMissionCombatWoodShieldBash = SoundEvent.GetEventIdFromString("event:/mission/combat/shield/bash");
			CombatSoundContainer.SoundCodeMissionCombatMetalShieldBash = SoundEvent.GetEventIdFromString("event:/mission/combat/shield/metal_bash");
		}
	}
}

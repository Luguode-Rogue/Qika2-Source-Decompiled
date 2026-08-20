using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F2 RID: 498
	public static class ItemPhysicsSoundContainer
	{
		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001D3E RID: 7486 RVA: 0x00063AD5 File Offset: 0x00061CD5
		// (set) Token: 0x06001D3F RID: 7487 RVA: 0x00063ADC File Offset: 0x00061CDC
		public static int SoundCodePhysicsBoulderDefault { get; private set; }

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001D40 RID: 7488 RVA: 0x00063AE4 File Offset: 0x00061CE4
		// (set) Token: 0x06001D41 RID: 7489 RVA: 0x00063AEB File Offset: 0x00061CEB
		public static int SoundCodePhysicsArrowlikeDefault { get; private set; }

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001D42 RID: 7490 RVA: 0x00063AF3 File Offset: 0x00061CF3
		// (set) Token: 0x06001D43 RID: 7491 RVA: 0x00063AFA File Offset: 0x00061CFA
		public static int SoundCodePhysicsBowlikeDefault { get; private set; }

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001D44 RID: 7492 RVA: 0x00063B02 File Offset: 0x00061D02
		// (set) Token: 0x06001D45 RID: 7493 RVA: 0x00063B09 File Offset: 0x00061D09
		public static int SoundCodePhysicsDaggerlikeDefault { get; private set; }

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x00063B11 File Offset: 0x00061D11
		// (set) Token: 0x06001D47 RID: 7495 RVA: 0x00063B18 File Offset: 0x00061D18
		public static int SoundCodePhysicsGreatswordlikeDefault { get; private set; }

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x00063B20 File Offset: 0x00061D20
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x00063B27 File Offset: 0x00061D27
		public static int SoundCodePhysicsShieldlikeDefault { get; private set; }

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x00063B2F File Offset: 0x00061D2F
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x00063B36 File Offset: 0x00061D36
		public static int SoundCodePhysicsSpearlikeDefault { get; private set; }

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x00063B3E File Offset: 0x00061D3E
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x00063B45 File Offset: 0x00061D45
		public static int SoundCodePhysicsSwordlikeDefault { get; private set; }

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x00063B4D File Offset: 0x00061D4D
		// (set) Token: 0x06001D4F RID: 7503 RVA: 0x00063B54 File Offset: 0x00061D54
		public static int SoundCodePhysicsBoulderWood { get; private set; }

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x00063B5C File Offset: 0x00061D5C
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x00063B63 File Offset: 0x00061D63
		public static int SoundCodePhysicsArrowlikeWood { get; private set; }

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x00063B6B File Offset: 0x00061D6B
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x00063B72 File Offset: 0x00061D72
		public static int SoundCodePhysicsBowlikeWood { get; private set; }

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x00063B7A File Offset: 0x00061D7A
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x00063B81 File Offset: 0x00061D81
		public static int SoundCodePhysicsDaggerlikeWood { get; private set; }

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x00063B89 File Offset: 0x00061D89
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x00063B90 File Offset: 0x00061D90
		public static int SoundCodePhysicsGreatswordlikeWood { get; private set; }

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x00063B98 File Offset: 0x00061D98
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x00063B9F File Offset: 0x00061D9F
		public static int SoundCodePhysicsShieldlikeWood { get; private set; }

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x00063BA7 File Offset: 0x00061DA7
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x00063BAE File Offset: 0x00061DAE
		public static int SoundCodePhysicsSpearlikeWood { get; private set; }

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x00063BB6 File Offset: 0x00061DB6
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x00063BBD File Offset: 0x00061DBD
		public static int SoundCodePhysicsSwordlikeWood { get; private set; }

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x00063BC5 File Offset: 0x00061DC5
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x00063BCC File Offset: 0x00061DCC
		public static int SoundCodePhysicsBoulderStone { get; private set; }

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x00063BD4 File Offset: 0x00061DD4
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x00063BDB File Offset: 0x00061DDB
		public static int SoundCodePhysicsArrowlikeStone { get; private set; }

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x00063BE3 File Offset: 0x00061DE3
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x00063BEA File Offset: 0x00061DEA
		public static int SoundCodePhysicsBowlikeStone { get; private set; }

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x00063BF2 File Offset: 0x00061DF2
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x00063BF9 File Offset: 0x00061DF9
		public static int SoundCodePhysicsDaggerlikeStone { get; private set; }

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x00063C01 File Offset: 0x00061E01
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x00063C08 File Offset: 0x00061E08
		public static int SoundCodePhysicsGreatswordlikeStone { get; private set; }

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x00063C10 File Offset: 0x00061E10
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x00063C17 File Offset: 0x00061E17
		public static int SoundCodePhysicsShieldlikeStone { get; private set; }

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x00063C1F File Offset: 0x00061E1F
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x00063C26 File Offset: 0x00061E26
		public static int SoundCodePhysicsSpearlikeStone { get; private set; }

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x00063C2E File Offset: 0x00061E2E
		// (set) Token: 0x06001D6D RID: 7533 RVA: 0x00063C35 File Offset: 0x00061E35
		public static int SoundCodePhysicsSwordlikeStone { get; private set; }

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001D6E RID: 7534 RVA: 0x00063C3D File Offset: 0x00061E3D
		// (set) Token: 0x06001D6F RID: 7535 RVA: 0x00063C44 File Offset: 0x00061E44
		public static int SoundCodePhysicsWater { get; private set; }

		// Token: 0x06001D70 RID: 7536 RVA: 0x00063C4C File Offset: 0x00061E4C
		static ItemPhysicsSoundContainer()
		{
			ItemPhysicsSoundContainer.UpdateItemPhysicsSoundCodes();
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x00063C54 File Offset: 0x00061E54
		private static void UpdateItemPhysicsSoundCodes()
		{
			ItemPhysicsSoundContainer.SoundCodePhysicsBoulderDefault = SoundEvent.GetEventIdFromString("event:/physics/boulder/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/arrowlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/bowlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/daggerlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/greatswordlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/shieldlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/spearlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeDefault = SoundEvent.GetEventIdFromString("event:/physics/swordlike/default");
			ItemPhysicsSoundContainer.SoundCodePhysicsBoulderWood = SoundEvent.GetEventIdFromString("event:/physics/boulder/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeWood = SoundEvent.GetEventIdFromString("event:/physics/arrowlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeWood = SoundEvent.GetEventIdFromString("event:/physics/bowlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeWood = SoundEvent.GetEventIdFromString("event:/physics/daggerlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeWood = SoundEvent.GetEventIdFromString("event:/physics/greatswordlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeWood = SoundEvent.GetEventIdFromString("event:/physics/shieldlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeWood = SoundEvent.GetEventIdFromString("event:/physics/spearlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeWood = SoundEvent.GetEventIdFromString("event:/physics/swordlike/wood");
			ItemPhysicsSoundContainer.SoundCodePhysicsBoulderStone = SoundEvent.GetEventIdFromString("event:/physics/boulder/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsArrowlikeStone = SoundEvent.GetEventIdFromString("event:/physics/arrowlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsBowlikeStone = SoundEvent.GetEventIdFromString("event:/physics/bowlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsDaggerlikeStone = SoundEvent.GetEventIdFromString("event:/physics/daggerlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsGreatswordlikeStone = SoundEvent.GetEventIdFromString("event:/physics/greatswordlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsShieldlikeStone = SoundEvent.GetEventIdFromString("event:/physics/shieldlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsSpearlikeStone = SoundEvent.GetEventIdFromString("event:/physics/spearlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsSwordlikeStone = SoundEvent.GetEventIdFromString("event:/physics/swordlike/stone");
			ItemPhysicsSoundContainer.SoundCodePhysicsWater = SoundEvent.GetEventIdFromString("event:/physics/water");
		}
	}
}

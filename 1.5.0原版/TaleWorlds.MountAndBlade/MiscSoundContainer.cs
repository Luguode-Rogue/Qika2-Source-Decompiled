using System;
using TaleWorlds.Engine;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020001F3 RID: 499
	public static class MiscSoundContainer
	{
		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x06001D72 RID: 7538 RVA: 0x00063DD8 File Offset: 0x00061FD8
		// (set) Token: 0x06001D73 RID: 7539 RVA: 0x00063DDF File Offset: 0x00061FDF
		public static int SoundCodeMovementFoleyDoorOpen { get; private set; }

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001D74 RID: 7540 RVA: 0x00063DE7 File Offset: 0x00061FE7
		// (set) Token: 0x06001D75 RID: 7541 RVA: 0x00063DEE File Offset: 0x00061FEE
		public static int SoundCodeMovementFoleyDoorClose { get; private set; }

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001D76 RID: 7542 RVA: 0x00063DF6 File Offset: 0x00061FF6
		// (set) Token: 0x06001D77 RID: 7543 RVA: 0x00063DFD File Offset: 0x00061FFD
		public static int SoundCodeAmbientNodeSiegeBallistaFire { get; private set; }

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x00063E05 File Offset: 0x00062005
		// (set) Token: 0x06001D79 RID: 7545 RVA: 0x00063E0C File Offset: 0x0006200C
		public static int SoundCodeAmbientNodeSiegeMangonelFire { get; private set; }

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x00063E14 File Offset: 0x00062014
		// (set) Token: 0x06001D7B RID: 7547 RVA: 0x00063E1B File Offset: 0x0006201B
		public static int SoundCodeAmbientNodeSiegeTrebuchetFire { get; private set; }

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x00063E23 File Offset: 0x00062023
		// (set) Token: 0x06001D7D RID: 7549 RVA: 0x00063E2A File Offset: 0x0006202A
		public static int SoundCodeAmbientNodeSiegeBallistaHit { get; private set; }

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x00063E32 File Offset: 0x00062032
		// (set) Token: 0x06001D7F RID: 7551 RVA: 0x00063E39 File Offset: 0x00062039
		public static int SoundCodeAmbientNodeSiegeBoulderHit { get; private set; }

		// Token: 0x06001D80 RID: 7552 RVA: 0x00063E41 File Offset: 0x00062041
		static MiscSoundContainer()
		{
			MiscSoundContainer.UpdateMiscSoundCodes();
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x00063E48 File Offset: 0x00062048
		private static void UpdateMiscSoundCodes()
		{
			MiscSoundContainer.SoundCodeMovementFoleyDoorOpen = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/door_open");
			MiscSoundContainer.SoundCodeMovementFoleyDoorClose = SoundEvent.GetEventIdFromString("event:/mission/movement/foley/door_close");
			MiscSoundContainer.SoundCodeAmbientNodeSiegeBallistaFire = SoundEvent.GetEventIdFromString("event:/map/ambient/node/siege/ballista_fire");
			MiscSoundContainer.SoundCodeAmbientNodeSiegeMangonelFire = SoundEvent.GetEventIdFromString("event:/map/ambient/node/siege/mangonel_fire");
			MiscSoundContainer.SoundCodeAmbientNodeSiegeTrebuchetFire = SoundEvent.GetEventIdFromString("event:/map/ambient/node/siege/trebuchet_fire");
			MiscSoundContainer.SoundCodeAmbientNodeSiegeBallistaHit = SoundEvent.GetEventIdFromString("event:/map/ambient/node/siege/ballista_hit");
			MiscSoundContainer.SoundCodeAmbientNodeSiegeBoulderHit = SoundEvent.GetEventIdFromString("event:/map/ambient/node/siege/boulder_hit");
		}
	}
}

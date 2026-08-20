using System;

namespace NavalDLC.Missions.ShipInput
{
	// Token: 0x0200008B RID: 139
	public struct ShipInputRecord
	{
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00045B62 File Offset: 0x00043D62
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x00045B6A File Offset: 0x00043D6A
		public RowerLateralInput RowerLateral { get; private set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00045B73 File Offset: 0x00043D73
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x00045B7B File Offset: 0x00043D7B
		public RowerLongitudinalInput RowerLongitudinal { get; private set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00045B84 File Offset: 0x00043D84
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x00045B8C File Offset: 0x00043D8C
		public RowerLongitudinalInput RowerLongitudinalDoubleTap { get; private set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00045B95 File Offset: 0x00043D95
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x00045B9D File Offset: 0x00043D9D
		public float RudderLateral { get; private set; }

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00045BA6 File Offset: 0x00043DA6
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x00045BAE File Offset: 0x00043DAE
		public SailInput Sail { get; private set; }

		// Token: 0x060009DA RID: 2522 RVA: 0x00045BB7 File Offset: 0x00043DB7
		public ShipInputRecord(RowerLateralInput rowerLateral, RowerLongitudinalInput rowerLongitudinal, RowerLongitudinalInput rowerLongitudinalDoubleTap, float rudderLateral, SailInput sail)
		{
			this.RowerLateral = rowerLateral;
			this.RowerLongitudinal = rowerLongitudinal;
			this.RowerLongitudinalDoubleTap = rowerLongitudinalDoubleTap;
			this.RudderLateral = rudderLateral;
			this.Sail = sail;
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00045BDE File Offset: 0x00043DDE
		public void SetRowerLateral(RowerLateralInput value)
		{
			this.RowerLateral = value;
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x00045BE7 File Offset: 0x00043DE7
		public void SetRowerLongitudinal(RowerLongitudinalInput value)
		{
			this.RowerLongitudinal = value;
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00045BF0 File Offset: 0x00043DF0
		public void SetRowerLongitudinalDoupleTap(RowerLongitudinalInput value)
		{
			this.RowerLongitudinalDoubleTap = value;
		}

		// Token: 0x060009DE RID: 2526 RVA: 0x00045BF9 File Offset: 0x00043DF9
		public void SetRudderLateral(float value)
		{
			this.RudderLateral = value;
		}

		// Token: 0x060009DF RID: 2527 RVA: 0x00045C02 File Offset: 0x00043E02
		public void SetSail(SailInput value)
		{
			this.Sail = value;
		}

		// Token: 0x060009E0 RID: 2528 RVA: 0x00045C0B File Offset: 0x00043E0B
		public static ShipInputRecord None()
		{
			return new ShipInputRecord(RowerLateralInput.None, RowerLongitudinalInput.None, RowerLongitudinalInput.None, 0f, SailInput.Raised);
		}

		// Token: 0x060009E1 RID: 2529 RVA: 0x00045C1B File Offset: 0x00043E1B
		public static ShipInputRecord Stop()
		{
			return new ShipInputRecord(RowerLateralInput.Stop, RowerLongitudinalInput.Stop, RowerLongitudinalInput.Stop, 0f, SailInput.Raised);
		}
	}
}

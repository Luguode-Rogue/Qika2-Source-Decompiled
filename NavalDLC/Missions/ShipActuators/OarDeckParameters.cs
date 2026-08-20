using System;

namespace NavalDLC.Missions.ShipActuators
{
	// Token: 0x02000094 RID: 148
	public class OarDeckParameters
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x0004A200 File Offset: 0x00048400
		// (set) Token: 0x06000A8F RID: 2703 RVA: 0x0004A208 File Offset: 0x00048408
		public float VerticalBaseAngle { get; private set; }

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x0004A211 File Offset: 0x00048411
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x0004A219 File Offset: 0x00048419
		public float LateralBaseAngle { get; private set; }

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x0004A222 File Offset: 0x00048422
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x0004A22A File Offset: 0x0004842A
		public float VerticalRotationAngle { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x0004A233 File Offset: 0x00048433
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x0004A23B File Offset: 0x0004843B
		public float LateralRotationAngle { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000A96 RID: 2710 RVA: 0x0004A244 File Offset: 0x00048444
		// (set) Token: 0x06000A97 RID: 2711 RVA: 0x0004A24C File Offset: 0x0004844C
		public float OarLength { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000A98 RID: 2712 RVA: 0x0004A255 File Offset: 0x00048455
		// (set) Token: 0x06000A99 RID: 2713 RVA: 0x0004A25D File Offset: 0x0004845D
		public float RetractionRate { get; private set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x0004A266 File Offset: 0x00048466
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x0004A26E File Offset: 0x0004846E
		public float RetractionOffset { get; private set; }

		// Token: 0x06000A9C RID: 2716 RVA: 0x0004A277 File Offset: 0x00048477
		public OarDeckParameters(float verticalBaseAngle = 0.2617994f, float lateralBaseAngle = 0f, float verticalRotationAngle = 0.17453292f, float lateralRotationAngle = 0.30019665f, float oarLength = 4f, float retractionRate = 0.4f, float retractionOffset = 1f)
		{
			this.SetParameters(verticalBaseAngle, lateralBaseAngle, verticalRotationAngle, lateralRotationAngle, oarLength, retractionRate, retractionOffset);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x0004A290 File Offset: 0x00048490
		public OarDeckParameters()
		{
			this.SetParameters(0.2617994f, 0f, 0.17453292f, 0.30019665f, 4f, 0.4f, 1f);
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x0004A2C1 File Offset: 0x000484C1
		public void SetParameters(float verticalBaseAngle = 0.2617994f, float lateralBaseAngle = 0f, float verticalRotationAngle = 0.17453292f, float lateralRotationAngle = 0.30019665f, float oarLength = 4f, float retractionRate = 0.4f, float retractionOffset = 1f)
		{
			this.VerticalBaseAngle = verticalBaseAngle;
			this.LateralBaseAngle = lateralBaseAngle;
			this.VerticalRotationAngle = verticalRotationAngle;
			this.LateralRotationAngle = lateralRotationAngle;
			this.OarLength = oarLength;
			this.RetractionRate = retractionRate;
			this.RetractionOffset = retractionOffset;
		}

		// Token: 0x04000612 RID: 1554
		public const float DefaultVerticalBaseAngle = 0.2617994f;

		// Token: 0x04000613 RID: 1555
		public const float DefaultLateralBaseAngle = 0f;

		// Token: 0x04000614 RID: 1556
		public const float DefaultVerticalRotationAngle = 0.17453292f;

		// Token: 0x04000615 RID: 1557
		public const float DefaultLateralRotationAngle = 0.30019665f;

		// Token: 0x04000616 RID: 1558
		public const float DefaultOarLength = 4f;

		// Token: 0x04000617 RID: 1559
		public const float DefaultRetractionRate = 0.4f;

		// Token: 0x04000618 RID: 1560
		public const float DefaultRetractionOffset = 1f;
	}
}

using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000258 RID: 600
	public class CompassMarker
	{
		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x0007880E File Offset: 0x00076A0E
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x00078816 File Offset: 0x00076A16
		public string Id { get; private set; }

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x0007881F File Offset: 0x00076A1F
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x00078827 File Offset: 0x00076A27
		public float Angle { get; private set; }

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x00078830 File Offset: 0x00076A30
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x00078838 File Offset: 0x00076A38
		public bool IsPrimary { get; private set; }

		// Token: 0x0600222F RID: 8751 RVA: 0x00078841 File Offset: 0x00076A41
		public CompassMarker(string id, float angle, bool isPrimary)
		{
			this.Id = id;
			this.Angle = angle % 360f;
			this.IsPrimary = isPrimary;
		}
	}
}

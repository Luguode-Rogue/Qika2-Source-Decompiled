using System;
using TaleWorlds.InputSystem;

namespace NavalDLC.HotKeyCategories
{
	// Token: 0x02000101 RID: 257
	public class NavalCheatsHotKeyCategory : GameKeyContext
	{
		// Token: 0x0600132B RID: 4907 RVA: 0x0008C47C File Offset: 0x0008A67C
		public NavalCheatsHotKeyCategory() : base("NavalCheatsHotKeyCategory", 0, GameKeyContext.GameKeyContextType.AuxiliaryNotSerialized)
		{
			base.RegisterHotKey(new HotKey("DebugSailingMoveToLeft", "NavalCheatsHotKeyCategory", InputKey.A, HotKey.Modifiers.Alt, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("DebugSailingMoveToRight", "NavalCheatsHotKeyCategory", InputKey.D, HotKey.Modifiers.Alt, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("DebugRammingCollision", "NavalCheatsHotKeyCategory", InputKey.R, HotKey.Modifiers.Shift | HotKey.Modifiers.Alt, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("DebugDealSiegeEngineDamage", "NavalCheatsHotKeyCategory", InputKey.B, HotKey.Modifiers.Shift | HotKey.Modifiers.Alt, HotKey.Modifiers.None), true);
			base.RegisterHotKey(new HotKey("DebugSetWindDirection", "NavalCheatsHotKeyCategory", InputKey.W, HotKey.Modifiers.Shift | HotKey.Modifiers.Alt, HotKey.Modifiers.None), true);
		}

		// Token: 0x04000AEF RID: 2799
		public const string CategoryId = "NavalCheatsHotKeyCategory";

		// Token: 0x04000AF0 RID: 2800
		public const string DebugSailingMoveToRight = "DebugSailingMoveToRight";

		// Token: 0x04000AF1 RID: 2801
		public const string DebugSailingMoveToLeft = "DebugSailingMoveToLeft";

		// Token: 0x04000AF2 RID: 2802
		public const string DebugRammingCollision = "DebugRammingCollision";

		// Token: 0x04000AF3 RID: 2803
		public const string DebugDealSiegeEngineDamage = "DebugDealSiegeEngineDamage";

		// Token: 0x04000AF4 RID: 2804
		public const string DebugSetWindDirection = "DebugSetWindDirection";
	}
}
